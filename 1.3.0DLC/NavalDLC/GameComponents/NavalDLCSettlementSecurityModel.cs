using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000135 RID: 309
	public class NavalDLCSettlementSecurityModel : SettlementSecurityModel
	{
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x00095D9B File Offset: 0x00093F9B
		public override int MaximumSecurityInSettlement
		{
			get
			{
				return base.BaseModel.MaximumSecurityInSettlement;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x00095DA8 File Offset: 0x00093FA8
		public override int SecurityDriftMedium
		{
			get
			{
				return base.BaseModel.SecurityDriftMedium;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x00095DB5 File Offset: 0x00093FB5
		public override float MapEventSecurityEffectRadius
		{
			get
			{
				return base.BaseModel.MapEventSecurityEffectRadius;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x00095DC2 File Offset: 0x00093FC2
		public override float HideoutClearedSecurityEffectRadius
		{
			get
			{
				return base.BaseModel.HideoutClearedSecurityEffectRadius;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x00095DCF File Offset: 0x00093FCF
		public override int HideoutClearedSecurityGain
		{
			get
			{
				return base.BaseModel.HideoutClearedSecurityGain;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x00095DDC File Offset: 0x00093FDC
		public override int ThresholdForTaxCorruption
		{
			get
			{
				return base.BaseModel.ThresholdForTaxCorruption;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x00095DE9 File Offset: 0x00093FE9
		public override int ThresholdForHigherTaxCorruption
		{
			get
			{
				return base.BaseModel.ThresholdForHigherTaxCorruption;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x00095DF6 File Offset: 0x00093FF6
		public override int ThresholdForTaxBoost
		{
			get
			{
				return base.BaseModel.ThresholdForTaxBoost;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x00095E03 File Offset: 0x00094003
		public override int SettlementTaxBoostPercentage
		{
			get
			{
				return base.BaseModel.SettlementTaxBoostPercentage;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x00095E10 File Offset: 0x00094010
		public override int SettlementTaxPenaltyPercentage
		{
			get
			{
				return base.BaseModel.SettlementTaxPenaltyPercentage;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600154D RID: 5453 RVA: 0x00095E1D File Offset: 0x0009401D
		public override int ThresholdForNotableRelationBonus
		{
			get
			{
				return base.BaseModel.ThresholdForNotableRelationBonus;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x00095E2A File Offset: 0x0009402A
		public override int ThresholdForNotableRelationPenalty
		{
			get
			{
				return base.BaseModel.ThresholdForNotableRelationPenalty;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x00095E37 File Offset: 0x00094037
		public override int DailyNotableRelationBonus
		{
			get
			{
				return base.BaseModel.DailyNotableRelationBonus;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x00095E44 File Offset: 0x00094044
		public override int DailyNotableRelationPenalty
		{
			get
			{
				return base.BaseModel.DailyNotableRelationPenalty;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x00095E51 File Offset: 0x00094051
		public override int DailyNotablePowerBonus
		{
			get
			{
				return base.BaseModel.DailyNotablePowerBonus;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x00095E5E File Offset: 0x0009405E
		public override int DailyNotablePowerPenalty
		{
			get
			{
				return base.BaseModel.DailyNotablePowerPenalty;
			}
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00095E6C File Offset: 0x0009406C
		public override ExplainedNumber CalculateSecurityChange(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateSecurityChange(town, includeDescriptions);
			Clan ownerClan = town.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null && kingdom.HasPolicy(NavalPolicies.RaidersSpoils))
			{
				result.Add((float)(-(float)town.Settlement.Parties.CountQ((MobileParty x) => x.IsLordParty)), NavalPolicies.RaidersSpoils.Name, null);
			}
			return result;
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x00095EEE File Offset: 0x000940EE
		public override float GetNearbyBanditPartyDefeatedSecurityEffect(Town town, float sumOfAttackedPartyStrengths)
		{
			return base.BaseModel.GetNearbyBanditPartyDefeatedSecurityEffect(town, sumOfAttackedPartyStrengths);
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x00095EFD File Offset: 0x000940FD
		public override float GetLootedNearbyPartySecurityEffect(Town town, float sumOfAttackedPartyStrengths)
		{
			return base.BaseModel.GetLootedNearbyPartySecurityEffect(town, sumOfAttackedPartyStrengths);
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x00095F0C File Offset: 0x0009410C
		public override void CalculateGoldGainDueToHighSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			base.BaseModel.CalculateGoldGainDueToHighSecurity(town, ref explainedNumber);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00095F1B File Offset: 0x0009411B
		public override void CalculateGoldCutDueToLowSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			base.BaseModel.CalculateGoldCutDueToLowSecurity(town, ref explainedNumber);
		}
	}
}
