using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200010D RID: 269
	public class DefaultClanTierModel : ClanTierModel
	{
		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x0006FF59 File Offset: 0x0006E159
		public override int MinClanTier
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060017BC RID: 6076 RVA: 0x0006FF5C File Offset: 0x0006E15C
		public override int MaxClanTier
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x0006FF5F File Offset: 0x0006E15F
		public override int MercenaryEligibleTier
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x0006FF62 File Offset: 0x0006E162
		public override int VassalEligibleTier
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x0006FF65 File Offset: 0x0006E165
		public override int BannerEligibleTier
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x0006FF68 File Offset: 0x0006E168
		public override int RebelClanStartingTier
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x0006FF6B File Offset: 0x0006E16B
		public override int CompanionToLordClanStartingTier
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x0006FF6E File Offset: 0x0006E16E
		private int KingdomEligibleTier
		{
			get
			{
				return Campaign.Current.Models.KingdomCreationModel.MinimumClanTierToCreateKingdom;
			}
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0006FF84 File Offset: 0x0006E184
		public override int CalculateInitialRenown(Clan clan)
		{
			int num = DefaultClanTierModel.TierLowerRenownLimits[clan.Tier];
			int num2 = (clan.Tier >= this.MaxClanTier) ? (DefaultClanTierModel.TierLowerRenownLimits[this.MaxClanTier] + 1500) : DefaultClanTierModel.TierLowerRenownLimits[clan.Tier + 1];
			int maxValue = (int)((float)num2 - (float)(num2 - num) * 0.4f);
			return MBRandom.RandomInt(num, maxValue);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0006FFE5 File Offset: 0x0006E1E5
		public override int CalculateInitialInfluence(Clan clan)
		{
			return (int)(150f + (float)MBRandom.RandomInt((int)((float)this.CalculateInitialRenown(clan) / 15f)) + (float)MBRandom.RandomInt(MBRandom.RandomInt(MBRandom.RandomInt(400))));
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0007001C File Offset: 0x0006E21C
		public override int CalculateTier(Clan clan)
		{
			int result = this.MinClanTier;
			for (int i = this.MinClanTier + 1; i <= this.MaxClanTier; i++)
			{
				if (clan.Renown >= (float)DefaultClanTierModel.TierLowerRenownLimits[i])
				{
					result = i;
				}
			}
			return result;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0007005C File Offset: 0x0006E25C
		public override ValueTuple<ExplainedNumber, bool> HasUpcomingTier(Clan clan, out TextObject extraExplanation, bool includeDescriptions = false)
		{
			bool flag = clan.Tier < this.MaxClanTier;
			ExplainedNumber item = new ExplainedNumber(0f, includeDescriptions, null);
			extraExplanation = null;
			if (flag)
			{
				int num = this.GetPartyLimitForTier(clan, clan.Tier + 1) - this.GetPartyLimitForTier(clan, clan.Tier);
				if (num != 0)
				{
					item.Add((float)num, this._partyLimitBonusText, null);
				}
				int num2 = this.GetCompanionLimitFromTier(clan.Tier + 1) - this.GetCompanionLimitFromTier(clan.Tier);
				if (num2 != 0)
				{
					item.Add((float)num2, this._companionLimitBonusText, null);
				}
				int nextClanTierPartySizeEffectChangeForHero = Campaign.Current.Models.PartySizeLimitModel.GetNextClanTierPartySizeEffectChangeForHero(clan.Leader);
				if (nextClanTierPartySizeEffectChangeForHero > 0)
				{
					item.Add((float)nextClanTierPartySizeEffectChangeForHero, this._additionalCurrentPartySizeBonus, null);
				}
				int num3 = Campaign.Current.Models.WorkshopModel.GetMaxWorkshopCountForClanTier(clan.Tier + 1) - Campaign.Current.Models.WorkshopModel.GetMaxWorkshopCountForClanTier(clan.Tier);
				if (num3 > 0)
				{
					item.Add((float)num3, this._additionalWorkshopCountBonus, null);
				}
				if (clan.Tier + 1 == this.MercenaryEligibleTier)
				{
					extraExplanation = this._mercenaryEligibleText;
				}
				else if (clan.Tier + 1 == this.VassalEligibleTier)
				{
					extraExplanation = this._vassalEligibleText;
				}
				else if (clan.Tier + 1 == this.KingdomEligibleTier)
				{
					extraExplanation = this._kingdomEligibleText;
				}
			}
			return new ValueTuple<ExplainedNumber, bool>(item, flag);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x000701C3 File Offset: 0x0006E3C3
		public override int GetRequiredRenownForTier(int tier)
		{
			return DefaultClanTierModel.TierLowerRenownLimits[tier];
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x000701CC File Offset: 0x0006E3CC
		public override int GetPartyLimitForTier(Clan clan, int clanTierToCheck)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
			if (!clan.IsMinorFaction)
			{
				if (clanTierToCheck < 3)
				{
					explainedNumber.Add(1f, null, null);
				}
				else if (clanTierToCheck < 5)
				{
					explainedNumber.Add(2f, null, null);
				}
				else
				{
					explainedNumber.Add(3f, null, null);
				}
			}
			else
			{
				explainedNumber.Add(MathF.Clamp((float)clanTierToCheck, 1f, 4f), null, null);
			}
			this.AddPartyLimitPerkEffects(clan, ref explainedNumber);
			return MathF.Round(explainedNumber.ResultNumber);
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x00070256 File Offset: 0x0006E456
		private void AddPartyLimitPerkEffects(Clan clan, ref ExplainedNumber result)
		{
			if (clan.Leader != null)
			{
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Leadership.TalentMagnet, BattleEnvironment.Any, clan.Leader.CharacterObject, false, ref result);
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0007027C File Offset: 0x0006E47C
		public override int GetCompanionLimit(Clan clan)
		{
			int num = this.GetCompanionLimitFromTier(clan.Tier);
			if (clan.Leader.GetPerkValue(DefaultPerks.Leadership.WePledgeOurSwords))
			{
				num += (int)DefaultPerks.Leadership.WePledgeOurSwords.PrimaryBonus;
			}
			if (clan.Leader.GetPerkValue(DefaultPerks.Charm.Camaraderie))
			{
				num += (int)DefaultPerks.Charm.Camaraderie.SecondaryBonus;
			}
			return num;
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000702D7 File Offset: 0x0006E4D7
		private int GetCompanionLimitFromTier(int clanTier)
		{
			return clanTier + 3;
		}

		// Token: 0x040007F5 RID: 2037
		private static readonly int[] TierLowerRenownLimits = new int[]
		{
			0,
			50,
			150,
			350,
			900,
			2350,
			6150
		};

		// Token: 0x040007F6 RID: 2038
		private readonly TextObject _partyLimitBonusText = GameTexts.FindText("str_clan_tier_party_limit_bonus", null);

		// Token: 0x040007F7 RID: 2039
		private readonly TextObject _companionLimitBonusText = GameTexts.FindText("str_clan_tier_companion_limit_bonus", null);

		// Token: 0x040007F8 RID: 2040
		private readonly TextObject _mercenaryEligibleText = GameTexts.FindText("str_clan_tier_mercenary_eligible", null);

		// Token: 0x040007F9 RID: 2041
		private readonly TextObject _vassalEligibleText = GameTexts.FindText("str_clan_tier_vassal_eligible", null);

		// Token: 0x040007FA RID: 2042
		private readonly TextObject _additionalCurrentPartySizeBonus = GameTexts.FindText("str_clan_tier_party_size_bonus", null);

		// Token: 0x040007FB RID: 2043
		private readonly TextObject _additionalWorkshopCountBonus = GameTexts.FindText("str_clan_tier_workshop_count_bonus", null);

		// Token: 0x040007FC RID: 2044
		private readonly TextObject _kingdomEligibleText = GameTexts.FindText("str_clan_tier_kingdom_eligible", null);
	}
}
