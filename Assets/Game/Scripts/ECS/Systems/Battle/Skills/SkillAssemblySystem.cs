using Database;
using ECS.Components;
using ECS.Extensions;
using Enum;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle.Skills
{
	public class SkillAssemblySystem : IEcsRunSystem
	{
		private const float MinimumAiUseDistance = 0f;
		private const float AiUseRangeMargin = 1f;
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		private readonly EcsFilter _initFilter;

		[Inject]
		public SkillAssemblySystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
			_initFilter = world.Filter<SkillId>().Inc<InitRequest>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _initFilter)
			{
				var skillId = _world.GetPool<SkillId>().Get(skillEntity);
				var config = _cms.GameConfig.Skills.Get(skillId);
				_world.GetPool<Damage>().Add(skillEntity).Value = config.Damage;
				_world.GetPool<Range>().Add(skillEntity).Value = config.Range;
				_world.GetPool<SelectedSkill>().Add(skillEntity);

				var ownerEntity = _world.GetPool<ChildComponent>().Get(skillEntity).OwnerEntity;
				var isEnemy = _world.GetPool<EnemyTeam>().Has(ownerEntity);
				_world.GetPool<Maskable>().Add(skillEntity).LayerMask = LayerMask.GetMask(isEnemy ? "Player" : "Enemy");

				if (isEnemy)
				{
					var useDistance = Mathf.Max(MinimumAiUseDistance, config.Range - AiUseRangeMargin);
					_world.GetPool<AiSkillUse>().Add(skillEntity).SqrDistanceToUse = useDistance * useDistance;
				}

				AssembleModules(skillEntity, config);
			}
		}

		private void AssembleModules(int skillEntity, SkillConfig config)
		{
			if (config.Modules == null)
				return;

			foreach (var module in config.Modules)
			{
				switch (module)
				{
					case ProjectileSkillModuleConfig projectile:
					{
						ref var component = ref _world.GetPool<ProjectileSkillComponent>().GetOrAdd(skillEntity);
						component.PoolKey = projectile.PoolKey;
						component.ProjectilesCount = projectile.ProjectilesCount;
						component.Speed = projectile.ProjectileSpeed;
					component.TrajectoryType = projectile.TrajectoryType;
						break;
					}
					case AoeSkillModuleConfig aoe:
					{
						ref var component = ref _world.GetPool<AoeSkillComponent>().GetOrAdd(skillEntity);
						component.Radius = aoe.Radius;
						component.DamageMultiplier = aoe.Multiplier;
						break;
					}
				}
			}
		}
	}
}
