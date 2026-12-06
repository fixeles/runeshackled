using ECS.Components;
using ECS.Extensions;
using FPS.Pool;
using FPS.UI;
using Leopotam.EcsLite;
using UI;
using VContainer;

namespace ECS.Systems.UI
{
	public sealed class EnemyHealthBarInitSystem : IEcsRunSystem
	{
		private const string PoolKey = "enemy_progress_bar";

		private readonly EcsWorld _world;
		private readonly IObjectPool _objectPool;
		private readonly EcsFilter _unitInitFilter;
		private readonly IUIService _uiService;

		[Inject]
		public EnemyHealthBarInitSystem(IUIService uiService, EcsWorld world, IObjectPool objectPool)
		{
			_uiService = uiService;
			_world = world;
			_objectPool = objectPool;
			_unitInitFilter = world.Filter<EnemyTeam>()
				.Inc<HealthComponent>()
				.Inc<InitRequest>()
				.End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _unitInitFilter)
			{
				UISlicedProgressBar bar = null;

				_world.GetPool<HealthComponent>().Get(entity).HealthChangedEvent += HealthChangedHandler;
				_world.OnLifetimeTerminated(entity, () => _objectPool.Return(bar));
				continue;

				void HealthChangedHandler(float currentHealth, float maxHealth)
				{
					var carrierPool = _world.GetPool<MonoReference<UISlicedProgressBar>>();
					if (currentHealth >= maxHealth || currentHealth <= 0)
					{
						if (carrierPool.Has(entity)) carrierPool.Get(entity).Reference.gameObject.SetActive(false);
						return;
					}

					if (!carrierPool.Has(entity))
					{
						bar = _objectPool.Get<UISlicedProgressBar>(PoolKey);
						bar.gameObject.SetActive(false);
						ref var hpBar = ref carrierPool.Add(entity);
						hpBar.Reference = bar;
						_uiService.AddToFrequentUpdateCanvas(bar.transform);
					}
					else
					{
						bar = carrierPool.Get(entity).Reference;
					}

					bar.UpdateHealthBar(currentHealth, maxHealth);
				}
			}
		}
	}
}