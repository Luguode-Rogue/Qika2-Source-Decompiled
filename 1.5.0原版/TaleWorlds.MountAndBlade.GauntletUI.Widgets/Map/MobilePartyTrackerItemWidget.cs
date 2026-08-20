using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map
{
	// Token: 0x02000119 RID: 281
	public class MobilePartyTrackerItemWidget : Widget
	{
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0002915C File Offset: 0x0002735C
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x00029164 File Offset: 0x00027364
		public Widget FrameVisualWidget { get; set; }

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002916D File Offset: 0x0002736D
		public MobilePartyTrackerItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00029176 File Offset: 0x00027376
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.UpdateScreenPosition();
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00029188 File Offset: 0x00027388
		private void UpdateScreenPosition()
		{
			this._screenWidth = base.Context.EventManager.PageSize.X;
			this._screenHeight = base.Context.EventManager.PageSize.Y;
			if (!this.IsActive)
			{
				base.IsHidden = true;
				return;
			}
			Vec2 vec = new Vec2(this.Position);
			if (this.IsTracked)
			{
				if (!this.IsBehind && vec.X - base.Size.X / 2f > 0f && vec.x + base.Size.X / 2f < base.Context.EventManager.PageSize.X && vec.y > 0f && vec.y + base.Size.Y < base.Context.EventManager.PageSize.Y)
				{
					base.ScaledPositionXOffset = vec.x - base.Size.X / 2f;
					base.ScaledPositionYOffset = vec.y;
				}
				else
				{
					Vec2 vec2 = new Vec2(base.Context.EventManager.PageSize.X / 2f, base.Context.EventManager.PageSize.Y / 2f);
					vec -= vec2;
					if (this.IsBehind)
					{
						vec *= -1f;
					}
					float radian = Mathf.Atan2(vec.y, vec.x) - 1.5707964f;
					float num = Mathf.Cos(radian);
					float num2 = Mathf.Sin(radian);
					float num3 = num / num2;
					Vec2 vec3 = vec2 * 1f;
					vec = ((num > 0f) ? new Vec2(-vec3.y / num3, vec2.y) : new Vec2(vec3.y / num3, -vec2.y));
					if (vec.x > vec3.x)
					{
						vec = new Vec2(vec3.x, -vec3.x * num3);
					}
					else if (vec.x < -vec3.x)
					{
						vec = new Vec2(-vec3.x, vec3.x * num3);
					}
					vec += vec2;
					base.ScaledPositionXOffset = Mathf.Clamp(vec.x - base.Size.X / 2f, 0f, this._screenWidth - base.Size.X);
					base.ScaledPositionYOffset = Mathf.Clamp(vec.y, 0f, this._screenHeight - (base.Size.Y + 55f));
				}
			}
			else
			{
				base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
				base.ScaledPositionYOffset = this.Position.y;
			}
			base.IsHidden = ((!this.IsTracked && this.IsBehind) || base.ScaledPositionXOffset > base.Context.TwoDimensionContext.Width || base.ScaledPositionYOffset > base.Context.TwoDimensionContext.Height || base.ScaledPositionXOffset + base.Size.X < 0f || base.ScaledPositionYOffset + base.Size.Y < 0f);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000294F0 File Offset: 0x000276F0
		private void UpdateTrackerVisual()
		{
			if (this.FrameVisualWidget != null && this.TrackerImageBrush != null && !string.IsNullOrEmpty(this.TrackerType))
			{
				Widget frameVisualWidget = this.FrameVisualWidget;
				BrushLayer layer = this.TrackerImageBrush.GetLayer(this.TrackerType);
				frameVisualWidget.Sprite = ((layer != null) ? layer.Sprite : null);
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00029542 File Offset: 0x00027742
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x0002954A File Offset: 0x0002774A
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
				}
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00029568 File Offset: 0x00027768
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x00029570 File Offset: 0x00027770
		public bool IsBehind
		{
			get
			{
				return this._isBehind;
			}
			set
			{
				if (this._isBehind != value)
				{
					this._isBehind = value;
					base.OnPropertyChanged(value, "IsBehind");
				}
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0002958E File Offset: 0x0002778E
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x00029596 File Offset: 0x00027796
		public bool IsTracked
		{
			get
			{
				return this._isTracked;
			}
			set
			{
				if (this._isTracked != value)
				{
					this._isTracked = value;
					base.OnPropertyChanged(value, "IsTracked");
				}
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x000295B4 File Offset: 0x000277B4
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x000295BC File Offset: 0x000277BC
		public string TrackerType
		{
			get
			{
				return this._trackerType;
			}
			set
			{
				if (this._trackerType != value)
				{
					this._trackerType = value;
					base.OnPropertyChanged<string>(value, "TrackerType");
					this.UpdateTrackerVisual();
				}
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x000295E5 File Offset: 0x000277E5
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x000295ED File Offset: 0x000277ED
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

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00029610 File Offset: 0x00027810
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x00029618 File Offset: 0x00027818
		public Brush TrackerImageBrush
		{
			get
			{
				return this._trackerImageBrush;
			}
			set
			{
				if (this._trackerImageBrush != value)
				{
					this._trackerImageBrush = value;
					base.OnPropertyChanged<Brush>(value, "TrackerImageBrush");
					this.UpdateTrackerVisual();
				}
			}
		}

		// Token: 0x040006C6 RID: 1734
		private float _screenWidth;

		// Token: 0x040006C7 RID: 1735
		private float _screenHeight;

		// Token: 0x040006C8 RID: 1736
		private bool _isActive;

		// Token: 0x040006C9 RID: 1737
		private bool _isBehind;

		// Token: 0x040006CA RID: 1738
		private bool _isTracked;

		// Token: 0x040006CB RID: 1739
		private string _trackerType;

		// Token: 0x040006CC RID: 1740
		private Vec2 _position;

		// Token: 0x040006CD RID: 1741
		private Brush _trackerImageBrush;
	}
}
