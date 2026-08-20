using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000EE RID: 238
	public class OrderOfBattleFormationMarkerBrushWidget : BrushWidget
	{
		// Token: 0x06000C48 RID: 3144 RVA: 0x00021AF6 File Offset: 0x0001FCF6
		public OrderOfBattleFormationMarkerBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00021B00 File Offset: 0x0001FD00
		protected override void OnUpdate(float dt)
		{
			base.IsVisible = (this.IsAvailable && this.WSign > 0);
			if (base.IsVisible)
			{
				base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
				base.ScaledPositionYOffset = this.Position.y - base.Size.Y / 2f;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00021B75 File Offset: 0x0001FD75
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x00021B7D File Offset: 0x0001FD7D
		[Editor(false)]
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (value != this._position)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00021BA0 File Offset: 0x0001FDA0
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x00021BA8 File Offset: 0x0001FDA8
		[Editor(false)]
		public bool IsAvailable
		{
			get
			{
				return this._isAvailable;
			}
			set
			{
				if (value != this._isAvailable)
				{
					this._isAvailable = value;
					base.OnPropertyChanged(value, "IsAvailable");
				}
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00021BC6 File Offset: 0x0001FDC6
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x00021BCE File Offset: 0x0001FDCE
		[Editor(false)]
		public bool IsTracked
		{
			get
			{
				return this._isTracked;
			}
			set
			{
				if (value != this._isTracked)
				{
					this._isTracked = value;
					base.OnPropertyChanged(value, "IsTracked");
				}
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00021BEC File Offset: 0x0001FDEC
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x00021BF4 File Offset: 0x0001FDF4
		[Editor(false)]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (this._wSign != value)
				{
					this._wSign = value;
					base.OnPropertyChanged(value, "WSign");
				}
			}
		}

		// Token: 0x0400058A RID: 1418
		private Vec2 _position;

		// Token: 0x0400058B RID: 1419
		private bool _isAvailable;

		// Token: 0x0400058C RID: 1420
		private bool _isTracked;

		// Token: 0x0400058D RID: 1421
		private int _wSign;
	}
}
