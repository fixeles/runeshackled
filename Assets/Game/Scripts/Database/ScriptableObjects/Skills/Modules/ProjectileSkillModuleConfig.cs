using UnityEngine;

namespace Database
{
	[CreateAssetMenu(fileName = "Projectile", menuName = "FPS/Skill module/Projectile")]
	public class ProjectileSkillModuleConfig : SkillModuleConfig
	{
		private const int MinimumProjectileCount = 1;
		private const float MinimumProjectileSpeed = 0.1f;
		private const float DefaultProjectileSpeed = 1f;

		[field: SerializeField] public string PoolKey { get; private set; }
		[field: SerializeField, Min(MinimumProjectileCount)] public int ProjectilesCount { get; private set; } = MinimumProjectileCount;
		[field: SerializeField, Min(MinimumProjectileSpeed)] public float ProjectileSpeed { get; private set; } = DefaultProjectileSpeed;
		[field: SerializeField] public global::Enum.ProjectileTrajectoryType TrajectoryType { get; private set; }
	}
}
