using UnityEngine;

namespace ECS.Mono
{
	public class RitualistCampMono : MonoBehaviour
	{
		public Transform[] GetSpawnPoints()
		{
			var spawnPoints = new Transform[transform.childCount];
			for (var i = 0; i < transform.childCount; i++)
				spawnPoints[i] = transform.GetChild(i);

			return spawnPoints;
		}
	}
}
