using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CustomBattle
{
	// Token: 0x0200015E RID: 350
	public class CustomBattleSliderLockButtonWidget : ButtonWidget
	{
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x000333C7 File Offset: 0x000315C7
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x000333CF File Offset: 0x000315CF
		public Brush LockOpenedBrush { get; set; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x000333D8 File Offset: 0x000315D8
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x000333E0 File Offset: 0x000315E0
		public Brush LockClosedBrush { get; set; }

		// Token: 0x06001295 RID: 4757 RVA: 0x000333E9 File Offset: 0x000315E9
		public CustomBattleSliderLockButtonWidget(UIContext context) : base(context)
		{
			base.boolPropertyChanged += this.CustomBattleSliderLockButtonWidget_PropertyChanged;
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00033404 File Offset: 0x00031604
		private void CustomBattleSliderLockButtonWidget_PropertyChanged(PropertyOwnerObject widget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsSelected")
			{
				base.Brush = (propertyValue ? this.LockClosedBrush : this.LockOpenedBrush);
			}
		}
	}
}
