using FPS;
using FPS.UI;
using FPS.UI.Buttons;
using TMPro;
using UnityEngine;

namespace UI
{
	public class UIBattleWindow : UIWindow
	{
		[SerializeField, Get] private ButtonsProvider _buttonsProvider;

		[SerializeField] private RectTransform _skillsParent;
		[SerializeField] private UISlicedProgressBar _playerHealthBar;
		[SerializeField] private TMP_Text _battleTimerText;
		[SerializeField] private TMP_Text _difficultyText;

		public IButtonsProvider ButtonsProvider => _buttonsProvider;

		public void UpdateBattleTimer(string value) => _battleTimerText.text = value;
		public void UpdateDifficulty(int value) => _difficultyText.text = $"Сложность: {value}";
		public void UpdateHealthBar(float currentHealth, float maxHealth) => _playerHealthBar.UpdateHealthBar(currentHealth, maxHealth);
		public void AddSkill(UISkillView view) => view.transform.SetParent(_skillsParent, false);
	}
}