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
		private readonly EcsFilter _triggerSkillFilter;

		[Inject]
		public OnHitTriggerSystem(EcsWorld world)
		{
			_world = world;
			_hitFilter = _world.Filter<HitRequest>().End();
			_triggerSkillFilter = _world.Filter<TriggerId>().Exc<TriggeredTag>().Exc<UseRequest>().End();
		}

		public void Run(IEcsSystems systems)
		{
			var playerPool = _world.GetPool<PlayerCharacter>();
			var skillsOwnerPool = _world.GetPool<SkillsOwner>();
			var childPool = _world.GetPool<ChildComponent>();
			var triggerPool = _world.GetPool<TriggerId>();
			var triggeredPool = _world.GetPool<TriggeredTag>();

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

				foreach (var skillEntity in _triggerSkillFilter)
				{
					if (triggerPool.Get(skillEntity) != TriggerId.OnHit
						|| childPool.Get(skillEntity).OwnerEntity != ownerEntity)
						continue;

					triggeredPool.Add(skillEntity);
				}
			}
		}
	}
}