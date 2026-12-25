using Enum;
using UnityEngine;

namespace Database
{
	[CreateAssetMenu(fileName = "CombatUnitConfig", menuName = "FPS/Enemy", order = 0)]
	public class CombatUnitConfig : ScriptableObject
	{
		[field: SerializeField, Min(1)] public int SpawnCost { get; private set; } = 1;
		[field: SerializeField] public int Health { get; private set; } = 100;
		[field: SerializeField] public float AggroRadius { get; private set; } = 5;
		[field: SerializeField] public SkillId[] Skills { get; private set; }
		[field: SerializeField] public float RotationSpeed { get; private set; } = 5;
		[field: SerializeField] public float AgentMoveSpeed { get; private set; } = 5;
		[field: SerializeField] public float AgentAcceleration { get; private set; } = 10;
		[field: SerializeField] public float AgentAngularSpeed { get; private set; } = 360;
		
	}
}