using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000136 RID: 310
	public class DefaultNotablePowerModel : NotablePowerModel
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x0007EDB1 File Offset: 0x0007CFB1
		public override int NotableDisappearPowerLimit
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0007EDB8 File Offset: 0x0007CFB8
		public override ExplainedNumber CalculateDailyPowerChangeForHero(Hero hero, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, null);
			if (!hero.IsActive)
			{
				return result;
			}
			if (hero.Power > (float)this.RegularNotableMaxPowerLevel)
			{
				this.CalculateDailyPowerChangeForInfluentialNotables(hero, ref result);
			}
			this.CalculateDailyPowerChangePerPropertyOwned(hero, ref result);
			if (hero.Issue != null)
			{
				this.CalculatePowerChangeFromIssues(hero, ref result);
			}
			if (hero.IsArtisan)
			{
				result.Add(-0.1f, this._propertyEffect, null);
			}
			if (hero.IsGangLeader)
			{
				result.Add(-0.4f, this._propertyEffect, null);
			}
			if (hero.IsRuralNotable)
			{
				result.Add(0.1f, this._propertyEffect, null);
			}
			if (hero.IsHeadman)
			{
				result.Add(0.1f, this._propertyEffect, null);
			}
			if (hero.IsMerchant)
			{
				result.Add(0.2f, this._propertyEffect, null);
			}
			if (hero.CurrentSettlement != null)
			{
				if (hero.CurrentSettlement.IsVillage && hero.CurrentSettlement.Village.Bound.IsCastle)
				{
					result.Add(0.1f, this._propertyEffect, null);
				}
				if (hero.SupporterOf == hero.CurrentSettlement.OwnerClan)
				{
					this.CalculateDailyPowerChangeForAffiliationWithRulerClan(ref result);
				}
			}
			return result;
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001990 RID: 6544 RVA: 0x0007EEF1 File Offset: 0x0007D0F1
		public override int RegularNotableMaxPowerLevel
		{
			get
			{
				return this.NotablePowerRanks[1].MinPowerValue;
			}
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x0007EF04 File Offset: 0x0007D104
		private void CalculateDailyPowerChangePerPropertyOwned(Hero hero, ref ExplainedNumber explainedNumber)
		{
			int count = hero.OwnedAlleys.Count;
			explainedNumber.Add(0.1f * (float)count, this._propertyEffect, null);
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x0007EF32 File Offset: 0x0007D132
		private void CalculateDailyPowerChangeForAffiliationWithRulerClan(ref ExplainedNumber explainedNumber)
		{
			explainedNumber.Add(0.2f, this._rulerClanEffect, null);
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0007EF48 File Offset: 0x0007D148
		private void CalculateDailyPowerChangeForInfluentialNotables(Hero hero, ref ExplainedNumber explainedNumber)
		{
			float value = -1f * ((hero.Power - (float)this.RegularNotableMaxPowerLevel) / 500f);
			explainedNumber.Add(value, this._currentRankEffect, null);
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0007EF7E File Offset: 0x0007D17E
		private void CalculatePowerChangeFromIssues(Hero hero, ref ExplainedNumber explainedNumber)
		{
			Campaign.Current.Models.IssueModel.GetIssueEffectOfHero(DefaultIssueEffects.IssueOwnerPower, hero, ref explainedNumber);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0007EF9B File Offset: 0x0007D19B
		public override TextObject GetPowerRankName(Hero hero)
		{
			return this.GetPowerRank(hero).Name;
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x0007EFA9 File Offset: 0x0007D1A9
		public override float GetInfluenceBonusToClan(Hero hero)
		{
			return this.GetPowerRank(hero).InfluenceBonus;
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x0007EFB8 File Offset: 0x0007D1B8
		private DefaultNotablePowerModel.NotablePowerRank GetPowerRank(Hero hero)
		{
			int num = 0;
			for (int i = 0; i < this.NotablePowerRanks.Length; i++)
			{
				if (hero.Power > (float)this.NotablePowerRanks[i].MinPowerValue)
				{
					num = i;
				}
			}
			return this.NotablePowerRanks[num];
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0007F004 File Offset: 0x0007D204
		public override int GetInitialPower(Hero hero)
		{
			int num = 0;
			float randomFloat = MBRandom.RandomFloat;
			num += ((randomFloat < 0.2f) ? MBRandom.RandomInt((int)((float)(this.NotablePowerRanks[0].MinPowerValue + this.NotablePowerRanks[1].MinPowerValue) * 0.5f), this.NotablePowerRanks[1].MinPowerValue) : ((randomFloat < 0.8f) ? MBRandom.RandomInt(this.NotablePowerRanks[1].MinPowerValue, this.NotablePowerRanks[2].MinPowerValue) : MBRandom.RandomInt(this.NotablePowerRanks[2].MinPowerValue, (int)((float)this.NotablePowerRanks[2].MinPowerValue * 2f))));
			if ((hero.Occupation == Occupation.GangLeader || hero.Occupation == Occupation.Artisan || hero.Occupation == Occupation.RuralNotable || hero.Occupation == Occupation.Merchant || hero.Occupation == Occupation.Headman) && hero.HomeSettlement.IsVillage && hero.HomeSettlement.Village.Bound != null && hero.HomeSettlement.Village.Bound.IsCastle)
			{
				num += (int)(MBRandom.RandomFloat * 20f);
			}
			return num;
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0007F13F File Offset: 0x0007D33F
		public override int GetInitialNotableSupporterCost(Hero hero)
		{
			return 20000 + 10000 * Clan.PlayerClan.SupporterNotables.Count;
		}

		// Token: 0x04000847 RID: 2119
		private DefaultNotablePowerModel.NotablePowerRank[] NotablePowerRanks = new DefaultNotablePowerModel.NotablePowerRank[]
		{
			new DefaultNotablePowerModel.NotablePowerRank(new TextObject("{=aTeuX4L0}Regular", null), 0, 0.05f),
			new DefaultNotablePowerModel.NotablePowerRank(new TextObject("{=nTETQEmy}Influential", null), 100, 0.1f),
			new DefaultNotablePowerModel.NotablePowerRank(new TextObject("{=UCpyo9hw}Powerful", null), 200, 0.15f)
		};

		// Token: 0x04000848 RID: 2120
		private TextObject _currentRankEffect = new TextObject("{=7j9uHxLM}Current Rank Effect", null);

		// Token: 0x04000849 RID: 2121
		private TextObject _militiaEffect = new TextObject("{=R1MaIgOb}Militia Effect", null);

		// Token: 0x0400084A RID: 2122
		private TextObject _rulerClanEffect = new TextObject("{=JE3RTqx5}Ruler Clan Effect", null);

		// Token: 0x0400084B RID: 2123
		private TextObject _propertyEffect = new TextObject("{=yDomN9L2}Property Effect", null);

		// Token: 0x020005C4 RID: 1476
		private struct NotablePowerRank
		{
			// Token: 0x0600516D RID: 20845 RVA: 0x00190249 File Offset: 0x0018E449
			public NotablePowerRank(TextObject name, int minPowerValue, float influenceBonus)
			{
				this.Name = name;
				this.MinPowerValue = minPowerValue;
				this.InfluenceBonus = influenceBonus;
			}

			// Token: 0x040018FC RID: 6396
			public readonly TextObject Name;

			// Token: 0x040018FD RID: 6397
			public readonly int MinPowerValue;

			// Token: 0x040018FE RID: 6398
			public readonly float InfluenceBonus;
		}
	}
}
