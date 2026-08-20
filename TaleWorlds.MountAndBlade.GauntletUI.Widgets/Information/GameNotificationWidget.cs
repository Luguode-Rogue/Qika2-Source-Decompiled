using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information
{
	// Token: 0x02000145 RID: 325
	public class GameNotificationWidget : BrushWidget
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x0002F65E File Offset: 0x0002D85E
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x0002F666 File Offset: 0x0002D866
		public float RampUpInSeconds { get; set; } = 0.2f;

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x0002F66F File Offset: 0x0002D86F
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x0002F677 File Offset: 0x0002D877
		public float RampDownInSeconds { get; set; } = 0.2f;

		// Token: 0x06001130 RID: 4400 RVA: 0x0002F680 File Offset: 0x0002D880
		public GameNotificationWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0002F6A8 File Offset: 0x0002D8A8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible && this._textWidgetAlignmentDirty)
			{
				ImageIdentifierWidget announcerImageIdentifier = this.AnnouncerImageIdentifier;
				if (announcerImageIdentifier != null && announcerImageIdentifier.IsVisible)
				{
					this.TextWidget.Brush.TextHorizontalAlignment = TextHorizontalAlignment.Left;
				}
				else
				{
					this.TextWidget.Brush.TextHorizontalAlignment = TextHorizontalAlignment.Center;
				}
				this._textWidgetAlignmentDirty = false;
			}
			if (base.IsVisible && !this.IsPaused)
			{
				this._notificationElapsedTimeInSeconds += dt;
				if (this.MustFadeOutCurrentNotification)
				{
					this._notificationElapsedTimeInSeconds = this.RampUpInSeconds + this.NotificationDurationInSeconds - this.NotificationFadeOutDelayInSeconds;
					this.MustFadeOutCurrentNotification = false;
					this.NotificationFadeOutDelayInSeconds = 0f;
				}
				if (this._notificationElapsedTimeInSeconds <= this.RampUpInSeconds)
				{
					float alphaFactor = Mathf.Lerp(0f, 1f, this._notificationElapsedTimeInSeconds / this.RampUpInSeconds);
					this.SetGlobalAlphaRecursively(alphaFactor);
					return;
				}
				if (this._notificationElapsedTimeInSeconds <= this.RampUpInSeconds + this.NotificationDurationInSeconds)
				{
					this.SetGlobalAlphaRecursively(1f);
					return;
				}
				if (this._notificationElapsedTimeInSeconds < this.RampUpInSeconds + this.NotificationDurationInSeconds + this.RampDownInSeconds)
				{
					float alphaFactor2 = Mathf.Lerp(1f, 0f, (this._notificationElapsedTimeInSeconds - this.RampUpInSeconds - this.NotificationDurationInSeconds) / this.RampDownInSeconds);
					this.SetGlobalAlphaRecursively(alphaFactor2);
					return;
				}
				this.SetGlobalAlphaRecursively(0f);
				base.EventFired("NotificationFinished", Array.Empty<object>());
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x0002F821 File Offset: 0x0002DA21
		// (set) Token: 0x06001133 RID: 4403 RVA: 0x0002F829 File Offset: 0x0002DA29
		public ImageIdentifierWidget AnnouncerImageIdentifier
		{
			get
			{
				return this._announcerImageIdentifier;
			}
			set
			{
				if (this._announcerImageIdentifier != value)
				{
					this._announcerImageIdentifier = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "AnnouncerImageIdentifier");
				}
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x0002F847 File Offset: 0x0002DA47
		// (set) Token: 0x06001135 RID: 4405 RVA: 0x0002F84F File Offset: 0x0002DA4F
		public int NotificationId
		{
			get
			{
				return this._notificationId;
			}
			set
			{
				if (this._notificationId != value)
				{
					this._notificationId = value;
					base.OnPropertyChanged(value, "NotificationId");
					this._textWidgetAlignmentDirty = true;
					this._notificationElapsedTimeInSeconds = 0f;
				}
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0002F87F File Offset: 0x0002DA7F
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x0002F887 File Offset: 0x0002DA87
		public float NotificationDurationInSeconds
		{
			get
			{
				return this._notificationDurationInSeconds;
			}
			set
			{
				if (this._notificationDurationInSeconds != value)
				{
					this._notificationDurationInSeconds = value;
				}
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x0002F899 File Offset: 0x0002DA99
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x0002F8A1 File Offset: 0x0002DAA1
		public RichTextWidget TextWidget
		{
			get
			{
				return this._textWidget;
			}
			set
			{
				if (this._textWidget != value)
				{
					this._textWidget = value;
					base.OnPropertyChanged<RichTextWidget>(value, "TextWidget");
				}
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x0002F8BF File Offset: 0x0002DABF
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x0002F8C7 File Offset: 0x0002DAC7
		public bool IsPaused
		{
			get
			{
				return this._isPaused;
			}
			set
			{
				if (this._isPaused != value)
				{
					this._isPaused = value;
					base.OnPropertyChanged(value, "IsPaused");
				}
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x0002F8E5 File Offset: 0x0002DAE5
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x0002F8ED File Offset: 0x0002DAED
		public bool MustFadeOutCurrentNotification
		{
			get
			{
				return this._mustFadeOutCurrentNotification;
			}
			set
			{
				if (this._mustFadeOutCurrentNotification != value)
				{
					this._mustFadeOutCurrentNotification = value;
					base.OnPropertyChanged(value, "MustFadeOutCurrentNotification");
				}
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x0002F90B File Offset: 0x0002DB0B
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x0002F913 File Offset: 0x0002DB13
		public float NotificationFadeOutDelayInSeconds
		{
			get
			{
				return this._notificationFadeOutDelayInSeconds;
			}
			set
			{
				if (this._notificationFadeOutDelayInSeconds != value)
				{
					this._notificationFadeOutDelayInSeconds = value;
					base.OnPropertyChanged(value, "NotificationFadeOutDelayInSeconds");
				}
			}
		}

		// Token: 0x040007C7 RID: 1991
		private bool _textWidgetAlignmentDirty = true;

		// Token: 0x040007C8 RID: 1992
		private float _notificationElapsedTimeInSeconds;

		// Token: 0x040007C9 RID: 1993
		private int _notificationId;

		// Token: 0x040007CA RID: 1994
		private RichTextWidget _textWidget;

		// Token: 0x040007CB RID: 1995
		private ImageIdentifierWidget _announcerImageIdentifier;

		// Token: 0x040007CC RID: 1996
		private float _notificationDurationInSeconds;

		// Token: 0x040007CD RID: 1997
		private bool _isPaused;

		// Token: 0x040007CE RID: 1998
		private bool _mustFadeOutCurrentNotification;

		// Token: 0x040007CF RID: 1999
		private float _notificationFadeOutDelayInSeconds;
	}
}
