using Database;
using ECS.Components;
using ECS.Mono;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle
{
	public class BattleEncounterSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly EcsFilter _requestFilter;
		private readonly EcsFilter _inProgressFilter;
		private readonly EcsFilter _enemyFilter;
		private readonly EcsFilter _difficultyFilter;
		private readonly EcsPool<DifficultyComponent> _difficultyPool;
		private readonly EcsFilter _playerFilter;
		private readonly EcsPool<PositionComponent> _positionPool;

		[Inject]
		public BattleEncounterSystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
			_requestFilter = world.Filter<MonoReference<BattleEncounterMono>>()
				.Inc<MonoReference<InteractableView>>()
				.Inc<InteractRequest>()
				.End();
			_inProgressFilter = world.Filter<MonoReference<BattleEncounterMono>>()
				.Inc<InProgress>()
				.End();
			_enemyFilter = world.Filter<EncounterEnemyComponent>().End();
			_difficultyFilter = world.Filter<DifficultyComponent>().End();
			_difficultyPool = world.GetPool<DifficultyComponent>();
			_playerFilter = world.Filter<PlayerCharacter>().Inc<PositionComponent>().End();
			_positionPool = world.GetPool<PositionComponent>();
		}

		public void Run(IEcsSystems systems)
		{
			TryStartEncounters();
			CompleteFinishedEncounters();
		}

		private void TryStartEncounters()
		{
			foreach (var encounterEntity in _requestFilter)
			{
				var requestPool = _world.GetPool<InteractRequest>();
				var interactablePool = _world.GetPool<MonoReference<InteractableView>>();
				var levelTargetPool = _world.GetPool<LevelTarget>();
				requestPool.Del(encounterEntity);
				interactablePool.Del(encounterEntity);
				if (levelTargetPool.Has(encounterEntity))
					levelTargetPool.Del(encounterEntity);

				var encounter = _world.GetPool<MonoReference<BattleEncounterMono>>().Get(encounterEntity).Reference;
				var lifetime = _world.GetEntityLifetime(encounterEntity);
				var difficulty = 0;
				foreach (var difficultyEntity in _difficultyFilter)
					difficulty = _difficultyPool.Get(difficultyEntity).Value.Value;

				var spawnBudget = _cms.GameConfig.GetEnemySpawnBudget(difficulty + 1);
				var enemyConfig = _cms.GameConfig.CombatUnits.Get(encounter.EnemyId);
				while (enemyConfig.SpawnCost <= spawnBudget)
				{
					var spawnPosition = GetEnemySpawnPosition(enemyConfig);
					var enemyEntity = SpawnHelper.SpawnEnemy(lifetime, _world, encounter.EnemyId, spawnPosition);
					_world.GetPool<LevelTarget>().Add(enemyEntity);
					_world.GetPool<EncounterEnemyComponent>().Add(enemyEntity).EncounterEntity = encounterEntity;
					spawnBudget -= enemyConfig.SpawnCost;
				}

				_world.GetPool<InProgress>().Add(encounterEntity);
			}
		}

		private Vector3 GetEnemySpawnPosition(CombatUnitConfig config)
		{
			foreach (var playerEntity in _playerFilter)
			{
				var playerPosition = _positionPool.Get(playerEntity).Value;
				var direction = Random.insideUnitCircle.normalized;
				if (direction.sqrMagnitude == 0)
					direction = Vector2.right;

				var spawnDistance = Mathf.Max(0, config.AggroRadius - 0.1f);
				return playerPosition + new Vector3(direction.x, 0, direction.y) * spawnDistance;
			}

			return Vector3.zero;
		}

		private void CompleteFinishedEncounters()
		{
			foreach (var encounterEntity in _inProgressFilter)
			{
				var hasAliveEnemies = false;
				var encounterEnemyPool = _world.GetPool<EncounterEnemyComponent>();
				foreach (var enemyEntity in _enemyFilter)
				{
					if (encounterEnemyPool.Get(enemyEntity).EncounterEntity != encounterEntity)
						continue;

					hasAliveEnemies = true;
					break;
				}

				if (hasAliveEnemies)
					continue;

				// TODO: Выдать награду за завершение Battle Encounter.
				_world.GetPool<InProgress>().Del(encounterEntity);
			}
		}
	}
}