using Database;
using ECS.Components;
using ECS.FSM;
using Enum;
using Leopotam.EcsLite;
using UnityEngine;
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
				var targetEnemyCount = _cms.GameConfig.GetTargetEnemyCount(difficulty);
				var aliveEnemyCount = 0;

				foreach (var enemyEntity in _enemyFilter)
				{
					aliveEnemyCount++;
				}

				var enemiesToSpawn = targetEnemyCount - aliveEnemyCount;
				if (enemiesToSpawn <= 0)
					continue;

				foreach (var spawnerEntity in _spawnerFilter)
				{
					var config = _cms.GameConfig.CombatUnits.Get(UnitId.base_enemy);
					var spawnPosition = GetEnemySpawnPosition(config, Vector3.zero);

					for (var i = 0; i < enemiesToSpawn; i++)
					{
						SpawnHelper.SpawnEnemy(_world.GetEntityLifetime(spawnerEntity), _world, UnitId.base_enemy, spawnPosition);
					}

					_cooldownPool.Add(spawnerEntity).TimeLeft = SpawnCheckInterval;
				}
			}
		}

		private Vector3 GetEnemySpawnPosition(CombatUnitConfig config, Vector3 fallbackPosition)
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

			return fallbackPosition;
		}
	}
}