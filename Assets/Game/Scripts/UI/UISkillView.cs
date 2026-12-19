using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class UISkillView : MonoBehaviour
	{
		[SerializeField] private Image _icon;
		[SerializeField] private Image _cooldown;

		public Sprite Icon
		{
			set => _icon.sprite = value;
		}

		public float FillAmount
		{
			set => _cooldown.fillAmount = Mathf.Clamp01(value);
		}
	}
}