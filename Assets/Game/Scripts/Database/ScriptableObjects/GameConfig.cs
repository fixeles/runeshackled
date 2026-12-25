using UnityEngine;

namespace Database
{
	public class GameConfig : ScriptableObject
	{
		[SerializeField] private AnimationCurve _enemySpawnByDifficulty;
		[field: SerializeField] public CombatUnits CombatUnits { get; private set; }
		[field: SerializeField] public Skills Skills { get; private set; }
		[field: SerializeField] public Weapons Weapons { get; private set; }
		
		public float GetEnemySpawnFrequency(int difficulty) => _enemySpawnByDifficulty.Evaluate(difficulty);
	}
}