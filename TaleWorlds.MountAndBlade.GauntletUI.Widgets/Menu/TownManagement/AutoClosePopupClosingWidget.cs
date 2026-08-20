using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x02000105 RID: 261
	public class AutoClosePopupClosingWidget : Widget
	{
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00026623 File Offset: 0x00024823
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0002662B File Offset: 0x0002482B
		public Widget Target { get; set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00026634 File Offset: 0x00024834
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0002663C File Offset: 0x0002483C
		public bool IncludeChildren { get; set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00026645 File Offset: 0x00024845
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x0002664D File Offset: 0x0002484D
		public bool IncludeTarget { get; set; }

		// Token: 0x06000DFC RID: 3580 RVA: 0x00026656 File Offset: 0x00024856
		public AutoClosePopupClosingWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00026660 File Offset: 0x00024860
		public bool ShouldClosePopup()
		{
			if (this.IncludeTarget && base.EventManager.LatestMouseUpWidget == this.Target)
			{
				return true;
			}
			if (this.IncludeChildren)
			{
				Widget target = this.Target;
				return target != null && target.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget);
			}
			return false;
		}
	}
}
