using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x0200014C RID: 332
	public class DWAAgent
	{
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x0009989C File Offset: 0x00097A9C
		// (set) Token: 0x060015F8 RID: 5624 RVA: 0x000998A4 File Offset: 0x00097AA4
		public int Id { get; private set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x000998AD File Offset: 0x00097AAD
		public ref readonly DWAAgentState State
		{
			get
			{
				return this.Delegate.State;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x000998BA File Offset: 0x00097ABA
		public MBReadOnlyList<KeyValuePair<float, DWAAgent>> AgentNeighbors
		{
			get
			{
				return this._agentNeighbors;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x000998C2 File Offset: 0x00097AC2
		public MBReadOnlyList<KeyValuePair<float, DWAObstacleVertex>> ObstacleNeighbors
		{
			get
			{
				return this._obstacleNeighbors;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x000998CA File Offset: 0x00097ACA
		// (set) Token: 0x060015FD RID: 5629 RVA: 0x000998D2 File Offset: 0x00097AD2
		public IDWAAgentDelegate Delegate { get; private set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x000998DB File Offset: 0x00097ADB
		// (set) Token: 0x060015FF RID: 5631 RVA: 0x000998E3 File Offset: 0x00097AE3
		public bool IsForecast { get; private set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x000998EC File Offset: 0x00097AEC
		// (set) Token: 0x06001601 RID: 5633 RVA: 0x000998F4 File Offset: 0x00097AF4
		public int LastForecastNumTimeSamples { get; private set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x000998FD File Offset: 0x00097AFD
		[TupleElementNames(new string[]
		{
			"distance",
			"amount"
		})]
		public ValueTuple<float, float> TargetOcclusion
		{
			[return: TupleElementNames(new string[]
			{
				"distance",
				"amount"
			})]
			get
			{
				return this._targetOcclusion;
			}
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00099905 File Offset: 0x00097B05
		public DWAAgent(DWASimulator simulator, int id, IDWAAgentDelegate agentDelegate)
		{
			this.Id = id;
			this._simulator = simulator;
			this.Delegate = agentDelegate;
			this._lastStateUpdateParity = ushort.MaxValue;
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00099943 File Offset: 0x00097B43
		public bool TryUpdateState(ushort parity)
		{
			if (parity != this._lastStateUpdateParity)
			{
				this.IsForecast = false;
				this.Delegate.OnStateUpdate();
				this._lastStateUpdateParity = parity;
				return true;
			}
			return false;
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x0009996A File Offset: 0x00097B6A
		public bool IsStateUpToDate(ushort parity)
		{
			return this._lastStateUpdateParity == parity;
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x00099978 File Offset: 0x00097B78
		public unsafe void ComputeNeighbors(ushort parity)
		{
			this._obstacleNeighbors.Clear();
			float neighborDistance = this.Delegate.NeighborDistance;
			float rangeSq = neighborDistance * neighborDistance;
			if (this.Delegate.AvoidObstacleCollisions)
			{
				DWASimulatorParameters dwasimulatorParameters = *this._simulator.Parameters;
				if (dwasimulatorParameters.MaxObstacleNeighbors > 0)
				{
					this._simulator.ComputeObstacleNeighbors(this, rangeSq);
				}
			}
			this._agentNeighbors.Clear();
			if (this.Delegate.AvoidAgentCollisions)
			{
				DWASimulatorParameters dwasimulatorParameters = *this._simulator.Parameters;
				if (dwasimulatorParameters.MaxAgentNeighbors > 0)
				{
					this._simulator.ComputeAgentNeighbors(this, rangeSq, parity);
				}
			}
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x00099A14 File Offset: 0x00097C14
		public void SetForecastStates(int maxTimeSamples)
		{
			if (this._forecastStates == null || this._forecastStates.Length != maxTimeSamples)
			{
				this._forecastStates = new DWAAgentState[maxTimeSamples];
			}
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x00099A38 File Offset: 0x00097C38
		public unsafe void ForecastTrajectory(float dt, int numTimeSamples)
		{
			this.LastForecastNumTimeSamples = numTimeSamples;
			DWAAgentState dwaagentState = *this.State;
			DWAAgentState dwaagentState2 = default(DWAAgentState);
			for (int i = 0; i < numTimeSamples; i++)
			{
				this.IntegrateState(dwaagentState, dt, ref dwaagentState2);
				this._forecastStates[i] = dwaagentState2;
				dwaagentState = dwaagentState2;
			}
			this.IsForecast = true;
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x00099A90 File Offset: 0x00097C90
		public unsafe void InsertAgentNeighbor(DWAAgent agent, ref float rangeSq, ushort parity)
		{
			if (this != agent)
			{
				agent.TryUpdateState(parity);
				float lengthSquared = (this.State.Position - agent.State.Position).LengthSquared;
				DWASimulatorParameters dwasimulatorParameters = *this._simulator.Parameters;
				int maxAgentNeighbors = dwasimulatorParameters.MaxAgentNeighbors;
				int num = this._agentNeighbors.Count;
				if (num == maxAgentNeighbors && lengthSquared >= rangeSq)
				{
					return;
				}
				if (num < maxAgentNeighbors)
				{
					this._agentNeighbors.Add(new KeyValuePair<float, DWAAgent>(lengthSquared, agent));
					num++;
				}
				int num2 = num - 1;
				while (num2 != 0 && lengthSquared < this._agentNeighbors[num2 - 1].Key)
				{
					this._agentNeighbors[num2] = this._agentNeighbors[num2 - 1];
					num2--;
				}
				this._agentNeighbors[num2] = new KeyValuePair<float, DWAAgent>(lengthSquared, agent);
				if (this._agentNeighbors.Count == maxAgentNeighbors)
				{
					rangeSq = this._agentNeighbors[this._agentNeighbors.Count - 1].Key;
				}
			}
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x00099BA0 File Offset: 0x00097DA0
		public unsafe void InsertObstacleNeighbor(DWAObstacleVertex obstacle, ref float rangeSq)
		{
			DWAObstacleVertex next = obstacle.Next;
			DWASimulatorParameters dwasimulatorParameters = *this._simulator.Parameters;
			int maxObstacleNeighbors = dwasimulatorParameters.MaxObstacleNeighbors;
			Vec2 point = obstacle.Point;
			Vec2 point2 = next.Point;
			float distanceSquareOfPointToLineSegment = MBMath.GetDistanceSquareOfPointToLineSegment(point, point2, this.State.Position);
			int num = this._obstacleNeighbors.Count;
			if (num == maxObstacleNeighbors && distanceSquareOfPointToLineSegment >= rangeSq)
			{
				return;
			}
			if (num < maxObstacleNeighbors)
			{
				this._obstacleNeighbors.Add(default(KeyValuePair<float, DWAObstacleVertex>));
				num++;
			}
			int num2 = num - 1;
			while (num2 != 0 && distanceSquareOfPointToLineSegment < this._obstacleNeighbors[num2 - 1].Key)
			{
				this._obstacleNeighbors[num2] = this._obstacleNeighbors[num2 - 1];
				num2--;
			}
			this._obstacleNeighbors[num2] = new KeyValuePair<float, DWAObstacleVertex>(distanceSquareOfPointToLineSegment, obstacle);
			if (this._obstacleNeighbors.Count == maxObstacleNeighbors)
			{
				rangeSq = this._obstacleNeighbors[this._obstacleNeighbors.Count - 1].Key;
			}
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00099CB4 File Offset: 0x00097EB4
		public void InitializeThreads(in DWASimulatorParameters parameters, DWAThread[] processThreads)
		{
			DWASimulatorParameters dwasimulatorParameters = parameters;
			int numLinearAccelerationSamples = dwasimulatorParameters.NumLinearAccelerationSamples;
			dwasimulatorParameters = parameters;
			int numAngularAccelerationSamples = dwasimulatorParameters.NumAngularAccelerationSamples;
			dwasimulatorParameters = parameters;
			bool ignoreZeroAction = dwasimulatorParameters.IgnoreZeroAction;
			float maxLinearAcceleration = this.Delegate.MaxLinearAcceleration;
			float maxAngularAcceleration = this.Delegate.MaxAngularAcceleration;
			int num = numLinearAccelerationSamples / 2;
			int num2 = numAngularAccelerationSamples / 2;
			float num3 = (numLinearAccelerationSamples > 1) ? (2f * maxLinearAcceleration / (float)(numLinearAccelerationSamples - 1)) : 0f;
			float num4 = (numAngularAccelerationSamples > 1) ? (2f * maxAngularAcceleration / (float)(numAngularAccelerationSamples - 1)) : 0f;
			int num5 = 0;
			for (int i = 0; i < numLinearAccelerationSamples; i++)
			{
				float num6 = -maxLinearAcceleration + (float)i * num3;
				if (i == num)
				{
					num6 = 0f;
				}
				for (int j = 0; j < numAngularAccelerationSamples; j++)
				{
					float num7 = -maxAngularAcceleration + (float)j * num4;
					if (j == num2)
					{
						num7 = 0f;
					}
					if (!ignoreZeroAction || j != num2 || i != num)
					{
						DWAThread dwathread = processThreads[num5++];
						float dV = num6;
						float dOmega = num7;
						dwasimulatorParameters = parameters;
						float deltaTime = dwasimulatorParameters.DeltaTime;
						dwasimulatorParameters = parameters;
						dwathread.Initialize(this, dV, dOmega, deltaTime, dwasimulatorParameters.NumTimeSamples);
					}
				}
			}
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00099DE4 File Offset: 0x00097FE4
		public unsafe void ComputeTargetOcclusion()
		{
			Vec2 vb;
			float goalDirection = this.Delegate.GetGoalDirection(out vb);
			DWAAgentState dwaagentState = *this.Delegate.State;
			float minExtent = dwaagentState.MinExtent;
			dwaagentState = *this.Delegate.State;
			float maxExtent = dwaagentState.MaxExtent;
			float num = 2.5f * minExtent;
			float num2 = MathF.Min(goalDirection, 8f * maxExtent);
			float num3 = 0f;
			float num4 = float.PositiveInfinity;
			foreach (KeyValuePair<float, DWAAgent> keyValuePair in this._agentNeighbors)
			{
				dwaagentState = *keyValuePair.Value.State;
				Vec2 va = dwaagentState.ShapeCenter - this.State.Position;
				float num5 = Vec2.DotProduct(va, vb);
				if (num5 > 0f && num5 < num2)
				{
					float num6 = MathF.Abs(Vec2.DotProduct(va, vb.LeftVec()));
					float num7 = 2f * maxExtent;
					float num8 = DWAHelpers.GateNear(num6, num, 0f) * DWAHelpers.GateNear(num5, MathF.Max(num2 - num7, 1E-05f), num7);
					if (num8 > num3)
					{
						num3 = num8;
					}
					if (num6 < num && num5 < num4)
					{
						num4 = num5;
					}
				}
			}
			int num9 = 100;
			foreach (KeyValuePair<float, DWAObstacleVertex> keyValuePair2 in this._obstacleNeighbors)
			{
				DWAObstacleVertex value = keyValuePair2.Value;
				int num10 = 0;
				DWAObstacleVertex dwaobstacleVertex = value;
				do
				{
					Vec2 va2 = dwaobstacleVertex.Point - this.State.Position;
					float num11 = Vec2.DotProduct(va2, vb);
					if (num11 > 0f && num11 < num2)
					{
						float num12 = MathF.Abs(Vec2.DotProduct(va2, vb.LeftVec()));
						float num13 = DWAHelpers.GateNear(num12, num, 0f) * DWAHelpers.GateNear(num11, num2, 0f);
						if (num13 > num3)
						{
							num3 = num13;
						}
						if (num12 < num && num11 < num4)
						{
							num4 = num11;
						}
					}
					dwaobstacleVertex = dwaobstacleVertex.Next;
				}
				while (dwaobstacleVertex != value && num10 < num9);
			}
			if (float.IsPositiveInfinity(num4))
			{
				num4 = num2;
			}
			this._targetOcclusion = new ValueTuple<float, float>(num4, num3);
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x0009A040 File Offset: 0x00098240
		public void EvaluateState(in DWAAgentState state, int sampleIndex, out bool hasCollision, out DWAAgent collidedAgent, out DWAObstacleVertex collidedObstacle, out float goalCost, out float proxCost, out float maxPenetration, Vec2[] obstaclePolyBuffer)
		{
			goalCost = this.Delegate.ComputeGoalCost(sampleIndex, state, this._targetOcclusion);
			hasCollision = false;
			collidedAgent = null;
			collidedObstacle = null;
			Vec2 shapeHalfSize = state.ShapeHalfSize;
			MathF.Max(shapeHalfSize.x, shapeHalfSize.y);
			float safetyFactor = this.Delegate.GetSafetyFactor();
			float num = 0f;
			float num2 = 0f;
			maxPenetration = 0f;
			foreach (KeyValuePair<float, DWAAgent> keyValuePair in this._agentNeighbors)
			{
				DWAAgent value = keyValuePair.Value;
				ref DWAAgentState ptr = ref value._forecastStates[sampleIndex];
				DWAAgentState dwaagentState = state;
				Vec2 shapeCenter = dwaagentState.ShapeCenter;
				dwaagentState = ptr;
				Vec2 shapeCenter2 = dwaagentState.ShapeCenter;
				float num3 = DWAHelpers.AgentToAgentSignedClearance(shapeCenter, state.Direction, state.ShapeHalfSize, shapeCenter2, ptr.Direction, ptr.ShapeHalfSize);
				bool flag = num3 < 0f;
				float b = -MathF.Min(0f, num3);
				maxPenetration = MathF.Max(maxPenetration, b);
				float num4 = DWAAgent.ProximityCost(num3, safetyFactor);
				num += num4;
				if (flag && collidedAgent == null)
				{
					hasCollision = true;
					collidedAgent = value;
				}
			}
			foreach (KeyValuePair<float, DWAObstacleVertex> keyValuePair2 in this._obstacleNeighbors)
			{
				DWAObstacleVertex value2 = keyValuePair2.Value;
				int count;
				DWAHelpers.ReadStaticObstacle(value2, obstaclePolyBuffer, out count);
				DWAAgentState dwaagentState = state;
				Vec2 shapeCenter = dwaagentState.ShapeCenter;
				bool flag2;
				float b2 = DWAHelpers.AgentToConvexPolySignedClearance(shapeCenter, state.Direction, state.ShapeHalfSize, obstaclePolyBuffer, count, out flag2);
				float b3 = -MathF.Min(0f, b2);
				maxPenetration = MathF.Max(maxPenetration, b3);
				float signedClearDist = MathF.Max(0f, b2);
				float num5;
				if (flag2)
				{
					hasCollision = true;
					if (collidedObstacle == null)
					{
						collidedObstacle = value2;
					}
					num5 = DWAAgent.ProximityCost(0f, safetyFactor);
				}
				else
				{
					num5 = DWAAgent.ProximityCost(signedClearDist, safetyFactor);
				}
				num2 += num5;
			}
			proxCost = num + num2;
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0009A274 File Offset: 0x00098474
		[return: TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		public ValueTuple<float, float> SelectAction(DWAThread[] threads, out int selectedActionThreadIndex, out DWAThread selectedActionThread)
		{
			float num = 0.02f;
			float num2 = 1f;
			Vec2 shapeHalfSize = this.State.ShapeHalfSize;
			float y = shapeHalfSize.Y;
			selectedActionThread = null;
			selectedActionThreadIndex = -1;
			int num3 = 0;
			float num4 = float.PositiveInfinity;
			for (int i = 0; i < threads.Length; i++)
			{
				float cost = threads[i].Cost;
				if (cost < num4)
				{
					num4 = cost;
					num3 = i;
				}
			}
			DWAThread dwathread = threads[num3];
			ValueTuple<float, float> selectedAction = this.Delegate.GetSelectedAction();
			float item = selectedAction.Item1;
			float item2 = selectedAction.Item2;
			int num5 = 0;
			float num6 = float.PositiveInfinity;
			for (int j = 0; j < threads.Length; j++)
			{
				DWAThread dwathread2 = threads[j];
				float num7 = num2 * MathF.Abs(dwathread2.DV - item) + y * MathF.Abs(dwathread2.DOmega - item2);
				if (num7 < num6)
				{
					num6 = num7;
					num5 = j;
				}
			}
			DWAThread dwathread3 = threads[num5];
			if (num5 == num3)
			{
				selectedActionThreadIndex = num3;
				selectedActionThread = dwathread;
				return new ValueTuple<float, float>(dwathread.DV, dwathread.DOmega);
			}
			float cost2 = dwathread3.Cost;
			float num8 = cost2 - num4;
			float num9 = MathF.Max(1f, cost2);
			if (num8 / num9 >= num)
			{
				selectedActionThreadIndex = num3;
				selectedActionThread = dwathread;
				return new ValueTuple<float, float>(dwathread.DV, dwathread.DOmega);
			}
			selectedActionThreadIndex = num5;
			selectedActionThread = dwathread3;
			return new ValueTuple<float, float>(dwathread3.DV, dwathread3.DOmega);
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x0009A3D0 File Offset: 0x000985D0
		internal void IntegrateState(in DWAAgentState curState, float dt, ref DWAAgentState newState)
		{
			float num = dt * dt;
			Vec2 position = curState.Position;
			Vec2 direction = curState.Direction;
			Vec2 linearVelocity = curState.LinearVelocity;
			float angularVelocity = curState.AngularVelocity;
			float linearAcceleration = curState.LinearAcceleration;
			float angularAcceleration = curState.AngularAcceleration;
			Vec2 v;
			float num2;
			this.Delegate.ComputeExternalAccelerationsOnState(dt, curState, out v, out num2);
			float num3 = angularVelocity * dt + 0.5f * angularAcceleration * num;
			Vec2 v2 = direction;
			v2.RotateCCW(num3 * 0.5f);
			Vec2 vec = linearVelocity + (linearAcceleration * v2 + v) * dt;
			float angularVelocity2 = angularVelocity + (angularAcceleration + num2) * dt;
			Vec2 position2 = position + 0.5f * (linearVelocity + vec) * dt;
			Vec2 direction2 = direction;
			direction2.RotateCCW(num3);
			newState.Position = position2;
			newState.Direction = direction2;
			newState.LinearVelocity = vec;
			newState.AngularVelocity = angularVelocity2;
			newState.LinearAcceleration = curState.LinearAcceleration;
			newState.AngularAcceleration = curState.AngularAcceleration;
			newState.PositionZ = curState.PositionZ;
			newState.ShapeHalfSize = curState.ShapeHalfSize;
			newState.ShapeOffset = curState.ShapeOffset;
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x0009A4EC File Offset: 0x000986EC
		public static float ProximityCost(float signedClearDist, float safetyFactor = 1f)
		{
			float num = 1f;
			if (signedClearDist <= 0f)
			{
				return 1f;
			}
			float num2 = 1f / (1f + signedClearDist / safetyFactor);
			return num * num2;
		}

		// Token: 0x04000B72 RID: 2930
		private ushort _lastStateUpdateParity;

		// Token: 0x04000B73 RID: 2931
		private MBList<KeyValuePair<float, DWAAgent>> _agentNeighbors = new MBList<KeyValuePair<float, DWAAgent>>();

		// Token: 0x04000B74 RID: 2932
		private MBList<KeyValuePair<float, DWAObstacleVertex>> _obstacleNeighbors = new MBList<KeyValuePair<float, DWAObstacleVertex>>();

		// Token: 0x04000B75 RID: 2933
		private readonly DWASimulator _simulator;

		// Token: 0x04000B76 RID: 2934
		private DWAAgentState[] _forecastStates;

		// Token: 0x04000B77 RID: 2935
		[TupleElementNames(new string[]
		{
			"distance",
			"amount"
		})]
		private ValueTuple<float, float> _targetOcclusion;
	}
}
