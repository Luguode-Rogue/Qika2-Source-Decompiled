using System;
using TaleWorlds.GauntletUI;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x0200013C RID: 316
	public class InventoryImageIdentifierWidget : ImageIdentifierWidget
	{
		// Token: 0x06001070 RID: 4208 RVA: 0x0002D11B File Offset: 0x0002B31B
		public InventoryImageIdentifierWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0002D124 File Offset: 0x0002B324
		public void SetRenderRequestedPreviousFrame(bool isRequested)
		{
			this._isRenderRequestedPreviousFrame = (isRequested && base.IsRecursivelyVisible() && base.EventManager.AreaRectangle.IsCollide(this.AreaRect));
		}
	}
}
