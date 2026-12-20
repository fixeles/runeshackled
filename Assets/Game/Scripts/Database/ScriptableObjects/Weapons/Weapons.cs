using Enum;
using FPS;
using UnityEngine;

namespace Database
{
	public class Weapons : ScriptableObject
	{
		[SerializeField] private SerializableDictionary<WeaponId, WeaponConfig> _weapons;

		public WeaponConfig Get(WeaponId id) => _weapons[id];
	}
}