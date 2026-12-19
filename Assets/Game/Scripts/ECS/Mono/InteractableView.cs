using UnityEngine;

namespace ECS.Mono
{
	public class InteractableView : MonoBehaviour
	{
		[SerializeField] private float _interactionRadius = 3;
		[SerializeField] private GameObject _interactHighlight;

		public float InteractionRadius => _interactionRadius;

		private void Awake()
		{
			_interactHighlight.SetActive(false);
		}

		public void SetHighlight(bool isEnabled) => _interactHighlight.SetActive(isEnabled);
	}
}