using ECS.Components;
using ECS.Mono;
using FPS.Pool;
using JetBrains.Lifetimes;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Health
{
	public class HitSystem : IEcsRunSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _hitFilter;
		private readonly IObjectPool _objectPool;
		private readonly EcsPool<HitRequest> _hitPool;
		private readonly EcsPool<MonoReference<HitableMono>> _hitablePool;
		private readonly EcsPool<TimerComponent> _timerPool;

		[Inject]
		public HitSystem(EcsWorld world, IObjectPool objectPool)
		{
			_world = world;
			_objectPool = objectPool;
			_hitFilter = world.Filter<HitRequest>().End();
			_hitPool = world.GetPool<HitRequest>();
			_hitablePool = world.GetPool<MonoReference<HitableMono>>();
			_timerPool = world.GetPool<TimerComponent>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var hitEntity in _hitFilter)
			{
				var hit = _hitPool.Get(hitEntity);
				if (!_hitablePool.Has(hit.TargetEntity))
					continue;

				var definition = new LifetimeDefinition();
				var fxMono = _objectPool.Get<HitEffect>("fx_blood", definition.Lifetime);
				fxMono.Play(hit.HitPoint, hit.HitNormal);
				var fxEntity = _world.NewEntity(definition.Lifetime);
				ref var timer = ref _timerPool.Add(fxEntity);
				timer.TimeLeft = fxMono.Duration;
				timer.Callback = () => definition.Terminate();
			}
		}
	}
}