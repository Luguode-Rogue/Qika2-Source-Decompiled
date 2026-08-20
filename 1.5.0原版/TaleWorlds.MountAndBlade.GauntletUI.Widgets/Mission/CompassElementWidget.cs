using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D8 RID: 216
	public class CompassElementWidget : Widget
	{
		// Token: 0x06000B07 RID: 2823 RVA: 0x0001F0BC File Offset: 0x0001D2BC
		public CompassElementWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0001F0D0 File Offset: 0x0001D2D0
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.HandleDistanceFading(dt);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0001F0E0 File Offset: 0x0001D2E0
		private void HandleDistanceFading(float dt)
		{
			if (this.Distance < 10)
			{
				this._alpha -= 2f * dt;
			}
			else
			{
				this._alpha += 2f * dt;
			}
			this._alpha = MBMath.ClampFloat(this._alpha, 0f, 1f);
			if (this.BannerWidget != null)
			{
				int childCount = this.BannerWidget.ChildCount;
				for (int i = 0; i < childCount; i++)
				{
					Widget child = this.FlagWidget.GetChild(i);
					Color color = child.Color;
					color.Alpha = this._alpha;
					child.Color = color;
				}
			}
			if (this.FlagWidget != null)
			{
				int childCount2 = this.FlagWidget.ChildCount;
				for (int j = 0; j < childCount2; j++)
				{
					Widget child2 = this.FlagWidget.GetChild(j);
					Color color2 = child2.Color;
					color2.Alpha = this._alpha;
					child2.Color = color2;
				}
			}
			base.IsVisible = (this._alpha > 1E-05f);
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x0001F1E2 File Offset: 0x0001D3E2
		// (set) Token: 0x06000B0B RID: 2827 RVA: 0x0001F1EA File Offset: 0x0001D3EA
		[DataSourceProperty]
		public float Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (Math.Abs(this._position - value) > 1E-45f)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0001F213 File Offset: 0x0001D413
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x0001F21B File Offset: 0x0001D41B
		[DataSourceProperty]
		public int Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (this._distance != value)
				{
					this._distance = value;
					base.OnPropertyChanged(value, "Distance");
				}
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x0001F239 File Offset: 0x0001D439
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x0001F241 File Offset: 0x0001D441
		[DataSourceProperty]
		public Widget BannerWidget
		{
			get
			{
				return this._bannerWidget;
			}
			set
			{
				if (this._bannerWidget != value)
				{
					this._bannerWidget = value;
					base.OnPropertyChanged<Widget>(value, "BannerWidget");
				}
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x0001F25F File Offset: 0x0001D45F
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x0001F267 File Offset: 0x0001D467
		[DataSourceProperty]
		public Widget FlagWidget
		{
			get
			{
				return this._flagWidget;
			}
			set
			{
				if (this._flagWidget != value)
				{
					this._flagWidget = value;
					base.OnPropertyChanged<Widget>(value, "FlagWidget");
				}
			}
		}

		// Token: 0x040004FF RID: 1279
		private float _alpha = 1f;

		// Token: 0x04000500 RID: 1280
		private float _position;

		// Token: 0x04000501 RID: 1281
		private int _distance;

		// Token: 0x04000502 RID: 1282
		private Widget _bannerWidget;

		// Token: 0x04000503 RID: 1283
		private Widget _flagWidget;
	}
}
