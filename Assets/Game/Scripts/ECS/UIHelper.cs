using ECS.Components;
using FPS.UI;
using JetBrains.Lifetimes;
using Leopotam.EcsLite;

namespace ECS
{
	public static class UIHelper
	{
		public static void ShowWindow<T>(Lifetime lifetime, EcsWorld world) where T : UIWindow
		{
			var entity = world.NewEntity(lifetime);
			world.GetPool<WindowComponent>().Add(entity);
			world.GetPool<OpenWindowRequest<T>>().Add(entity);
		}
	}
}