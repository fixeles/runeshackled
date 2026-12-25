using ECS.Components;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Timer
{
	public class TimerUpdateSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _filter;
		private readonly EcsPool<TimerComponent> _timerPool;

		[Inject]
		public TimerUpdateSystem(EcsWorld world)
		{
			_world = world;
			_filter = world.Filter<TimerComponent>().End();
			_timerPool = world.GetPool<TimerComponent>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				ref var timer = ref _timerPool.Get(entity);
				var deltaTime = Time.deltaTime;
				timer.TimeLeft -= deltaTime;

				if (timer.TimeLeft > 0)
					continue;

				timer.Callback?.Invoke();
				if (timer.Loop)
					timer.TimeLeft += timer.LoopTime;
				else
					_world.DelEntity(entity);
			}
		}
	}
}