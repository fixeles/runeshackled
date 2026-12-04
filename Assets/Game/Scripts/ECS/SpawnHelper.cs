using ECS.Components;
using ECS.Extensions;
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
			var enemyEntity = world.CreateLifetimedEntity(lifetime);
			world.GetPool<EnemyTeam>().Add(enemyEntity);
			world.GetPool<UnitId>().Add(enemyEntity) = unitId;
			SetSpawnPosition(world, enemyEntity, spawnPointPosition);
			world.GetPool<InitRequest>().Add(enemyEntity);
			return enemyEntity;
		}

		public static void SetSpawnPosition(EcsWorld world, int entity, Vector3 position)
		{
			world.GetPool<PositionComponent>().Add(entity).Value = position;
		}
	}
}
