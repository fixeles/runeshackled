namespace ECS.Components
{
	public struct PlayerCharacter { }

	public struct EnemyTeam { }

	public struct LevelTarget { }

	public struct BattleEncounterInProgress { }

	public struct SelectedSkill { }
	
	public struct AiMovable { }

	public struct AiSkillUse
	{
		public float SqrDistanceToUse;
	}
}