using System;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameMenus
{
	// Token: 0x020000F0 RID: 240
	public class MenuCallbackArgs
	{
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x00065D3D File Offset: 0x00063F3D
		// (set) Token: 0x06001656 RID: 5718 RVA: 0x00065D45 File Offset: 0x00063F45
		public MenuContext MenuContext { get; private set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x00065D4E File Offset: 0x00063F4E
		// (set) Token: 0x06001658 RID: 5720 RVA: 0x00065D56 File Offset: 0x00063F56
		public MapState MapState { get; private set; }

		// Token: 0x06001659 RID: 5721 RVA: 0x00065D5F File Offset: 0x00063F5F
		public MenuCallbackArgs(MenuContext menuContext, TextObject text)
		{
			this.MenuContext = menuContext;
			this.Text = text;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00065D7C File Offset: 0x00063F7C
		public MenuCallbackArgs(MapState mapState, TextObject text)
		{
			this.MapState = mapState;
			this.Text = text;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00065D99 File Offset: 0x00063F99
		public MenuCallbackArgs(MapState mapState, TextObject text, float dt)
		{
			this.MapState = mapState;
			this.Text = text;
			this.DeltaTime = dt;
		}

		// Token: 0x04000751 RID: 1873
		public float DeltaTime;

		// Token: 0x04000752 RID: 1874
		public bool IsEnabled = true;

		// Token: 0x04000753 RID: 1875
		public TextObject Text;

		// Token: 0x04000754 RID: 1876
		public TextObject Tooltip;

		// Token: 0x04000755 RID: 1877
		public GameMenuOption.IssueQuestFlags OptionQuestData;

		// Token: 0x04000756 RID: 1878
		public GameMenuOption.LeaveType optionLeaveType;

		// Token: 0x04000757 RID: 1879
		public TextObject MenuTitle;
	}
}
