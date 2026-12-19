using Enum;
using UnityEngine;

namespace ECS.Mono
{
	public class RitualistCampMono : InteractableView
	{
		[SerializeField] private UnitId _enemyId = UnitId.ritualist;
		[field: SerializeField] public Transform [] SpawnPoints { get; private set; }
		

		public UnitId EnemyId => _enemyId;
	}
}