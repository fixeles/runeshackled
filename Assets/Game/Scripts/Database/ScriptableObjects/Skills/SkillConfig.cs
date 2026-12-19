using UnityEngine;

namespace Database
{
	[CreateAssetMenu(fileName = "SkillConfig", menuName = "FPS/Skill Config")]
	public class SkillConfig : ScriptableObject
	{
		[field: SerializeField] public Sprite Icon { get; private set; }
		[field: SerializeField] public SkillModuleConfig[] Modules { get; private set; }

		[field: SerializeField, Min(0)] public int Damage { get; private set; }
		[field: SerializeField, Min(1)] public float Range { get; private set; }
		[field: SerializeField, Min(0)] public float Cooldown { get; private set; }
		[field: SerializeField, Min(0)] public float CastTime { get; private set; }
		[field: SerializeField, Min(0)] public bool CanMoveWhileCast { get; private set; }
	}
}