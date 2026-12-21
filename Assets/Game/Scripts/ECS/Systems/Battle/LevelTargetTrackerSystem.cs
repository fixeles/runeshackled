using ECS.Components;
using ECS.FSM;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle
{
	public class LevelTargetTrackerSystem : IStateUpdate, IEcsSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _targetFilter;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public LevelTargetTrackerSystem(EcsWorld world)
		{
			_world = world;
			_targetFilter = world.Filter<LevelTarget>().End();
		}

		public void Update()
		{
			foreach (var _ in _targetFilter)
				return;

			Debug.LogWarning("Win");
			StateMachineHelper.SetAppState(_world, AppState.PostBattle);
		}
	}
}