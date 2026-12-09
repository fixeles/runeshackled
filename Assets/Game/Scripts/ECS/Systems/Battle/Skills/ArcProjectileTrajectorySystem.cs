using ECS.Components;
using ECS.Mono;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle.Skills
{
	public class ArcProjectileTrajectorySystem : IEcsRunSystem
	{
		private const float ParabolaPeakMultiplier = 4f;
		private const float ArcHeightPerDistanceUnit = 0.25f;
		private readonly EcsWorld _world;
		private readonly EcsFilter _filter;

		[Inject]
		public ArcProjectileTrajectorySystem(EcsWorld world)
		{
			_world = world;
			_filter = world.Filter<ProjectileComponent>().Inc<ArcProjectileTrajectory>()
				.Inc<MonoReference<ProjectileView>>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				ref var projectile = ref _world.GetPool<ProjectileComponent>().Get(entity);
				var progress = projectile.HorizontalDistance <= float.Epsilon || projectile.Speed <= 0
					? 1
					: Mathf.Clamp01((projectile.DistanceTravelled + projectile.Speed * Time.deltaTime) / projectile.HorizontalDistance);

				if (projectile is { HorizontalDistance: > float.Epsilon, Speed: > 0 })
					projectile.DistanceTravelled += projectile.Speed * Time.deltaTime;

				var position = Vector3.Lerp(projectile.StartPosition, projectile.TargetPosition, progress);
				var arcHeight = projectile.HorizontalDistance * ArcHeightPerDistanceUnit;
				position.y += ParabolaPeakMultiplier * arcHeight * progress * (1f - progress);
				_world.GetPool<MonoReference<ProjectileView>>().Get(entity).Reference.CachedTransform.position = position;

				if (progress >= 1)
					_world.GetPool<ProjectileImpactRequest>().Add(entity);
			}
		}
	}
}
