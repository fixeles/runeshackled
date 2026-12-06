using ECS.Components;
using ECS.FSM;
using ECS.Mono;
using FPS.UI;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.UI
{
	public sealed class EnemyHealthBarProjectionSystem : IEcsSystem, IStateEnter, IStateUpdate
	{
		private readonly IUIService _uiService;
		private readonly EcsWorld _world;
		private readonly EcsFilter _barCarrierFilter;

		private Camera _mainCamera;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public EnemyHealthBarProjectionSystem(EcsWorld world, IUIService uiService)
		{
			_uiService = uiService;
			_world = world;
			_barCarrierFilter = world.Filter<EnemyTeam>()
				.Inc<MonoReference<UISlicedProgressBar>>()
				.Inc<MonoReference<NavigationFollower>>()
				.End();
		}

		public void Enter(Lifetime lifetime)
		{
			_mainCamera = Camera.main;
		}

		public void Update()
		{
			var followerPool = _world.GetPool<MonoReference<NavigationFollower>>();
			var hpBarPool = _world.GetPool<MonoReference<UISlicedProgressBar>>();

			foreach (var entity in _barCarrierFilter)
			{
				var bar = hpBarPool.Get(entity).Reference;
				var follower = followerPool.Get(entity).Reference;
				var projectionResult = _uiService.ProjectWorldPosition(_mainCamera, follower.HealthBarAcnchor.position);


				if (projectionResult.IsBehindCamera || !projectionResult.HasLocalPoint)
				{
					bar.gameObject.SetActive(false);
					continue;
				}

				var barRect = (RectTransform)bar.transform;
				barRect.anchoredPosition = projectionResult.LocalPoint;
				bar.gameObject.SetActive(true);
			}
		}
	}
}