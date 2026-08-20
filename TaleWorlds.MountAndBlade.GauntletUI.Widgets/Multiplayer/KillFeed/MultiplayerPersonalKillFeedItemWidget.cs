using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.KillFeed
{
	// Token: 0x020000C1 RID: 193
	public class MultiplayerPersonalKillFeedItemWidget : Widget
	{
		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0001C400 File Offset: 0x0001A600
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0001C408 File Offset: 0x0001A608
		public Widget NotificationTypeIconWidget { get; set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0001C411 File Offset: 0x0001A611
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0001C419 File Offset: 0x0001A619
		public Widget NotificationBackgroundWidget { get; set; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0001C422 File Offset: 0x0001A622
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0001C42A File Offset: 0x0001A62A
		public TextWidget AmountTextWidget { get; set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0001C433 File Offset: 0x0001A633
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0001C43B File Offset: 0x0001A63B
		public RichTextWidget MessageTextWidget { get; set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0001C444 File Offset: 0x0001A644
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0001C44C File Offset: 0x0001A64C
		public float FadeInTime { get; set; } = 0.2f;

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x0001C455 File Offset: 0x0001A655
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0001C45D File Offset: 0x0001A65D
		public float StayTime { get; set; } = 2f;

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0001C466 File Offset: 0x0001A666
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0001C46E File Offset: 0x0001A66E
		public float FadeOutTime { get; set; } = 0.2f;

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0001C477 File Offset: 0x0001A677
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0001C47F File Offset: 0x0001A67F
		public float TimeSinceCreation { get; private set; }

		// Token: 0x06000A1F RID: 2591 RVA: 0x0001C488 File Offset: 0x0001A688
		public MultiplayerPersonalKillFeedItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0001C4C4 File Offset: 0x0001A6C4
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
				this.DetermineSoundEvent();
				this._initialized = true;
			}
			this.UpdateAlphaValues(dt);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0001C517 File Offset: 0x0001A717
		private void DetermineSoundEvent()
		{
			if (this.ItemType == 6)
			{
				base.Context.TwoDimensionContext.PlaySound(this._goldGainedSound);
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0001C538 File Offset: 0x0001A738
		private void UpdateAlphaValues(float dt)
		{
			this.TimeSinceCreation += dt * this._speedModifier;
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

		// Token: 0x06000A23 RID: 2595 RVA: 0x0001C628 File Offset: 0x0001A828
		public void SetSpeedModifier(float newSpeed)
		{
			if (newSpeed > this._speedModifier)
			{
				this._speedModifier = newSpeed;
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0001C63C File Offset: 0x0001A83C
		private void UpdateNotificationTypeIconWidget()
		{
			if (this.ItemType == 0)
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
				this.NotificationTypeIconWidget.SetState("GoldChange");
				return;
			case 7:
				this.NotificationTypeIconWidget.SetState("NormalKillHeadshot");
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Multiplayer\\KillFeed\\MultiplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationTypeIconWidget", 122);
				this.NotificationTypeIconWidget.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0001C724 File Offset: 0x0001A924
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
			case 7:
				this.MessageTextWidget.SetState("Normal");
				return;
			case 1:
			case 2:
				this.MessageTextWidget.SetState("FriendlyFire");
				return;
			case 6:
				if (this.Amount >= 0)
				{
					this.MessageTextWidget.SetState("GoldChangePositive");
					return;
				}
				this.MessageTextWidget.SetState("GoldChangeNegative");
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Multiplayer\\KillFeed\\MultiplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationMessageWidget", 163);
				this.MessageTextWidget.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0001C800 File Offset: 0x0001AA00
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
			case 7:
				this.AmountTextWidget.SetState("Normal");
				this.AmountTextWidget.IntText = this.Amount;
				return;
			case 1:
			case 2:
				this.AmountTextWidget.SetState("FriendlyFire");
				this.AmountTextWidget.IntText = this.Amount;
				return;
			case 5:
				this.AmountTextWidget.IsVisible = false;
				return;
			case 6:
				if (this.Amount >= 0)
				{
					this.AmountTextWidget.SetState("GoldChangePositive");
					this.AmountTextWidget.Text = "+" + this.Amount.ToString();
					return;
				}
				this.AmountTextWidget.SetState("GoldChangeNegative");
				this.AmountTextWidget.Text = this.Amount.ToString();
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Multiplayer\\KillFeed\\MultiplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationAmountWidget", 209);
				this.AmountTextWidget.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0001C93C File Offset: 0x0001AB3C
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
			case 7:
				this.NotificationBackgroundWidget.SetState("Normal");
				return;
			case 5:
				break;
			case 6:
				if (this.Amount >= 0)
				{
					this.NotificationBackgroundWidget.SetState("GoldChangePositive");
					return;
				}
				this.NotificationBackgroundWidget.SetState("GoldChangeNegative");
				return;
			default:
				Debug.FailedAssert("Undefined personal feed notification type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Multiplayer\\KillFeed\\MultiplayerPersonalKillFeedItemWidget.cs", "UpdateNotificationBackgroundWidget", 245);
				this.NotificationBackgroundWidget.SetState("Hidden");
				break;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0001C9FF File Offset: 0x0001ABFF
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0001CA07 File Offset: 0x0001AC07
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

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0001CA25 File Offset: 0x0001AC25
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x0001CA2D File Offset: 0x0001AC2D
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

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0001CA50 File Offset: 0x0001AC50
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x0001CA58 File Offset: 0x0001AC58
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0001CA76 File Offset: 0x0001AC76
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x0001CA7E File Offset: 0x0001AC7E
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

		// Token: 0x04000494 RID: 1172
		private bool _initialized;

		// Token: 0x04000495 RID: 1173
		private float _speedModifier;

		// Token: 0x04000496 RID: 1174
		private readonly string _goldGainedSound = "multiplayer/coin_add";

		// Token: 0x04000497 RID: 1175
		private bool _isDamage;

		// Token: 0x04000498 RID: 1176
		private int _itemType;

		// Token: 0x04000499 RID: 1177
		private int _amount = -1;

		// Token: 0x0400049A RID: 1178
		private string _message;
	}
}
