using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Notification
{
	// Token: 0x02000121 RID: 289
	public class MapNotificationItemWidget : BrushWidget
	{
		// Token: 0x06000F49 RID: 3913 RVA: 0x0002A37B File Offset: 0x0002857B
		public MapNotificationItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0002A390 File Offset: 0x00028590
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._imageDetermined)
			{
				this.NotificationRingImageWidget.RegisterBrushStatesOfWidget();
				this.NotificationRingImageWidget.SetState(this.NotificationType);
				this._imageDetermined = true;
			}
			if (!this._sizeDetermined && this.NotificationDescriptionText != null)
			{
				this.DetermineSize();
			}
			bool flag = this._ringHoverBegan || this._extensionHoverBegan || this._removeHoverBegan;
			this._isExtended = flag;
			if (this.RemoveButtonVisualWidget != null)
			{
				this.RemoveButtonVisualWidget.IsVisible = (this._isExtended && base.EventManager.IsControllerActive);
			}
			this.NotificationRingWidget.IsEnabled = !this._removeInitiated;
			this.NotificationExtensionWidget.IsEnabled = !this._removeInitiated;
			this.RemoveNotificationButtonWidget.IsVisible = (flag && !this.IsInspectionForced);
			this.NotificationTextContainerWidget.IsVisible = flag;
			this.RefreshHorizontalPositioning(dt, flag);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0002A488 File Offset: 0x00028688
		private void DetermineSize()
		{
			if (this.NotificationDescriptionText.Size.Y > base.Size.Y - 45f * base._scaleToUse)
			{
				this.NotificationExtensionWidget.Sprite = this.ExtendedWidthSprite;
				this.NotificationExtensionWidget.SuggestedWidth = this.ExtendedWidth;
			}
			else
			{
				this.NotificationExtensionWidget.Sprite = this.DefaultWidthSprite;
			}
			this._sizeDetermined = true;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0002A4FC File Offset: 0x000286FC
		private void RefreshHorizontalPositioning(float dt, bool shouldExtend)
		{
			float num = this.NotificationExtensionWidget.Size.X - this.NotificationRingWidget.Size.X + 20f * base._scaleToUse;
			float num2 = -(this.NotificationExtensionWidget.Size.X - (this.NotificationExtensionWidget.Size.X - this.NotificationRingWidget.Size.X)) + 35f * base._scaleToUse;
			float end = shouldExtend ? num2 : num;
			this.NotificationExtensionWidget.ScaledPositionXOffset = this.LocalLerp(this.NotificationExtensionWidget.ScaledPositionXOffset, end, dt * 18f);
			float num3 = 0f;
			if (this._removeInitiated)
			{
				num3 = this.NotificationRingWidget.Size.X;
			}
			else if (!base.IsVisible)
			{
				num3 = this.NotificationRingWidget.Size.X;
			}
			base.ScaledPositionXOffset = this.LocalLerp(base.ScaledPositionXOffset, num3, dt * 18f);
			if (this._removeInitiated && MathF.Abs(base.ScaledPositionXOffset - num3) < 0.7f)
			{
				base.EventFired("OnRemove", Array.Empty<object>());
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0002A625 File Offset: 0x00028825
		private void OnRemoveClick(Widget button)
		{
			if (!this.IsInspectionForced)
			{
				this._removeInitiated = true;
				base.EventFired("OnRemoveBegin", Array.Empty<object>());
			}
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0002A646 File Offset: 0x00028846
		private void OnInspectionClick(Widget button)
		{
			base.EventFired("OnInspection", Array.Empty<object>());
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0002A658 File Offset: 0x00028858
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x0002A660 File Offset: 0x00028860
		[Editor(false)]
		public bool IsFocusItem
		{
			get
			{
				return this._isFocusItem;
			}
			set
			{
				if (value != this._isFocusItem)
				{
					this._isFocusItem = value;
					base.OnPropertyChanged(value, "IsFocusItem");
				}
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0002A67E File Offset: 0x0002887E
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x0002A686 File Offset: 0x00028886
		[Editor(false)]
		public float DefaultWidth
		{
			get
			{
				return this._defaultWidth;
			}
			set
			{
				if (value != this._defaultWidth)
				{
					this._defaultWidth = value;
					base.OnPropertyChanged(value, "DefaultWidth");
				}
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0002A6A4 File Offset: 0x000288A4
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x0002A6AC File Offset: 0x000288AC
		[Editor(false)]
		public float ExtendedWidth
		{
			get
			{
				return this._extendedWidth;
			}
			set
			{
				if (value != this._extendedWidth)
				{
					this._extendedWidth = value;
					base.OnPropertyChanged(value, "ExtendedWidth");
				}
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x0002A6CA File Offset: 0x000288CA
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0002A6D4 File Offset: 0x000288D4
		[Editor(false)]
		public ButtonWidget RemoveNotificationButtonWidget
		{
			get
			{
				return this._removeNotificationButtonWidget;
			}
			set
			{
				if (this._removeNotificationButtonWidget != value)
				{
					this._removeNotificationButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "RemoveNotificationButtonWidget");
					value.ClickEventHandlers.Add(new Action<Widget>(this.OnRemoveClick));
					value.boolPropertyChanged += this.RemoveButtonWidgetPropertyChanged;
				}
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0002A726 File Offset: 0x00028926
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x0002A72E File Offset: 0x0002892E
		[Editor(false)]
		public Widget NotificationRingImageWidget
		{
			get
			{
				return this._notificationRingImageWidget;
			}
			set
			{
				if (this._notificationRingImageWidget != value)
				{
					this._notificationRingImageWidget = value;
					base.OnPropertyChanged<Widget>(value, "NotificationRingImageWidget");
				}
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x0002A74C File Offset: 0x0002894C
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x0002A754 File Offset: 0x00028954
		[Editor(false)]
		public bool IsInspectionForced
		{
			get
			{
				return this._isInspectionForced;
			}
			set
			{
				if (this._isInspectionForced != value)
				{
					this._isInspectionForced = value;
					base.OnPropertyChanged(value, "IsInspectionForced");
				}
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0002A772 File Offset: 0x00028972
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x0002A77A File Offset: 0x0002897A
		[Editor(false)]
		public string NotificationType
		{
			get
			{
				return this._notificationType;
			}
			set
			{
				if (this._notificationType != value)
				{
					this._notificationType = value;
					base.OnPropertyChanged<string>(value, "NotificationType");
				}
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x0002A79D File Offset: 0x0002899D
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x0002A7A5 File Offset: 0x000289A5
		[Editor(false)]
		public Sprite DefaultWidthSprite
		{
			get
			{
				return this._defaultWidthSprite;
			}
			set
			{
				if (this._defaultWidthSprite != value)
				{
					this._defaultWidthSprite = value;
					base.OnPropertyChanged<Sprite>(value, "DefaultWidthSprite");
				}
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0002A7C3 File Offset: 0x000289C3
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0002A7CB File Offset: 0x000289CB
		[Editor(false)]
		public Sprite ExtendedWidthSprite
		{
			get
			{
				return this._extendedWidthSprite;
			}
			set
			{
				if (this._extendedWidthSprite != value)
				{
					this._extendedWidthSprite = value;
					base.OnPropertyChanged<Sprite>(value, "ExtendedWidthSprite");
				}
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0002A7E9 File Offset: 0x000289E9
		private void RemoveButtonWidgetPropertyChanged(PropertyOwnerObject widget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsHovered")
			{
				this._removeHoverBegan = propertyValue;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000F62 RID: 3938 RVA: 0x0002A7FF File Offset: 0x000289FF
		// (set) Token: 0x06000F63 RID: 3939 RVA: 0x0002A808 File Offset: 0x00028A08
		[Editor(false)]
		public Widget NotificationRingWidget
		{
			get
			{
				return this._notificationRingWidget;
			}
			set
			{
				if (this._notificationRingWidget != value)
				{
					this._notificationRingWidget = value;
					base.OnPropertyChanged<Widget>(value, "NotificationRingWidget");
					value.boolPropertyChanged += this.RingWidgetOnPropertyChanged;
					value.EventFire += this.InspectionWidgetsEventFire;
				}
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0002A855 File Offset: 0x00028A55
		private void RingWidgetOnPropertyChanged(PropertyOwnerObject widget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsHovered")
			{
				this._ringHoverBegan = propertyValue;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0002A86B File Offset: 0x00028A6B
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0002A874 File Offset: 0x00028A74
		[Editor(false)]
		public Widget NotificationExtensionWidget
		{
			get
			{
				return this._notificationExtensionWidget;
			}
			set
			{
				if (this._notificationExtensionWidget != value)
				{
					this._notificationExtensionWidget = value;
					base.OnPropertyChanged<Widget>(value, "NotificationExtensionWidget");
					value.boolPropertyChanged += this.ExtensionWidgetOnPropertyChanged;
					value.EventFire += this.InspectionWidgetsEventFire;
				}
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0002A8C1 File Offset: 0x00028AC1
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x0002A8C9 File Offset: 0x00028AC9
		[Editor(false)]
		public Widget NotificationTextContainerWidget
		{
			get
			{
				return this._notificationTextContainerWidget;
			}
			set
			{
				if (this._notificationTextContainerWidget != value)
				{
					this._notificationTextContainerWidget = value;
					base.OnPropertyChanged<Widget>(value, "NotificationTextContainerWidget");
				}
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0002A8E7 File Offset: 0x00028AE7
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x0002A8EF File Offset: 0x00028AEF
		[Editor(false)]
		public RichTextWidget NotificationDescriptionText
		{
			get
			{
				return this._notificationDescriptionText;
			}
			set
			{
				if (this._notificationDescriptionText != value)
				{
					this._notificationDescriptionText = value;
					base.OnPropertyChanged<RichTextWidget>(value, "NotificationDescriptionText");
				}
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0002A90D File Offset: 0x00028B0D
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x0002A915 File Offset: 0x00028B15
		[Editor(false)]
		public InputKeyVisualWidget RemoveButtonVisualWidget
		{
			get
			{
				return this._removeButtonVisualWidget;
			}
			set
			{
				if (this._removeButtonVisualWidget != value)
				{
					this._removeButtonVisualWidget = value;
					base.OnPropertyChanged<InputKeyVisualWidget>(value, "RemoveButtonVisualWidget");
				}
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0002A933 File Offset: 0x00028B33
		private void InspectionWidgetsEventFire(Widget widget, string eventName, object[] eventParameters)
		{
			if (eventName == "Click")
			{
				this.OnInspectionClick(widget);
				return;
			}
			if (eventName == "AlternateClick")
			{
				this.OnRemoveClick(this);
			}
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0002A95E File Offset: 0x00028B5E
		private void ExtensionWidgetOnPropertyChanged(PropertyOwnerObject widget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsHovered")
			{
				this._extensionHoverBegan = propertyValue;
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x0002A974 File Offset: 0x00028B74
		private float LocalLerp(float start, float end, float delta)
		{
			if (MathF.Abs(start - end) > 1E-45f)
			{
				return (end - start) * delta + start;
			}
			return end;
		}

		// Token: 0x040006F1 RID: 1777
		private bool _ringHoverBegan;

		// Token: 0x040006F2 RID: 1778
		private bool _extensionHoverBegan;

		// Token: 0x040006F3 RID: 1779
		private bool _removeHoverBegan;

		// Token: 0x040006F4 RID: 1780
		private bool _removeInitiated;

		// Token: 0x040006F5 RID: 1781
		private bool _imageDetermined;

		// Token: 0x040006F6 RID: 1782
		private bool _sizeDetermined;

		// Token: 0x040006F7 RID: 1783
		private bool _isExtended;

		// Token: 0x040006F8 RID: 1784
		private bool _isFocusItem;

		// Token: 0x040006F9 RID: 1785
		private float _defaultWidth;

		// Token: 0x040006FA RID: 1786
		private float _extendedWidth;

		// Token: 0x040006FB RID: 1787
		private bool _isInspectionForced;

		// Token: 0x040006FC RID: 1788
		private string _notificationType = "Default";

		// Token: 0x040006FD RID: 1789
		private Sprite _defaultWidthSprite;

		// Token: 0x040006FE RID: 1790
		private Sprite _extendedWidthSprite;

		// Token: 0x040006FF RID: 1791
		private Widget _notificationRingWidget;

		// Token: 0x04000700 RID: 1792
		private Widget _notificationRingImageWidget;

		// Token: 0x04000701 RID: 1793
		private Widget _notificationExtensionWidget;

		// Token: 0x04000702 RID: 1794
		private Widget _notificationTextContainerWidget;

		// Token: 0x04000703 RID: 1795
		private ButtonWidget _removeNotificationButtonWidget;

		// Token: 0x04000704 RID: 1796
		private RichTextWidget _notificationDescriptionText;

		// Token: 0x04000705 RID: 1797
		private InputKeyVisualWidget _removeButtonVisualWidget;
	}
}
