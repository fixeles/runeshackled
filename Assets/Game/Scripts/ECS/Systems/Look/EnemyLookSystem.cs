using ECS.Components;
using ECS.Mono;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Look
{
	public class EnemyLookSystem : IEcsRunSystem
	{
		private readonly EcsFilter _filter;
		private readonly EcsWorld _world;

		[Inject]
		public EnemyLookSystem(EcsWorld world)
		{
			_world = world;
			_filter = _world.Filter<EnemyTeam>().Inc<MonoReference<NavigationAgent>>().Inc<LookDirection>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				ref var lookDirection = ref _world.GetPool<LookDirection>().Get(entity);
				var agent = _world.GetPool<MonoReference<NavigationAgent>>().Get(entity).Reference;
				lookDirection.TargetRotation = agent.CachedTransform.rotation;
			}
		}
	}

	public class EnemyAimSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _filter;

		[Inject]
		public EnemyAimSystem(EcsWorld world)
		{
			_world = world;
			_filter = world.Filter<EnemyTeam>().Inc<HasTargetComponent>().End();
		}

		public void Run(IEcsSystems systems)
		{
			var aimPointPool = _world.GetPool<AimPoint>();
			var positionPool = _world.GetPool<PositionComponent>();
			var hitablePool = _world.GetPool<MonoReference<HitableMono>>();

			foreach (var enemyEntity in _filter)
			{
				var targetEntity = _world.GetPool<HasTargetComponent>().Get(enemyEntity).TargetEntity;
				var targetPosition = positionPool.Get(targetEntity).Value;
				if (hitablePool.Has(targetEntity))
				{
					var hitable = hitablePool.Get(targetEntity).Reference;
					if (hitable && hitable.AimPoint)
						targetPosition = hitable.AimPoint.position;
				}

				ref var aimPoint = ref aimPointPool.GetOrAdd(enemyEntity);
				aimPoint.Position = targetPosition;
				aimPoint.TargetEntity = targetEntity;
			}
		}
	}
}