using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000162 RID: 354
	public class CardSelectionPopupButtonWidget : ButtonWidget
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x00033944 File Offset: 0x00031B44
		// (set) Token: 0x060012B8 RID: 4792 RVA: 0x0003394C File Offset: 0x00031B4C
		public CircularAutoScrollablePanelWidget PropertiesContainer { get; set; }

		// Token: 0x060012B9 RID: 4793 RVA: 0x00033955 File Offset: 0x00031B55
		public CardSelectionPopupButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0003395E File Offset: 0x00031B5E
		public override void SetState(string stateName)
		{
			base.SetState(stateName);
			CircularAutoScrollablePanelWidget propertiesContainer = this.PropertiesContainer;
			if (propertiesContainer == null)
			{
				return;
			}
			propertiesContainer.SetState(stateName);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00033978 File Offset: 0x00031B78
		protected override void OnHoverBegin()
		{
			base.OnHoverBegin();
			CircularAutoScrollablePanelWidget propertiesContainer = this.PropertiesContainer;
			if (propertiesContainer == null)
			{
				return;
			}
			propertiesContainer.SetHoverBegin();
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00033990 File Offset: 0x00031B90
		protected override void OnHoverEnd()
		{
			base.OnHoverEnd();
			CircularAutoScrollablePanelWidget propertiesContainer = this.PropertiesContainer;
			if (propertiesContainer == null)
			{
				return;
			}
			propertiesContainer.SetHoverEnd();
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x000339A8 File Offset: 0x00031BA8
		protected override void OnMouseScroll()
		{
			base.OnMouseScroll();
			CircularAutoScrollablePanelWidget propertiesContainer = this.PropertiesContainer;
			if (propertiesContainer == null)
			{
				return;
			}
			propertiesContainer.SetScrollMouse();
		}
	}
}
