using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000163 RID: 355
	public class ClanFleetManagementCampaignBehavior : CampaignBehaviorBase, IFleetManagementCampaignBehavior
	{
		// Token: 0x06001742 RID: 5954 RVA: 0x0009E8EA File Offset: 0x0009CAEA
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0009E91C File Offset: 0x0009CB1C
		private void HourlyTick()
		{
			if (Campaign.Current.Models.FleetManagementModel.CanTroopsReturn())
			{
				for (int i = this._sentTroops.Count - 1; i >= 0; i--)
				{
					if (this._sentTroops[i].TroopReturnTime.IsPast)
					{
						this.MakeTroopsReturn(this._sentTroops[i]);
						this._sentTroops.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x0009E990 File Offset: 0x0009CB90
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddDialogs(starter);
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x0009E999 File Offset: 0x0009CB99
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<ClanFleetManagementCampaignBehavior.SentTroopsData>>("_sentTroops", ref this._sentTroops);
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x0009E9B0 File Offset: 0x0009CBB0
		private void AddDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("clan_party_manage_fleet", "hero_main_options", "clan_party_manage_fleet_screen", "{=7DdiFD9W}Let me inspect your ships.", new ConversationSentence.OnConditionDelegate(this.conversation_clan_member_manage_fleet_on_condition), null, 90, new ConversationSentence.OnClickableConditionDelegate(this.conversation_clan_member_manage_fleet_clickable_condition), null);
			starter.AddDialogLine("clan_party_manage_fleet_screen", "clan_party_manage_fleet_screen", "lord_pretalk", "{=!}fleet screen goes here.", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_clan_member_manage_fleet_on_consequence), 100, null);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0009EA20 File Offset: 0x0009CC20
		private void MakeTroopsReturn(ClanFleetManagementCampaignBehavior.SentTroopsData sentTroops)
		{
			MobileParty.MainParty.MemberRoster.Add(sentTroops.SentTroops);
			TextObject textObject = new TextObject("{=CC5Aa5VH}Your troops have returned from delivering {SHIP_NAME} to {PARTY_NAME}.", null);
			textObject.SetTextVariable("SHIP_NAME", sentTroops.ShipName);
			textObject.SetTextVariable("PARTY_NAME", sentTroops.PartyName);
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x0009EA9C File Offset: 0x0009CC9C
		private bool conversation_clan_member_manage_fleet_on_condition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			return MobileParty.MainParty.MapEvent == null && oneToOneConversationHero != null && oneToOneConversationHero.Clan == Clan.PlayerClan && oneToOneConversationHero.PartyBelongedTo != null && oneToOneConversationHero.PartyBelongedTo.LeaderHero == oneToOneConversationHero && oneToOneConversationHero.PartyBelongedTo.MapEvent == null && !oneToOneConversationHero.PartyBelongedTo.IsCaravan && !oneToOneConversationHero.PartyBelongedTo.IsMilitia && !oneToOneConversationHero.PartyBelongedTo.IsVillager && !oneToOneConversationHero.PartyBelongedTo.IsPatrolParty && (oneToOneConversationHero.PartyBelongedTo.Ships.Count > 0 || MobileParty.MainParty.Ships.Count > 0);
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0009EB54 File Offset: 0x0009CD54
		private bool conversation_clan_member_manage_fleet_clickable_condition(out TextObject explanation)
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			if (oneToOneConversationHero != null && oneToOneConversationHero.PartyBelongedTo != null && !oneToOneConversationHero.CanHaveFleet && oneToOneConversationHero.PartyBelongedTo.Ships.Count == 0)
			{
				explanation = new TextObject("{=U4WWJ0bi}{PARTY_NAME} is not allowed to have ships.", null);
				explanation.SetTextVariable("PARTY_NAME", oneToOneConversationHero.PartyBelongedTo.Name);
				return false;
			}
			explanation = TextObject.GetEmpty();
			return true;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0009EBBB File Offset: 0x0009CDBB
		private void conversation_clan_member_manage_fleet_on_consequence()
		{
			PortStateHelper.OpenAsManageOtherFleet(Hero.OneToOneConversationHero.PartyBelongedTo.Party, new Action(this.OnManageOtherFleetDone));
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0009EBDD File Offset: 0x0009CDDD
		private void OnManageOtherFleetDone()
		{
			Campaign.Current.ConversationManager.ContinueConversation();
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x0009EBF0 File Offset: 0x0009CDF0
		public void SendShipToParty(Ship ship, MobileParty mobileParty)
		{
			TroopRoster troops = MobileParty.MainParty.MemberRoster.RemoveNumberOfNonHeroTroopsRandomly(Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips);
			this._sentTroops.Add(ClanFleetManagementCampaignBehavior.SentTroopsData.GetSentTroops(troops, Campaign.Current.Models.FleetManagementModel.GetReturnTimeForTroops(ship), ship.Name, mobileParty.Name));
			ChangeShipOwnerAction.ApplyByTransferring(mobileParty.Party, ship);
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0009EC60 File Offset: 0x0009CE60
		public void SendShipToClan(Ship ship, Clan clan)
		{
			bool flag;
			MobileParty clanPartyToGetAvailableShip = ShipHelper.GetClanPartyToGetAvailableShip(ship, clan, out flag);
			if (clanPartyToGetAvailableShip != null)
			{
				this.SendShipToParty(ship, clanPartyToGetAvailableShip);
			}
		}

		// Token: 0x04000C19 RID: 3097
		private List<ClanFleetManagementCampaignBehavior.SentTroopsData> _sentTroops = new List<ClanFleetManagementCampaignBehavior.SentTroopsData>();

		// Token: 0x020002A3 RID: 675
		private class SentTroopsData
		{
			// Token: 0x17000466 RID: 1126
			// (get) Token: 0x06001D76 RID: 7542 RVA: 0x000C2715 File Offset: 0x000C0915
			// (set) Token: 0x06001D77 RID: 7543 RVA: 0x000C271D File Offset: 0x000C091D
			[SaveableProperty(0)]
			public TroopRoster SentTroops { get; private set; }

			// Token: 0x17000467 RID: 1127
			// (get) Token: 0x06001D78 RID: 7544 RVA: 0x000C2726 File Offset: 0x000C0926
			// (set) Token: 0x06001D79 RID: 7545 RVA: 0x000C272E File Offset: 0x000C092E
			[SaveableProperty(1)]
			public CampaignTime TroopReturnTime { get; private set; }

			// Token: 0x17000468 RID: 1128
			// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000C2737 File Offset: 0x000C0937
			// (set) Token: 0x06001D7B RID: 7547 RVA: 0x000C273F File Offset: 0x000C093F
			[SaveableProperty(2)]
			public TextObject ShipName { get; private set; }

			// Token: 0x17000469 RID: 1129
			// (get) Token: 0x06001D7C RID: 7548 RVA: 0x000C2748 File Offset: 0x000C0948
			// (set) Token: 0x06001D7D RID: 7549 RVA: 0x000C2750 File Offset: 0x000C0950
			[SaveableProperty(3)]
			public TextObject PartyName { get; private set; }

			// Token: 0x06001D7E RID: 7550 RVA: 0x000C2759 File Offset: 0x000C0959
			public static ClanFleetManagementCampaignBehavior.SentTroopsData GetSentTroops(TroopRoster troops, CampaignTime returnTime, TextObject shipName, TextObject partyName)
			{
				ClanFleetManagementCampaignBehavior.SentTroopsData sentTroopsData = new ClanFleetManagementCampaignBehavior.SentTroopsData();
				sentTroopsData.SentTroops = TroopRoster.CreateDummyTroopRoster();
				sentTroopsData.SentTroops.Add(troops);
				sentTroopsData.TroopReturnTime = returnTime;
				sentTroopsData.ShipName = shipName;
				sentTroopsData.PartyName = partyName;
				return sentTroopsData;
			}
		}

		// Token: 0x020002A4 RID: 676
		public class ClanFleetManagementCampaignBehaviorTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x06001D80 RID: 7552 RVA: 0x000C2794 File Offset: 0x000C0994
			public ClanFleetManagementCampaignBehaviorTypeDefiner() : base(612504)
			{
			}

			// Token: 0x06001D81 RID: 7553 RVA: 0x000C27A1 File Offset: 0x000C09A1
			protected override void DefineContainerDefinitions()
			{
				base.ConstructContainerDefinition(typeof(List<ClanFleetManagementCampaignBehavior.SentTroopsData>));
			}

			// Token: 0x06001D82 RID: 7554 RVA: 0x000C27B3 File Offset: 0x000C09B3
			protected override void DefineClassTypes()
			{
				base.AddClassDefinition(typeof(ClanFleetManagementCampaignBehavior.SentTroopsData), 2, null);
			}
		}
	}
}
