using Cysharp.Threading.Tasks;
using ECS.Components;
using FPS.UI;
using Leopotam.EcsLite;

namespace ECS.Systems.UI
{
	public abstract class BaseUIWindowSystem<T> : IEcsRunSystem, IEcsInitSystem where T : UIWindow
	{
		private readonly IUIService _uiService;
		private EcsFilter _filter;

		protected BaseUIWindowSystem(IUIService uiService)
		{
			_uiService = uiService;
		}

		public void Init(IEcsSystems systems)
		{
			_filter = systems.GetWorld().Filter<WindowComponent>().Inc<OpenWindowRequest<T>>().End();
		}

		public virtual void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				systems.GetWorld().GetPool<OpenWindowRequest<T>>().Del(entity);
				ShowWindow(systems, entity).Forget();
			}
		}

		private async UniTaskVoid ShowWindow(IEcsSystems systems, int entity)
		{
			var window = await _uiService.Show<T>(systems.GetWorld().GetEntityLifetime(entity));

			systems.GetWorld().GetPool<MonoReference<T>>().Add(entity).Reference = window;
			OnShow(window, entity);
		}

		protected abstract void OnShow(T window, int entity);
	}
}