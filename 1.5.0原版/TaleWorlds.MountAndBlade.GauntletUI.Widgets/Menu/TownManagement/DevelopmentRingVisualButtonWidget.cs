using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x0200010C RID: 268
	public class DevelopmentRingVisualButtonWidget : ButtonWidget
	{
		// Token: 0x06000E50 RID: 3664 RVA: 0x000279F7 File Offset: 0x00025BF7
		public DevelopmentRingVisualButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00027A00 File Offset: 0x00025C00
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!base.IsSelected)
			{
				this.SetState(base.ParentWidget.CurrentState);
				return;
			}
			this.SetState("Selected");
		}
	}
}
