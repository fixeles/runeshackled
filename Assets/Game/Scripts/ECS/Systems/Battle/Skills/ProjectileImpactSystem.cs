using System.Collections.Generic;
using ECS.Components;
using ECS.Extensions;
using ECS.FSM;
using ECS.Mono;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle.Skills
{
	public class ProjectileImpactSystem : IEcsRunSystem
	{
		private const float DirectHitDamageMultiplier = 1f;
		private readonly EcsWorld _world;
		private readonly EcsFilter _filter;
		private readonly HashSet<int> _damagedTargets = new();
		private readonly EcsPool<ProjectileComponent> _projectilePool;
		private readonly EcsPool<AoeSkillComponent> _aoePool;
		private readonly EcsPool<HealthComponent> _healthPool;
		private readonly EcsPool<MonoReference<HitableMono>> _hitablePool;
		private readonly EcsPool<HitRequest> _hitRequestPool;
		private readonly EcsPool<DamageRequest> _damageRequestPool;
		private readonly EcsPool<ChildComponent> _childPool;

		[Inject]
		public ProjectileImpactSystem(EcsWorld world)
		{
			_world = world;
			_filter = world.Filter<ProjectileComponent>().Inc<ProjectileImpactRequest>().End();
			_projectilePool = world.GetPool<ProjectileComponent>();
			_aoePool = world.GetPool<AoeSkillComponent>();
			_healthPool = world.GetPool<HealthComponent>();
			_hitablePool = world.GetPool<MonoReference<HitableMono>>();
			_hitRequestPool = world.GetPool<HitRequest>();
			_damageRequestPool = world.GetPool<DamageRequest>();
			_childPool = world.GetPool<ChildComponent>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var projectileEntity in _filter)
			{
				var projectile = _projectilePool.Get(projectileEntity);
				if (_aoePool.Has(projectileEntity))
					ApplyAreaImpact(projectileEntity, projectile);
				else
					ApplyDirectImpact(projectile);

				_world.DelEntity(projectileEntity);
			}
		}

		private void ApplyAreaImpact(int projectileEntity, ProjectileComponent projectile)
		{
			var aoe = _aoePool.Get(projectileEntity);
			var hits = Physics.OverlapSphere(projectile.TargetPosition, aoe.Radius, projectile.LayerMask);
			_damagedTargets.Clear();
			foreach (var collider in hits)
			{
				var hitable = collider.GetComponentInParent<HitableMono>();
				if (!hitable || !hitable.gameObject.activeInHierarchy || !_damagedTargets.Add(hitable.Entity))
					continue;

				if (!_healthPool.Has(hitable.Entity))
					continue;

				var hitPoint = collider.ClosestPoint(projectile.TargetPosition);
				AddHitAndDamage(projectile, hitable.Entity, hitPoint,
					(hitPoint - projectile.TargetPosition).normalized, aoe.DamageMultiplier);
			}
		}

		private void ApplyDirectImpact(ProjectileComponent projectile)
		{
			if (!_hitablePool.Has(projectile.TargetEntity))
				return;

			var hitable = _hitablePool.Get(projectile.TargetEntity).Reference;
			if (!hitable || !hitable.gameObject.activeInHierarchy)
				return;

			var hitPoint = hitable.AimPoint ? hitable.AimPoint.position : projectile.TargetPosition;
			AddHitAndDamage(projectile, projectile.TargetEntity, hitPoint,
				(hitPoint - projectile.TargetPosition).normalized, DirectHitDamageMultiplier);
		}

		private void AddHitAndDamage(ProjectileComponent projectile, int targetEntity, Vector3 hitPoint,
			Vector3 hitNormal, float damageMultiplier)
		{
			var appStateLifetime = StateMachineHelper.GetAppStateLifetime(_world);
			var hitEntity = _world.NewEntity(appStateLifetime);
			ref var hitRequest = ref _hitRequestPool.Add(hitEntity);
			hitRequest.SourceEntity = projectile.SourceEntity;
			hitRequest.TargetEntity = targetEntity;
			hitRequest.HitPoint = hitPoint;
			hitRequest.HitNormal = hitNormal;

			var damageEntity = _world.NewEntity(targetEntity);
			ref var damageRequest = ref _damageRequestPool.Add(damageEntity);
			damageRequest.SourceEntity = _childPool.Get(projectile.SourceEntity).OwnerEntity;
			damageRequest.TargetEntity = targetEntity;
			damageRequest.DamageValue = projectile.Damage * damageMultiplier;
		}
	}
}