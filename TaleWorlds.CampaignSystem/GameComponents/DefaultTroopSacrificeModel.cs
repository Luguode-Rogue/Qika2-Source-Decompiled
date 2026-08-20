using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000168 RID: 360
	public class DefaultTroopSacrificeModel : TroopSacrificeModel
	{
		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0008E0A7 File Offset: 0x0008C2A7
		public override int BreakOutArmyLeaderRelationPenalty
		{
			get
			{
				return -5;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x0008E0AB File Offset: 0x0008C2AB
		public override int BreakOutArmyMemberRelationPenalty
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x0008E0AE File Offset: 0x0008C2AE
		public override ExplainedNumber GetLostTroopCountForBreakingInBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent)
		{
			return this.GetLostTroopCount(party, siegeEvent, party.IsTargetingPort && party.IsCurrentlyAtSea);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x0008E0C9 File Offset: 0x0008C2C9
		public override ExplainedNumber GetLostTroopCountForBreakingOutOfBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent, bool isBreakingOutFromPort)
		{
			return this.GetLostTroopCount(party, siegeEvent, isBreakingOutFromPort);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x0008E0D4 File Offset: 0x0008C2D4
		public override int GetNumberOfTroopsSacrificedForTryingToGetAway(BattleSideEnum playerBattleSide, MapEvent mapEvent)
		{
			mapEvent.RecalculateStrengthOfSides();
			MapEventSide mapEventSide = mapEvent.GetMapEventSide(playerBattleSide);
			float num = mapEvent.StrengthOfSide[(int)playerBattleSide] + 1f;
			float a = mapEvent.StrengthOfSide[(int)playerBattleSide.GetOppositeSide()] / num;
			int num2 = PartyBase.MainParty.NumberOfRegularMembers;
			if (MobileParty.MainParty.Army != null)
			{
				foreach (MobileParty mobileParty in MobileParty.MainParty.Army.LeaderParty.AttachedParties)
				{
					num2 += mobileParty.Party.NumberOfRegularMembers;
				}
			}
			int num3 = mapEventSide.CountTroops((FlattenedTroopRosterElement x) => x.State == RosterTroopState.Active && !x.Troop.IsHero);
			float baseNumber = (float)num2 * MathF.Pow(MathF.Min(a, 3f), 1.3f) * 0.1f + 5f;
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.TacticsTroopSacrificeReduction, CharacterObject.PlayerCharacter, ref explainedNumber);
			explainedNumber = new ExplainedNumber((float)MathF.Max(1, MathF.Round(explainedNumber.ResultNumber)), false, null);
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Tactics.SwiftRegroup, MobileParty.MainParty, false, ref explainedNumber);
			if (explainedNumber.ResultNumber <= (float)num3)
			{
				return MathF.Round(explainedNumber.ResultNumber);
			}
			return -1;
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x0008E238 File Offset: 0x0008C438
		private ExplainedNumber GetLostTroopCount(MobileParty party, SiegeEvent siegeEvent, bool isFromPort)
		{
			if (isFromPort && !siegeEvent.IsBlockadeActive)
			{
				return new ExplainedNumber(0f, false, null);
			}
			int num = 5;
			float num2 = 0f;
			foreach (PartyBase partyBase in siegeEvent.BesiegerCamp.GetInvolvedPartiesForEventType(MapEvent.BattleTypes.Siege))
			{
				num2 += (isFromPort ? partyBase.GetCustomStrength(BattleSideEnum.Attacker, MapEvent.PowerCalculationContext.SeaBattle) : partyBase.GetCustomStrength(BattleSideEnum.Attacker, MapEvent.PowerCalculationContext.PlainBattle));
			}
			float num3;
			int num4;
			if (party.Army != null && party.Army.LeaderParty == party)
			{
				num3 = (isFromPort ? party.Army.LeaderParty.Party.GetCustomStrength(BattleSideEnum.Defender, MapEvent.PowerCalculationContext.SeaBattle) : party.Army.LeaderParty.Party.GetCustomStrength(BattleSideEnum.Defender, MapEvent.PowerCalculationContext.PlainBattle));
				foreach (MobileParty mobileParty in party.Army.LeaderParty.AttachedParties)
				{
					num3 += (isFromPort ? mobileParty.Party.GetCustomStrength(BattleSideEnum.Defender, MapEvent.PowerCalculationContext.SeaBattle) : mobileParty.Party.GetCustomStrength(BattleSideEnum.Defender, MapEvent.PowerCalculationContext.PlainBattle));
				}
				num4 = party.Army.TotalRegularCount;
			}
			else
			{
				num3 = (isFromPort ? party.Party.GetCustomStrength(BattleSideEnum.Defender, MapEvent.PowerCalculationContext.SeaBattle) : party.Party.GetCustomStrength(BattleSideEnum.Defender, MapEvent.PowerCalculationContext.PlainBattle));
				num4 = party.MemberRoster.TotalRegulars;
			}
			float num5 = MathF.Clamp(0.12f * MathF.Pow((num2 + 1f) / (num3 + 1f), 0.25f), 0.12f, 0.24f);
			ExplainedNumber result = new ExplainedNumber(num5 * (float)num4, false, null);
			SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.TacticsTroopSacrificeReduction, CharacterObject.PlayerCharacter, ref result);
			result = new ExplainedNumber((float)(num + (int)result.ResultNumber), false, null);
			BattleEnvironment battleEnvironment = isFromPort ? BattleEnvironment.Naval : MobileParty.MainParty.CurrentBattleEnvironment;
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Tactics.Improviser, battleEnvironment, MobileParty.MainParty, false, ref result);
			return result;
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x0008E44C File Offset: 0x0008C64C
		public override bool CanPlayerGetAwayFromEncounter(out TextObject explanation)
		{
			explanation = TextObject.GetEmpty();
			int num = PartyBase.MainParty.NumberOfHealthyMembers - PartyBase.MainParty.MemberRoster.TotalHeroes;
			if (MobileParty.MainParty.Army != null && (MobileParty.MainParty.Army.LeaderParty == MobileParty.MainParty || MobileParty.MainParty.AttachedTo != null))
			{
				foreach (MobileParty mobileParty in MobileParty.MainParty.Army.LeaderParty.AttachedParties)
				{
					num += mobileParty.Party.NumberOfHealthyMembers - mobileParty.Party.MemberRoster.TotalHeroes;
				}
			}
			if (num <= 8 || Campaign.Current.Models.TroopSacrificeModel.GetNumberOfTroopsSacrificedForTryingToGetAway(PlayerEncounter.Current.PlayerSide, PlayerEncounter.Battle) == -1)
			{
				explanation = new TextObject("{=MTbOGRCF}You don't have enough men!", null);
				return false;
			}
			return true;
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x0008E550 File Offset: 0x0008C750
		public override void GetShipsToSacrificeForTryingToGetAway(BattleSideEnum playerBattleSide, MapEvent mapEvent, out MBList<Ship> shipsToCapture, out Ship shipToTakeDamage, out float damageToApplyForLastShip)
		{
			shipsToCapture = new MBList<Ship>();
			shipToTakeDamage = null;
			damageToApplyForLastShip = 0f;
		}

		// Token: 0x04000935 RID: 2357
		public const int MinimumNumberOfTroopsRequiredForGetAway = 8;
	}
}
