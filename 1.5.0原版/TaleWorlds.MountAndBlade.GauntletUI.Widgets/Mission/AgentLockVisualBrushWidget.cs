using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D6 RID: 214
	public class AgentLockVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000AFC RID: 2812 RVA: 0x0001EF12 File Offset: 0x0001D112
		public AgentLockVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0001EF24 File Offset: 0x0001D124
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			base.ScaledPositionXOffset = this.Position.X - base.Size.X / 2f;
			base.ScaledPositionYOffset = this.Position.Y - base.Size.Y / 2f;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0001EF84 File Offset: 0x0001D184
		private void UpdateVisualState(int lockState)
		{
			if (lockState == 0)
			{
				this.SetState("Possible");
				return;
			}
			if (lockState != 1)
			{
				return;
			}
			this.SetState("Active");
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0001EFA5 File Offset: 0x0001D1A5
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		[Editor(false)]
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0001EFD0 File Offset: 0x0001D1D0
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x0001EFD8 File Offset: 0x0001D1D8
		[Editor(false)]
		public int LockState
		{
			get
			{
				return this._lockState;
			}
			set
			{
				if (this._lockState != value)
				{
					this._lockState = value;
					base.OnPropertyChanged(value, "LockState");
					this.UpdateVisualState(value);
				}
			}
		}

		// Token: 0x040004FB RID: 1275
		private Vec2 _position;

		// Token: 0x040004FC RID: 1276
		private int _lockState = -1;
	}
}
