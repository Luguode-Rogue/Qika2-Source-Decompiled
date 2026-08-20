using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000138 RID: 312
	public class DefaultPartyDesertionModel : PartyDesertionModel
	{
		// Token: 0x0600199D RID: 6557 RVA: 0x0007F273 File Offset: 0x0007D473
		public override int GetMoraleThresholdForTroopDesertion()
		{
			return 10;
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x0007F277 File Offset: 0x0007D477
		public override float GetDesertionChanceForTroop(MobileParty mobileParty, in TroopRosterElement troopRosterElement)
		{
			return this.CalculateDesertionChanceFromTroopLevel(mobileParty.Morale, troopRosterElement.Character.Level);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x0007F290 File Offset: 0x0007D490
		private float CalculateDesertionChanceFromTroopLevel(float partyMorale, int level)
		{
			int moraleThresholdForTroopDesertion = Campaign.Current.Models.PartyDesertionModel.GetMoraleThresholdForTroopDesertion();
			float num = (partyMorale > (float)moraleThresholdForTroopDesertion) ? ((float)moraleThresholdForTroopDesertion) : partyMorale;
			return 1f - MathF.Pow((float)level * 0.01f, 0.1f * (((float)moraleThresholdForTroopDesertion - num) / (float)moraleThresholdForTroopDesertion));
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x0007F2E0 File Offset: 0x0007D4E0
		public override TroopRoster GetTroopsToDesert(MobileParty mobileParty)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			this.GetTroopsToDesertDueToMorale(mobileParty, troopRoster);
			this.GetTroopsToDesertDueToWageAndPartySize(mobileParty, troopRoster);
			return troopRoster;
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x0007F304 File Offset: 0x0007D504
		private void GetTroopsToDesertDueToMorale(MobileParty mobileParty, TroopRoster troopsToDesert)
		{
			int num = (int)((float)mobileParty.Party.NumberOfRegularMembers * this.CalculateDesertionChanceFromTroopLevel(mobileParty.Morale, 20));
			if (num <= 0)
			{
				return;
			}
			this.SelectTroopsForDesertion(mobileParty, troopsToDesert, num, true);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x0007F340 File Offset: 0x0007D540
		private void GetTroopsToDesertDueToWageAndPartySize(MobileParty mobileParty, TroopRoster troopsToDesert)
		{
			int a = 0;
			int b = 0;
			int num = mobileParty.Party.NumberOfAllMembers - troopsToDesert.TotalManCount - mobileParty.Party.PartySizeLimit;
			float resultNumber = Campaign.Current.Models.PartyWageModel.GetTotalWage(mobileParty, troopsToDesert, false).ResultNumber;
			float num2 = (float)mobileParty.TotalWage - resultNumber;
			if (mobileParty.HasLimitedWage() && (float)mobileParty.PaymentLimit < num2)
			{
				int num3 = mobileParty.TotalWage - mobileParty.PaymentLimit;
				a = MathF.Min(20, MathF.Max(1, (int)((float)num3 / Campaign.Current.AverageWage * 0.25f)));
			}
			if (num > 0)
			{
				b = MathF.Max(1, (int)((float)num * 0.25f));
			}
			int num4 = MathF.Max(a, b);
			if (mobileParty.IsGarrison && mobileParty.HasUnpaidWages > 0f)
			{
				num4 += MathF.Min(mobileParty.Party.NumberOfHealthyMembers, 5);
			}
			num4 = MathF.Min(num4, mobileParty.MemberRoster.TotalRegulars);
			if (num4 <= 0)
			{
				return;
			}
			this.SelectTroopsForDesertion(mobileParty, troopsToDesert, num4, false);
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x0007F454 File Offset: 0x0007D654
		private void SelectTroopsForDesertion(MobileParty mobileParty, TroopRoster troopsToDesert, int maxDesertionCount, bool useProbability)
		{
			int num = 0;
			int num2 = mobileParty.MemberRoster.Count - 1;
			while (num2 >= 0 && num < maxDesertionCount)
			{
				TroopRosterElement elementCopyAtIndex = mobileParty.MemberRoster.GetElementCopyAtIndex(num2);
				if (elementCopyAtIndex.Character.HeroObject == null)
				{
					int num3 = 0;
					int num4 = 0;
					float num5 = useProbability ? this.GetDesertionChanceForTroop(mobileParty, elementCopyAtIndex) : 1f;
					int troopCount = troopsToDesert.GetTroopCount(elementCopyAtIndex.Character);
					int num6 = 0;
					while (num6 < elementCopyAtIndex.WoundedNumber - troopCount && num + num4 < maxDesertionCount)
					{
						if (!useProbability || num5 > mobileParty.RandomFloatWithSeed((uint)(CampaignTime.Now.ToHours + (double)(num2 * 100 + num6))))
						{
							num4++;
						}
						num6++;
					}
					int num7 = 0;
					while (num7 < elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber - troopCount && num + num4 + num3 < maxDesertionCount)
					{
						if (!useProbability || num5 > mobileParty.RandomFloatWithSeed((uint)(CampaignTime.Now.ToHours + (double)(num2 * 100 + num7))))
						{
							num3++;
						}
						num7++;
					}
					if (num3 != 0 || num4 != 0)
					{
						int num8 = num3 + num4;
						troopsToDesert.AddToCounts(elementCopyAtIndex.Character, num8, false, num4, 0, true, -1);
						num += num8;
					}
				}
				num2--;
			}
		}

		// Token: 0x0400084C RID: 2124
		private const int MaxAcceptableDesertionCountForNormal = 20;

		// Token: 0x0400084D RID: 2125
		private const int MoraleThresholdForParty = 10;

		// Token: 0x0400084E RID: 2126
		private const int AverageTroopLevel = 20;
	}
}
