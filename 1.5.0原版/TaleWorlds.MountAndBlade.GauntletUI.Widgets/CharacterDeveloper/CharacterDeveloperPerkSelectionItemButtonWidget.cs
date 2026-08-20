using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x0200017D RID: 381
	public class CharacterDeveloperPerkSelectionItemButtonWidget : ButtonWidget
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x00036578 File Offset: 0x00034778
		// (set) Token: 0x060013E5 RID: 5093 RVA: 0x00036580 File Offset: 0x00034780
		public Widget PerkSelectionIndicatorWidget { get; set; }

		// Token: 0x060013E6 RID: 5094 RVA: 0x00036589 File Offset: 0x00034789
		public CharacterDeveloperPerkSelectionItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x00036594 File Offset: 0x00034794
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.PerkSelectionIndicatorWidget != null)
			{
				if (base.ParentWidget.ChildCount == 1)
				{
					this.PerkSelectionIndicatorWidget.VerticalAlignment = VerticalAlignment.Center;
					return;
				}
				this.PerkSelectionIndicatorWidget.VerticalAlignment = ((base.GetSiblingIndex() % 2 == 0) ? VerticalAlignment.Bottom : VerticalAlignment.Top);
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x000365E4 File Offset: 0x000347E4
		protected override void OnHoverBegin()
		{
			base.OnHoverBegin();
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x000365EC File Offset: 0x000347EC
		protected override void OnHoverEnd()
		{
			base.OnHoverEnd();
		}
	}
}
