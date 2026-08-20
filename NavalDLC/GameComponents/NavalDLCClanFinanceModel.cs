using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000114 RID: 276
	public class NavalDLCClanFinanceModel : ClanFinanceModel
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x00090AAE File Offset: 0x0008ECAE
		public override int PartyGoldLowerThreshold
		{
			get
			{
				return base.BaseModel.PartyGoldLowerThreshold;
			}
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x00090ABC File Offset: 0x0008ECBC
		public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber explainedNumber = base.BaseModel.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.CoastalGuardEdict))
			{
				ExplainedNumber explainedNumber2 = new ExplainedNumber(0f, false, null);
				foreach (Town town in clan.Fiefs)
				{
					if (town.Settlement.HasPort && town.GarrisonParty != null && town.GarrisonParty.IsActive)
					{
						int num = this.AddPartyExpense(town.GarrisonParty, clan, explainedNumber, applyWithdrawals);
						explainedNumber2.Add((float)num, null, null);
					}
				}
				explainedNumber.Add(explainedNumber2.ResultNumber * -0.15f, NavalPolicies.CoastalGuardEdict.Name, null);
			}
			return explainedNumber;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00090BA8 File Offset: 0x0008EDA8
		public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			return base.BaseModel.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00090BBC File Offset: 0x0008EDBC
		public override ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber explainedNumber = base.BaseModel.CalculateClanExpenses(clan, includeDescriptions, applyWithdrawals, includeDetails);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.CoastalGuardEdict))
			{
				ExplainedNumber explainedNumber2 = new ExplainedNumber(0f, false, null);
				foreach (Town town in clan.Fiefs)
				{
					if (town.Settlement.HasPort && town.GarrisonParty != null && town.GarrisonParty.IsActive)
					{
						int num = this.AddPartyExpense(town.GarrisonParty, clan, explainedNumber, applyWithdrawals);
						explainedNumber2.Add((float)num, null, null);
					}
				}
				explainedNumber.Add(explainedNumber2.ResultNumber * 0.15f, NavalPolicies.CoastalGuardEdict.Name, null);
			}
			return explainedNumber;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x00090CA8 File Offset: 0x0008EEA8
		public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.ArsenalDepositoryAct))
			{
				result.AddFactor(-0.1f, NavalPolicies.ArsenalDepositoryAct.Name);
			}
			return result;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x00090CF5 File Offset: 0x0008EEF5
		public override int CalculateTownIncomeFromProjects(Town town)
		{
			return base.BaseModel.CalculateTownIncomeFromProjects(town);
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x00090D03 File Offset: 0x0008EF03
		public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals)
		{
			return base.BaseModel.CalculateNotableDailyGoldChange(hero, applyWithdrawals);
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x00090D12 File Offset: 0x0008EF12
		public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false)
		{
			return base.BaseModel.CalculateVillageIncome(clan, village, applyWithdrawals);
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00090D22 File Offset: 0x0008EF22
		public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan)
		{
			return base.BaseModel.CalculateOwnerIncomeFromCaravan(caravan);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x00090D30 File Offset: 0x0008EF30
		public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop)
		{
			return base.BaseModel.CalculateOwnerIncomeFromWorkshop(workshop);
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x00090D3E File Offset: 0x0008EF3E
		public override float RevenueSmoothenFraction()
		{
			return base.BaseModel.RevenueSmoothenFraction();
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x00090D4C File Offset: 0x0008EF4C
		private int AddPartyExpense(MobileParty party, Clan clan, ExplainedNumber goldChange, bool applyWithdrawals)
		{
			int num = clan.Gold + (int)goldChange.ResultNumber;
			int num2 = num;
			if (num < (party.IsGarrison ? 8000 : 4000) && applyWithdrawals && clan != Clan.PlayerClan)
			{
				num2 = ((party.LeaderHero != null && party.PartyTradeGold < 500) ? MathF.Min(num, 250) : 0);
			}
			int num3 = NavalDLCClanFinanceModel.CalculatePartyWage(party, num2, applyWithdrawals);
			int num4 = party.PartyTradeGold;
			if (applyWithdrawals)
			{
				if (party.IsLordParty && party.LeaderHero == null)
				{
					party.ActualClan.Leader.Gold -= num3;
				}
				else
				{
					party.PartyTradeGold -= num3;
				}
			}
			num4 -= num3;
			if (num4 < this.PartyGoldLowerThreshold)
			{
				int num5 = this.PartyGoldLowerThreshold - num4;
				if (party.IsLordParty && party.LeaderHero == null)
				{
					num5 = num3;
				}
				if (applyWithdrawals)
				{
					num5 = MathF.Min(num5, num2);
					party.PartyTradeGold += num5;
				}
				return -num5;
			}
			return 0;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00090E4C File Offset: 0x0008F04C
		private static int CalculatePartyWage(MobileParty mobileParty, int budget, bool applyWithdrawals)
		{
			int totalWage = mobileParty.TotalWage;
			int num = totalWage;
			if (applyWithdrawals)
			{
				num = MathF.Min(totalWage, budget);
				NavalDLCClanFinanceModel.ApplyMoraleEffect(mobileParty, totalWage, num);
			}
			return num;
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x00090E78 File Offset: 0x0008F078
		private static void ApplyMoraleEffect(MobileParty mobileParty, int wage, int paymentAmount)
		{
			if (paymentAmount < wage && wage > 0)
			{
				float num = 1f - (float)paymentAmount / (float)wage;
				float num2 = (float)Campaign.Current.Models.PartyMoraleModel.GetDailyNoWageMoralePenalty(mobileParty) * num;
				if (mobileParty.HasUnpaidWages < num)
				{
					num2 += (float)Campaign.Current.Models.PartyMoraleModel.GetDailyNoWageMoralePenalty(mobileParty) * (num - mobileParty.HasUnpaidWages);
				}
				mobileParty.RecentEventsMorale += num2;
				mobileParty.HasUnpaidWages = num;
				MBTextManager.SetTextVariable("reg1", MathF.Round(MathF.Abs(num2), 1), 2);
				if (mobileParty == MobileParty.MainParty)
				{
					MBInformationManager.AddQuickInformation(GameTexts.FindText("str_party_loses_moral_due_to_insufficent_funds", null), 0, null, null, "");
					return;
				}
			}
			else
			{
				mobileParty.HasUnpaidWages = 0f;
			}
		}

		// Token: 0x04000B1D RID: 2845
		private const int payGarrisonWagesTreshold = 8000;

		// Token: 0x04000B1E RID: 2846
		private const int payClanPartiesTreshold = 4000;
	}
}
