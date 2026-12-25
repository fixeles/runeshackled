using ECS.Components;
using Enum;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Triggers
{
	public class OnKillTriggerSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _deathFilter;
		private readonly EcsFilter _triggerSkillFilter;
		private readonly EcsPool<DeathRequest> _deathPool;
		private readonly EcsPool<PlayerCharacter> _playerPool;
		private readonly EcsPool<ChildComponent> _childPool;
		private readonly EcsPool<TriggerId> _triggerPool;
		private readonly EcsPool<TriggeredTag> _triggeredPool;

		[Inject]
		public OnKillTriggerSystem(EcsWorld world)
		{
			_world = world;
			_deathFilter = world.Filter<DeathRequest>().End();
			_triggerSkillFilter = world.Filter<TriggerId>().Exc<TriggeredTag>().Exc<UseRequest>().End();
			_deathPool = world.GetPool<DeathRequest>();
			_playerPool = world.GetPool<PlayerCharacter>();
			_childPool = world.GetPool<ChildComponent>();
			_triggerPool = world.GetPool<TriggerId>();
			_triggeredPool = world.GetPool<TriggeredTag>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var deathEntity in _deathFilter)
			{
				var sourceEntity = _deathPool.Get(deathEntity).SourceEntity;
				var ownerEntity = _playerPool.Has(sourceEntity)
					? sourceEntity
					: _childPool.Has(sourceEntity) ? _childPool.Get(sourceEntity).OwnerEntity : -1;

				if (ownerEntity == -1 || !_playerPool.Has(ownerEntity))
					continue;

				foreach (var skillEntity in _triggerSkillFilter)
				{
					if (_triggerPool.Get(skillEntity) != TriggerId.OnKill
						|| _childPool.Get(skillEntity).OwnerEntity != ownerEntity)
						continue;

					_triggeredPool.Add(skillEntity);
				}
			}
		}
	}
}