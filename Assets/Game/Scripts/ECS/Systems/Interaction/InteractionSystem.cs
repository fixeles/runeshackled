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
		private readonly EcsPool<PositionComponent> _positionPool;
		private readonly EcsPool<MonoReference<InteractableView>> _viewPool;
		private readonly EcsPool<InteractionTarget> _targetPool;
		private readonly EcsPool<InteractRequest> _interactRequestPool;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public InteractionSystem(EcsWorld world, GameInputs inputs)
		{
			_world = world;
			_inputs = inputs;
			_playerFilter = world.Filter<PlayerCharacter>().Inc<PositionComponent>().End();
			_interactableFilter = world.Filter<PositionComponent>().Inc<MonoReference<InteractableView>>().End();
			_positionPool = world.GetPool<PositionComponent>();
			_viewPool = world.GetPool<MonoReference<InteractableView>>();
			_targetPool = world.GetPool<InteractionTarget>();
			_interactRequestPool = world.GetPool<InteractRequest>();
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
			var playerPosition = _positionPool.Get(playerEntity).Value;
			var nearestEntity = -1;
			var nearestDistance = float.MaxValue;

			foreach (var interactableEntity in _interactableFilter)
			{
				var view = _viewPool.Get(interactableEntity).Reference;
				var radius = view.InteractionRadius;
				var sqrDistance = (_positionPool.Get(interactableEntity).Value - playerPosition).sqrMagnitude;
				if (sqrDistance > radius * radius || sqrDistance >= nearestDistance)
					continue;

				nearestEntity = interactableEntity;
				nearestDistance = sqrDistance;
			}

			if (_targetPool.Has(playerEntity) && _targetPool.Get(playerEntity).TargetEntity == nearestEntity)
				return;

			ClearTarget(playerEntity);
			if (nearestEntity < 0)
				return;

			_targetPool.Add(playerEntity).TargetEntity = nearestEntity;
			_viewPool.Get(nearestEntity).Reference.SetHighlight(true);
		}

		private void TryInteract(InputAction.CallbackContext callbackContext)
		{
			foreach (var playerEntity in _playerFilter)
			{
				if (!_targetPool.Has(playerEntity))
					continue;

				var targetEntity = _targetPool.Get(playerEntity).TargetEntity;
				if (!_viewPool.Has(targetEntity) || !_positionPool.Has(targetEntity))
				{
					ClearTarget(playerEntity);
					continue;
				}

				var radius = _viewPool.Get(targetEntity).Reference.InteractionRadius;
				var sqrDistance = (_positionPool.Get(targetEntity).Value - _positionPool.Get(playerEntity).Value).sqrMagnitude;
				if (sqrDistance > radius * radius)
				{
					ClearTarget(playerEntity);
					continue;
				}

				_interactRequestPool.GetOrAdd(targetEntity);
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
			if (!_targetPool.Has(playerEntity))
				return;

			var targetEntity = _targetPool.Get(playerEntity).TargetEntity;
			if (_viewPool.Has(targetEntity))
				_viewPool.Get(targetEntity).Reference.SetHighlight(false);

			_targetPool.Del(playerEntity);
		}
	}
}