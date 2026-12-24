using System.Collections.Generic;
using Common;
using Database;
using ECS.Components;
using ECS.Extensions;
using ECS.Mono;
using Enum;
using FPS.Pool;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.Battle
{
	public class CombatUnitInitSystem : IEcsRunSystem
	{
		private readonly EcsFilter _filter;
		private readonly EcsWorld _world;
		private readonly IObjectPool _objectPool;
		private readonly CMS _cms;
		private readonly RuntimeData _runtimeData;

		[Inject]
		public CombatUnitInitSystem(EcsWorld world, IObjectPool objectPool, CMS cms, RuntimeData runtimeData)
		{
			_world = world;
			_objectPool = objectPool;
			_cms = cms;
			_runtimeData = runtimeData;
			_filter = _world.Filter<UnitId>().Inc<InitRequest>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				var id = _world.GetPool<UnitId>().Get(entity);
				var config = _cms.GameConfig.CombatUnits.Get(id);

				var follower = _objectPool.Get<NavigationFollower>(id.ToString(), _world.GetEntityLifetime(entity));
				_world.GetPool<MonoReference<NavigationFollower>>().Add(entity).Reference = follower;
				var position = _world.GetPool<PositionComponent>().Get(entity).Value;
				follower.CachedTransform.position = position;


				AddHitable(entity, config, follower);
				AddAggro(entity, config);
				TryAddAttack(entity, follower);
				AddLookTracker(entity, config, follower);
				AddSkills(entity, config);
				AddNavigation(entity, config, position);
			}
		}

		private void AddNavigation(int entity, CombatUnitConfig config, Vector3 position)
		{
			if (config.AgentMoveSpeed <= 0)
				return;

			var agentComponent = _objectPool.Get<NavigationAgent>(_world.GetEntityLifetime(entity));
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
			var isPlayer = _world.GetPool<PlayerCharacter>().Has(ownerEntity);
			var skillIds = new List<SkillId>();
			var triggerIds = new List<TriggerId>();

			if (isPlayer)
			{
				var weaponConfig = _cms.GameConfig.Weapons.Get(_runtimeData.SelectedWeapon);
				skillIds.Add(weaponConfig.SkillId);

				foreach (var triggerId in weaponConfig.Triggers)
				{
					if (triggerId != TriggerId.OnHit)
						continue;

					skillIds.Add(SkillId.bomb_throw);
					triggerIds.Add(triggerId);
				}
			}
			else
			{
				skillIds.AddRange(config.Skills);
			}

			ref var skills = ref _world.GetPool<SkillsOwner>().Add(ownerEntity);
			skills.SkillsEntities = new int[skillIds.Count];

			for (var i = 0; i < skillIds.Count; i++)
			{
				var skillEntity = _world.NewEntity(ownerEntity);
				skills.SkillsEntities[i] = skillEntity;
				_world.GetPool<SkillId>().Add(skillEntity) = skillIds[i];
				_world.GetPool<InitRequest>().Add(skillEntity);
				_world.GetPool<ChildComponent>().Add(skillEntity).OwnerEntity = ownerEntity;

				if (isPlayer && i > 0)
					_world.GetPool<TriggerId>().Add(skillEntity) = triggerIds[i - 1];
			}
		}
	}
}