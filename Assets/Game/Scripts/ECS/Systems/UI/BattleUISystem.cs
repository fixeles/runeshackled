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
		private readonly EcsPool<DifficultyComponent> _difficultyPool;
		private readonly EcsPool<HealthComponent> _healthPool;
		private readonly EcsPool<SkillsOwner> _skillsOwnerPool;
		private readonly EcsPool<MonoReference<UISkillView>> _skillViewPool;
		private readonly EcsPool<SkillId> _skillIdPool;
		private readonly EcsPool<MonoReference<UIBattleWindow>> _battleWindowPool;
		private readonly EcsPool<TimerComponent> _timerPool;
		private readonly EcsPool<CooldownComponent> _cooldownPool;

		[Inject]
		public BattleUISystem(IUIService uiService, EcsWorld ecsWorld, IObjectPool objectPool, CMS cms)
			: base(ecsWorld, uiService)
		{
			_ecsWorld = ecsWorld;
			_objectPool = objectPool;
			_cms = cms;
			_playerFilter = ecsWorld.Filter<PlayerCharacter>().Inc<HealthComponent>().End();
			_difficultyTimerFilter = ecsWorld.Filter<TimerComponent>().Inc<DifficultyComponent>().End();
			_windowFilter = ecsWorld.Filter<WindowComponent>().Inc<MonoReference<UIBattleWindow>>().End();
			_skillViewFilter = ecsWorld.Filter<SkillId>().Inc<MonoReference<UISkillView>>().End();
			_difficultyPool = ecsWorld.GetPool<DifficultyComponent>();
			_healthPool = ecsWorld.GetPool<HealthComponent>();
			_skillsOwnerPool = ecsWorld.GetPool<SkillsOwner>();
			_skillViewPool = ecsWorld.GetPool<MonoReference<UISkillView>>();
			_skillIdPool = ecsWorld.GetPool<SkillId>();
			_battleWindowPool = ecsWorld.GetPool<MonoReference<UIBattleWindow>>();
			_timerPool = ecsWorld.GetPool<TimerComponent>();
			_cooldownPool = ecsWorld.GetPool<CooldownComponent>();
		}

		protected override void OnShow(UIBattleWindow window, int entity)
		{
			foreach (var difficultyEntity in _difficultyTimerFilter)
			{
				var difficulty = _difficultyPool.Get(difficultyEntity);
				difficulty.Value.Advise(window.gameObject.GetLifetime(), window.UpdateDifficulty);
			}

			foreach (var playerEntity in _playerFilter)
			{
				ref var health = ref _healthPool.Get(playerEntity);
				health.HealthChangedEvent += window.UpdateHealthBar;
				window.UpdateHealthBar(health.CurrentHealth, health.MaxHealth);

				CreateSkillViews(window, playerEntity);
			}
		}

		private void CreateSkillViews(UIBattleWindow window, int playerEntity)
		{
			var skills = _skillsOwnerPool.Get(playerEntity).SkillsEntities;

			foreach (var skillEntity in skills)
			{
				var skillId = _skillIdPool.Get(skillEntity);
				var config = _cms.GameConfig.Skills.Get(skillId);
				var view = _objectPool.Get<UISkillView>(_ecsWorld.GetEntityLifetime(skillEntity));
				view.Icon = config.Icon;
				view.FillAmount = 0;

				_skillViewPool.Add(skillEntity).Reference = view;
				window.AddSkill(view);
			}
		}

		public override void Run(IEcsSystems systems)
		{
			base.Run(systems);
			UpdateSkillCooldowns();

			foreach (var windowEntity in _windowFilter)
			{
				var window = _battleWindowPool.Get(windowEntity).Reference;
				foreach (var entity in _difficultyTimerFilter)
				{
					var timer = _timerPool.Get(entity);
					var completedLoops = _difficultyPool.Get(entity).Value.Value;
					var totalSeconds = Mathf.FloorToInt(completedLoops * timer.LoopTime + timer.LoopTime - timer.TimeLeft);

					window.UpdateBattleTimer($" {totalSeconds / 60:00}:{totalSeconds % 60:00}");
				}
			}
		}

		private void UpdateSkillCooldowns()
		{
			foreach (var skillEntity in _skillViewFilter)
			{
				var skillId = _skillIdPool.Get(skillEntity);
				var cooldownDuration = _cms.GameConfig.Skills.Get(skillId).Cooldown;
				var fillAmount = _cooldownPool.Has(skillEntity) && cooldownDuration > 0
					? _cooldownPool.Get(skillEntity).TimeLeft / cooldownDuration
					: 0;

				_skillViewPool.Get(skillEntity).Reference.FillAmount = fillAmount;
			}
		}
	}
}