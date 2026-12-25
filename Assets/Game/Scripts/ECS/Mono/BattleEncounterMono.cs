using Enum;
using UnityEngine;

namespace ECS.Mono
{
	public class BattleEncounterMono : MonoBehaviour
	{
		[SerializeField] private UnitId _enemyId = UnitId.ritualist;

		public UnitId EnemyId => _enemyId;
	}
}