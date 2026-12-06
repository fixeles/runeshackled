using UnityEngine;

namespace ECS.Mono
{
	public class NavigationFollower : MonoBehaviour
	{
		[field: SerializeField] public Transform CachedTransform { get; private set; }
		[field: SerializeField] public Transform HealthBarAcnchor { get; private set; }
	}
}