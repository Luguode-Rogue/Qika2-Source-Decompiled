using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004D9 RID: 1241
	public static class GainKingdomInfluenceAction
	{
		// Token: 0x06004D89 RID: 19849 RVA: 0x00187AA8 File Offset: 0x00185CA8
		private static void ApplyInternal(Hero hero, MobileParty party, float gainedInfluence, GainKingdomInfluenceAction.InfluenceGainingReason detail)
		{
			Clan clan = null;
			if (hero != null)
			{
				if (hero.CompanionOf != null)
				{
					clan = hero.CompanionOf;
				}
				else if (hero.Clan != null)
				{
					clan = hero.Clan;
				}
			}
			else if (party.ActualClan != null)
			{
				clan = party.ActualClan;
			}
			else if (party.Owner != null)
			{
				clan = party.Owner.Clan;
			}
			if (clan == null || clan.Kingdom == null)
			{
				return;
			}
			MobileParty mobileParty = party ?? hero.PartyBelongedTo;
			if (detail != GainKingdomInfluenceAction.InfluenceGainingReason.BeingAtArmy && detail == GainKingdomInfluenceAction.InfluenceGainingReason.ClanSupport)
			{
				gainedInfluence = 0.5f;
			}
			if (detail != GainKingdomInfluenceAction.InfluenceGainingReason.Default && detail != GainKingdomInfluenceAction.InfluenceGainingReason.GivingFood && detail != GainKingdomInfluenceAction.InfluenceGainingReason.JoinFaction && detail != GainKingdomInfluenceAction.InfluenceGainingReason.ClanSupport && ((Kingdom)clan.MapFaction).ActivePolicies.Contains(DefaultPolicies.MilitaryCoronae))
			{
				gainedInfluence *= 1.2f;
			}
			ExplainedNumber explainedNumber = new ExplainedNumber(gainedInfluence, false, null);
			if (detail == GainKingdomInfluenceAction.InfluenceGainingReason.Battle && gainedInfluence > 0f)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Tactics.PreBattleManeuvers, mobileParty, true, ref explainedNumber);
			}
			if (detail == GainKingdomInfluenceAction.InfluenceGainingReason.CaptureSettlement && (hero != null || mobileParty.LeaderHero != null))
			{
				Hero hero2 = hero ?? mobileParty.LeaderHero;
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Tactics.Besieged, mobileParty.CurrentBattleEnvironment, hero2.CharacterObject, false, ref explainedNumber);
			}
			gainedInfluence = explainedNumber.ResultNumber;
			ChangeClanInfluenceAction.Apply(clan, gainedInfluence);
			int num = (int)gainedInfluence;
			if (MathF.Abs(num) > 0)
			{
				if ((detail == GainKingdomInfluenceAction.InfluenceGainingReason.DonatePrisoners && party == MobileParty.MainParty) || (detail == GainKingdomInfluenceAction.InfluenceGainingReason.Battle && hero == Hero.MainHero))
				{
					TextObject textObject = GameTexts.FindText("str_influence_gain_message", null);
					textObject.SetTextVariable("INFLUENCE", num);
					textObject.SetTextVariable("NEW_INFLUENCE", (int)clan.Influence);
					InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
				}
				if (detail == GainKingdomInfluenceAction.InfluenceGainingReason.SiegeSafePassage && hero == Hero.MainHero)
				{
					TextObject textObject2 = GameTexts.FindText("str_leave_siege_lose_influence_message", null);
					textObject2.SetTextVariable("INFLUENCE", -num);
					InformationManager.DisplayMessage(new InformationMessage(textObject2.ToString()));
				}
			}
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x00187C61 File Offset: 0x00185E61
		public static void ApplyForBattle(Hero hero, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(hero, null, value, GainKingdomInfluenceAction.InfluenceGainingReason.Battle);
		}

		// Token: 0x06004D8B RID: 19851 RVA: 0x00187C6C File Offset: 0x00185E6C
		public static void ApplyForGivingFood(Hero hero1, Hero hero2, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(hero1, null, value, GainKingdomInfluenceAction.InfluenceGainingReason.GivingFood);
			GainKingdomInfluenceAction.ApplyInternal(hero2, null, -value, GainKingdomInfluenceAction.InfluenceGainingReason.GivingFood);
		}

		// Token: 0x06004D8C RID: 19852 RVA: 0x00187C81 File Offset: 0x00185E81
		public static void ApplyForDefault(Hero hero, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(hero, null, value, GainKingdomInfluenceAction.InfluenceGainingReason.Default);
		}

		// Token: 0x06004D8D RID: 19853 RVA: 0x00187C8C File Offset: 0x00185E8C
		public static void ApplyForJoiningFaction(Hero hero, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(hero, null, value, GainKingdomInfluenceAction.InfluenceGainingReason.JoinFaction);
		}

		// Token: 0x06004D8E RID: 19854 RVA: 0x00187C97 File Offset: 0x00185E97
		public static void ApplyForDonatePrisoners(MobileParty donatingParty, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(null, donatingParty, value, GainKingdomInfluenceAction.InfluenceGainingReason.DonatePrisoners);
		}

		// Token: 0x06004D8F RID: 19855 RVA: 0x00187CA3 File Offset: 0x00185EA3
		public static void ApplyForRaidingEnemyVillage(MobileParty side1Party, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(null, side1Party, value, GainKingdomInfluenceAction.InfluenceGainingReason.Raiding);
		}

		// Token: 0x06004D90 RID: 19856 RVA: 0x00187CAE File Offset: 0x00185EAE
		public static void ApplyForBesiegingEnemySettlement(MobileParty side1Party, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(null, side1Party, value, GainKingdomInfluenceAction.InfluenceGainingReason.Besieging);
		}

		// Token: 0x06004D91 RID: 19857 RVA: 0x00187CB9 File Offset: 0x00185EB9
		public static void ApplyForSiegeSafePassageBarter(MobileParty side1Party, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(null, side1Party, value, GainKingdomInfluenceAction.InfluenceGainingReason.SiegeSafePassage);
		}

		// Token: 0x06004D92 RID: 19858 RVA: 0x00187CC5 File Offset: 0x00185EC5
		public static void ApplyForCapturingEnemySettlement(MobileParty side1Party, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(null, side1Party, value, GainKingdomInfluenceAction.InfluenceGainingReason.CaptureSettlement);
		}

		// Token: 0x06004D93 RID: 19859 RVA: 0x00187CD0 File Offset: 0x00185ED0
		public static void ApplyForLeavingTroopToGarrison(Hero hero, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(hero, null, value, GainKingdomInfluenceAction.InfluenceGainingReason.LeaveGarrison);
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x00187CDB File Offset: 0x00185EDB
		public static void ApplyForBoardGameWon(Hero hero, float value)
		{
			GainKingdomInfluenceAction.ApplyInternal(hero, null, value, GainKingdomInfluenceAction.InfluenceGainingReason.BoardGameWon);
		}

		// Token: 0x020008E5 RID: 2277
		private enum InfluenceGainingReason
		{
			// Token: 0x04002681 RID: 9857
			Default,
			// Token: 0x04002682 RID: 9858
			BeingAtArmy,
			// Token: 0x04002683 RID: 9859
			Battle,
			// Token: 0x04002684 RID: 9860
			Raiding,
			// Token: 0x04002685 RID: 9861
			Besieging,
			// Token: 0x04002686 RID: 9862
			CaptureSettlement,
			// Token: 0x04002687 RID: 9863
			JoinFaction,
			// Token: 0x04002688 RID: 9864
			GivingFood,
			// Token: 0x04002689 RID: 9865
			LeaveGarrison,
			// Token: 0x0400268A RID: 9866
			BoardGameWon,
			// Token: 0x0400268B RID: 9867
			ClanSupport,
			// Token: 0x0400268C RID: 9868
			DonatePrisoners,
			// Token: 0x0400268D RID: 9869
			SiegeSafePassage
		}
	}
}
