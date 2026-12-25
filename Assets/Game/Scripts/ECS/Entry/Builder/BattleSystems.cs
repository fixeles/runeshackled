using ECS.Systems;
using ECS.Systems.Battle;
using ECS.Systems.Battle.Health;
using ECS.Systems.Battle.Skills;
using ECS.Systems.Battle.Triggers;
using ECS.Systems.Interaction;
using ECS.Systems.UI;
using ECS.Systems.Look;
using ECS.Systems.Move;
using ECS.Systems.Timer;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Entry.Builder
{
	public class BattleSystems : SystemsBuilder
	{
		public BattleSystems(IObjectResolver resolver) : base(resolver) { }

		public override void Build(IEcsSystems systems)
		{
			systems
				.Add(CreateSystem<BuildMapSystem>())
				.Add(CreateSystem<PlayerSpawnSystem>())
				.Add(CreateSystem<EnemySpawnSystem>())
				.Add(CreateSystem<BattleDifficultySystem>())
				.Add(CreateSystem<BattleEncounterSystem>())
				.Add(CreateSystem<CombatUnitInitSystem>())
				.Add(CreateSystem<SkillAssemblySystem>())
				.Add(CreateSystem<HealthBarInitSystem>())
				.Add(CreateSystem<BattleEncounterInitSystem>())
				.Add(CreateSystem<CameraSystem>())

				.Add(CreateSystem<EnemyAggroSystem>())
				.Add(CreateSystem<TargetFollowSystem>())
				.Add(CreateSystem<TargetDistanceUpdateSystem>())

				.Add(CreateSystem<PlayerLookCalculationSystem>())
				.Add(CreateSystem<EnemyAimSystem>())
				.Add(CreateSystem<TriggeredTagSystem>())
				.Add(CreateSystem<InputUseSkillSystem>())
				.Add(CreateSystem<AiSkillUseSystem>())
				.Add(CreateSystem<UsePreparationSystem>())

				.Add(CreateSystem<RaycastAttackSystem>())
				.Add(CreateSystem<ProjectileImpactSystem>())
				.Add(CreateSystem<OnHitTriggerSystem>())
				.Add(CreateSystem<ProjectileLaunchSystem>())
				.Add(CreateSystem<ArcProjectileTrajectorySystem>())

				.Add(CreateSystem<ImmobilizationSystem>())
				.Add(CreateSystem<MoveSystem>())
				.Add(CreateSystem<LinkPositionSystem>())

				.Add(CreateSystem<EnemyLookSystem>())
				.Add(CreateSystem<LookRotationSystem>())

				.Add(CreateSystem<HealthBarProjectionSystem>())
				.Add(CreateSystem<HitSystem>())
				.Add(CreateSystem<DamageSystem>())
				.Add(CreateSystem<OnKillTriggerSystem>())
				.Add(CreateSystem<InteractionSystem>())
				.Add(CreateSystem<PlayerDeathSystem>())
				.Add(CreateSystem<DeathSystem>())
				.Add(CreateSystem<LevelTargetTrackerSystem>());
		}
	}
}