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

		public static Vector3 GetEnemySpawnPosition(
			EcsFilter playerFilter,
			EcsPool<PositionComponent> positionPool,
			CombatUnitConfig config,
			Vector3 fallbackPosition)
		{
			foreach (var playerEntity in playerFilter)
			{
				var playerPosition = positionPool.Get(playerEntity).Value;
				var direction = Random.insideUnitCircle.normalized;
				if (direction.sqrMagnitude == 0)
					direction = Vector2.right;

				var spawnDistance = Mathf.Max(0, config.AggroRadius - 0.1f);
				return playerPosition + new Vector3(direction.x, 0, direction.y) * spawnDistance;
			}

			return fallbackPosition;
		}

		public static void SetSpawnPosition(EcsWorld world, int entity, Vector3 position)
		{
			world.GetPool<PositionComponent>().Add(entity).Value = position;
		}
	}
}