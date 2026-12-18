using System.Collections.Generic;
using ECS.Components;
using ECS.Extensions;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle
{
	public class BattleEncounterSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _requestFilter;
		private readonly EcsFilter _inProgressFilter;
		private readonly EcsFilter _enemyFilter;
		private readonly List<int> _requestsToProcess = new();
		private readonly List<int> _completedEncounters = new();

		[Inject]
		public BattleEncounterSystem(EcsWorld world)
		{
			_world = world;
			_requestFilter = world.Filter<BattleEncounterComponent>()
				.Inc<InteractableComponent>()
				.Inc<InteractRequest>()
				.End();
			_inProgressFilter = world.Filter<BattleEncounterComponent>()
				.Inc<BattleEncounterInProgress>()
				.End();
			_enemyFilter = world.Filter<EncounterEnemyComponent>().End();
		}

		public void Run(IEcsSystems systems)
		{
			StartRequestedEncounters();
			CompleteFinishedEncounters();
		}

		private void StartRequestedEncounters()
		{
			_requestsToProcess.Clear();
			foreach (var encounterEntity in _requestFilter)
				_requestsToProcess.Add(encounterEntity);

			var requestPool = _world.GetPool<InteractRequest>();
			var interactablePool = _world.GetPool<InteractableComponent>();
			var levelTargetPool = _world.GetPool<LevelTarget>();
			var encounterPool = _world.GetPool<BattleEncounterComponent>();
			var progressPool = _world.GetPool<BattleEncounterInProgress>();

			foreach (var encounterEntity in _requestsToProcess)
			{
				requestPool.Del(encounterEntity);
				interactablePool.Del(encounterEntity);
				if (levelTargetPool.Has(encounterEntity))
					levelTargetPool.Del(encounterEntity);

				var encounter = encounterPool.Get(encounterEntity);
				var lifetime = _world.GetPool<LifetimeComponent>().Get(encounterEntity).Lifetime;
				if (encounter.SpawnPositions != null)
				{
					foreach (var spawnPosition in encounter.SpawnPositions)
					{
						var enemyEntity = SpawnHelper.SpawnEnemy(lifetime, _world, encounter.EnemyId, spawnPosition);
						_world.GetPool<LevelTarget>().Add(enemyEntity);
						_world.GetPool<EncounterEnemyComponent>().Add(enemyEntity).EncounterEntity = encounterEntity;
					}
				}

				progressPool.Add(encounterEntity);
			}
		}

		private void CompleteFinishedEncounters()
		{
			_completedEncounters.Clear();
			var encounterEnemyPool = _world.GetPool<EncounterEnemyComponent>();

			foreach (var encounterEntity in _inProgressFilter)
			{
				var hasAliveEnemies = false;
				foreach (var enemyEntity in _enemyFilter)
				{
					if (encounterEnemyPool.Get(enemyEntity).EncounterEntity != encounterEntity)
						continue;

					hasAliveEnemies = true;
					break;
				}

				if (!hasAliveEnemies)
					_completedEncounters.Add(encounterEntity);
			}

			var progressPool = _world.GetPool<BattleEncounterInProgress>();
			foreach (var encounterEntity in _completedEncounters)
			{
				progressPool.Del(encounterEntity);

				// TODO: Выдать награду за завершение Battle Encounter.
			}
		}
	}
}