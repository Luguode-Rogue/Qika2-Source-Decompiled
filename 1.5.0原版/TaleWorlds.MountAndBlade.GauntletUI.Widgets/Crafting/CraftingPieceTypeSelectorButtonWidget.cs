using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000169 RID: 361
	public class CraftingPieceTypeSelectorButtonWidget : ButtonWidget
	{
		// Token: 0x06001317 RID: 4887 RVA: 0x0003434C File Offset: 0x0003254C
		public CraftingPieceTypeSelectorButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00034355 File Offset: 0x00032555
		public override void SetState(string stateName)
		{
			base.SetState(stateName);
			Widget visualsWidget = this.VisualsWidget;
			if (visualsWidget == null)
			{
				return;
			}
			visualsWidget.SetState(stateName);
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x0003436F File Offset: 0x0003256F
		// (set) Token: 0x0600131A RID: 4890 RVA: 0x00034377 File Offset: 0x00032577
		public Widget VisualsWidget
		{
			get
			{
				return this._visualsWidget;
			}
			set
			{
				if (value != this._visualsWidget)
				{
					this._visualsWidget = value;
				}
			}
		}

		// Token: 0x040008A8 RID: 2216
		private Widget _visualsWidget;
	}
}
