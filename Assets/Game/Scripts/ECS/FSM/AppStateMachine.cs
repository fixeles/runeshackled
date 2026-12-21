using System.Collections.Generic;
using ECS.Components;
using JetBrains.Lifetimes;
using Leopotam.EcsLite;

namespace ECS.FSM
{
	public class AppStateMachine : IEcsRunSystem, IEcsInitSystem
	{
		private AppState _currentState;
		private int _stateEntity;
		private readonly EcsWorld _world;
		private readonly Dictionary<AppState, StateHandlers> _states = new();
		private readonly SequentialLifetimes _sequentialLifetimes;

		public AppStateMachine(EcsWorld world, Lifetime appLifetime)
		{
			_world = world;
			_sequentialLifetimes = new SequentialLifetimes(appLifetime);
		}

		public void Init(IEcsSystems systems)
		{
			Dictionary<AppState, HandlersBuilder> builders = new();
			foreach (var system in systems.GetAllSystems())
			{
				if (system is not IStateHandler state)
					continue;

				builders.TryAdd(state.TargetState, new());
				builders[state.TargetState].Add(state);
			}

			foreach (var kvp in builders)
			{
				_states.TryAdd(kvp.Key, new(kvp.Value));
			}

			_currentState = AppState.Init;
			EnterState();
		}

		public void Run(IEcsSystems systems)
		{
			var requests = _world.Filter<ChangeStateRequest>().End();
			foreach (var entity in requests)
			{
				var request = _world.GetPool<ChangeStateRequest>().Get(entity);
				ChangeState(request.TargetState);
				return;
			}

			_states[_currentState].Update();
		}

		private void ChangeState(AppState targetState)
		{
			_states[_currentState].Exit();
			_world.DelEntity(_stateEntity);

			_currentState = targetState;
			EnterState();
		}

		private void EnterState()
		{
			var stateLifetime = _sequentialLifetimes.Next();
			_stateEntity = _world.NewEntity(stateLifetime);
			_world.GetPool<AppState>().Add(_stateEntity) = _currentState;
			_states[_currentState].Enter(stateLifetime);
		}

		private class HandlersBuilder
		{
			private readonly List<IStateEnter> _enterHandlers = new();
			private readonly List<IStateUpdate> _updateHandlers = new();
			private readonly List<IStateExit> _exitHandlers = new();

			public void Build(
				out IStateEnter[] enterHandlers,
				out IStateUpdate[] updateHandlers,
				out IStateExit[] exitHandlers)
			{
				enterHandlers = _enterHandlers.ToArray();
				updateHandlers = _updateHandlers.ToArray();
				exitHandlers = _exitHandlers.ToArray();
			}

			public void Add(IStateHandler state)
			{
				if (state is IStateEnter enterHandle)
					_enterHandlers.Add(enterHandle);

				if (state is IStateUpdate updateHandle)
					_updateHandlers.Add(updateHandle);

				if (state is IStateExit exitHandle)
					_exitHandlers.Add(exitHandle);
			}
		}

		private class StateHandlers
		{
			private readonly IStateEnter[] _enterHandlers;
			private readonly IStateUpdate[] _updateHandlers;
			private readonly IStateExit[] _exitHandlers;

			public StateHandlers(HandlersBuilder builder)
			{
				builder.Build(out _enterHandlers, out _updateHandlers, out _exitHandlers);
			}

			public void Update()
			{
				foreach (var handle in _updateHandlers)
					handle.Update();
			}

			public void Enter(Lifetime lifetime)
			{
				foreach (var handle in _enterHandlers)
					handle.Enter(lifetime);
			}

			public void Exit()
			{
				for (var i = _exitHandlers.Length - 1; i >= 0; i--)
					_exitHandlers[i].Exit();
			}
		}
	}
}