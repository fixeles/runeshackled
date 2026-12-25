using Database;
using ECS.Components;
using ECS.FSM;
using JetBrains.Collections.Viewable;
using Leopotam.EcsLite;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.Battle
{
	public class BattleDifficultySystem : IStateEnter, IEcsSystem
	{
		private readonly EcsWorld _world;
		private readonly CMS _cms;
		public AppState TargetState => AppState.Battle;

		[Inject]
		public BattleDifficultySystem(EcsWorld world, CMS cms)
		{
			_world = world;
			_cms = cms;
		}

		public void Enter(Lifetime lifetime)
		{
			var entity = _world.NewEntity(lifetime);
			_world.GetPool<DifficultyComponent>().Add(entity).Value = new ViewableProperty<int>(0);
			ref var timer = ref _world.GetPool<TimerComponent>().Add(entity);
			timer.LoopTime = _cms.GameConfig.DifficultyIncreaseInterval;
			timer.TimeLeft = timer.LoopTime;
			timer.Callback = () =>
			{
				ref var difficulty = ref _world.GetPool<DifficultyComponent>().Get(entity);
				difficulty.Value.Value++;
			};
		}
	}
}