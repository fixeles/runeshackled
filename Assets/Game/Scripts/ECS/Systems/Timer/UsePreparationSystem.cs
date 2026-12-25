using Database;
using ECS.Components;
using ECS.Extensions;
using Enum;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Timer
{
	public class UsePreparationSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly EcsFilter _preparationFilter;
		private readonly EcsFilter _requestsFilter;
		private readonly EcsPool<PreparationComponent> _preparationPool;
		private readonly EcsPool<PreparationRequest> _preparationRequestPool;
		private readonly EcsPool<CooldownComponent> _cooldownPool;
		private readonly EcsPool<UseRequest> _useRequestPool;
		private readonly EcsPool<SkillId> _skillIdPool;
		private readonly EcsPool<ChildComponent> _childPool;
		private readonly EcsPool<ImmobilizedComponent> _immobilizedPool;

		[Inject]
		public UsePreparationSystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
			_preparationFilter = world.Filter<PreparationComponent>().End();
			_requestsFilter = world.Filter<PreparationRequest>().Exc<PreparationComponent>().Exc<CooldownComponent>().End();
			_preparationPool = world.GetPool<PreparationComponent>();
			_preparationRequestPool = world.GetPool<PreparationRequest>();
			_cooldownPool = world.GetPool<CooldownComponent>();
			_useRequestPool = world.GetPool<UseRequest>();
			_skillIdPool = world.GetPool<SkillId>();
			_childPool = world.GetPool<ChildComponent>();
			_immobilizedPool = world.GetPool<ImmobilizedComponent>();
		}

		public void Run(IEcsSystems systems)
		{
			HandleRequests();

			foreach (var entity in _preparationFilter)
			{
				ref var preparationComponent = ref _preparationPool.Get(entity);
				preparationComponent.TimeLeft -= Time.deltaTime;

				if (preparationComponent.TimeLeft > 0)
					continue;

				_preparationPool.Del(entity);
				_useRequestPool.Add(entity);
			}
		}

		private void HandleRequests()
		{
			foreach (var entity in _requestsFilter)
			{
				var skillId = _skillIdPool.Get(entity);
				var skillConfig = _cms.GameConfig.Skills.Get(skillId);
				var castTime = skillConfig.CastTime;
				_preparationPool.Add(entity).TimeLeft = castTime;

				if (!skillConfig.CanMoveWhileCast)
				{
					var owner = _childPool.Get(entity).OwnerEntity;
					_immobilizedPool.GetOrAdd(owner).TimeLeft = castTime;
				}

				//todo: start animation? or another system?
			}
		}
	}
}