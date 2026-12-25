using ECS.Components;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Health
{
	public class DamageSystem : IEcsRunSystem
	{
		private readonly EcsFilter _damageFilter;
		private readonly EcsWorld _world;
		private readonly EcsPool<DamageRequest> _damagePool;
		private readonly EcsPool<HealthComponent> _healthPool;
		private readonly EcsPool<DeathRequest> _deathPool;
		private readonly EcsPool<KillRequest> _killPool;

		[Inject]
		public DamageSystem(EcsWorld world)
		{
			_world = world;
			_damageFilter = _world.Filter<DamageRequest>().End();
			_damagePool = _world.GetPool<DamageRequest>();
			_healthPool = _world.GetPool<HealthComponent>();
			_deathPool = _world.GetPool<DeathRequest>();
			_killPool = _world.GetPool<KillRequest>();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _damageFilter)
			{
				ref var request = ref _damagePool.Get(entity);
				ref var targetHealth = ref _healthPool.Get(request.TargetEntity);
				targetHealth.CurrentHealth -= request.DamageValue;

				if (targetHealth.CurrentHealth > 0 || _deathPool.Has(request.TargetEntity))
					continue;

				_deathPool.Add(request.TargetEntity);
				ref var killRequest = ref _killPool.Add(request.TargetEntity);
				killRequest.SourceEntity = request.SourceEntity;
				killRequest.TargetEntity = request.TargetEntity;
			}
		}
	}
}