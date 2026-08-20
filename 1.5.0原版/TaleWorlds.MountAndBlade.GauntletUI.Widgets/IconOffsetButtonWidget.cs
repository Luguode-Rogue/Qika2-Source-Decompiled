using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000027 RID: 39
	public class IconOffsetButtonWidget : IconBrushWidget
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000770D File Offset: 0x0000590D
		// (set) Token: 0x060001FF RID: 511 RVA: 0x00007715 File Offset: 0x00005915
		public int NormalXOffset { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000771E File Offset: 0x0000591E
		// (set) Token: 0x06000201 RID: 513 RVA: 0x00007726 File Offset: 0x00005926
		public int NormalYOffset { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000772F File Offset: 0x0000592F
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00007737 File Offset: 0x00005937
		public int PressedXOffset { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00007740 File Offset: 0x00005940
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00007748 File Offset: 0x00005948
		public int PressedYOffset { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00007751 File Offset: 0x00005951
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00007759 File Offset: 0x00005959
		public Widget ButtonIcon { get; set; }

		// Token: 0x06000208 RID: 520 RVA: 0x00007762 File Offset: 0x00005962
		public IconOffsetButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000776C File Offset: 0x0000596C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			Brush iconBrush = base.IconBrush;
			BrushLayer brushLayer = (iconBrush != null) ? iconBrush.GetLayer(base.IconID) : null;
			if (((brushLayer != null) ? brushLayer.Sprite : null) != null)
			{
				base.SuggestedWidth = (float)brushLayer.Sprite.Width;
				base.SuggestedHeight = (float)brushLayer.Sprite.Height;
			}
			if (this.ButtonIcon != null)
			{
				if (base.IsPressed || base.IsSelected)
				{
					this.ButtonIcon.PositionYOffset = (float)this.PressedYOffset;
					this.ButtonIcon.PositionXOffset = (float)this.PressedXOffset;
					return;
				}
				this.ButtonIcon.PositionYOffset = (float)this.NormalYOffset;
				this.ButtonIcon.PositionXOffset = (float)this.NormalXOffset;
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000782C File Offset: 0x00005A2C
		protected override void RefreshState()
		{
			if (base.IsSelected)
			{
				this.SetState("Selected");
				return;
			}
			if (base.IsDisabled)
			{
				this.SetState("Disabled");
				return;
			}
			if (base.IsPressed)
			{
				this.SetState("Pressed");
				return;
			}
			if (base.IsHovered)
			{
				this.SetState("Hovered");
				return;
			}
			this.SetState("Default");
		}
	}
}
