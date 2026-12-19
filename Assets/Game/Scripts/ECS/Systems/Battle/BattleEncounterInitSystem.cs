using ECS.Components;
using ECS.Extensions;
using ECS.FSM;
using ECS.Mono;
using Leopotam.EcsLite;
using VContainer;
using Lifetime = JetBrains.Lifetimes.Lifetime;

namespace ECS.Systems.Battle
{
	public class BattleEncounterInitSystem : IStateEnter, IEcsSystem
	{
		private readonly EcsWorld _world;
		private readonly EcsFilter _levelFilter;

		public AppState TargetState => AppState.Battle;

		[Inject]
		public BattleEncounterInitSystem(EcsWorld world)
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
				var camps = level.GetComponentsInChildren<BattleEncounterMono>(true);

				foreach (var camp in camps)
				{
					if (camp.SpawnPoints.Length == 0)
						continue;

					var encounterEntity = _world.CreateLifetimedEntity(lifetime);
					_world.GetPool<MonoReference<BattleEncounterMono>>().Add(encounterEntity).Reference = camp;
					_world.GetPool<MonoReference<InteractableView>>().Add(encounterEntity).Reference = camp.GetComponent<InteractableView>();
					_world.GetPool<PositionComponent>().Add(encounterEntity).Value = camp.transform.position; //убрать
					_world.GetPool<LevelTarget>().Add(encounterEntity);
				}

				return;
			}
		}
	}
}