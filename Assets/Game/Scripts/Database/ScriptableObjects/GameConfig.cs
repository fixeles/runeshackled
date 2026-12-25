using UnityEngine;
using UnityEngine.Serialization;

namespace Database
{
	public class GameConfig : ScriptableObject
	{
		[FormerlySerializedAs("_enemySpawnByDifficulty")]
		[SerializeField] private AnimationCurve _enemyCountByDifficulty;
		[field: SerializeField] public CombatUnits CombatUnits { get; private set; }
		[field: SerializeField] public Skills Skills { get; private set; }
		[field: SerializeField] public Weapons Weapons { get; private set; }
		
		public int GetTargetEnemyCount(int difficulty) => Mathf.RoundToInt(_enemyCountByDifficulty.Evaluate(difficulty));
	}
}