using Database;
using ECS.Components;
using ECS.Extensions;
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
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly EcsFilter _spawnerFilter;
		private readonly EcsFilter _playerFilter;
		private readonly EcsFilter _difficultyFilter;
		public AppState TargetState => AppState.Battle;

		[Inject]
		public EnemySpawnSystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
			_spawnerFilter = _world.Filter<SpawnerComponent>().Exc<CooldownComponent>().End();
			_playerFilter = _world.Filter<PlayerCharacter>().Inc<PositionComponent>().End();
			_difficultyFilter = _world.Filter<DifficultyComponent>().End();
		}

		public void Enter(Lifetime lifetime)
		{
			var spawnerEntity = _world.CreateLifetimedEntity(lifetime);
			_world.GetPool<SpawnerComponent>().Add(spawnerEntity);
			_world.GetPool<CooldownComponent>().Add(spawnerEntity).TimeLeft = FirstSpawnDelay;
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var difficultyEntity in _difficultyFilter)
			{
				var difficulty = _world.GetPool<DifficultyComponent>().Get(difficultyEntity).Value.Value;
				foreach (var spawnerEntity in _spawnerFilter)
				{
					var spawnerLifetime = _world.GetPool<LifetimeComponent>().Get(spawnerEntity).Lifetime;
					var config = _cms.GameConfig.CombatUnits.Get(UnitId.base_enemy);
					var spawnPosition = GetEnemySpawnPosition(config, Vector3.zero);
					SpawnHelper.SpawnEnemy(spawnerLifetime, _world, UnitId.base_enemy, spawnPosition);
					_world.GetPool<CooldownComponent>().Add(spawnerEntity).TimeLeft = _cms.GameConfig.GetEnemySpawnFrequency(difficulty);
				}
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
	}
}