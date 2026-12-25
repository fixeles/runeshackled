using ECS.FSM;
using FPS.UI;
using Leopotam.EcsLite;
using UI;
using VContainer;

namespace ECS.Systems.UI
{
	public class HubUISystem : BaseUIWindowSystem<UIHubWindow>
	{
		private readonly IObjectResolver _resolver;
		private readonly EcsWorld _world;

		[Inject]
		public HubUISystem(IObjectResolver resolver, IUIService uiService, EcsWorld world) : base(world, uiService)
		{
			_resolver = resolver;
			_world = world;
		}

		protected override void OnShow(UIHubWindow window, int entity)
		{
			window.ButtonsProvider.Subscribe("Start", () => StateMachineHelper.SetAppState(_world, AppState.Battle));

			// CreateObserver(window.ArmyParent, categories.Army);
			// CreateObserver(window.CurrencyParent, categories.Currency);
			// return;
			//
			// void CreateObserver(Transform parent, HashSet<string> category)
			// {
			// 	var inventoryObserver = _resolver.Resolve<InventoryObserver>();
			// 	inventoryObserver.Init(window.gameObject.GetLifetime(), parent, category);
			// }
		}
	}
}