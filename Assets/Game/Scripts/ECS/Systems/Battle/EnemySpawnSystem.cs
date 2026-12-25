using System.Collections.Generic;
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
		private readonly EcsPool<UnitId> _unitIdPool;
		private readonly UnitId[] _spawnableUnitIds;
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

			var unitIds = new List<UnitId>();
			foreach (UnitId unitId in System.Enum.GetValues(typeof(UnitId)))
			{
				if (unitId != UnitId.player)
					unitIds.Add(unitId);
			}

			_spawnableUnitIds = unitIds.ToArray();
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
				var spawnBudget = _cms.GameConfig.GetEnemySpawnBudget(difficulty);
				var usedBudget = 0;

				foreach (var enemyEntity in _enemyFilter)
				{
					var unitId = _unitIdPool.Get(enemyEntity);
					usedBudget += _cms.GameConfig.CombatUnits.Get(unitId).SpawnCost;
				}

				var remainingBudget = spawnBudget - usedBudget;
				foreach (var spawnerEntity in _spawnerFilter)
				{
					while (remainingBudget > 0)
					{
						var affordableUnitIds = new List<UnitId>();
						foreach (var unitId in _spawnableUnitIds)
						{
							var unitConfig = _cms.GameConfig.CombatUnits.Get(unitId);
							if (unitConfig.SpawnCost <= remainingBudget)
								affordableUnitIds.Add(unitId);
						}

						if (affordableUnitIds.Count == 0)
							break;

						var selectedUnitId = affordableUnitIds[Random.Range(0, affordableUnitIds.Count)];
						var selectedConfig = _cms.GameConfig.CombatUnits.Get(selectedUnitId);
						var spawnPosition = GetEnemySpawnPosition(selectedConfig, Vector3.zero);
						SpawnHelper.SpawnEnemy(
							_world.GetEntityLifetime(spawnerEntity),
							_world,
							selectedUnitId,
							spawnPosition);

						remainingBudget -= selectedConfig.SpawnCost;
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