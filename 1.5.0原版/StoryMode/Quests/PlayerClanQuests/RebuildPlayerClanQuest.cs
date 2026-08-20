using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace StoryMode.Quests.PlayerClanQuests
{
	// Token: 0x0200002F RID: 47
	public class RebuildPlayerClanQuest : StoryModeQuestBase
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000EAD3 File Offset: 0x0000CCD3
		private static int _partySizeGoal
		{
			get
			{
				return Campaign.Current.Models.BanditDensityModel.GetMinimumTroopCountForHideoutMission(MobileParty.MainParty, false);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000EAEF File Offset: 0x0000CCEF
		private TextObject _startQuestLogText
		{
			get
			{
				return new TextObject("{=IITkXnnU}Calradia is a land full of peril - but also opportunities. To face the challenges that await, you will need to build up your clan.{newline}Your brother told you that there are many ways to go about this but that none forego coin. Trade would be one means to this end, fighting and selling off captured bandits in town another. Whatever path you choose to pursue, travelling alone would make you easy pickings for whomever came across your trail.{newline}You know that you can recruit men to follow you from the notables of villages and towns, though they may ask you for a favor or two of their own before they allow you access to their more valued fighters.{newline}Naturally, you may also find more unique characters in the taverns of Calradia. However, these tend to favor more established clans.", null);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000EAFC File Offset: 0x0000CCFC
		private TextObject _goldGoalLogText
		{
			get
			{
				return new TextObject("{=bXYFXLgg}Increase your denars by 1000", null);
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000EB09 File Offset: 0x0000CD09
		private TextObject _partySizeGoalLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=b6hQWKHe}Grow your party to {PARTY_SIZE} men", null);
				textObject.SetTextVariable("PARTY_SIZE", RebuildPlayerClanQuest._partySizeGoal);
				return textObject;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000EB27 File Offset: 0x0000CD27
		private TextObject _clanTierGoalLogText
		{
			get
			{
				return new TextObject("{=RbXiEdXk}Reach Clan Tier 1", null);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000EB34 File Offset: 0x0000CD34
		private TextObject _hireCompanionGoalLogText
		{
			get
			{
				return new TextObject("{=e8Tjf8Ph}Hire 1 Companion", null);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000EB41 File Offset: 0x0000CD41
		private TextObject _successLogText
		{
			get
			{
				return new TextObject("{=eJX7rhch}You have successfully rebuilt your clan.", null);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000EB4E File Offset: 0x0000CD4E
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=bESRdcRo}Establish Your Clan", null);
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000EB5B File Offset: 0x0000CD5B
		public RebuildPlayerClanQuest() : base("rebuild_player_clan_storymode_quest", null, CampaignTime.Never)
		{
			this._finishQuest = false;
			this.SetDialogs();
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000EB7B File Offset: 0x0000CD7B
		protected override void InitializeQuestOnGameLoad()
		{
			this.SetDialogs();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000EB84 File Offset: 0x0000CD84
		protected override void RegisterEvents()
		{
			CampaignEvents.HeroOrPartyTradedGold.AddNonSerializedListener(this, new Action<ValueTuple<Hero, PartyBase>, ValueTuple<Hero, PartyBase>, ValueTuple<int, string>, bool>(this.HeroOrPartyTradedGold));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, Hero, CharacterObject, int>(this.OnTroopRecruited));
			CampaignEvents.RenownGained.AddNonSerializedListener(this, new Action<Hero, int, bool>(this.OnRenownGained));
			CampaignEvents.NewCompanionAdded.AddNonSerializedListener(this, new Action<Hero>(this.OnNewCompanionAdded));
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000EC34 File Offset: 0x0000CE34
		protected override void OnStartQuest()
		{
			base.AddLog(this._startQuestLogText, true);
			this._goldGoalLog = base.AddDiscreteLog(this._goldGoalLogText, new TextObject("{=hYgmzZJX}Denars", null), Hero.MainHero.Gold, 2000, null, true);
			this._partySizeGoalLog = base.AddDiscreteLog(this._partySizeGoalLogText, new TextObject("{=DO4PE3Oo}Current Party Size", null), 1, RebuildPlayerClanQuest._partySizeGoal, null, true);
			this._clanTierGoalLog = base.AddDiscreteLog(this._clanTierGoalLogText, new TextObject("{=aZxHIra4}Renown", null), (int)Clan.PlayerClan.Renown, 50, null, true);
			this._hireCompanionGoalLog = base.AddDiscreteLog(this._hireCompanionGoalLogText, new TextObject("{=VLD5416o}Companion Hired", null), 0, 1, null, true);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000ECEF File Offset: 0x0000CEEF
		protected override void OnCompleteWithSuccess()
		{
			GainRenownAction.Apply(Hero.MainHero, 25f, false);
			base.AddLog(this._successLogText, false);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000ED0F File Offset: 0x0000CF0F
		protected override void SetDialogs()
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000ED11 File Offset: 0x0000CF11
		private void HeroOrPartyTradedGold(ValueTuple<Hero, PartyBase> giver, ValueTuple<Hero, PartyBase> recipient, ValueTuple<int, string> goldAmount, bool showNotification)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000ED19 File Offset: 0x0000CF19
		protected override void HourlyTick()
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000ED21 File Offset: 0x0000CF21
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000ED29 File Offset: 0x0000CF29
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000ED31 File Offset: 0x0000CF31
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000ED39 File Offset: 0x0000CF39
		private void OnTroopRecruited(Hero recruiterHero, Settlement recruitmentSettlement, Hero recruitmentSource, CharacterObject troop, int amount)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000ED41 File Offset: 0x0000CF41
		private void OnRenownGained(Hero hero, int gainedRenown, bool doNotNotify)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000ED49 File Offset: 0x0000CF49
		private void OnNewCompanionAdded(Hero newCompanion)
		{
			this.UpdateProgresses();
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000ED54 File Offset: 0x0000CF54
		private void UpdateProgresses()
		{
			this._goldGoalLog.UpdateCurrentProgress((Hero.MainHero.Gold > 2000) ? 2000 : Hero.MainHero.Gold);
			this._partySizeGoalLog.UpdateCurrentProgress((PartyBase.MainParty.MemberRoster.TotalManCount > RebuildPlayerClanQuest._partySizeGoal) ? RebuildPlayerClanQuest._partySizeGoal : PartyBase.MainParty.MemberRoster.TotalManCount);
			this._clanTierGoalLog.UpdateCurrentProgress((Clan.PlayerClan.Renown > 50f) ? 50 : ((int)Clan.PlayerClan.Renown));
			this._hireCompanionGoalLog.UpdateCurrentProgress((Clan.PlayerClan.Companions.Count > 1) ? 1 : Clan.PlayerClan.Companions.Count);
			if (this._goldGoalLog.CurrentProgress >= 2000 && this._partySizeGoalLog.CurrentProgress >= RebuildPlayerClanQuest._partySizeGoal && this._clanTierGoalLog.CurrentProgress >= 50 && this._hireCompanionGoalLog.CurrentProgress >= 1 && !this._finishQuest)
			{
				this._finishQuest = true;
				base.CompleteQuestWithSuccess();
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000EE75 File Offset: 0x0000D075
		internal static void AutoGeneratedStaticCollectObjectsRebuildPlayerClanQuest(object o, List<object> collectedObjects)
		{
			((RebuildPlayerClanQuest)o).AutoGeneratedInstanceCollectObjects(collectedObjects);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000EE83 File Offset: 0x0000D083
		protected override void AutoGeneratedInstanceCollectObjects(List<object> collectedObjects)
		{
			base.AutoGeneratedInstanceCollectObjects(collectedObjects);
			collectedObjects.Add(this._goldGoalLog);
			collectedObjects.Add(this._partySizeGoalLog);
			collectedObjects.Add(this._clanTierGoalLog);
			collectedObjects.Add(this._hireCompanionGoalLog);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000EEBC File Offset: 0x0000D0BC
		internal static object AutoGeneratedGetMemberValue_goldGoalLog(object o)
		{
			return ((RebuildPlayerClanQuest)o)._goldGoalLog;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000EEC9 File Offset: 0x0000D0C9
		internal static object AutoGeneratedGetMemberValue_partySizeGoalLog(object o)
		{
			return ((RebuildPlayerClanQuest)o)._partySizeGoalLog;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000EED6 File Offset: 0x0000D0D6
		internal static object AutoGeneratedGetMemberValue_clanTierGoalLog(object o)
		{
			return ((RebuildPlayerClanQuest)o)._clanTierGoalLog;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000EEE3 File Offset: 0x0000D0E3
		internal static object AutoGeneratedGetMemberValue_hireCompanionGoalLog(object o)
		{
			return ((RebuildPlayerClanQuest)o)._hireCompanionGoalLog;
		}

		// Token: 0x040000DA RID: 218
		private const int GoldGoal = 2000;

		// Token: 0x040000DB RID: 219
		private const int ClanTierRenownGoal = 50;

		// Token: 0x040000DC RID: 220
		private const int RenownReward = 25;

		// Token: 0x040000DD RID: 221
		private const int HiredCompanionGoal = 1;

		// Token: 0x040000DE RID: 222
		private bool _finishQuest;

		// Token: 0x040000DF RID: 223
		[SaveableField(1)]
		private JournalLog _goldGoalLog;

		// Token: 0x040000E0 RID: 224
		[SaveableField(2)]
		private JournalLog _partySizeGoalLog;

		// Token: 0x040000E1 RID: 225
		[SaveableField(3)]
		private JournalLog _clanTierGoalLog;

		// Token: 0x040000E2 RID: 226
		[SaveableField(4)]
		private JournalLog _hireCompanionGoalLog;
	}
}
