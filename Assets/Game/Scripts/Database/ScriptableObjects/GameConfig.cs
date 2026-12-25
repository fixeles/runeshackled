using UnityEngine;

namespace Database
{
	public class GameConfig : ScriptableObject
	{
		[SerializeField] private AnimationCurve _enemySpawnBudgetByDifficulty;
		[field: SerializeField, Min(1)] public int DifficultyIncreaseInterval { get; private set; } = 60;
		[field: SerializeField] public CombatUnits CombatUnits { get; private set; }
		[field: SerializeField] public Skills Skills { get; private set; }
		[field: SerializeField] public Weapons Weapons { get; private set; }

		public int GetEnemySpawnBudget(int difficulty) => Mathf.RoundToInt(_enemySpawnBudgetByDifficulty.Evaluate(difficulty));
	}
}