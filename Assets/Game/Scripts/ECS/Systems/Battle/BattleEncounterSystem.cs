using ECS.Components;
using ECS.Mono;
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

		[Inject]
		public BattleEncounterSystem(EcsWorld world)
		{
			_world = world;
			_requestFilter = world.Filter<MonoReference<BattleEncounterMono>>()
				.Inc<MonoReference<InteractableView>>()
				.Inc<InteractRequest>()
				.End();
			_inProgressFilter = world.Filter<MonoReference<BattleEncounterMono>>()
				.Inc<InProgress>()
				.End();
			_enemyFilter = world.Filter<EncounterEnemyComponent>().End();
		}

		public void Run(IEcsSystems systems)
		{
			TryStartEncounters();
			CompleteFinishedEncounters();
		}

		private void TryStartEncounters()
		{
			var progressPool = _world.GetPool<InProgress>();
			var interactablePool = _world.GetPool<MonoReference<InteractableView>>();
			var requestPool = _world.GetPool<InteractRequest>();
			var levelTargetPool = _world.GetPool<LevelTarget>();
			var encounterPool = _world.GetPool<MonoReference<BattleEncounterMono>>();
			var lifetimePool = _world.GetPool<LifetimeComponent>();
			var enemyPool = _world.GetPool<EncounterEnemyComponent>();
			
			foreach (var encounterEntity in _requestFilter)
			{
				requestPool.Del(encounterEntity);
				interactablePool.Del(encounterEntity);
				if (levelTargetPool.Has(encounterEntity))
					levelTargetPool.Del(encounterEntity);

				var encounter = encounterPool.Get(encounterEntity).Reference;
				var lifetime = lifetimePool.Get(encounterEntity).Lifetime;
				foreach (var spawnPosition in encounter.SpawnPoints)
				{
					var enemyEntity = SpawnHelper.SpawnEnemy(lifetime, _world, encounter.EnemyId, spawnPosition.position);
					levelTargetPool.Add(enemyEntity);
					enemyPool.Add(enemyEntity).EncounterEntity = encounterEntity;
				}

				progressPool.Add(encounterEntity);
			}
		}

		private void CompleteFinishedEncounters()
		{
			var encounterEnemyPool = _world.GetPool<EncounterEnemyComponent>();
			var progressPool = _world.GetPool<InProgress>();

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

				if (hasAliveEnemies)
					continue;

				// TODO: Выдать награду за завершение Battle Encounter.
				progressPool.Del(encounterEntity);
			}
		}
	}
}