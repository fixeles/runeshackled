using UnityEngine;

namespace ECS.Mono
{
	public class HitEffect : MonoBehaviour
	{
		[SerializeField] private ParticleSystem _particleSystem;

		public float Duration => _particleSystem.main.duration;

		public void Play(Vector3 position, Vector3 normal)
		{
			var direction = normal.sqrMagnitude > 0 ? normal.normalized : Vector3.up;
			transform.SetPositionAndRotation(position, Quaternion.FromToRotation(Vector3.up, direction));
			_particleSystem.Clear(true);
			_particleSystem.Play(true);
		}
	}
}