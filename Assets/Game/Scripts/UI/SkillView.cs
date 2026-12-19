using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class SkillView : MonoBehaviour
	{
		[SerializeField] private Image _icon;
		[SerializeField] private Image _cooldown;

		public void SetIcon(Sprite icon) => _icon.sprite = icon;
		public void UpdateCooldown(float fillAmount) => _cooldown.fillAmount = Mathf.Clamp01(fillAmount);
	}
}