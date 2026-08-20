using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003FF RID: 1023
	public abstract class BattleMoraleModel : MBGameModel<BattleMoraleModel>
	{
		// Token: 0x0600380C RID: 14348
		[return: TupleElementNames(new string[]
		{
			"affectedSideMaxMoraleLoss",
			"affectorSideMaxMoraleGain"
		})]
		public abstract ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentIncapacitated(Agent affectedAgent, AgentState affectedAgentState, Agent affectorAgent, in KillingBlow killingBlow);

		// Token: 0x0600380D RID: 14349
		[return: TupleElementNames(new string[]
		{
			"affectedSideMaxMoraleLoss",
			"affectorSideMaxMoraleGain"
		})]
		public abstract ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentPanicked(Agent agent);

		// Token: 0x0600380E RID: 14350
		public abstract float CalculateMoraleChangeToCharacter(Agent agent, float maxMoraleChange);

		// Token: 0x0600380F RID: 14351
		public abstract float GetEffectiveInitialMorale(Agent agent, float baseMorale);

		// Token: 0x06003810 RID: 14352
		public abstract bool CanPanicDueToMorale(Agent agent);

		// Token: 0x06003811 RID: 14353
		public abstract float CalculateCasualtiesFactor(BattleSideEnum battleSide);

		// Token: 0x06003812 RID: 14354
		public abstract float GetAverageMorale(Formation formation);

		// Token: 0x06003813 RID: 14355
		public abstract float CalculateMoraleChangeOnShipSunk(IShipOrigin shipOrigin);

		// Token: 0x06003814 RID: 14356
		public abstract float CalculateMoraleOnRamming(Agent agent, IShipOrigin rammingShip, IShipOrigin rammedShip);

		// Token: 0x06003815 RID: 14357
		public abstract float CalculateMoraleOnShipsConnected(Agent agent, IShipOrigin ownerShip, IShipOrigin targetShip);

		// Token: 0x04001801 RID: 6145
		public const float BaseMoraleGainOnKill = 3f;

		// Token: 0x04001802 RID: 6146
		public const float BaseMoraleLossOnKill = 4f;

		// Token: 0x04001803 RID: 6147
		public const float BaseMoraleGainOnPanic = 2f;

		// Token: 0x04001804 RID: 6148
		public const float BaseMoraleLossOnPanic = 1.1f;

		// Token: 0x04001805 RID: 6149
		public const float MeleeWeaponMoraleMultiplier = 0.75f;

		// Token: 0x04001806 RID: 6150
		public const float RangedWeaponMoraleMultiplier = 0.5f;

		// Token: 0x04001807 RID: 6151
		public const float SiegeWeaponMoraleMultiplier = 0.25f;

		// Token: 0x04001808 RID: 6152
		public const float BurningSiegeWeaponMoraleBonus = 0.25f;

		// Token: 0x04001809 RID: 6153
		public const float CasualtyFactorRate = 2f;
	}
}
