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
		private const int InvalidEntity = -1;
		private const float SpawnHeight = 1.5f;
		private const float SpawnOffsetRadius = 0.2f;
		private const float LandingOffsetRadius = 0.4f;
		private const float ProjectileVolleyDuration = 0.15f;
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly IObjectPool _objectPool;
		private readonly EcsFilter _skillFilter;
		private readonly EcsFilter _enemyFilter;
		private readonly EcsFilter _playerFilter;

		[Inject]
		public ProjectileLaunchSystem(EcsWorld world, CMS cms, IObjectPool objectPool)
		{
			_world = world;
			_cms = cms;
			_objectPool = objectPool;
			_skillFilter = world.Filter<SkillId>().Inc<UseRequest>().Inc<ProjectileSkillComponent>()
				.Exc<CooldownComponent>().End();
			_enemyFilter = world.Filter<EnemyTeam>().Inc<PositionComponent>().Inc<MonoReference<HitableMono>>().End();
			_playerFilter = world.Filter<PlayerCharacter>().Inc<PositionComponent>().Inc<MonoReference<HitableMono>>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _skillFilter)
			{
				var ownerEntity = _world.GetPool<ChildComponent>().Get(skillEntity).OwnerEntity;
				var isEnemy = _world.GetPool<EnemyTeam>().Has(ownerEntity);
				var skill = _world.GetPool<ProjectileSkillComponent>().Get(skillEntity);
				var range = _world.GetPool<Range>().Get(skillEntity).Value;
				if (string.IsNullOrEmpty(skill.PoolKey) ||
					!TryGetClosestTarget(ownerEntity, isEnemy, range, out var targetEntity, out var targetPosition))
					continue;

				var config = _cms.GameConfig.Skills.Get(_world.GetPool<SkillId>().Get(skillEntity));
				var ownerPosition = _world.GetPool<PositionComponent>().Get(ownerEntity).Value;
				var projectileCount = Mathf.Max(MinimumProjectileCount, skill.ProjectilesCount);
				var damage = _world.GetPool<Damage>().Get(skillEntity).Value;
				var aoePool = _world.GetPool<AoeSkillComponent>();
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
							skill, isEnemy, damage, hasAoe, aoe);
						continue;
					}

					var timerEntity = _world.CreateLifetimedEntity(ownerEntity);
					ref var timer = ref _world.GetPool<TimerComponent>().Add(timerEntity);
					timer.TimeLeft = spawnDelay;
					timer.Callback = () => SpawnProjectile(ownerEntity, targetEntity, targetPosition,
						ownerPosition, skill, isEnemy, damage, hasAoe, aoe);
				}

				if (config.Cooldown > 0)
					_world.GetPool<CooldownComponent>().Add(skillEntity).TimeLeft = config.Cooldown;
			}
		}

		private void SpawnProjectile(int ownerEntity, int targetEntity, Vector3 targetPosition, Vector3 ownerPosition,
			ProjectileSkillComponent skill, bool isEnemy, float damage, bool hasAoe, AoeSkillComponent aoe)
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
			projectile.LayerMask = LayerMask.GetMask(isEnemy ? "Player" : "Enemy");

			if (skill.TrajectoryType == ProjectileTrajectoryType.Arc)
				_world.GetPool<ArcProjectileTrajectory>().Add(projectileEntity);
			if (hasAoe)
				_world.GetPool<AoeSkillComponent>().Add(projectileEntity) = aoe;

			_world.OnLifetimeTerminated(projectileEntity, () => _objectPool.Return(view));
		}

		private bool TryGetClosestTarget(int ownerEntity, bool isEnemy, float range, out int closestEntity, out Vector3 closestPosition)
		{
			closestEntity = InvalidEntity;
			closestPosition = default;
			var ownerPosition = _world.GetPool<PositionComponent>().Get(ownerEntity).Value;
			var closestSqrDistance = range * range;
			var candidates = isEnemy ? _playerFilter : _enemyFilter;
			var healthPool = _world.GetPool<HealthComponent>();
			var hitablePool = _world.GetPool<MonoReference<HitableMono>>();

			foreach (var candidate in candidates)
			{
				if (!healthPool.Has(candidate) || !hitablePool.Has(candidate))
					continue;

				var hitable = hitablePool.Get(candidate).Reference;
				if (!hitable || !hitable.gameObject.activeInHierarchy)
					continue;

				var position = hitable.AimPoint ? hitable.AimPoint.position : _world.GetPool<PositionComponent>().Get(candidate).Value;
				var sqrDistance = (position - ownerPosition).sqrMagnitude;
				if (sqrDistance >= closestSqrDistance)
					continue;

				closestSqrDistance = sqrDistance;
				closestEntity = candidate;
				closestPosition = position;
			}

			return closestEntity != InvalidEntity;
		}
	}
}