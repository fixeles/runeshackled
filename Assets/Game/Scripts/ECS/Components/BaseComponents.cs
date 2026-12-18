using System;
using ECS.Mono;
using Enum;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using UnityEngine;

namespace ECS.Components
{
	public struct MonoReference<T> where T : MonoBehaviour
	{
		public T Reference;
	}

	public struct WindowComponent
	{
		public Type WindowType;
		public Action WindowCloseCallback;
	}

	public struct TimerComponent
	{
		public Action Callback;
		public float LoopTime;
		public float TimeLeft;

		public bool Loop => LoopTime > 0;
	}

	public struct DifficultyComponent
	{
		public IViewableProperty<int> Value;
	}

	public struct SpawnerComponent
	{
		public UnitId Id;
	}

	public struct PositionComponent
	{
		public Vector3 Value;
	}

	public struct InteractableComponent
	{
		public float InteractionRadius;
	}

	public struct InteractionTarget
	{
		public int TargetEntity;
	}

	public struct BattleEncounterComponent
	{
		public UnitId EnemyId;
		public Vector3[] SpawnPositions;
	}

	public struct EncounterEnemyComponent
	{
		public int EncounterEntity;
	}

	public struct AimPoint
	{
		public Vector3 Position;
	}

	public struct CooldownComponent
	{
		public float TimeLeft;
	}

	public struct PreparationComponent
	{
		public float TimeLeft;
	}

	public struct ImmobilizedComponent
	{
		public float TimeLeft;
	}

	public struct HealthComponent
	{
		public event Action<float, float> HealthChangedEvent;
		public float MaxHealth;
		private float _currentHealth;

		public float CurrentHealth
		{
			readonly get => _currentHealth;
			set
			{
				_currentHealth = value;
				HealthChangedEvent?.Invoke(_currentHealth, MaxHealth);
			}
		}
	}

	public struct HasTargetComponent
	{
		public int TargetEntity;
		public float SqrDistanceToTarget;
	}

	public struct AggroComponent
	{
		public float AggroRadius;
	}

	public struct SkillsOwner
	{
		public int[] SkillsEntities;
	}

	public struct ChildComponent
	{
		public int OwnerEntity;
	}

	public struct LifetimeComponent
	{
		public Lifetime Lifetime => _definition.Lifetime;
		private LifetimeDefinition _definition;

		public void Terminate() => _definition.Terminate();
		public void CreateNested(Lifetime parentLifetime) => _definition = parentLifetime.CreateNested();
	}

	public struct LookDirection
	{
		public float RotationSpeed;
		public Quaternion TargetRotation;
		public LookTracker Tracker;
	}
}