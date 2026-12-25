namespace ECS.Components
{
	public struct PlayerCharacter { }

	public struct EnemyTeam { }

	public struct LevelTarget { }

	public struct InProgress { }

	public struct SelectedSkill { }

	public struct TriggeredTag { }
	
	public struct AiMovable { }

	public struct AiSkillUse
	{
		public float SqrDistanceToUse;
	}
}