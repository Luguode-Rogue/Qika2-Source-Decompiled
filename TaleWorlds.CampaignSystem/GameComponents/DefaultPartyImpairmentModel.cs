using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200013B RID: 315
	public class DefaultPartyImpairmentModel : PartyImpairmentModel
	{
		// Token: 0x060019B5 RID: 6581 RVA: 0x000801E4 File Offset: 0x0007E3E4
		public override float GetSiegeExpectedVulnerabilityTime()
		{
			float num = ((float)CampaignTime.SunRise + MBRandom.RandomFloatNormal + (float)CampaignTime.HoursInDay - CampaignTime.Now.CurrentHourInDay) % (float)CampaignTime.HoursInDay;
			float num2 = MathF.Pow(MBRandom.RandomFloat, 6f);
			return (((MBRandom.RandomFloatNormal > 0f) ? num2 : (1f - num2)) * (float)CampaignTime.HoursInDay + num) % (float)CampaignTime.HoursInDay;
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x00080250 File Offset: 0x0007E450
		public override ExplainedNumber GetDisorganizedStateDuration(MobileParty party)
		{
			ExplainedNumber result = new ExplainedNumber(6f, false, null);
			if (party.MapEvent != null && (party.MapEvent.IsRaid || party.MapEvent.IsSiegeAssault))
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Tactics.SwiftRegroup, party, true, ref result);
			}
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.Foragers, party, false, ref result);
			Army army = party.Army;
			Hero hero;
			if (army == null)
			{
				hero = null;
			}
			else
			{
				MobileParty leaderParty = army.LeaderParty;
				hero = ((leaderParty != null) ? leaderParty.LeaderHero : null);
			}
			Hero hero2 = hero ?? party.LeaderHero;
			if (hero2 != null)
			{
				TraitEffectHelper.ApplyTraitEffect(hero2, DefaultPersonalityTraitEffects.CalculatingLongerDisorganizeEffect, ref result);
			}
			return result;
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x000802EC File Offset: 0x0007E4EC
		public override bool CanGetDisorganized(PartyBase party)
		{
			return party.IsActive && party.IsMobile && party.MobileParty.MemberRoster.TotalManCount >= 10 && (party.MobileParty.Army == null || party.MobileParty == party.MobileParty.Army.LeaderParty || party.MobileParty.AttachedTo != null);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x00080354 File Offset: 0x0007E554
		public override float GetVulnerabilityStateDuration(PartyBase party)
		{
			return MBRandom.RandomFloatNormal + 4f;
		}

		// Token: 0x0400085F RID: 2143
		private const float BaseDisorganizedStateDuration = 6f;

		// Token: 0x04000860 RID: 2144
		private static readonly TextObject _settlementInvolvedMapEvent = new TextObject("{=KVlPhPSD}Settlement involved map event", null);
	}
}
