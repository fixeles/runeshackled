using Enum;
using UnityEngine;

namespace ECS.Components
{
	public struct Maskable
	{
		public int LayerMask;
	}

	public struct Damage
	{
		public float Value;
	}

	public struct Range
	{
		public float Value;
	}

	public struct ProjectileSkillComponent
	{
		public string PoolKey;
		public int ProjectilesCount;
		public float Speed;
		public ProjectileTrajectoryType TrajectoryType;
	}

	public struct AoeSkillComponent
	{
		public float Radius;
		public float DamageMultiplier;
	}

	public struct ProjectileComponent
	{
		public Vector3 StartPosition;
		public Vector3 TargetPosition;
		public float Speed;
		public float DistanceTravelled;
		public float HorizontalDistance;
		public float Damage;
		public int SourceEntity;
		public int SourceSkillEntity;
		public int TargetEntity;
		public int LayerMask;
	}

	public struct ArcProjectileTrajectory { }

	public struct ProjectileImpactRequest { }
}