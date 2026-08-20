using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.NameMarker
{
	// Token: 0x020000F3 RID: 243
	public class AlwaysVisibleNameMarkerListPanel : ListPanel
	{
		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0002236F File Offset: 0x0002056F
		private float _normalOpacity
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00022376 File Offset: 0x00020576
		private float _screenCenterOpacity
		{
			get
			{
				return 0.15f;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0002237D File Offset: 0x0002057D
		private float _stayOnScreenTimeInSeconds
		{
			get
			{
				return 5f;
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00022384 File Offset: 0x00020584
		public AlwaysVisibleNameMarkerListPanel(UIContext context) : base(context)
		{
			this._parentScreenWidget = base.EventManager.Root.GetChild(0).GetChild(0);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x000223AC File Offset: 0x000205AC
		protected override void OnLateUpdate(float dt)
		{
			base.ApplyActionToAllChildrenRecursive(delegate(Widget child)
			{
				child.IsVisible = true;
			});
			base.ScaledPositionYOffset = this.Position.y - base.Size.Y / 2f;
			base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
			this.UpdateOpacity();
			if (this._totalDt > this._stayOnScreenTimeInSeconds)
			{
				base.EventFired("Remove", Array.Empty<object>());
			}
			this._totalDt += dt;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00022458 File Offset: 0x00020658
		private void UpdateOpacity()
		{
			Vec2 v = new Vec2(base.Context.TwoDimensionContext.Platform.Width / 2f, base.Context.TwoDimensionContext.Platform.Height / 2f);
			Vec2 vec = new Vec2(base.ScaledPositionXOffset, base.ScaledPositionYOffset);
			float alphaFactor = (vec.Distance(v) <= 150f) ? this._screenCenterOpacity : this._normalOpacity;
			this.SetGlobalAlphaRecursively(alphaFactor);
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x000224DF File Offset: 0x000206DF
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x000224E7 File Offset: 0x000206E7
		[DataSourceProperty]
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

		// Token: 0x040005A4 RID: 1444
		private Widget _parentScreenWidget;

		// Token: 0x040005A5 RID: 1445
		private float _totalDt;

		// Token: 0x040005A6 RID: 1446
		private Vec2 _position;
	}
}
