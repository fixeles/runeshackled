using ECS.Components;
using ECS.Extensions;
using ECS.FSM;
using JetBrains.Collections.Viewable;
using Leopotam.EcsLite;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.Battle
{
	public class BattleDifficultySystem : IStateEnter, IEcsSystem
	{
		private const float DifficultyIncreaseInterval = 60f;
		private readonly EcsWorld _world;
		public AppState TargetState => AppState.Battle;

		[Inject]
		public BattleDifficultySystem(EcsWorld world)
		{
			_world = world;
		}

		public void Enter(Lifetime lifetime)
		{
			var entity = _world.CreateLifetimedEntity(lifetime);
			_world.GetPool<DifficultyComponent>().Add(entity).Value = new ViewableProperty<int>(0);
			ref var timer = ref _world.GetPool<TimerComponent>().Add(entity);
			timer.LoopTime = DifficultyIncreaseInterval;
			timer.TimeLeft = DifficultyIncreaseInterval;
			timer.Callback = () =>
			{
				ref var difficulty = ref _world.GetPool<DifficultyComponent>().Get(entity);
				difficulty.Value.Value++;
			};
		}
	}
}
