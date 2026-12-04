using ECS.Components;
using ECS.FSM;
using ECS.Mono;
using Enum;
using Leopotam.EcsLite;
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
			SpawnCamps(lifetime);
		}

		private void SpawnCamps(Lifetime lifetime)
		{
			foreach (var levelEntity in _levelFilter)
			{
				var level = _world.GetPool<MonoReference<LevelView>>().Get(levelEntity).Reference;
				var camps = level.GetComponentsInChildren<RitualistCampMono>(true);

				foreach (var camp in camps)
				foreach (var spawnPoint in camp.GetSpawnPoints())
				{
					var enemyEntity = SpawnHelper.SpawnEnemy(lifetime, _world, UnitId.ritualist, spawnPoint.position);
					_world.GetPool<LevelTarget>().Add(enemyEntity);
				}

				return;
			}
		}
	}
}