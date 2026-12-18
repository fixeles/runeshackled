using UnityEngine;

namespace ECS.Mono
{
	public class InteractableView : MonoBehaviour
	{
		private const float DefaultInteractionRadius = 3f;

		[SerializeField] private float _interactionRadius = DefaultInteractionRadius;
		[SerializeField] private Behaviour[] _outlineEffects;

		public float InteractionRadius => _interactionRadius;

		public void SetOutlineEnabled(bool enabled)
		{
			if (_outlineEffects == null)
				return;

			foreach (var outlineEffect in _outlineEffects)
			{
				if (outlineEffect != null)
					outlineEffect.enabled = enabled;
			}
		}
	}
}