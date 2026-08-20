using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.KillFeed.Personal
{
	// Token: 0x020000FB RID: 251
	public class SingleplayerPersonalKillFeedItemWidget : Widget
	{
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x000248A4 File Offset: 0x00022AA4
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x000248AC File Offset: 0x00022AAC
		public Widget NotificationTypeIconWidget { get; set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x000248B5 File Offset: 0x00022AB5
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x000248BD File Offset: 0x00022ABD
		public Widget NotificationBackgroundWidget { get; set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x000248C6 File Offset: 0x00022AC6
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x000248CE File Offset: 0x00022ACE
		public TextWidget AmountTextWidget { get; set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x000248D7 File Offset: 0x00022AD7
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x000248DF File Offset: 0x00022ADF
		public RichTextWidget MessageTextWidget { get; set; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x000248E8 File Offset: 0x00022AE8
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x000248F0 File Offset: 0x00022AF0
		public float FadeInTime { get; set; } = 0.2f;

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x000248F9 File Offset: 0x00022AF9
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x00024901 File Offset: 0x00022B01
		public float StayTime { get; set; } = 2f;

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0002490A File Offset: 0x00022B0A
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00024912 File Offset: 0x00022B12
		public float FadeOutTime { get; set; } = 0.2f;

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0002491B File Offset: 0x00022B1B
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x00024923 File Offset: 0x00022B23
		public float TimeSinceCreation { get; private set; }

		// Token: 0x06000D5C RID: 3420 RVA: 0x0002492C File Offset: 0x00022B2C
		public SingleplayerPersonalKillFeedItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00024958 File Offset: 0x00022B58
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._initialized)
			{
				this.SetGlobalAlphaRecursively(0f);
				this.UpdateNotificationBackgroundWidget();
				this.UpdateNotificationTypeIconWidget();
				this.UpdateNotificationMessageWidget();
				this.UpdateNotificationAmountWidget();
				this.UpdateTroopTypeVisualWidget();
				this._initialized = true;
			}
			this.UpdateAlphaValues(dt);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x000249AC File Offset: 0x00022BAC
		private void UpdateAlphaValues(float dt)
		{
			if (!this.IsPaused)
			{
				this.TimeSinceCreation += dt * this._speedModifier;
			}
			if (this.TimeSinceCreation <= this.FadeInTime)
			{
				this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 1f, this.TimeSinceCreation / this.FadeInTime));
				return;
			}
			if (this.TimeSinceCreation - this.FadeInTime <= this.StayTime)
			{
				this.SetGlobalAlphaRecursively(1f);
				return;
			}
			if (this.TimeSinceCreation - (this.FadeInTime + this.StayTime) <= this.FadeOutTime)
			{
				this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 0f, (this.TimeSinceCreation - (this.FadeInTime + this.StayTime)) / this.FadeOutTime));
				if (base.AlphaFactor <= 0.1f)
				{
					base.EventFired("OnRemove", Array.Empty<object>());
					return;
				}
			}
			else
			{
				base.EventFired("OnRemove", Array.Empty<object>());
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00024AA4 File Offset: 0x00022CA4
		public void SetSpeedModifier(float newSpeed)
		{
			if (newSpeed > this._speedModifier)
			{
				this._speedModifier = newSpeed;
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00024AB8 File Offset: 0x00022CB8
		private void UpdateNotificationTypeIconWidget()
		{
			if (this.ItemType == 0 || this.ItemType == 9)
			{
				this.NotificationTypeIconWidget.IsVisible = false;
				return;
			}
			switch (this.ItemType)
			{
			case 1:
				this.NotificationTypeIconWidget.SetState("FriendlyFireDamage");
				return;
			case 2:
				this.NotificationTypeIconWidget.SetState("FriendlyFireKill");
				return;
			case 3:
				this.NotificationTypeIconWidget.SetState("MountDamage");
				return;
			case 4:
				this.NotificationTypeIconWidget.SetState("NormalKill");
				return;
			case 5:
				this.NotificationTypeIconWidget.SetState("Assist");
				return;
			case 6:
				this.NotificationTypeIconWidget.SetState("MakeUnconscious");
				return;
			case 7:
				this.NotificationTypeIconWidget.SetState("NormalKillHeadshot");
				return;
			case 8:
				this.NotificationTypeIconWidget.SetState("MakeUnconsciousHeadshot");
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Mission\\KillFeed\\Personal\\SingleplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationTypeIconWidget", 128);
				this.NotificationTypeIconWidget.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00024BC8 File Offset: 0x00022DC8
		private void UpdateNotificationAmountWidget()
		{
			if (this.ItemType != 6 && this.Amount == -1)
			{
				this.AmountTextWidget.IsVisible = false;
				return;
			}
			switch (this.ItemType)
			{
			case 0:
			case 3:
			case 4:
			case 6:
			case 7:
			case 8:
				this.AmountTextWidget.SetState("Normal");
				this.AmountTextWidget.IntText = this.Amount;
				return;
			case 1:
			case 2:
				this.AmountTextWidget.SetState("FriendlyFire");
				this.AmountTextWidget.IntText = this.Amount;
				return;
			case 5:
			case 9:
				this.AmountTextWidget.IsVisible = false;
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Mission\\KillFeed\\Personal\\SingleplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationAmountWidget", 166);
				this.AmountTextWidget.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00024CA4 File Offset: 0x00022EA4
		private void UpdateNotificationMessageWidget()
		{
			this.MessageTextWidget.Text = this.Message;
			if (string.IsNullOrEmpty(this.Message))
			{
				this.MessageTextWidget.IsVisible = false;
				return;
			}
			switch (this.ItemType)
			{
			case 0:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
				this.MessageTextWidget.SetState("Normal");
				return;
			case 1:
			case 2:
				this.MessageTextWidget.SetState("FriendlyFire");
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Mission\\KillFeed\\Personal\\SingleplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationMessageWidget", 200);
				this.MessageTextWidget.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00024D5C File Offset: 0x00022F5C
		private void UpdateNotificationBackgroundWidget()
		{
			switch (this.ItemType)
			{
			case 0:
			case 1:
			case 3:
				this.NotificationBackgroundWidget.SetState("Hidden");
				return;
			case 2:
				this.NotificationBackgroundWidget.SetState("FriendlyFire");
				return;
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
				this.NotificationBackgroundWidget.SetState("Normal");
				return;
			case 9:
				this.NotificationBackgroundWidget.SetState("Message");
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Mission\\KillFeed\\Personal\\SingleplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationBackgroundWidget", 230);
				this.NotificationBackgroundWidget.SetState("Hidden");
				return;
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00024E10 File Offset: 0x00023010
		private void UpdateTroopTypeVisualWidget()
		{
			if (this.TroopTypeWidget != null)
			{
				if (string.IsNullOrEmpty(this.TypeID))
				{
					this.TroopTypeWidget.IsVisible = false;
					return;
				}
				Widget troopTypeWidget = this.TroopTypeWidget;
				Brush troopTypeIconBrush = this.TroopTypeIconBrush;
				Sprite sprite;
				if (troopTypeIconBrush == null)
				{
					sprite = null;
				}
				else
				{
					BrushLayer layer = troopTypeIconBrush.GetLayer(this._typeID);
					sprite = ((layer != null) ? layer.Sprite : null);
				}
				troopTypeWidget.Sprite = sprite;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x00024E6E File Offset: 0x0002306E
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x00024E76 File Offset: 0x00023076
		public bool IsDamage
		{
			get
			{
				return this._isDamage;
			}
			set
			{
				if (value != this._isDamage)
				{
					this._isDamage = value;
					base.OnPropertyChanged(value, "IsDamage");
				}
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x00024E94 File Offset: 0x00023094
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x00024E9C File Offset: 0x0002309C
		public int Amount
		{
			get
			{
				return this._amount;
			}
			set
			{
				if (value != this._amount)
				{
					this._amount = value;
					base.OnPropertyChanged(value, "Amount");
				}
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x00024EBA File Offset: 0x000230BA
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x00024EC2 File Offset: 0x000230C2
		public int ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (value != this._itemType)
				{
					this._itemType = value;
					base.OnPropertyChanged(value, "ItemType");
				}
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x00024EE0 File Offset: 0x000230E0
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x00024EE8 File Offset: 0x000230E8
		public string Message
		{
			get
			{
				return this._message;
			}
			set
			{
				if (value != this._message)
				{
					this._message = value;
					base.OnPropertyChanged<string>(value, "Message");
				}
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00024F0B File Offset: 0x0002310B
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x00024F13 File Offset: 0x00023113
		public string TypeID
		{
			get
			{
				return this._typeID;
			}
			set
			{
				if (value != this._typeID)
				{
					this._typeID = value;
					base.OnPropertyChanged<string>(value, "TypeID");
				}
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x00024F36 File Offset: 0x00023136
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x00024F3E File Offset: 0x0002313E
		public Brush TroopTypeIconBrush
		{
			get
			{
				return this._troopTypeIconBrush;
			}
			set
			{
				if (value != this._troopTypeIconBrush)
				{
					this._troopTypeIconBrush = value;
				}
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00024F50 File Offset: 0x00023150
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00024F58 File Offset: 0x00023158
		public Widget TroopTypeWidget
		{
			get
			{
				return this._troopTypeWidget;
			}
			set
			{
				if (value != this._troopTypeWidget)
				{
					this._troopTypeWidget = value;
					if (!string.IsNullOrEmpty(this._typeID))
					{
						Widget troopTypeWidget = this._troopTypeWidget;
						Brush troopTypeIconBrush = this.TroopTypeIconBrush;
						Sprite sprite;
						if (troopTypeIconBrush == null)
						{
							sprite = null;
						}
						else
						{
							BrushLayer layer = troopTypeIconBrush.GetLayer(this._typeID);
							sprite = ((layer != null) ? layer.Sprite : null);
						}
						troopTypeWidget.Sprite = sprite;
					}
				}
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00024FB1 File Offset: 0x000231B1
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x00024FB9 File Offset: 0x000231B9
		public bool IsPaused
		{
			get
			{
				return this._isPaused;
			}
			set
			{
				if (value != this._isPaused)
				{
					this._isPaused = value;
					base.OnPropertyChanged(value, "IsPaused");
				}
			}
		}

		// Token: 0x0400060B RID: 1547
		private bool _initialized;

		// Token: 0x0400060C RID: 1548
		private float _speedModifier;

		// Token: 0x0400060D RID: 1549
		private bool _isDamage;

		// Token: 0x0400060E RID: 1550
		private int _amount;

		// Token: 0x0400060F RID: 1551
		private int _itemType;

		// Token: 0x04000610 RID: 1552
		private string _message;

		// Token: 0x04000611 RID: 1553
		private string _typeID;

		// Token: 0x04000612 RID: 1554
		private Brush _troopTypeIconBrush;

		// Token: 0x04000613 RID: 1555
		private Widget _troopTypeWidget;

		// Token: 0x04000614 RID: 1556
		private bool _isPaused;
	}
}
