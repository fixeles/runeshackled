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

		[Inject]
		public ProjectileImpactSystem(EcsWorld world)
		{
			_world = world;
			_filter = world.Filter<ProjectileComponent>().Inc<ProjectileImpactRequest>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var projectileEntity in _filter)
			{
				var projectile = _world.GetPool<ProjectileComponent>().Get(projectileEntity);
				if (_world.GetPool<AoeSkillComponent>().Has(projectileEntity))
					ApplyAreaImpact(projectileEntity, projectile);
				else
					ApplyDirectImpact(projectile);

				_world.DelEntity(projectileEntity);
			}
		}

		private void ApplyAreaImpact(int projectileEntity, ProjectileComponent projectile)
		{
			var aoe = _world.GetPool<AoeSkillComponent>().Get(projectileEntity);
			var hits = Physics.OverlapSphere(projectile.TargetPosition, aoe.Radius, projectile.LayerMask);
			_damagedTargets.Clear();
			foreach (var collider in hits)
			{
				var hitable = collider.GetComponentInParent<HitableMono>();
				if (!hitable || !hitable.gameObject.activeInHierarchy || !_damagedTargets.Add(hitable.Entity))
					continue;

				if (!_world.GetPool<HealthComponent>().Has(hitable.Entity))
					continue;

				var hitPoint = collider.ClosestPoint(projectile.TargetPosition);
				AddHitAndDamage(projectile, hitable.Entity, hitPoint,
					(hitPoint - projectile.TargetPosition).normalized, aoe.DamageMultiplier);
			}
		}

		private void ApplyDirectImpact(ProjectileComponent projectile)
		{
			var hitablePool = _world.GetPool<MonoReference<HitableMono>>();
			if (!hitablePool.Has(projectile.TargetEntity))
				return;

			var hitable = hitablePool.Get(projectile.TargetEntity).Reference;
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
			ref var hitRequest = ref _world.GetPool<HitRequest>().Add(hitEntity);
			hitRequest.SourceEntity = projectile.SourceEntity;
			hitRequest.SourceSkillEntity = projectile.SourceSkillEntity;
			hitRequest.TargetEntity = targetEntity;
			hitRequest.HitPoint = hitPoint;
			hitRequest.HitNormal = hitNormal;

			var damageEntity = _world.NewEntity(targetEntity);
			ref var damageRequest = ref _world.GetPool<DamageRequest>().Add(damageEntity);
			damageRequest.SourceEntity = projectile.SourceEntity;
			damageRequest.TargetEntity = targetEntity;
			damageRequest.DamageValue = projectile.Damage * damageMultiplier;
		}
	}
}