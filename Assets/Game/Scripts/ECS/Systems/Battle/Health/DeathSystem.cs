using ECS.Components;
using ECS.Extensions;
using ECS.Mono;
using FPS.Pool;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Health
{
	public class DeathSystem : IEcsRunSystem
	{
		private const float ClearDelay = 2f;
		private readonly EcsFilter _navigationFilter;
		private readonly EcsFilter _deathFilter;
		private readonly EcsFilter _hitableFilter;
		private readonly EcsWorld _world;

		[Inject]
		public DeathSystem(EcsWorld world)
		{
			_world = world;
			_navigationFilter = _world.Filter<DeathRequest>().Inc<MonoReference<NavigationAgent>>().End();
			_hitableFilter = _world.Filter<DeathRequest>().Inc<MonoReference<HitableMono>>().End();
			_deathFilter = _world.Filter<DeathRequest>().End();
		}

		public void Run(IEcsSystems systems)
		{
			ClearNavigation();
			ClearHitable();
			foreach (var entity in _deathFilter)
			{
				_world.DelEntity(entity);
			}
		}

		private void ClearHitable()
		{
			foreach (var entity in _hitableFilter)
			{
				var hitablePool = _world.GetPool<MonoReference<HitableMono>>();
				hitablePool.Get(entity).Reference.SetActive(false);
				hitablePool.Del(entity);
			}
		}

		private void ClearNavigation()
		{
			foreach (var entity in _navigationFilter)
			{
				var navigationAgentPool = _world.GetPool<MonoReference<NavigationAgent>>();
				var navigationAgent = navigationAgentPool.Get(entity).Reference;
				navigationAgent.Agent.isStopped = true;
				navigationAgentPool.Del(entity);

				var navigationFollowerPool = _world.GetPool<MonoReference<NavigationFollower>>();
				navigationFollowerPool.Del(entity);
			}
		}
	}
}