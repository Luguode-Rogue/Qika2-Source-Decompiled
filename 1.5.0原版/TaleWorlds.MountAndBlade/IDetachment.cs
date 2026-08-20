using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200014B RID: 331
	public interface IDetachment
	{
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001124 RID: 4388
		MBReadOnlyList<Formation> UserFormations { get; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001125 RID: 4389
		bool IsLoose { get; }

		// Token: 0x06001126 RID: 4390
		bool IsAgentUsingOrInterested(Agent agent);

		// Token: 0x06001127 RID: 4391
		float? GetWeightOfNextSlot(BattleSideEnum side);

		// Token: 0x06001128 RID: 4392
		float GetDetachmentWeight(BattleSideEnum side);

		// Token: 0x06001129 RID: 4393
		float ComputeAndCacheDetachmentWeight(BattleSideEnum side);

		// Token: 0x0600112A RID: 4394
		float GetDetachmentWeightFromCache();

		// Token: 0x0600112B RID: 4395
		void GetSlotIndexWeightTuples(List<ValueTuple<int, float>> slotIndexWeightTuples);

		// Token: 0x0600112C RID: 4396
		bool IsSlotAtIndexAvailableForAgent(int slotIndex, Agent agent);

		// Token: 0x0600112D RID: 4397
		bool IsAgentEligible(Agent agent);

		// Token: 0x0600112E RID: 4398
		void AddAgentAtSlotIndex(Agent agent, int slotIndex);

		// Token: 0x0600112F RID: 4399
		Agent GetMovingAgentAtSlotIndex(int slotIndex);

		// Token: 0x06001130 RID: 4400
		void MarkSlotAtIndex(int slotIndex);

		// Token: 0x06001131 RID: 4401
		bool IsDetachmentRecentlyEvaluated();

		// Token: 0x06001132 RID: 4402
		void UnmarkDetachment();

		// Token: 0x06001133 RID: 4403
		float? GetWeightOfAgentAtNextSlot(List<Agent> candidates, out Agent match);

		// Token: 0x06001134 RID: 4404
		float? GetWeightOfAgentAtNextSlot(List<ValueTuple<Agent, float>> agentTemplateScores, out Agent match);

		// Token: 0x06001135 RID: 4405
		float GetTemplateWeightOfAgent(Agent candidate);

		// Token: 0x06001136 RID: 4406
		List<float> GetTemplateCostsOfAgent(Agent candidate, List<float> oldValue);

		// Token: 0x06001137 RID: 4407
		float GetExactCostOfAgentAtSlot(Agent candidate, int slotIndex);

		// Token: 0x06001138 RID: 4408
		float GetWeightOfOccupiedSlot(Agent detachedAgent);

		// Token: 0x06001139 RID: 4409
		float? GetWeightOfAgentAtOccupiedSlot(Agent detachedAgent, List<Agent> candidates, out Agent match);

		// Token: 0x0600113A RID: 4410
		bool IsStandingPointAvailableForAgent(Agent agent);

		// Token: 0x0600113B RID: 4411
		void AddAgent(Agent agent, int slotIndex = -1, Agent.AIScriptedFrameFlags customFlags = Agent.AIScriptedFrameFlags.None);

		// Token: 0x0600113C RID: 4412
		void RemoveAgent(Agent detachedAgent);

		// Token: 0x0600113D RID: 4413
		int GetNumberOfUsableSlots();

		// Token: 0x0600113E RID: 4414
		void FormationStartUsing(Formation formation);

		// Token: 0x0600113F RID: 4415
		void FormationStopUsing(Formation formation);

		// Token: 0x06001140 RID: 4416
		bool IsUsedByFormation(Formation formation);

		// Token: 0x06001141 RID: 4417
		WorldFrame? GetAgentFrame(Agent detachedAgent);

		// Token: 0x06001142 RID: 4418
		void ResetEvaluation();

		// Token: 0x06001143 RID: 4419
		bool IsEvaluated();

		// Token: 0x06001144 RID: 4420
		void SetAsEvaluated();

		// Token: 0x06001145 RID: 4421
		void OnFormationLeave(Formation formation);
	}
}
