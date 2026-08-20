using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapEvents
{
	// Token: 0x02000125 RID: 293
	public class MapEventVisualItemWidget : Widget
	{
		// Token: 0x06000F7F RID: 3967 RVA: 0x0002B01A File Offset: 0x0002921A
		public MapEventVisualItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0002B023 File Offset: 0x00029223
		protected override void OnParallelUpdate(float dt)
		{
			base.OnParallelUpdate(dt);
			this.UpdatePosition();
			this.UpdateVisibility();
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0002B038 File Offset: 0x00029238
		private void UpdateVisibility()
		{
			base.IsVisible = this.IsVisibleOnMap;
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0002B048 File Offset: 0x00029248
		private void UpdatePosition()
		{
			if (this.IsVisibleOnMap)
			{
				base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
				base.ScaledPositionYOffset = this.Position.y - base.Size.Y;
				return;
			}
			base.ScaledPositionXOffset = -10000f;
			base.ScaledPositionYOffset = -10000f;
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0002B0B4 File Offset: 0x000292B4
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x0002B0BC File Offset: 0x000292BC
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

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x0002B0DF File Offset: 0x000292DF
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x0002B0E7 File Offset: 0x000292E7
		public bool IsVisibleOnMap
		{
			get
			{
				return this._isVisibleOnMap;
			}
			set
			{
				if (this._isVisibleOnMap != value)
				{
					this._isVisibleOnMap = value;
					base.OnPropertyChanged(value, "IsVisibleOnMap");
				}
			}
		}

		// Token: 0x0400070D RID: 1805
		private Vec2 _position;

		// Token: 0x0400070E RID: 1806
		private bool _isVisibleOnMap;
	}
}
