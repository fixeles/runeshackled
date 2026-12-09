using ECS.Components;
using ECS.Extensions;
using Leopotam.EcsLite;
using UnityEngine;

namespace ECS.Systems.Look
{
	public class PlayerLookCalculationSystem : IEcsRunSystem, IEcsInitSystem
	{
		private const int NoTargetEntity = -1;
		private EcsFilter _playerFilter;
		private Camera _camera;

		public void Init(IEcsSystems systems)
		{
			_camera = Camera.main;
			_playerFilter = systems.GetWorld().Filter<PlayerCharacter>().Inc<LookDirection>().End();
		}

		public void Run(IEcsSystems systems)
		{
			var ray = _camera.ScreenPointToRay(Input.mousePosition);
			var groundPlane = new Plane(Vector3.up, Vector3.zero);
			if (!groundPlane.Raycast(ray, out float distance))
				return;

			var world = systems.GetWorld();
			foreach (var entity in _playerFilter)
			{
				ref var lookComponent = ref world.GetPool<LookDirection>().Get(entity);
				var aimPosition = ray.GetPoint(distance);
				ref var aimPoint = ref world.GetPool<AimPoint>().GetOrAdd(entity);
				aimPoint.Position = aimPosition;
				aimPoint.TargetEntity = NoTargetEntity;

				var lookPosition = aimPosition;
				lookPosition.y = lookComponent.Tracker.LookTransform.position.y;
				var lookVector = lookPosition - lookComponent.Tracker.LookTransform.position;
				lookComponent.TargetRotation = Quaternion.LookRotation(lookVector);
			}
		}
	}
}