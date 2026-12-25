using ECS.FSM;
using Enum;
using FPS.UI;
using UnityEngine;

namespace ECS.Components
{
	public struct OpenWindowRequest<T> where T : IWindow { }

	public struct MoveRequest
	{
		public Vector3 Position;
	}

	public struct UseRequest { }
	public struct InteractRequest { }
	public struct PreparationRequest { }
	public struct InitRequest { }
	public struct DeathRequest { }

	public struct DamageRequest
	{
		public int SourceEntity;
		public int TargetEntity;
		public float DamageValue;
		public DamageType DamageType;
	}

	public struct HitRequest
	{
		public int SourceEntity;
		public int TargetEntity;
		public Vector3 HitPoint;
		public Vector3 HitNormal;
	}

	public struct KillRequest
	{
		public int SourceEntity;
		public int TargetEntity;
	}

	public struct ChangeStateRequest
	{
		public AppState TargetState;
	}
}