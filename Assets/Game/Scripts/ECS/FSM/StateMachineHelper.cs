using ECS.Components;
using JetBrains.Lifetimes;
using Leopotam.EcsLite;

namespace ECS.FSM
{
	public static class StateMachineHelper
	{
		public static void SetAppState(EcsWorld world, AppState targetState)
		{
			var filter = world.Filter<AppState>().End();
			foreach (var entity in filter)
			{
				world.GetPool<ChangeStateRequest>().Add(entity).TargetState = targetState;
				return;
			}
		}

		public static Lifetime GetAppStateLifetime(EcsWorld world)
		{
			var filter = world.Filter<AppState>().End();
			foreach (var entity in filter)
			{
				return world.GetEntityLifetime(entity);
			}

			throw new System.Exception("No app state found");
		}
	}
}