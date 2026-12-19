using ECS.Components;
using FPS.UI;
using Leopotam.EcsLite;
using UI;
using UnityEngine;
using Utils;
using VContainer;

namespace ECS.Systems.UI
{
	public class BattleUISystem : BaseUIWindowSystem<UIBattleWindow>
	{
		private readonly EcsWorld _ecsWorld;
		private readonly EcsFilter _playerFilter;
		private readonly EcsFilter _difficultyTimerFilter;
		private readonly EcsFilter _windowFilter;

		[Inject]
		public BattleUISystem(IUIService uiService, EcsWorld ecsWorld) : base(uiService)
		{
			_ecsWorld = ecsWorld;
			_playerFilter = ecsWorld.Filter<PlayerCharacter>().Inc<HealthComponent>().End();
			_difficultyTimerFilter = ecsWorld.Filter<TimerComponent>().Inc<DifficultyComponent>().End();
			_windowFilter = ecsWorld.Filter<WindowComponent>().Inc<MonoReference<UIBattleWindow>>().End();
		}

		protected override void OnShow(UIBattleWindow window, int entity)
		{
			foreach (var difficultyEntity in _difficultyTimerFilter)
			{
				var difficulty = _ecsWorld.GetPool<DifficultyComponent>().Get(difficultyEntity);
				difficulty.Value.Advise(window.gameObject.GetLifetime(), window.UpdateDifficulty);
			}

			var healthPool = _ecsWorld.GetPool<HealthComponent>();

			foreach (var playerEntity in _playerFilter)
			{
				var health = healthPool.Get(playerEntity);
				health.HealthChangedEvent += window.UpdateHealthBar;
				window.UpdateHealthBar(health.CurrentHealth, health.MaxHealth);
			}
		}

		public override void Run(IEcsSystems systems)
		{
			base.Run(systems);

			foreach (var windowEntity in _windowFilter)
			{
				var window = _ecsWorld.GetPool<MonoReference<UIBattleWindow>>().Get(windowEntity).Reference;
				foreach (var entity in _difficultyTimerFilter)
				{
					var timer = _ecsWorld.GetPool<TimerComponent>().Get(entity);
					var completedLoops = _ecsWorld.GetPool<DifficultyComponent>().Get(entity).Value.Value;
					var totalSeconds = Mathf.FloorToInt(completedLoops * timer.LoopTime + timer.LoopTime - timer.TimeLeft);

					window.UpdateBattleTimer($" {totalSeconds / 60:00}:{totalSeconds % 60:00}");
				}
			}
		}
	}
}