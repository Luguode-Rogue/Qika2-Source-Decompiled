using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.Radial
{
	// Token: 0x020000E6 RID: 230
	public class MissionRadialButtonWidget : ButtonWidget
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00020FDB File Offset: 0x0001F1DB
		public MissionRadialButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00020FE4 File Offset: 0x0001F1E4
		public void ExecuteFocused()
		{
			if (base.IsDisabled)
			{
				this.SetState("DisabledSelected");
			}
			base.EventFired("OnFocused", Array.Empty<object>());
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00021009 File Offset: 0x0001F209
		public void ExecuteUnfocused()
		{
			if (base.IsDisabled)
			{
				this.SetState("Disabled");
				return;
			}
			this.SetState("Default");
		}
	}
}
