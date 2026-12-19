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
				var lifetime = _world.GetPool<LifetimeComponent>().Get(encounterEntity).Lifetime;
				foreach (var spawnPosition in encounter.SpawnPoints)
				{
					var enemyEntity = SpawnHelper.SpawnEnemy(lifetime, _world, encounter.EnemyId, spawnPosition.position);
					_world.GetPool<LevelTarget>().Add(enemyEntity);
					_world.GetPool<EncounterEnemyComponent>().Add(enemyEntity).EncounterEntity = encounterEntity;
				}

				_world.GetPool<InProgress>().Add(encounterEntity);
			}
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