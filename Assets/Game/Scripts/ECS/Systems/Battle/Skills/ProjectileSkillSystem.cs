using Database;
using ECS.Components;
using ECS.Extensions;
using ECS.Mono;
using Enum;
using FPS.Pool;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle.Skills
{
	public class ProjectileLaunchSystem : IEcsRunSystem
	{
		private const int MinimumProjectileCount = 1;
		private const float SpawnHeight = 1.5f;
		private const float SpawnOffsetRadius = 0.2f;
		private const float LandingOffsetRadius = 0.4f;
		private const float ProjectileVolleyDuration = 0.15f;
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly IObjectPool _objectPool;
		private readonly EcsFilter _skillFilter;

		[Inject]
		public ProjectileLaunchSystem(EcsWorld world, CMS cms, IObjectPool objectPool)
		{
			_world = world;
			_cms = cms;
			_objectPool = objectPool;
			_skillFilter = world.Filter<SkillId>().Inc<UseRequest>().Inc<ProjectileSkillComponent>()
				.Exc<CooldownComponent>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _skillFilter)
			{
				var aimPointPool = _world.GetPool<AimPoint>();
				var targetPool = _world.GetPool<HasTargetComponent>();
				var positionPool = _world.GetPool<PositionComponent>();
				var maskPool = _world.GetPool<Maskable>();
				var aoePool = _world.GetPool<AoeSkillComponent>();
				var ownerEntity = _world.GetPool<ChildComponent>().Get(skillEntity).OwnerEntity;
				var skill = _world.GetPool<ProjectileSkillComponent>().Get(skillEntity);
				if (string.IsNullOrEmpty(skill.PoolKey) || !aimPointPool.Has(ownerEntity))
					continue;

				var aimPoint = aimPointPool.Get(ownerEntity);
				var targetPosition = aimPoint.Position;
				var targetEntity = targetPool.Has(ownerEntity) ? targetPool.Get(ownerEntity).TargetEntity : -1;
				var layerMask = maskPool.Get(skillEntity).LayerMask;
				var config = _cms.GameConfig.Skills.Get(_world.GetPool<SkillId>().Get(skillEntity));
				var ownerPosition = positionPool.Get(ownerEntity).Value;
				var projectileCount = Mathf.Max(MinimumProjectileCount, skill.ProjectilesCount);
				var damage = _world.GetPool<Damage>().Get(skillEntity).Value;
				var hasAoe = aoePool.Has(skillEntity);
				var aoe = hasAoe ? aoePool.Get(skillEntity) : default;

				for (var i = 0; i < projectileCount; i++)
				{
					var spawnDelay = i == 0
						? 0f
						: ProjectileVolleyDuration * i / (projectileCount - MinimumProjectileCount);
					if (i == 0)
					{
						SpawnProjectile(ownerEntity, targetEntity, targetPosition, ownerPosition,
							skill, layerMask, damage, hasAoe, aoe);
						continue;
					}

					var timerEntity = _world.CreateLifetimedEntity(ownerEntity);
					ref var timer = ref _world.GetPool<TimerComponent>().Add(timerEntity);
					timer.TimeLeft = spawnDelay;
					timer.Callback = () => SpawnProjectile(ownerEntity, targetEntity, targetPosition,
						ownerPosition, skill, layerMask, damage, hasAoe, aoe);
				}

				if (config.Cooldown > 0)
					_world.GetPool<CooldownComponent>().Add(skillEntity).TimeLeft = config.Cooldown;
			}
		}

		private void SpawnProjectile(int ownerEntity, int targetEntity, Vector3 targetPosition, Vector3 ownerPosition,
			ProjectileSkillComponent skill, int layerMask, float damage, bool hasAoe, AoeSkillComponent aoe)
		{
			var spawnOffset = Random.insideUnitCircle * SpawnOffsetRadius;
			var landingOffset = Random.insideUnitCircle * LandingOffsetRadius;
			var startPosition = ownerPosition + Vector3.up * SpawnHeight + new Vector3(spawnOffset.x, 0, spawnOffset.y);
			targetPosition += new Vector3(landingOffset.x, 0, landingOffset.y);
			var view = _objectPool.Get<ProjectileView>(skill.PoolKey);
			view.CachedTransform.position = startPosition;

			var projectileEntity = _world.CreateLifetimedEntity(ownerEntity);
			_world.GetPool<MonoReference<ProjectileView>>().Add(projectileEntity).Reference = view;
			ref var projectile = ref _world.GetPool<ProjectileComponent>().Add(projectileEntity);
			projectile.StartPosition = startPosition;
			projectile.TargetPosition = targetPosition;
			projectile.Speed = skill.Speed;
			projectile.HorizontalDistance = Vector2.Distance(
				new Vector2(startPosition.x, startPosition.z), new Vector2(targetPosition.x, targetPosition.z));
			projectile.Damage = damage;
			projectile.SourceEntity = ownerEntity;
			projectile.TargetEntity = targetEntity;
			projectile.LayerMask = layerMask;

			if (skill.TrajectoryType == ProjectileTrajectoryType.Arc)
				_world.GetPool<ArcProjectileTrajectory>().Add(projectileEntity);
			if (hasAoe)
				_world.GetPool<AoeSkillComponent>().Add(projectileEntity) = aoe;

			_world.OnLifetimeTerminated(projectileEntity, () => _objectPool.Return(view));
		}
	}
}