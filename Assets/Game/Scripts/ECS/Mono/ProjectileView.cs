using FPS;
using UnityEngine;

namespace ECS.Mono
{
	public class ProjectileView : MonoBehaviour
	{
		[field: SerializeField, Get] public Transform CachedTransform { get; private set; }
	}
}
