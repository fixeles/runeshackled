using ECS.Components;
using ECS.Extensions;
using Enum;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle.Skills
{
	public class AiSkillUseSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _filter;
		private readonly EcsPool<ChildComponent> _childPool;
		private readonly EcsPool<HasTargetComponent> _targetPool;
		private readonly EcsPool<AiSkillUse> _aiSkillUsePool;
		private readonly EcsPool<LookDirection> _lookDirectionPool;
		private readonly EcsPool<PositionComponent> _positionPool;
		private readonly EcsPool<PreparationRequest> _preparationRequestPool;

		[Inject]
		public AiSkillUseSystem(EcsWorld world)
		{
			_world = world;
			_filter = world.Filter<SkillId>().Inc<AiSkillUse>().Exc<CooldownComponent>()
				.Exc<PreparationComponent>().End();
			_childPool = world.GetPool<ChildComponent>();
			_targetPool = world.GetPool<HasTargetComponent>();
			_aiSkillUsePool = world.GetPool<AiSkillUse>();
			_lookDirectionPool = world.GetPool<LookDirection>();
			_positionPool = world.GetPool<PositionComponent>();
			_preparationRequestPool = world.GetPool<PreparationRequest>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _filter)
			{
				var ownerEntity = _childPool.Get(skillEntity).OwnerEntity;
				if (!_targetPool.Has(ownerEntity)) //todo: sleep unit if have not target
					continue;

				ref var targetComponent = ref _targetPool.Get(ownerEntity);
				ref var ai = ref _aiSkillUsePool.Get(skillEntity);

				if (targetComponent.SqrDistanceToTarget >= ai.SqrDistanceToUse)
					continue;

				ref var lookDirection = ref _lookDirectionPool.Get(ownerEntity);
				var targetPosition = _positionPool.Get(targetComponent.TargetEntity).Value;
				var ownerPosition = _positionPool.Get(ownerEntity).Value;
				var direction = targetPosition - ownerPosition;
				direction.y = 0;
				if (direction.sqrMagnitude <= 0)
					continue;

				lookDirection.TargetRotation = Quaternion.LookRotation(direction);
				const float angleToUse = 5f;
				if (Quaternion.Angle(lookDirection.Tracker.LookTransform.rotation, lookDirection.TargetRotation) <= angleToUse)
					_preparationRequestPool.TryAdd(skillEntity);
			}
		}
	}
}