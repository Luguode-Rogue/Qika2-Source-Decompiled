using System;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011C RID: 284
	public class NavalDLCFleetManagementModel : FleetManagementModel
	{
		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x000925D8 File Offset: 0x000907D8
		public override int MinimumTroopCountRequiredToSendShips
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x000925DB File Offset: 0x000907DB
		public override bool CanTroopsReturn()
		{
			return !Hero.MainHero.IsPrisoner && (!MobileParty.MainParty.IsCurrentlyAtSea || Settlement.CurrentSettlement != null) && MobileParty.MainParty.MapEvent == null;
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0009260C File Offset: 0x0009080C
		public override CampaignTime GetReturnTimeForTroops(Ship ship)
		{
			return CampaignTime.DaysFromNow(Hero.MainHero.RandomFloatWithSeed((uint)CampaignTime.Now.ToMinutes, 3f, 6f));
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00092640 File Offset: 0x00090840
		public override bool CanSendShipToPlayerClan(Ship ship, int playerShipsCount, int troopsCountToSend, out TextObject hint)
		{
			hint = TextObject.GetEmpty();
			bool result = true;
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				hint = new TextObject("{=lwbwTg5b}You can't perform this action during this time.", null);
				result = false;
			}
			else if (!ship.IsTradeable || ship.IsUsedByQuest)
			{
				hint = GameTexts.FindText("str_port_cant_take_action_quest_ship", null);
				result = false;
			}
			else if (playerShipsCount == 1 && MobileParty.MainParty.IsCurrentlyAtSea)
			{
				hint = GameTexts.FindText("str_cannot_give_all_ships", null);
				result = false;
			}
			else if (Clan.PlayerClan.WarPartyComponents.AllQ((WarPartyComponent x) => !Campaign.Current.Models.ShipDistributionModel.CanSendShipToParty(ship, x.MobileParty)))
			{
				hint = new TextObject("{=SwV5iZbN}There are no suitable parties in your clan to send ships to.", null);
				result = false;
			}
			else if (MobileParty.MainParty.MemberRoster.TotalRegulars - troopsCountToSend < Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips)
			{
				hint = new TextObject("{=U4avdcnH}You need at least {NUMBER} troops to send with the ship.", null);
				hint.SetTextVariable("NUMBER", Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips);
				result = false;
			}
			else if (MobileParty.MainParty.MapEvent != null && MobileParty.MainParty.MapEvent.PlayerSide != MobileParty.MainParty.MapEvent.WinningSide)
			{
				hint = GameTexts.FindText("str_action_disabled_reason_encounter", null);
				result = false;
			}
			else
			{
				hint = new TextObject("{=iRfrlsB8}{NUMBER} troops will spend {DAYS} {?DAYS > 1}days{?}day{\\?} to deliver the ship and return to your party.", null);
				hint.SetTextVariable("NUMBER", Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips);
				int variable = MathF.Round(Campaign.Current.Models.FleetManagementModel.GetReturnTimeForTroops(ship).RemainingDaysFromNow);
				hint.SetTextVariable("DAYS", variable);
			}
			return result;
		}
	}
}
