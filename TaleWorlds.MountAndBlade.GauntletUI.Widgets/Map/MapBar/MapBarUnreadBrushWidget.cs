using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar
{
	// Token: 0x0200012B RID: 299
	public class MapBarUnreadBrushWidget : BrushWidget
	{
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0002B68E File Offset: 0x0002988E
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0002B696 File Offset: 0x00029896
		public bool IsBannerNotification { get; set; }

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0002B69F File Offset: 0x0002989F
		public MapBarUnreadBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0002B6A8 File Offset: 0x000298A8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible && this._animState == MapBarUnreadBrushWidget.AnimState.Idle)
			{
				this._animState = MapBarUnreadBrushWidget.AnimState.Start;
			}
			if (this._animState == MapBarUnreadBrushWidget.AnimState.Start)
			{
				this._animState = MapBarUnreadBrushWidget.AnimState.FirstFrame;
			}
			else if (this._animState == MapBarUnreadBrushWidget.AnimState.FirstFrame)
			{
				if (base.BrushRenderer.Brush == null)
				{
					this._animState = MapBarUnreadBrushWidget.AnimState.Start;
				}
				else
				{
					this._animState = MapBarUnreadBrushWidget.AnimState.Playing;
					base.BrushRenderer.RestartAnimation();
				}
			}
			if (this.IsBannerNotification && base.IsVisible && this._animState == MapBarUnreadBrushWidget.AnimState.Idle)
			{
				this._animState = MapBarUnreadBrushWidget.AnimState.Start;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0002B735 File Offset: 0x00029935
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0002B73D File Offset: 0x0002993D
		[Editor(false)]
		public TextWidget UnreadTextWidget
		{
			get
			{
				return this._unreadTextWidget;
			}
			set
			{
				if (this._unreadTextWidget != value)
				{
					this._unreadTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "UnreadTextWidget");
					if (value != null)
					{
						value.boolPropertyChanged += this.UnreadTextWidgetOnPropertyChanged;
					}
				}
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0002B770 File Offset: 0x00029970
		private void UnreadTextWidgetOnPropertyChanged(PropertyOwnerObject widget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsVisible")
			{
				base.IsVisible = propertyValue;
				this._animState = (base.IsVisible ? MapBarUnreadBrushWidget.AnimState.Start : MapBarUnreadBrushWidget.AnimState.Idle);
			}
		}

		// Token: 0x04000720 RID: 1824
		private MapBarUnreadBrushWidget.AnimState _animState;

		// Token: 0x04000721 RID: 1825
		private TextWidget _unreadTextWidget;

		// Token: 0x020001C9 RID: 457
		public enum AnimState
		{
			// Token: 0x04000A32 RID: 2610
			Idle,
			// Token: 0x04000A33 RID: 2611
			Start,
			// Token: 0x04000A34 RID: 2612
			FirstFrame,
			// Token: 0x04000A35 RID: 2613
			Playing
		}
	}
}
