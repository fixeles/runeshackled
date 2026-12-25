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
		private readonly EcsPool<SkillId> _skillIdPool;
		private readonly EcsPool<Damage> _damagePool;
		private readonly EcsPool<Range> _rangePool;
		private readonly EcsPool<SelectedSkill> _selectedSkillPool;
		private readonly EcsPool<ChildComponent> _childPool;
		private readonly EcsPool<EnemyTeam> _enemyTeamPool;
		private readonly EcsPool<Maskable> _maskablePool;
		private readonly EcsPool<AiSkillUse> _aiSkillUsePool;
		private readonly EcsPool<ProjectileSkillComponent> _projectileSkillPool;
		private readonly EcsPool<AoeSkillComponent> _aoeSkillPool;

		[Inject]
		public SkillAssemblySystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
			_initFilter = world.Filter<SkillId>().Inc<InitRequest>().End();
			_skillIdPool = world.GetPool<SkillId>();
			_damagePool = world.GetPool<Damage>();
			_rangePool = world.GetPool<Range>();
			_selectedSkillPool = world.GetPool<SelectedSkill>();
			_childPool = world.GetPool<ChildComponent>();
			_enemyTeamPool = world.GetPool<EnemyTeam>();
			_maskablePool = world.GetPool<Maskable>();
			_aiSkillUsePool = world.GetPool<AiSkillUse>();
			_projectileSkillPool = world.GetPool<ProjectileSkillComponent>();
			_aoeSkillPool = world.GetPool<AoeSkillComponent>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _initFilter)
			{
				var skillId = _skillIdPool.Get(skillEntity);
				var config = _cms.GameConfig.Skills.Get(skillId);
				_damagePool.Add(skillEntity).Value = config.Damage;
				_rangePool.Add(skillEntity).Value = config.Range;
				_selectedSkillPool.Add(skillEntity);

				var ownerEntity = _childPool.Get(skillEntity).OwnerEntity;
				var isEnemy = _enemyTeamPool.Has(ownerEntity);
				_maskablePool.Add(skillEntity).LayerMask = LayerMask.GetMask(isEnemy ? "Player" : "Enemy");

				if (isEnemy)
				{
					var useDistance = Mathf.Max(MinimumAiUseDistance, config.Range - AiUseRangeMargin);
					_aiSkillUsePool.Add(skillEntity).SqrDistanceToUse = useDistance * useDistance;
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
						ref var component = ref _projectileSkillPool.GetOrAdd(skillEntity);
						component.PoolKey = projectile.PoolKey;
						component.ProjectilesCount = projectile.ProjectilesCount;
						component.Speed = projectile.ProjectileSpeed;
						component.TrajectoryType = projectile.TrajectoryType;
						break;
					}
					case AoeSkillModuleConfig aoe:
					{
						ref var component = ref _aoeSkillPool.GetOrAdd(skillEntity);
						component.Radius = aoe.Radius;
						component.DamageMultiplier = aoe.Multiplier;
						break;
					}
				}
			}
		}
	}
}