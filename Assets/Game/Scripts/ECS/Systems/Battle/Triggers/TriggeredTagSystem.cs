using ECS.Components;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Triggers
{
	public class TriggeredTagSystem : IEcsRunSystem
	{
		private readonly EcsFilter _filter;
		private readonly EcsPool<TriggeredTag> _triggeredPool;
		private readonly EcsPool<UseRequest> _useRequestPool;

		[Inject]
		public TriggeredTagSystem(EcsWorld world)
		{
			_filter = world.Filter<TriggeredTag>().End();
			_triggeredPool = world.GetPool<TriggeredTag>();
			_useRequestPool = world.GetPool<UseRequest>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				_triggeredPool.Del(entity);
				_useRequestPool.Add(entity);
			}
		}
	}
}