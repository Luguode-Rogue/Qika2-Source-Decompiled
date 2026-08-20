using System;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameMenus
{
	// Token: 0x020000EF RID: 239
	public class GameMenuOption
	{
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x00065B41 File Offset: 0x00063D41
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x00065B49 File Offset: 0x00063D49
		public GameMenu.MenuAndOptionType Type { get; private set; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x00065B52 File Offset: 0x00063D52
		// (set) Token: 0x0600163C RID: 5692 RVA: 0x00065B5A File Offset: 0x00063D5A
		public GameMenuOption.LeaveType OptionLeaveType { get; set; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00065B63 File Offset: 0x00063D63
		// (set) Token: 0x0600163E RID: 5694 RVA: 0x00065B6B File Offset: 0x00063D6B
		public GameMenuOption.IssueQuestFlags OptionQuestData { get; set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x00065B74 File Offset: 0x00063D74
		// (set) Token: 0x06001640 RID: 5696 RVA: 0x00065B7C File Offset: 0x00063D7C
		public string IdString { get; private set; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001641 RID: 5697 RVA: 0x00065B85 File Offset: 0x00063D85
		// (set) Token: 0x06001642 RID: 5698 RVA: 0x00065B8D File Offset: 0x00063D8D
		public TextObject Text { get; private set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001643 RID: 5699 RVA: 0x00065B96 File Offset: 0x00063D96
		// (set) Token: 0x06001644 RID: 5700 RVA: 0x00065B9E File Offset: 0x00063D9E
		public TextObject Text2 { get; private set; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x00065BA7 File Offset: 0x00063DA7
		// (set) Token: 0x06001646 RID: 5702 RVA: 0x00065BAF File Offset: 0x00063DAF
		public TextObject Tooltip { get; private set; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x00065BB8 File Offset: 0x00063DB8
		// (set) Token: 0x06001648 RID: 5704 RVA: 0x00065BC0 File Offset: 0x00063DC0
		public bool IsLeave { get; private set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x00065BC9 File Offset: 0x00063DC9
		// (set) Token: 0x0600164A RID: 5706 RVA: 0x00065BD1 File Offset: 0x00063DD1
		public bool IsRepeatable { get; private set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x00065BDA File Offset: 0x00063DDA
		// (set) Token: 0x0600164C RID: 5708 RVA: 0x00065BE2 File Offset: 0x00063DE2
		public bool IsEnabled { get; private set; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x00065BEB File Offset: 0x00063DEB
		// (set) Token: 0x0600164E RID: 5710 RVA: 0x00065BF3 File Offset: 0x00063DF3
		public object RelatedObject { get; private set; }

		// Token: 0x0600164F RID: 5711 RVA: 0x00065BFC File Offset: 0x00063DFC
		internal GameMenuOption()
		{
			this.Text = null;
			this.Tooltip = null;
			this.IsEnabled = true;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00065C1C File Offset: 0x00063E1C
		public GameMenuOption(GameMenu.MenuAndOptionType type, string idString, TextObject text, TextObject text2, GameMenuOption.OnConditionDelegate condition, GameMenuOption.OnConsequenceDelegate consequence, bool isLeave = false, bool isRepeatable = false, object relatedObject = null)
		{
			this.Type = type;
			this.IdString = idString;
			this.Text = text;
			this.Text2 = text2;
			this.OnCondition = condition;
			this.OnConsequence = consequence;
			this.Tooltip = null;
			this.IsRepeatable = isRepeatable;
			this.IsEnabled = true;
			this.IsLeave = isLeave;
			this.RelatedObject = relatedObject;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00065C84 File Offset: 0x00063E84
		public bool GetConditionsHold(Game game, MenuContext menuContext)
		{
			if (this.OnCondition != null)
			{
				MenuCallbackArgs menuCallbackArgs = new MenuCallbackArgs(menuContext, this.Text);
				bool result = this.OnCondition(menuCallbackArgs);
				this.IsEnabled = menuCallbackArgs.IsEnabled;
				this.Tooltip = menuCallbackArgs.Tooltip;
				this.OptionQuestData = menuCallbackArgs.OptionQuestData;
				this.OptionLeaveType = menuCallbackArgs.optionLeaveType;
				return result;
			}
			return true;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00065CE4 File Offset: 0x00063EE4
		public void RunConsequence(MenuContext menuContext)
		{
			if (this.OnConsequence != null)
			{
				MenuCallbackArgs args = new MenuCallbackArgs(menuContext, this.Text);
				this.OnConsequence(args);
			}
			menuContext.OnConsequence(this);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00065D19 File Offset: 0x00063F19
		public void SetEnable(bool isEnable)
		{
			this.IsEnabled = isEnable;
		}

		// Token: 0x04000743 RID: 1859
		public static GameMenuOption.IssueQuestFlags[] IssueQuestFlagsValues = (GameMenuOption.IssueQuestFlags[])Enum.GetValues(typeof(GameMenuOption.IssueQuestFlags));

		// Token: 0x0400074B RID: 1867
		public GameMenuOption.OnConditionDelegate OnCondition;

		// Token: 0x0400074C RID: 1868
		public GameMenuOption.OnConsequenceDelegate OnConsequence;

		// Token: 0x02000591 RID: 1425
		// (Invoke) Token: 0x060050BD RID: 20669
		public delegate bool OnConditionDelegate(MenuCallbackArgs args);

		// Token: 0x02000592 RID: 1426
		// (Invoke) Token: 0x060050C1 RID: 20673
		public delegate void OnConsequenceDelegate(MenuCallbackArgs args);

		// Token: 0x02000593 RID: 1427
		public enum LeaveType
		{
			// Token: 0x04001829 RID: 6185
			Default,
			// Token: 0x0400182A RID: 6186
			Mission,
			// Token: 0x0400182B RID: 6187
			Submenu,
			// Token: 0x0400182C RID: 6188
			BribeAndEscape,
			// Token: 0x0400182D RID: 6189
			Escape,
			// Token: 0x0400182E RID: 6190
			Craft,
			// Token: 0x0400182F RID: 6191
			ForceToGiveGoods,
			// Token: 0x04001830 RID: 6192
			ForceToGiveTroops,
			// Token: 0x04001831 RID: 6193
			Bribe,
			// Token: 0x04001832 RID: 6194
			LeaveTroopsAndFlee,
			// Token: 0x04001833 RID: 6195
			OrderTroopsToAttack,
			// Token: 0x04001834 RID: 6196
			Raid,
			// Token: 0x04001835 RID: 6197
			HostileAction,
			// Token: 0x04001836 RID: 6198
			Recruit,
			// Token: 0x04001837 RID: 6199
			Trade,
			// Token: 0x04001838 RID: 6200
			Wait,
			// Token: 0x04001839 RID: 6201
			Leave,
			// Token: 0x0400183A RID: 6202
			Continue,
			// Token: 0x0400183B RID: 6203
			Manage,
			// Token: 0x0400183C RID: 6204
			TroopSelection,
			// Token: 0x0400183D RID: 6205
			WaitQuest,
			// Token: 0x0400183E RID: 6206
			Surrender,
			// Token: 0x0400183F RID: 6207
			Conversation,
			// Token: 0x04001840 RID: 6208
			DefendAction,
			// Token: 0x04001841 RID: 6209
			Devastate,
			// Token: 0x04001842 RID: 6210
			Pillage,
			// Token: 0x04001843 RID: 6211
			ShowMercy,
			// Token: 0x04001844 RID: 6212
			Leaderboard,
			// Token: 0x04001845 RID: 6213
			OpenStash,
			// Token: 0x04001846 RID: 6214
			ManageGarrison,
			// Token: 0x04001847 RID: 6215
			StagePrisonBreak,
			// Token: 0x04001848 RID: 6216
			ManagePrisoners,
			// Token: 0x04001849 RID: 6217
			Ransom,
			// Token: 0x0400184A RID: 6218
			PracticeFight,
			// Token: 0x0400184B RID: 6219
			BesiegeTown,
			// Token: 0x0400184C RID: 6220
			SneakIn,
			// Token: 0x0400184D RID: 6221
			LeadAssault,
			// Token: 0x0400184E RID: 6222
			DonateTroops,
			// Token: 0x0400184F RID: 6223
			DonatePrisoners,
			// Token: 0x04001850 RID: 6224
			SiegeAmbush,
			// Token: 0x04001851 RID: 6225
			Warehouse,
			// Token: 0x04001852 RID: 6226
			VisitPort,
			// Token: 0x04001853 RID: 6227
			VisitTown,
			// Token: 0x04001854 RID: 6228
			SetSail,
			// Token: 0x04001855 RID: 6229
			ManageFleet,
			// Token: 0x04001856 RID: 6230
			CallFleet,
			// Token: 0x04001857 RID: 6231
			OrderShipsToAttack,
			// Token: 0x04001858 RID: 6232
			RepairShips,
			// Token: 0x04001859 RID: 6233
			TakeFerry
		}

		// Token: 0x02000594 RID: 1428
		[Flags]
		public enum IssueQuestFlags
		{
			// Token: 0x0400185B RID: 6235
			None = 0,
			// Token: 0x0400185C RID: 6236
			AvailableIssue = 1,
			// Token: 0x0400185D RID: 6237
			ActiveIssue = 2,
			// Token: 0x0400185E RID: 6238
			ActiveStoryQuest = 4,
			// Token: 0x0400185F RID: 6239
			TrackedIssue = 8,
			// Token: 0x04001860 RID: 6240
			TrackedStoryQuest = 16
		}
	}
}
