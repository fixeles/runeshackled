using System.Collections.Generic;
using Database;
using ECS.Components;
using Enum;
using FPS.Pool;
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
		private readonly IObjectPool _objectPool;
		private readonly CMS _cms;
		private readonly EcsFilter _playerFilter;
		private readonly EcsFilter _difficultyTimerFilter;
		private readonly EcsFilter _windowFilter;
		private readonly EcsFilter _skillViewFilter;

		[Inject]
		public BattleUISystem(IUIService uiService, EcsWorld ecsWorld, IObjectPool objectPool, CMS cms) : base(uiService)
		{
			_ecsWorld = ecsWorld;
			_objectPool = objectPool;
			_cms = cms;
			_playerFilter = ecsWorld.Filter<PlayerCharacter>().Inc<HealthComponent>().End();
			_difficultyTimerFilter = ecsWorld.Filter<TimerComponent>().Inc<DifficultyComponent>().End();
			_windowFilter = ecsWorld.Filter<WindowComponent>().Inc<MonoReference<UIBattleWindow>>().End();
			_skillViewFilter = ecsWorld.Filter<SkillId>().Inc<MonoReference<UISkillView>>().End();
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

				CreateSkillViews(window, playerEntity, entity);
			}
		}

		private void CreateSkillViews(UIBattleWindow window, int playerEntity, int windowEntity)
		{
			var skills = _ecsWorld.GetPool<SkillsOwner>().Get(playerEntity).SkillsEntities;
			var skillViewPool = _ecsWorld.GetPool<MonoReference<UISkillView>>();
			var createdViews = new List<(int SkillEntity, UISkillView View)>(skills.Length);

			foreach (var skillEntity in skills)
			{
				var skillId = _ecsWorld.GetPool<SkillId>().Get(skillEntity);
				var config = _cms.GameConfig.Skills.Get(skillId);
				var view = _objectPool.Get<UISkillView>();
				view.Icon = config.Icon;
				view.FillAmount = 0;

				skillViewPool.Add(skillEntity).Reference = view;
				window.AddSkill(view);
				createdViews.Add((skillEntity, view));
			}

			ref var windowComponent = ref _ecsWorld.GetPool<WindowComponent>().Get(windowEntity);
			windowComponent.WindowCloseCallback += () =>
			{
				foreach (var (skillEntity, view) in createdViews)
				{
					skillViewPool.Del(skillEntity);
					_objectPool.Return(view);
				}
			};
		}

		public override void Run(IEcsSystems systems)
		{
			base.Run(systems);
			UpdateSkillCooldowns();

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

		private void UpdateSkillCooldowns()
		{
			var skillIdPool = _ecsWorld.GetPool<SkillId>();
			var cooldownPool = _ecsWorld.GetPool<CooldownComponent>();
			var viewPool = _ecsWorld.GetPool<MonoReference<UISkillView>>();

			foreach (var skillEntity in _skillViewFilter)
			{
				var skillId = skillIdPool.Get(skillEntity);
				var cooldownDuration = _cms.GameConfig.Skills.Get(skillId).Cooldown;
				var fillAmount = cooldownPool.Has(skillEntity) && cooldownDuration > 0
					? cooldownPool.Get(skillEntity).TimeLeft / cooldownDuration
					: 0;

				viewPool.Get(skillEntity).Reference.FillAmount = fillAmount;
			}
		}
	}
}