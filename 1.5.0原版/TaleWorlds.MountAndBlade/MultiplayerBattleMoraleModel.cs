using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000207 RID: 519
	public class MultiplayerBattleMoraleModel : BattleMoraleModel
	{
		// Token: 0x06001E52 RID: 7762 RVA: 0x00068681 File Offset: 0x00066881
		[return: TupleElementNames(new string[]
		{
			"affectedSideMaxMoraleLoss",
			"affectorSideMaxMoraleGain"
		})]
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentIncapacitated(Agent affectedAgent, AgentState affectedAgentState, Agent affectorAgent, in KillingBlow killingBlow)
		{
			return new ValueTuple<float, float>(0f, 0f);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00068692 File Offset: 0x00066892
		[return: TupleElementNames(new string[]
		{
			"affectedSideMaxMoraleLoss",
			"affectorSideMaxMoraleGain"
		})]
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentPanicked(Agent agent)
		{
			return new ValueTuple<float, float>(0f, 0f);
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x000686A3 File Offset: 0x000668A3
		public override float CalculateMoraleChangeToCharacter(Agent agent, float maxMoraleChange)
		{
			return 0f;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x000686AA File Offset: 0x000668AA
		public override float GetEffectiveInitialMorale(Agent agent, float baseMorale)
		{
			return baseMorale;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000686AD File Offset: 0x000668AD
		public override bool CanPanicDueToMorale(Agent agent)
		{
			return true;
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000686B0 File Offset: 0x000668B0
		public override float CalculateCasualtiesFactor(BattleSideEnum battleSide)
		{
			return 1f;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000686B7 File Offset: 0x000668B7
		public override float GetAverageMorale(Formation formation)
		{
			return 0f;
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000686BE File Offset: 0x000668BE
		public override float CalculateMoraleChangeOnShipSunk(IShipOrigin shipOrigin)
		{
			return 0f;
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000686C5 File Offset: 0x000668C5
		public override float CalculateMoraleOnRamming(Agent agent, IShipOrigin rammingShip, IShipOrigin rammedShip)
		{
			return agent.GetMorale();
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x000686CD File Offset: 0x000668CD
		public override float CalculateMoraleOnShipsConnected(Agent agent, IShipOrigin ownerShip, IShipOrigin targetShip)
		{
			return agent.GetMorale();
		}
	}
}
