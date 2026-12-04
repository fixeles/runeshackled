using ECS.Components;
using ECS.FSM;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle
{
	public class LevelTargetTrackerSystem : IStateUpdate
	{
		private readonly EcsFilter _targetFilter;
		private readonly IAppStateMachine _stateMachine;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public LevelTargetTrackerSystem(EcsWorld world, IAppStateMachine stateMachine)
		{
			_targetFilter = world.Filter<LevelTarget>().End();
			_stateMachine = stateMachine;
		}

		public void Update()
		{
			foreach (var _ in _targetFilter)
				return;

			_stateMachine.SetState(AppState.PostBattle);
		}
	}
}