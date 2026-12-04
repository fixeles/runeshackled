using Leopotam.EcsLite;
using UI;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.FSM
{
	public class PostBattleState : IEcsSystem, IStateEnter, IStateExit
	{
		private readonly EcsWorld _world;

		[Inject]
		public PostBattleState(EcsWorld world)
		{
			_world = world;
		}

		public AppState TargetState => AppState.PostBattle;

		public void Enter(Lifetime lifetime) => UIHelper.ShowWindow<UIPostBattleWindow>(_world);

		public void Exit() => UIHelper.HideWindow<UIPostBattleWindow>(_world);
	}
}
