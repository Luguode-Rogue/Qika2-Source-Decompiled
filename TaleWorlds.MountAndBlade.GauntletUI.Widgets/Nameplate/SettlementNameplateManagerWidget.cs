using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate
{
	// Token: 0x02000082 RID: 130
	public class SettlementNameplateManagerWidget : Widget
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x00015515 File Offset: 0x00013715
		public SettlementNameplateManagerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00015534 File Offset: 0x00013734
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			this._visibleNameplates.Clear();
			for (int i = 0; i < this._allChildrenNameplates.Count; i++)
			{
				SettlementNameplateWidget settlementNameplateWidget = this._allChildrenNameplates[i];
				if (settlementNameplateWidget != null && settlementNameplateWidget.IsVisibleOnMap)
				{
					this._visibleNameplates.Add(settlementNameplateWidget);
				}
			}
			this._visibleNameplates.Sort();
			for (int j = 0; j < this._visibleNameplates.Count; j++)
			{
				SettlementNameplateWidget settlementNameplateWidget2 = this._visibleNameplates[j];
				settlementNameplateWidget2.DisableRender = false;
				settlementNameplateWidget2.Render(twoDimensionContext, drawContext);
				settlementNameplateWidget2.DisableRender = true;
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000155C8 File Offset: 0x000137C8
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			child.DisableRender = true;
			this._allChildrenNameplates.Add(child as SettlementNameplateWidget);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000155E9 File Offset: 0x000137E9
		protected override void OnBeforeChildRemoved(Widget child)
		{
			base.OnBeforeChildRemoved(child);
			this._allChildrenNameplates.Remove(child as SettlementNameplateWidget);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00015604 File Offset: 0x00013804
		protected override void OnDisconnectedFromRoot()
		{
			base.OnDisconnectedFromRoot();
			this._allChildrenNameplates.Clear();
			this._allChildrenNameplates = null;
		}

		// Token: 0x04000329 RID: 809
		private readonly List<SettlementNameplateWidget> _visibleNameplates = new List<SettlementNameplateWidget>();

		// Token: 0x0400032A RID: 810
		private List<SettlementNameplateWidget> _allChildrenNameplates = new List<SettlementNameplateWidget>();
	}
}
