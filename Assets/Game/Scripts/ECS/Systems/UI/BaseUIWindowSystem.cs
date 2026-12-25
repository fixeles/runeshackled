using Cysharp.Threading.Tasks;
using ECS.Components;
using FPS.UI;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.UI
{
	public abstract class BaseUIWindowSystem<T> : IEcsRunSystem where T : UIWindow
	{
		private readonly EcsWorld _world;
		private readonly IUIService _uiService;
		private readonly EcsFilter _filter;
		private readonly EcsPool<OpenWindowRequest<T>> _openWindowRequestPool;
		private readonly EcsPool<MonoReference<T>> _monoReferencePool;

		protected BaseUIWindowSystem(EcsWorld world, IUIService uiService)
		{
			_world = world;
			_uiService = uiService;
			_filter = world.Filter<WindowComponent>().Inc<OpenWindowRequest<T>>().End();
			_openWindowRequestPool = world.GetPool<OpenWindowRequest<T>>();
			_monoReferencePool = world.GetPool<MonoReference<T>>();
		}

		public virtual void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				_openWindowRequestPool.Del(entity);
				ShowWindow(entity).Forget();
			}
		}

		private async UniTaskVoid ShowWindow(int entity)
		{
			var window = await _uiService.Show<T>(_world.GetEntityLifetime(entity));
			_monoReferencePool.Add(entity).Reference = window;
			OnShow(window, entity);
		}

		protected abstract void OnShow(T window, int entity);
	}
}