using Database;
using ECS.Components;
using ECS.FSM;
using Enum;
using Leopotam.EcsLite;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.Battle
{
	public class EnemySpawnSystem : IStateEnter, IEcsRunSystem
	{
		private const float FirstSpawnDelay = 3;
		private const float SpawnCheckInterval = 1;
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly EcsFilter _spawnerFilter;
		private readonly EcsFilter _playerFilter;
		private readonly EcsFilter _difficultyFilter;
		private readonly EcsFilter _enemyFilter;
		private readonly EcsPool<PositionComponent> _positionPool;
		private readonly EcsPool<CooldownComponent> _cooldownPool;
		private readonly EcsPool<DifficultyComponent> _difficultyPool;
		private readonly EcsPool<UnitId> _unitIdPool;
		public AppState TargetState => AppState.Battle;

		[Inject]
		public EnemySpawnSystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
			_spawnerFilter = _world.Filter<SpawnerComponent>().Exc<CooldownComponent>().End();
			_playerFilter = _world.Filter<PlayerCharacter>().Inc<PositionComponent>().End();
			_difficultyFilter = _world.Filter<DifficultyComponent>().End();
			_enemyFilter = _world.Filter<EnemyTeam>().End();
			_positionPool = _world.GetPool<PositionComponent>();
			_cooldownPool = _world.GetPool<CooldownComponent>();
			_difficultyPool = _world.GetPool<DifficultyComponent>();
			_unitIdPool = _world.GetPool<UnitId>();

		}

		public void Enter(Lifetime lifetime)
		{
			var spawnerEntity = _world.NewEntity(lifetime);
			_world.GetPool<SpawnerComponent>().Add(spawnerEntity);
			_cooldownPool.Add(spawnerEntity).TimeLeft = FirstSpawnDelay;
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var difficultyEntity in _difficultyFilter)
			{
				var difficulty = _difficultyPool.Get(difficultyEntity).Value.Value;
				var usedBudget = 0;

				foreach (var enemyEntity in _enemyFilter)
				{
					var unitId = _unitIdPool.Get(enemyEntity);
					usedBudget += _cms.GameConfig.CombatUnits.Get(unitId).SpawnCost;
				}

				foreach (var spawnerEntity in _spawnerFilter)
				{
					SpawnHelper.SpawnEnemiesByDifficulty(
						_world.GetEntityLifetime(spawnerEntity),
						_world,
						_cms.GameConfig,
						difficulty,
						usedBudget,
						_playerFilter,
						_positionPool);

					_cooldownPool.Add(spawnerEntity).TimeLeft = SpawnCheckInterval;
				}
			}
		}
	}
}