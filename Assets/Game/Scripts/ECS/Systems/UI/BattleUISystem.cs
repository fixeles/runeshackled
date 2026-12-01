using ECS.Components;
using FPS.UI;
using Leopotam.EcsLite;
using UI;
using VContainer;

namespace ECS.Systems.UI
{
	public class BattleUISystem : BaseUIWindowSystem<UIBattleWindow>
	{
		private readonly EcsWorld _ecsWorld;
		private EcsFilter _playerFilter;

		[Inject]
		public BattleUISystem(IUIService uiService, EcsWorld ecsWorld) : base(uiService)
		{
			_ecsWorld = ecsWorld;
			_playerFilter = ecsWorld.Filter<PlayerTeam>().Inc<HealthComponent>().End();
		}

		protected override void OnShow(UIBattleWindow window, int entity)
		{
			var healthPool = _ecsWorld.GetPool<HealthComponent>();
			foreach (var playerEntity in _playerFilter)
			{
				healthPool.Get(playerEntity).HealthChangedEvent += window.UpdateHealthBar;

				_ecsWorld.GetPool<WindowComponent>().Get(entity).WindowCloseCallback += ()
					=> healthPool.Get(playerEntity).HealthChangedEvent -= window.UpdateHealthBar;
			}
		}
	}
}