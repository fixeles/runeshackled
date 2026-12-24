using ECS.Components;
using Enum;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Triggers
{
	public class OnHitTriggerSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _hitFilter;

		[Inject]
		public OnHitTriggerSystem(EcsWorld world)
		{
			_world = world;
			_hitFilter = _world.Filter<HitRequest>().End();
		}

		public void Run(IEcsSystems systems)
		{
			var playerPool = _world.GetPool<PlayerCharacter>();
			var skillsOwnerPool = _world.GetPool<SkillsOwner>();
			var triggerPool = _world.GetPool<TriggerId>();
			var cooldownPool = _world.GetPool<CooldownComponent>();
			var preparationPool = _world.GetPool<PreparationComponent>();
			var preparationRequestPool = _world.GetPool<PreparationRequest>();

			foreach (var hitEntity in _hitFilter)
			{
				var hit = _world.GetPool<HitRequest>().Get(hitEntity);
				var sourceSkillEntity = hit.SourceEntity;
				var ownerEntity = _world.GetPool<ChildComponent>().Get(sourceSkillEntity).OwnerEntity;
				if (!playerPool.Has(ownerEntity))
					continue;

				var skillEntities = skillsOwnerPool.Get(ownerEntity).SkillsEntities;
				if (sourceSkillEntity != skillEntities[0])
					continue;

				foreach (var skillEntity in skillEntities)
				{
					if (!triggerPool.Has(skillEntity) || triggerPool.Get(skillEntity) != TriggerId.OnHit)
						continue;

					if (cooldownPool.Has(skillEntity) || preparationPool.Has(skillEntity)
						|| preparationRequestPool.Has(skillEntity))
						continue;

					preparationRequestPool.Add(skillEntity);
				}
			}
		}
	}
}