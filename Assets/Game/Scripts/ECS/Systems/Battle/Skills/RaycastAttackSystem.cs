using Database;
using ECS.Components;
using ECS.FSM;
using ECS.Mono;
using Enum;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace ECS.Systems.Battle.Skills
{
	public class RaycastAttackSystem : IEcsRunSystem
	{
		private readonly EcsFilter _skillFilter;
		private readonly CMS _cms;
		private readonly EcsWorld _world;

		[Inject]
		public RaycastAttackSystem(CMS cms, EcsWorld world)
		{
			_cms = cms;
			_world = world;
			_skillFilter = _world.Filter<SkillId>().Inc<UseRequest>().Exc<CooldownComponent>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var skillEntity in _skillFilter)
			{
				var skillId = _world.GetPool<SkillId>().Get(skillEntity);
				if (skillId is not SkillId.melee_attack)
					continue;

				var ownerEntity = _world.GetPool<ChildComponent>().Get(skillEntity).OwnerEntity;
				var attackableMono = _world.GetPool<MonoReference<AttackableMono>>().Get(ownerEntity);
				var range = _world.GetPool<Range>().Get(skillEntity).Value;
				var attackPoint = attackableMono.Reference.AttackPoint;
				var mask = _world.GetPool<Maskable>().Get(skillEntity).LayerMask;
				var isRaycastHit = Physics.Raycast(attackPoint.position, attackPoint.forward, out var hit, range, mask);

				var cooldown = _cms.GameConfig.Skills.Get(skillId).Cooldown;
				if (cooldown > 0)
					_world.GetPool<CooldownComponent>().Add(skillEntity).TimeLeft = cooldown;

				if (!isRaycastHit)
					continue;

				if (!hit.collider.TryGetComponent<HitableMono>(out var hitableMono))
					continue;
				
				var appStateLifetime = StateMachineHelper.GetAppStateLifetime(_world);
				var hitRequestEntity = _world.NewEntity(appStateLifetime);
				ref var hitRequest = ref _world.GetPool<HitRequest>().Add(hitRequestEntity);
				hitRequest.SourceEntity = ownerEntity;
				hitRequest.SourceSkillEntity = skillEntity;
				hitRequest.TargetEntity = hitableMono.Entity;
				hitRequest.HitPoint = hit.point;
				hitRequest.HitNormal = hit.normal;

				var requestEntity = _world.NewEntity(hitableMono.Entity);
				ref var request = ref _world.GetPool<DamageRequest>().Add(requestEntity);
				request.SourceEntity = ownerEntity;
				request.TargetEntity = hitableMono.Entity;
				ref var damage = ref _world.GetPool<Damage>().Get(skillEntity);
				request.DamageValue = damage.Value;
			}
		}
	}
}