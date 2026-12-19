using ECS.Components;
using ECS.Extensions;
using ECS.FSM;
using ECS.Mono;
using Leopotam.EcsLite;
using UnityEngine.InputSystem;
using VContainer;

namespace ECS.Systems.Interaction
{
	public class InteractionSystem : IEcsRunSystem, IEcsInitSystem, IEcsDestroySystem, IStateExit
	{
		private readonly EcsWorld _world;
		private readonly GameInputs _inputs;
		private readonly EcsFilter _playerFilter;
		private readonly EcsFilter _interactableFilter;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public InteractionSystem(EcsWorld world, GameInputs inputs)
		{
			_world = world;
			_inputs = inputs;
			_playerFilter = world.Filter<PlayerCharacter>().Inc<PositionComponent>().End();
			_interactableFilter = world.Filter<PositionComponent>()
				.Inc<MonoReference<InteractableView>>()
				.End();
		}

		public void Init(IEcsSystems systems)
		{
			_inputs.Gameplay.Interact.performed += TryInteract;
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var playerEntity in _playerFilter)
				UpdateTarget(playerEntity);
		}

		public void Exit()
		{
			ClearTargets();
		}

		public void Destroy(IEcsSystems systems)
		{
			_inputs.Gameplay.Interact.performed -= TryInteract;
			ClearTargets();
		}

		private void UpdateTarget(int playerEntity)
		{
			var playerPosition = _world.GetPool<PositionComponent>().Get(playerEntity).Value;
			var positionPool = _world.GetPool<PositionComponent>();
			var viewPool = _world.GetPool<MonoReference<InteractableView>>();
			var nearestEntity = -1;
			var nearestDistance = float.MaxValue;

			foreach (var interactableEntity in _interactableFilter)
			{
				var view = viewPool.Get(interactableEntity).Reference;
				var radius = view.InteractionRadius;
				var sqrDistance = (positionPool.Get(interactableEntity).Value - playerPosition).sqrMagnitude;
				if (sqrDistance > radius * radius || sqrDistance >= nearestDistance)
					continue;

				nearestEntity = interactableEntity;
				nearestDistance = sqrDistance;
			}

			var targetPool = _world.GetPool<InteractionTarget>();
			if (targetPool.Has(playerEntity) && targetPool.Get(playerEntity).TargetEntity == nearestEntity)
				return;

			ClearTarget(playerEntity);
			if (nearestEntity < 0)
				return;

			targetPool.Add(playerEntity).TargetEntity = nearestEntity;
			viewPool.Get(nearestEntity).Reference.SetHighlight(true);
		}

		private void TryInteract(InputAction.CallbackContext callbackContext)
		{
			var targetPool = _world.GetPool<InteractionTarget>();
			var viewPool = _world.GetPool<MonoReference<InteractableView>>();
			var positionPool = _world.GetPool<PositionComponent>();
			var requestPool = _world.GetPool<InteractRequest>();

			foreach (var playerEntity in _playerFilter)
			{
				if (!targetPool.Has(playerEntity))
					continue;

				var targetEntity = targetPool.Get(playerEntity).TargetEntity;
				if (!viewPool.Has(targetEntity) || !positionPool.Has(targetEntity))
				{
					ClearTarget(playerEntity);
					continue;
				}

				var radius = viewPool.Get(targetEntity).Reference.InteractionRadius;
				var sqrDistance = (positionPool.Get(targetEntity).Value - positionPool.Get(playerEntity).Value).sqrMagnitude;
				if (sqrDistance > radius * radius)
				{
					ClearTarget(playerEntity);
					continue;
				}

				requestPool.GetOrAdd(targetEntity);
				ClearTarget(playerEntity);
			}
		}

		private void ClearTargets()
		{
			foreach (var playerEntity in _playerFilter)
				ClearTarget(playerEntity);
		}

		private void ClearTarget(int playerEntity)
		{
			var targetPool = _world.GetPool<InteractionTarget>();
			if (!targetPool.Has(playerEntity))
				return;

			var targetEntity = targetPool.Get(playerEntity).TargetEntity;
			var viewPool = _world.GetPool<MonoReference<InteractableView>>();
			if (viewPool.Has(targetEntity))
				viewPool.Get(targetEntity).Reference.SetHighlight(false);

			targetPool.Del(playerEntity);
		}
	}
}