using UnityEngine;

namespace Database
{
	[CreateAssetMenu(fileName = "Aoe", menuName = "FPS/Skill module/Aoe")]
	public class AoeSkillModuleConfig : SkillModuleConfig
	{
		private const float MinimumDamageMultiplier = 0.01f;
		private const float MaximumDamageMultiplier = 1f;
		private const float DefaultDamageMultiplier = MaximumDamageMultiplier;

		[field: SerializeField, Min(float.Epsilon)] public float Radius { get; private set; } = 1f;

		[field: SerializeField, Range(MinimumDamageMultiplier, MaximumDamageMultiplier)]
		public float Multiplier { get; private set; } = DefaultDamageMultiplier;
	}
}
