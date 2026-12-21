using Leopotam.EcsLite;
using UI;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.FSM
{
	public class BattleState : IEcsSystem, IStateEnter
	{
		private readonly EcsWorld _world;

		[Inject]
		public BattleState(EcsWorld world)
		{
			_world = world;
		}

		public AppState TargetState => AppState.Battle;

		public void Enter(Lifetime lifetime)
		{
			UIHelper.ShowWindow<UIBattleWindow>(lifetime, _world);
		}
	}
}