using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000DD RID: 221
	public class DisguiseMarkerBrushWidget : BrushWidget
	{
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0001FD35 File Offset: 0x0001DF35
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x0001FD3D File Offset: 0x0001DF3D
		public Vec2 Position { get; set; }

		// Token: 0x06000B63 RID: 2915 RVA: 0x0001FD46 File Offset: 0x0001DF46
		public DisguiseMarkerBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0001FD50 File Offset: 0x0001DF50
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			base.ScaledPositionYOffset = this.Position.y - base.Size.Y / 2f;
			base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0001FDAA File Offset: 0x0001DFAA
		private void UpdateState()
		{
			this.SetState(this.OffenseTypeIdentifier);
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0001FDB8 File Offset: 0x0001DFB8
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x0001FDC0 File Offset: 0x0001DFC0
		public string OffenseTypeIdentifier
		{
			get
			{
				return this._offenseTypeIdentifier;
			}
			set
			{
				if (value != this._offenseTypeIdentifier)
				{
					this._offenseTypeIdentifier = value;
					base.OnPropertyChanged<string>(value, "OffenseTypeIdentifier");
					this.UpdateState();
				}
			}
		}

		// Token: 0x04000524 RID: 1316
		private string _offenseTypeIdentifier;
	}
}
