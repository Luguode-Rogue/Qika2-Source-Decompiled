using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000156 RID: 342
	public interface IDWAAgentDelegate
	{
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001698 RID: 5784
		ref readonly DWAAgentState State { get; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001699 RID: 5785
		float NeighborDistance { get; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600169A RID: 5786
		float MaxLinearSpeed { get; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x0600169B RID: 5787
		float MaxLinearAcceleration { get; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600169C RID: 5788
		float MaxAngularSpeed { get; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x0600169D RID: 5789
		float MaxAngularAcceleration { get; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600169E RID: 5790
		bool AvoidAgentCollisions { get; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600169F RID: 5791
		bool AvoidObstacleCollisions { get; }

		// Token: 0x060016A0 RID: 5792
		void Initialize(int id);

		// Token: 0x060016A1 RID: 5793
		void SetParameters(in DWASimulatorParameters parameters);

		// Token: 0x060016A2 RID: 5794
		float GetSafetyFactor();

		// Token: 0x060016A3 RID: 5795
		bool CanPlanTrajectory();

		// Token: 0x060016A4 RID: 5796
		bool HasArrivedAtTarget();

		// Token: 0x060016A5 RID: 5797
		bool IsAgentEligibleNeighbor(int targetAgentId, IDWAAgentDelegate targetAgentDelegate);

		// Token: 0x060016A6 RID: 5798
		bool IsObstacleSegmentEligibleNeighbor(IDWAObstacleVertex obstacle1, IDWAObstacleVertex obstacle2);

		// Token: 0x060016A7 RID: 5799
		void OnStateUpdate();

		// Token: 0x060016A8 RID: 5800
		void UpdateSelectedAction(float dV, float dOmega);

		// Token: 0x060016A9 RID: 5801
		float GetGoalDirection(out Vec2 goalDir);

		// Token: 0x060016AA RID: 5802
		[return: TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		ValueTuple<float, float> GetSelectedAction();

		// Token: 0x060016AB RID: 5803
		void ComputeExternalAccelerationsOnState(float dt, in DWAAgentState state, out Vec2 extLinearAcc, out float extAngularAcc);

		// Token: 0x060016AC RID: 5804
		float ComputeGoalCost(int sampleIndex, in DWAAgentState atState, [TupleElementNames(new string[]
		{
			"distance",
			"amount"
		})] ValueTuple<float, float> targetOcclusion);
	}
}
