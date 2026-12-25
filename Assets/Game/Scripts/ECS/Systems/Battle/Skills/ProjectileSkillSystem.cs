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
		private readonly EcsPool<AimPoint> _aimPointPool;
		private readonly EcsPool<HasTargetComponent> _targetPool;
		private readonly EcsPool<PositionComponent> _positionPool;
		private readonly EcsPool<Maskable> _maskPool;
		private readonly EcsPool<AoeSkillComponent> _aoePool;
		private readonly EcsPool<ChildComponent> _childPool;
		private readonly EcsPool<ProjectileSkillComponent> _projectileSkillPool;
		private readonly EcsPool<SkillId> _skillIdPool;
		private readonly EcsPool<Damage> _damagePool;
		private readonly EcsPool<TimerComponent> _timerPool;
		private readonly EcsPool<CooldownComponent> _cooldownPool;
		private readonly EcsPool<MonoReference<ProjectileView>> _projectileViewPool;
		private readonly EcsPool<ProjectileComponent> _projectilePool;
		private readonly EcsPool<ArcProjectileTrajectory> _arcTrajectoryPool;

		[Inject]
		public ProjectileLaunchSystem(EcsWorld world, CMS cms, IObjectPool objectPool)
		{
			_world = world;
			_cms = cms;
			_objectPool = objectPool;
			_skillFilter = world.Filter<SkillId>().Inc<UseRequest>().Inc<ProjectileSkillComponent>()
				.Exc<CooldownComponent>().End();
			_aimPointPool = world.GetPool<AimPoint>();
			_targetPool = world.GetPool<HasTargetComponent>();
			_positionPool = world.GetPool<PositionComponent>();
			_maskPool = world.GetPool<Maskable>();
			_aoePool = world.GetPool<AoeSkillComponent>();
			_childPool = world.GetPool<ChildComponent>();
			_projectileSkillPool = world.GetPool<ProjectileSkillComponent>();
			_skillIdPool = world.GetPool<SkillId>();
			_damagePool = world.GetPool<Damage>();
			_timerPool = world.GetPool<TimerComponent>();
			_cooldownPool = world.GetPool<CooldownComponent>();
			_projectileViewPool = world.GetPool<MonoReference<ProjectileView>>();
			_projectilePool = world.GetPool<ProjectileComponent>();
			_arcTrajectoryPool = world.GetPool<ArcProjectileTrajectory>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _skillFilter)
			{
				var ownerEntity = _childPool.Get(skillEntity).OwnerEntity;
				var skill = _projectileSkillPool.Get(skillEntity);
				var aimPoint = _aimPointPool.Get(ownerEntity);
				var targetPosition = aimPoint.Position;
				var targetEntity = _targetPool.Has(ownerEntity) ? _targetPool.Get(ownerEntity).TargetEntity : -1;
				var layerMask = _maskPool.Get(skillEntity).LayerMask;
				var config = _cms.GameConfig.Skills.Get(_skillIdPool.Get(skillEntity));
				var ownerPosition = _positionPool.Get(ownerEntity).Value;
				var projectileCount = Mathf.Max(MinimumProjectileCount, skill.ProjectilesCount);
				var damage = _damagePool.Get(skillEntity).Value;
				var hasAoe = _aoePool.Has(skillEntity);
				var aoe = hasAoe ? _aoePool.Get(skillEntity) : default;

				for (var i = 0; i < projectileCount; i++)
				{
					var spawnDelay = i == 0
						? 0f
						: ProjectileVolleyDuration * i / (projectileCount - MinimumProjectileCount);
					if (i == 0)
					{
						SpawnProjectile(skillEntity, ownerEntity, targetEntity, targetPosition, ownerPosition,
							skill, layerMask, damage, hasAoe, aoe);
						continue;
					}

					var timerEntity = _world.NewEntity(ownerEntity);
					ref var timer = ref _timerPool.Add(timerEntity);
					timer.TimeLeft = spawnDelay;
					timer.Callback = () => SpawnProjectile(skillEntity, ownerEntity, targetEntity, targetPosition,
						ownerPosition, skill, layerMask, damage, hasAoe, aoe);
				}

				if (config.Cooldown > 0)
					_cooldownPool.Add(skillEntity).TimeLeft = config.Cooldown;
			}
		}

		private void SpawnProjectile(int skillEntity, int ownerEntity, int targetEntity, Vector3 targetPosition, Vector3 ownerPosition,
			ProjectileSkillComponent skill, int layerMask, float damage, bool hasAoe, AoeSkillComponent aoe)
		{
			var spawnOffset = Random.insideUnitCircle * SpawnOffsetRadius;
			var landingOffset = Random.insideUnitCircle * LandingOffsetRadius;
			var startPosition = ownerPosition + Vector3.up * SpawnHeight + new Vector3(spawnOffset.x, 0, spawnOffset.y);
			targetPosition += new Vector3(landingOffset.x, 0, landingOffset.y);

			var projectileEntity = _world.NewEntity(ownerEntity);
			var view = _objectPool.Get<ProjectileView>(skill.PoolKey, _world.GetEntityLifetime(projectileEntity));
			view.CachedTransform.position = startPosition;

			_projectileViewPool.Add(projectileEntity).Reference = view;
			ref var projectile = ref _projectilePool.Add(projectileEntity);
			projectile.StartPosition = startPosition;
			projectile.TargetPosition = targetPosition;
			projectile.Speed = skill.Speed;
			projectile.HorizontalDistance = Vector2.Distance(
				new Vector2(startPosition.x, startPosition.z), new Vector2(targetPosition.x, targetPosition.z));
			projectile.Damage = damage;
			projectile.SourceEntity = skillEntity;
			projectile.TargetEntity = targetEntity;
			projectile.LayerMask = layerMask;

			if (skill.TrajectoryType == ProjectileTrajectoryType.Arc)
				_arcTrajectoryPool.Add(projectileEntity);
			if (hasAoe)
				_aoePool.Add(projectileEntity) = aoe;
		}
	}
}