using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000139 RID: 313
	public class InventoryCenterPanelWidget : Widget
	{
		// Token: 0x06001052 RID: 4178 RVA: 0x0002CC78 File Offset: 0x0002AE78
		public InventoryCenterPanelWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0002CC81 File Offset: 0x0002AE81
		protected override bool OnPreviewDragBegin()
		{
			return false;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0002CC84 File Offset: 0x0002AE84
		protected override bool OnPreviewDrop()
		{
			return true;
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0002CC87 File Offset: 0x0002AE87
		protected override bool OnPreviewDragHover()
		{
			return false;
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0002CC8A File Offset: 0x0002AE8A
		protected override bool OnPreviewMouseMove()
		{
			return false;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0002CC8D File Offset: 0x0002AE8D
		protected override bool OnPreviewMousePressed()
		{
			return false;
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0002CC90 File Offset: 0x0002AE90
		protected override bool OnPreviewMouseReleased()
		{
			return false;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0002CC93 File Offset: 0x0002AE93
		protected override bool OnPreviewMouseScroll()
		{
			return false;
		}
	}
}
