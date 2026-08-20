using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010B RID: 267
	public class NavalDLCArmyManagementCalculationModel : ArmyManagementCalculationModel
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x0008EBB9 File Offset: 0x0008CDB9
		public override float AIMobilePartySizeRatioToCallToArmy
		{
			get
			{
				return base.BaseModel.AIMobilePartySizeRatioToCallToArmy;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x0008EBC6 File Offset: 0x0008CDC6
		public override float PlayerMobilePartySizeRatioToCallToArmy
		{
			get
			{
				return base.BaseModel.PlayerMobilePartySizeRatioToCallToArmy;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x0008EBD3 File Offset: 0x0008CDD3
		public override float MinimumNeededFoodInDaysToCallToArmy
		{
			get
			{
				return base.BaseModel.MinimumNeededFoodInDaysToCallToArmy;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x0008EBE0 File Offset: 0x0008CDE0
		public override float MaximumDistanceToCallToArmy
		{
			get
			{
				return base.BaseModel.MaximumDistanceToCallToArmy;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x0008EBED File Offset: 0x0008CDED
		public override int InfluenceValuePerGold
		{
			get
			{
				return base.BaseModel.InfluenceValuePerGold;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x0008EBFA File Offset: 0x0008CDFA
		public override int AverageCallToArmyCost
		{
			get
			{
				return base.BaseModel.AverageCallToArmyCost;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x0008EC07 File Offset: 0x0008CE07
		public override int CohesionThresholdForDispersion
		{
			get
			{
				return base.BaseModel.CohesionThresholdForDispersion;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x0008EC14 File Offset: 0x0008CE14
		public override float MaximumWaitTime
		{
			get
			{
				return base.BaseModel.MaximumWaitTime;
			}
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0008EC24 File Offset: 0x0008CE24
		public override ExplainedNumber CalculateDailyCohesionChange(Army army, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyCohesionChange(army, includeDescriptions);
			if (army.LeaderParty != null && !army.LeaderParty.IsCurrentlyAtSea)
			{
				FeatHelper.ApplyCultureFeat(army.LeaderParty.Party, NavalCulturalFeats.NordArmyCohesionFeat, ref result);
			}
			return result;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0008EC6C File Offset: 0x0008CE6C
		public override int CalculateNewCohesion(Army army, PartyBase newParty, int calculatedCohesion, int sign)
		{
			return base.BaseModel.CalculateNewCohesion(army, newParty, calculatedCohesion, sign);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0008EC7E File Offset: 0x0008CE7E
		public override int CalculatePartyInfluenceCost(MobileParty armyLeaderParty, MobileParty party)
		{
			return base.BaseModel.CalculatePartyInfluenceCost(armyLeaderParty, party);
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0008EC8D File Offset: 0x0008CE8D
		public override bool CanLordCreateArmy(MobileParty leaderParty, out MBList<MobileParty> possibleArmyMembers)
		{
			return base.BaseModel.CanLordCreateArmy(leaderParty, out possibleArmyMembers);
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0008EC9C File Offset: 0x0008CE9C
		public override int CalculateTotalInfluenceCost(Army army, float percentage)
		{
			return base.BaseModel.CalculateTotalInfluenceCost(army, percentage);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0008ECAC File Offset: 0x0008CEAC
		public override bool CanPlayerCreateArmy(out TextObject disabledReason)
		{
			if (!NavalStorylineData.IsNavalStoryLineActive())
			{
				MenuContext currentMenuContext = Campaign.Current.CurrentMenuContext;
				string a;
				if (currentMenuContext == null)
				{
					a = null;
				}
				else
				{
					GameMenu gameMenu = currentMenuContext.GameMenu;
					a = ((gameMenu != null) ? gameMenu.StringId : null);
				}
				if (!(a == "naval_storyline_outside_town"))
				{
					return base.BaseModel.CanPlayerCreateArmy(out disabledReason);
				}
			}
			disabledReason = new TextObject("{=lwbwTg5b}You can't perform this action during this time.", null);
			return false;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0008ED09 File Offset: 0x0008CF09
		public override bool CheckPartyEligibility(MobileParty party, out TextObject explanation)
		{
			return base.BaseModel.CheckPartyEligibility(party, out explanation);
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0008ED18 File Offset: 0x0008CF18
		public override float DailyBeingAtArmyInfluenceAward(MobileParty armyMemberParty)
		{
			return base.BaseModel.DailyBeingAtArmyInfluenceAward(armyMemberParty);
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0008ED26 File Offset: 0x0008CF26
		public override int GetCohesionBoostInfluenceCost(Army army, int percentageToBoost = 100)
		{
			return base.BaseModel.GetCohesionBoostInfluenceCost(army, percentageToBoost);
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0008ED35 File Offset: 0x0008CF35
		public override int GetPartyRelation(Hero hero)
		{
			return base.BaseModel.GetPartyRelation(hero);
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0008ED43 File Offset: 0x0008CF43
		public override float GetPartySizeScore(MobileParty party)
		{
			return base.BaseModel.GetPartySizeScore(party);
		}
	}
}
