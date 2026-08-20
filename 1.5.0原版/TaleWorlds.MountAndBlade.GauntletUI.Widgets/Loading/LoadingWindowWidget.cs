using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading
{
	// Token: 0x0200012E RID: 302
	public class LoadingWindowWidget : Widget
	{
		// Token: 0x06000FCB RID: 4043 RVA: 0x0002BB07 File Offset: 0x00029D07
		public LoadingWindowWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0002BB10 File Offset: 0x00029D10
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.AnimWidget != null && base.IsVisible && this.AnimWidget.IsVisible)
			{
				this.AnimWidget.PositionXOffset = MathF.PingPong(-200f, 200f, this._totalDt);
				this._totalDt += dt * 500f;
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0002BB75 File Offset: 0x00029D75
		private void UpdateStates()
		{
			base.IsVisible = this.IsActive;
			base.IsEnabled = this.IsActive;
			base.ParentWidget.IsVisible = this.IsActive;
			base.ParentWidget.IsEnabled = this.IsActive;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0002BBB4 File Offset: 0x00029DB4
		private void UpdateImage(string imageName)
		{
			Sprite sprite = base.Context.SpriteData.GetSprite(imageName);
			if (sprite == null)
			{
				base.Sprite = base.Context.SpriteData.GetSprite("background_1");
				return;
			}
			base.Sprite = sprite;
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0002BBF9 File Offset: 0x00029DF9
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0002BC01 File Offset: 0x00029E01
		[Editor(false)]
		public Widget AnimWidget
		{
			get
			{
				return this._animWidget;
			}
			set
			{
				if (this._animWidget != value)
				{
					this._animWidget = value;
					base.OnPropertyChanged<Widget>(value, "AnimWidget");
				}
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0002BC1F File Offset: 0x00029E1F
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x0002BC27 File Offset: 0x00029E27
		[Editor(false)]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (this._isActive != value)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
					this.UpdateStates();
				}
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0002BC4B File Offset: 0x00029E4B
		// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x0002BC53 File Offset: 0x00029E53
		[Editor(false)]
		public string ImageName
		{
			get
			{
				return this._imageName;
			}
			set
			{
				if (this._imageName != value)
				{
					this._imageName = value;
					base.OnPropertyChanged<string>(value, "ImageName");
					this.UpdateImage(value);
				}
			}
		}

		// Token: 0x04000729 RID: 1833
		private const string _defaultBackgroundSpriteData = "background_1";

		// Token: 0x0400072A RID: 1834
		private const float _animWidgetMaxOffset = 200f;

		// Token: 0x0400072B RID: 1835
		private float _totalDt;

		// Token: 0x0400072C RID: 1836
		private Widget _animWidget;

		// Token: 0x0400072D RID: 1837
		private bool _isActive;

		// Token: 0x0400072E RID: 1838
		private string _imageName;
	}
}
