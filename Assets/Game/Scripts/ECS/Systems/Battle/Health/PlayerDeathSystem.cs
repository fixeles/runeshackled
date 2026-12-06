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
		private readonly IAppStateMachine _stateMachine;

		[Inject]
		public PlayerDeathSystem(EcsWorld world, IAppStateMachine stateMachine)
		{
			_world = world;
			_stateMachine = stateMachine;
			_filter = _world.Filter<DeathRequest>().Inc<PlayerCharacter>().End();
		}

		public void Run(IEcsSystems systems)
		{
			foreach (var entity in _filter)
			{
				_world.GetPool<PlayerCharacter>().Del(entity);
				_stateMachine.SetState(AppState.PostBattle);
				return;
			}
		}
	}
}

