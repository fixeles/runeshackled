using FPS;
using FPS.UI;
using FPS.UI.Buttons;
using UnityEngine;

namespace UI
{
	public class UIBattleWindow : UIWindow
	{
		[SerializeField, Get] private ButtonsProvider _buttonsProvider;

		[SerializeField] private UISlicedProgressBar _playerHealthBar;
		[SerializeField] private RectTransform _enemyProgressBarsRoot;

		public IButtonsProvider ButtonsProvider => _buttonsProvider;
		public RectTransform EnemyProgressBarsRoot => _enemyProgressBarsRoot;
		
		public void UpdateHealthBar(float currentHealth, float maxHealth) => _playerHealthBar.UpdateHealthBar(currentHealth, maxHealth);
	}
}