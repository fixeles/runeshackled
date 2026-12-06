using FPS.UI;

namespace UI
{
	public static class Extensions
	{
		public static void UpdateHealthBar(this UISlicedProgressBar progressBar, float currentHealth, float maxHealth)
		{
			progressBar.FillAmount = currentHealth / maxHealth;
			progressBar.Text = $"{currentHealth}/{maxHealth}";
		}
	}
}