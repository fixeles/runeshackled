using ECS.Components;
using ECS.FSM;
using ECS.Mono;
using FPS.Pool;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle
{
	public class MapCleanupSystem : IEcsSystem, IStateExit
	{
		private readonly EcsWorld _world;
		private readonly IObjectPool _objectPool;

		[Inject]
		public MapCleanupSystem(EcsWorld world, IObjectPool objectPool)
		{
			_world = world;
			_objectPool = objectPool;
		}

		public AppState TargetState => AppState.Battle;

		public void Exit()
		{
			// ClearLevelViews();
		}

		// private void ClearLevelViews()
		// {
		// 	var filter = _world.Filter<MonoReference<LevelView>>().End();
		// 	var pool = _world.GetPool<MonoReference<LevelView>>();
		// 	foreach (var entity in filter)
		// 	{
		// 		var levelView = pool.Get(entity).Reference;
		// 		if (levelView != null)
		// 			Object.Destroy(levelView.gameObject);
		// 		pool.Del(entity);
		// 	}
		// }

		// private void ReturnNavigationFollowers()
		// {
		// 	var filter = _world.Filter<MonoReference<NavigationFollower>>().End();
		// 	var pool = _world.GetPool<MonoReference<NavigationFollower>>();
		// 	foreach (var entity in filter)
		// 	{
		// 		var follower = pool.Get(entity).Reference;
		// 		if (follower != null)
		// 			_objectPool.Return(follower);
		// 		pool.Del(entity);
		// 	}
		// }
		//
		// private void ReturnNavigationAgents()
		// {
		// 	var filter = _world.Filter<MonoReference<NavigationAgent>>().End();
		// 	var pool = _world.GetPool<MonoReference<NavigationAgent>>();
		// 	foreach (var entity in filter)
		// 	{
		// 		var agent = pool.Get(entity).Reference;
		// 		if (agent != null)
		// 			_objectPool.Return(agent);
		// 		pool.Del(entity);
		// 	}
		// }
	}
}