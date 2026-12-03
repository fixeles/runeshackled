using Database;
using ECS.Components;
using ECS.Extensions;
using ECS.Mono;
using Enum;
using FPS.Pool;
using JetBrains.Collections.Viewable;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle
{
	public class CombatUnitInitSystem : IEcsRunSystem
	{
		private readonly EcsFilter _filter;
		private readonly EcsFilter _playerFilter;
		private readonly EcsWorld _world;
		private readonly IObjectPool _objectPool;
		private readonly CMS _cms;

		[Inject]
		public CombatUnitInitSystem(EcsWorld world, IObjectPool objectPool, CMS cms)
		{
			_world = world;
			_objectPool = objectPool;
			_cms = cms;
			_filter = _world.Filter<UnitId>().Inc<InitRequest>().End();
			_playerFilter = _world.Filter<PlayerTeam>().Inc<PositionComponent>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				var id = _world.GetPool<UnitId>().Get(entity);
				var config = _cms.GameConfig.CombatUnits.Get(id);

				var follower = _objectPool.Get<NavigationFollower>(id.ToString());
				_world.GetPool<MonoReference<NavigationFollower>>().Add(entity).Reference = follower;
				var position = follower.CachedTransform.position;
				if (_world.GetPool<EnemyTeam>().Has(entity))
					position = GetEnemySpawnPosition(config, position);

				follower.CachedTransform.position = position;
				_world.GetPool<PositionComponent>().Add(entity).Value = position;


				AddHitable(entity, config, follower);
				AddAggro(entity, config);
				TryAddAttack(entity, follower);
				AddLookTracker(entity, config, follower);
				AddSkills(entity, config);
				AddNavigation(entity, config, position);
			}
		}

		private Vector3 GetEnemySpawnPosition(CombatUnitConfig config, Vector3 fallbackPosition)
		{
			foreach (var playerEntity in _playerFilter)
			{
				var playerPosition = _world.GetPool<PositionComponent>().Get(playerEntity).Value;
				var direction = Random.insideUnitCircle.normalized;
				if (direction.sqrMagnitude == 0)
					direction = Vector2.right;

				var spawnDistance = Mathf.Max(0, config.AggroRadius - 0.1f);
				return playerPosition + new Vector3(direction.x, 0, direction.y) * spawnDistance;
			}

			return fallbackPosition;
		}

		private void AddNavigation(int entity, CombatUnitConfig config, Vector3 position)
		{
			if (config.AgentMoveSpeed <= 0)
				return;

			var agentComponent = _objectPool.Get<NavigationAgent>();
			_world.GetPool<MonoReference<NavigationAgent>>().Add(entity).Reference = agentComponent;
			agentComponent.CachedTransform.position = position;
			agentComponent.Agent.Warp(position);
			agentComponent.Agent.acceleration = config.AgentAcceleration;
			agentComponent.Agent.speed = config.AgentMoveSpeed;
			agentComponent.Agent.angularSpeed = config.AgentAngularSpeed;
		}


		private void TryAddAttack(int enemyEntity, NavigationFollower follower)
		{
			_world.GetPool<MonoReference<AttackableMono>>().Add(enemyEntity).Reference
				= follower.GetComponent<AttackableMono>();
		}

		private void AddHitable(int entity, CombatUnitConfig config, NavigationFollower follower)
		{
			if (config.Health <= 0)
				return;

			ref var health = ref _world.GetPool<HealthComponent>().Add(entity);
			health.MaxHealth = config.Health;
			health.CurrentHealth = config.Health;

			var hitable = _world.GetPool<MonoReference<HitableMono>>().Add(entity).Reference =
				follower.GetComponentInChildren<HitableMono>();
			hitable.Entity = entity;
			hitable.SetActive(true);
		}

		private void AddLookTracker(int entity, CombatUnitConfig config, NavigationFollower navigationFollower)
		{
			ref var lookComponent = ref _world.GetPool<LookDirection>().Add(entity);
			lookComponent.Tracker = navigationFollower.GetComponentInChildren<LookTracker>();
			lookComponent.TargetRotation = Quaternion.identity;
			lookComponent.RotationSpeed = config.RotationSpeed;
		}

		private void AddAggro(int enemyEntity, CombatUnitConfig config)
		{
			if (config.AggroRadius <= 0)
				return;

			_world.GetPool<AggroComponent>().Add(enemyEntity).AggroRadius = config.AggroRadius;
		}


		private void AddSkills(int ownerEntity, CombatUnitConfig config)
		{
			ref var skills = ref _world.GetPool<SkillsOwner>().Add(ownerEntity);
			skills.SkillsEntities = new int[config.Skills.Length];

			for (var i = 0; i < config.Skills.Length; i++)
			{
				var skillEntity = _world.CreateLifetimedEntity(ownerEntity);
				skills.SkillsEntities[i] = skillEntity;
				_world.GetPool<SkillId>().Add(skillEntity) = config.Skills[i];
				_world.GetPool<InitRequest>().Add(skillEntity);
				_world.GetPool<ChildComponent>().Add(skillEntity).OwnerEntity = ownerEntity;
			}
		}
	}
}
