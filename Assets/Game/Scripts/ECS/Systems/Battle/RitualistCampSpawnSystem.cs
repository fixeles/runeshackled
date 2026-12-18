using ECS.Components;
using ECS.Extensions;
using ECS.FSM;
using ECS.Mono;
using Leopotam.EcsLite;
using UnityEngine;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.Battle
{
	public class RitualistCampSpawnSystem : IStateEnter, IEcsSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _levelFilter;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public RitualistCampSpawnSystem(EcsWorld world)
		{
			_world = world;
			_levelFilter = world.Filter<MonoReference<LevelView>>().End();
		}

		public void Enter(Lifetime lifetime)
		{
			SpawnEncounters(lifetime);
		}

		private void SpawnEncounters(Lifetime lifetime)
		{
			foreach (var levelEntity in _levelFilter)
			{
				var level = _world.GetPool<MonoReference<LevelView>>().Get(levelEntity).Reference;
				var camps = level.GetComponentsInChildren<RitualistCampMono>(true);

				foreach (var camp in camps)
				{
					var spawnPoints = camp.GetSpawnPoints();
					if (spawnPoints.Length == 0)
						continue;

					var encounterEntity = _world.CreateLifetimedEntity(lifetime);
					_world.GetPool<MonoReference<InteractableView>>().Add(encounterEntity).Reference = camp;
					_world.GetPool<InteractableComponent>().Add(encounterEntity).InteractionRadius = camp.InteractionRadius;
					_world.GetPool<PositionComponent>().Add(encounterEntity).Value = camp.transform.position;
					_world.GetPool<LevelTarget>().Add(encounterEntity);

					ref var encounter = ref _world.GetPool<BattleEncounterComponent>().Add(encounterEntity);
					encounter.EnemyId = camp.EnemyId;
					encounter.SpawnPositions = new Vector3[spawnPoints.Length];

					for (var i = 0; i < spawnPoints.Length; i++)
						encounter.SpawnPositions[i] = spawnPoints[i].position;
				}

				return;
			}
		}
	}
}