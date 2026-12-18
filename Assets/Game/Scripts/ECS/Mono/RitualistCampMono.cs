using Enum;
using UnityEngine;

namespace ECS.Mono
{
	public class RitualistCampMono : InteractableView
	{
		[SerializeField] private UnitId _enemyId = UnitId.ritualist;

		public UnitId EnemyId => _enemyId;

		public Transform[] GetSpawnPoints()
		{
			var spawnPoints = new Transform[transform.childCount];
			for (var i = 0; i < transform.childCount; i++)
				spawnPoints[i] = transform.GetChild(i);

			return spawnPoints;
		}
	}
}