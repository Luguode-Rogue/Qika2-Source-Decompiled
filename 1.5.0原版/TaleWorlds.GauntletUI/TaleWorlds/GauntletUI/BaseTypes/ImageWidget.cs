using System;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x0200005B RID: 91
	public class ImageWidget : BrushWidget
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001AC77 File Offset: 0x00018E77
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001AC7F File Offset: 0x00018E7F
		public bool OverrideDefaultStateSwitchingEnabled { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001AC88 File Offset: 0x00018E88
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001AC93 File Offset: 0x00018E93
		public bool OverrideDefaultStateSwitchingDisabled
		{
			get
			{
				return !this.OverrideDefaultStateSwitchingEnabled;
			}
			set
			{
				if (value != !this.OverrideDefaultStateSwitchingEnabled)
				{
					this.OverrideDefaultStateSwitchingEnabled = !value;
				}
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001ACAB File Offset: 0x00018EAB
		public ImageWidget(UIContext context) : base(context)
		{
			base.AddState("Pressed");
			base.AddState("Hovered");
			base.AddState("Disabled");
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001ACD8 File Offset: 0x00018ED8
		protected override void RefreshState()
		{
			if (!this.OverrideDefaultStateSwitchingEnabled)
			{
				if (base.IsDisabled)
				{
					this.SetState("Disabled");
				}
				else if (base.IsPressed)
				{
					this.SetState("Pressed");
				}
				else if (base.IsHovered)
				{
					this.SetState("Hovered");
				}
				else
				{
					this.SetState("Default");
				}
			}
			base.RefreshState();
		}
	}
}
