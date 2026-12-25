using System.Collections.Generic;
using Database;
using ECS.Components;
using Enum;
using JetBrains.Lifetimes;
using Leopotam.EcsLite;
using UnityEngine;

namespace ECS
{
	public static class SpawnHelper
	{
		private const int MaxSpawnUnitTypes = 3;

		/// <summary>
		/// Returns entity id
		/// </summary>
		/// <param name="lifetime"></param>
		/// <param name="world"></param>
		/// <param name="unitId"></param>
		/// <param name="spawnPointPosition"></param>
		/// <returns></returns>
		public static int SpawnEnemy(Lifetime lifetime, EcsWorld world, UnitId unitId, Vector3 spawnPointPosition)
		{
			var enemyEntity = world.NewEntity(lifetime);
			world.GetPool<EnemyTeam>().Add(enemyEntity);
			world.GetPool<UnitId>().Add(enemyEntity) = unitId;
			SetSpawnPosition(world, enemyEntity, spawnPointPosition);
			world.GetPool<InitRequest>().Add(enemyEntity);
			return enemyEntity;
		}

		public static List<int> SpawnEnemiesByDifficulty(
			Lifetime lifetime,
			EcsWorld world,
			GameConfig gameConfig,
			int difficulty,
			int usedBudget,
			EcsFilter playerFilter,
			EcsPool<PositionComponent> positionPool)
		{
			var spawnBudget = Mathf.Max(0, gameConfig.GetEnemySpawnBudget(difficulty) - usedBudget);
			var spawnableUnitIds = new List<UnitId>();

			foreach (UnitId unitId in System.Enum.GetValues(typeof(UnitId)))
			{
				if (unitId != UnitId.player)
					spawnableUnitIds.Add(unitId);
			}

			spawnableUnitIds.Sort((left, right) =>
				gameConfig.CombatUnits.Get(right).SpawnCost.CompareTo(gameConfig.CombatUnits.Get(left).SpawnCost));

			if (spawnableUnitIds.Count > MaxSpawnUnitTypes)
				spawnableUnitIds.RemoveRange(MaxSpawnUnitTypes, spawnableUnitIds.Count - MaxSpawnUnitTypes);

			var bestSpent = new int[spawnBudget + 1];
			foreach (var unitId in spawnableUnitIds)
			{
				var spawnCost = gameConfig.CombatUnits.Get(unitId).SpawnCost;
				for (var budget = spawnCost; budget <= spawnBudget; budget++)
					bestSpent[budget] = Mathf.Max(bestSpent[budget], spawnCost + bestSpent[budget - spawnCost]);
			}

			var spawnedEntities = new List<int>();
			var remainingBudget = spawnBudget;
			while (bestSpent[remainingBudget] > 0)
			{
				var affordableUnitIds = new List<UnitId>();
				foreach (var unitId in spawnableUnitIds)
				{
					var spawnCost = gameConfig.CombatUnits.Get(unitId).SpawnCost;
					if (spawnCost <= remainingBudget
						&& spawnCost + bestSpent[remainingBudget - spawnCost] == bestSpent[remainingBudget])
						affordableUnitIds.Add(unitId);
				}

				var selectedUnitId = affordableUnitIds[Random.Range(0, affordableUnitIds.Count)];
				var selectedConfig = gameConfig.CombatUnits.Get(selectedUnitId);
				var spawnPosition = GetEnemySpawnPosition(playerFilter, positionPool, selectedConfig);
				spawnedEntities.Add(SpawnEnemy(lifetime, world, selectedUnitId, spawnPosition));
				remainingBudget -= selectedConfig.SpawnCost;
			}

			return spawnedEntities;
		}

		public static Vector3 GetEnemySpawnPosition(
			EcsFilter playerFilter,
			EcsPool<PositionComponent> positionPool,
			CombatUnitConfig config)
		{
			var playerEntity = playerFilter.GetRawEntities()[0];
			var playerPosition = positionPool.Get(playerEntity).Value;
			var direction = Random.insideUnitCircle.normalized;
			if (direction.sqrMagnitude == 0)
				direction = Vector2.right;

			var spawnDistance = Mathf.Max(0, config.AggroRadius - 0.1f);
			return playerPosition + new Vector3(direction.x, 0, direction.y) * spawnDistance;
		}

		public static void SetSpawnPosition(EcsWorld world, int entity, Vector3 position)
		{
			world.GetPool<PositionComponent>().Add(entity).Value = position;
		}
	}
}