using Enum;
using UnityEngine;

namespace Database.Weapons
{
	[CreateAssetMenu(fileName = "WeaponConfig", menuName = "FPS/Weapon config", order = 0)]
	public class WeaponConfig : ScriptableObject
	{
		[field: SerializeField] public SkillId SkillId { get; private set; }
		[field: SerializeField] public TriggerId[] Triggers { get; private set; }
		
	}
}