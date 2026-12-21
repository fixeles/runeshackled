using ECS.Components;
using ECS.FSM;
using Leopotam.EcsLite;
using VContainer;

namespace ECS.Systems.Battle.Health
{
	public class PlayerDeathSystem : IEcsRunSystem
	{
		private readonly EcsFilter _filter;
		private readonly EcsWorld _world;

		[Inject]
		public PlayerDeathSystem(EcsWorld world)
		{
			_world = world;
			_filter = _world.Filter<DeathRequest>().Inc<PlayerCharacter>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				_world.GetPool<PlayerCharacter>().Del(entity);
				StateMachineHelper.SetAppState(_world, AppState.PostBattle);
				return;
			}
		}
	}
}