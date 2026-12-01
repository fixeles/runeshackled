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

		public IButtonsProvider ButtonsProvider => _buttonsProvider;


		public void UpdateHealthBar(float currentHealth, float maxHealth)
		{
			_playerHealthBar.FillAmount = currentHealth / maxHealth;
			_playerHealthBar.Text = $"{currentHealth}/{maxHealth}";	
		}
	}
}