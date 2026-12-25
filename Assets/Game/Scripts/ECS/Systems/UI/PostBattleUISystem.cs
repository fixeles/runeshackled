using ECS.FSM;
using FPS.UI;
using Leopotam.EcsLite;
using UI;
using VContainer;

namespace ECS.Systems.UI
{
	public class PostBattleUISystem : BaseUIWindowSystem<UIPostBattleWindow>
	{
		private readonly EcsWorld _world;

		[Inject]
		public PostBattleUISystem(IUIService uiService, EcsWorld world) : base(world, uiService)
		{
			_world = world;
		}

		protected override void OnShow(UIPostBattleWindow window, int entity)
		{
			window.ButtonsProvider.Subscribe("Hub", () => StateMachineHelper.SetAppState(_world, AppState.Hub));
		}
	}
}