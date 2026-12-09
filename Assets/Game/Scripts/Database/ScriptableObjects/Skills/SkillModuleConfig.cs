using UnityEngine;

namespace Database
{
	public abstract class SkillModuleConfig : ScriptableObject
	{
		[field: SerializeField] public SkillTag Tag { get; private set; }
	}
}