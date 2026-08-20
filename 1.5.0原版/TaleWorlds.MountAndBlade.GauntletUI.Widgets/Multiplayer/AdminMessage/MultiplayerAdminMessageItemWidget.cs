using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.AdminMessage
{
	// Token: 0x020000D1 RID: 209
	public class MultiplayerAdminMessageItemWidget : Widget
	{
		// Token: 0x06000AD3 RID: 2771 RVA: 0x0001E60C File Offset: 0x0001C80C
		public MultiplayerAdminMessageItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0001E615 File Offset: 0x0001C815
		public void Remove()
		{
			base.EventFired("Remove", Array.Empty<object>());
		}
	}
}
