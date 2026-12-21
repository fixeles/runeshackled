using System;
using Common;
using ECS.FSM;
using FPS;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;

namespace Commands
{
	public class StartGameLoopCommand : SyncCommand
	{
		private readonly EcsWorld _world;
		private readonly GameProgress _gameProgress;

		[Inject]
		public StartGameLoopCommand(EcsWorld world, GameProgress gameProgress)
		{
			_world = world;
			_gameProgress = gameProgress;
		}

		public override void Do()
		{
			try
			{
				StateMachineHelper.SetAppState(_world, _gameProgress.IsTutorialComplete ? AppState.Hub : AppState.Tutorial);
				Status = CommandStatus.Success;
			}
			catch (Exception e)
			{
				Status = CommandStatus.Error;
				Debug.LogException(e);
			}
		}
	}
}