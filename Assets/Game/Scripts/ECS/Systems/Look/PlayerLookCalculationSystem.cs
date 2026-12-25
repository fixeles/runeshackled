using ECS.Components;
using ECS.Extensions;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Look
{
	public class PlayerLookCalculationSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _playerFilter;
		private readonly EcsPool<LookDirection> _lookDirectionPool;
		private readonly EcsPool<AimPoint> _aimPointPool;
		private readonly Camera _camera;

		[Inject]
		public PlayerLookCalculationSystem(EcsWorld world)
		{
			_world = world;
			_playerFilter = world.Filter<PlayerCharacter>().Inc<LookDirection>().End();
			_lookDirectionPool = world.GetPool<LookDirection>();
			_aimPointPool = world.GetPool<AimPoint>();
			_camera = Camera.main;
		}

		public void Run(IEcsSystems systems)
		{
			var ray = _camera.ScreenPointToRay(Input.mousePosition);
			var groundPlane = new Plane(Vector3.up, Vector3.zero);
			if (!groundPlane.Raycast(ray, out float distance))
				return;

			foreach (var entity in _playerFilter)
			{
				ref var lookComponent = ref _lookDirectionPool.Get(entity);
				var aimPosition = ray.GetPoint(distance);
				ref var aimPoint = ref _aimPointPool.GetOrAdd(entity);
				aimPoint.Position = aimPosition;

				var lookPosition = aimPosition;
				lookPosition.y = lookComponent.Tracker.LookTransform.position.y;
				var lookVector = lookPosition - lookComponent.Tracker.LookTransform.position;
				lookComponent.TargetRotation = Quaternion.LookRotation(lookVector);
			}
		}
	}
}