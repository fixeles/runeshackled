using ECS.FSM;
using FPS.UI;
using Leopotam.EcsLite;
using UI;
using VContainer;

namespace ECS.Systems.UI
{
	public class PostBattleUISystem : BaseUIWindowSystem<UIPostBattleWindow>
	{
		private readonly IAppStateMachine _stateMachine;

		[Inject]
		public PostBattleUISystem(IUIService uiService, IAppStateMachine stateMachine) : base(uiService)
		{
			_stateMachine = stateMachine;
		}

		protected override void OnShow(UIPostBattleWindow window, int entity)
		{
			window.ButtonsProvider.Subscribe("Hub", () => _stateMachine.SetState(AppState.Hub));
		}
	}
}
