using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.KillFeed.General
{
	// Token: 0x020000FD RID: 253
	public class SingleplayerGeneralKillFeedItemWidget : Widget
	{
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000250DC File Offset: 0x000232DC
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000250E4 File Offset: 0x000232E4
		public Brush TroopTypeIconBrush { get; set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x000250ED File Offset: 0x000232ED
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x000250F5 File Offset: 0x000232F5
		public Widget MurdererTypeWidget { get; set; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x000250FE File Offset: 0x000232FE
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00025106 File Offset: 0x00023306
		public Widget VictimTypeWidget { get; set; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0002510F File Offset: 0x0002330F
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x00025117 File Offset: 0x00023317
		public Widget ActionIconWidget { get; set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x00025120 File Offset: 0x00023320
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x00025128 File Offset: 0x00023328
		public TextWidget VictimNameWidget { get; set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00025131 File Offset: 0x00023331
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x00025139 File Offset: 0x00023339
		public TextWidget MurdererNameWidget { get; set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00025142 File Offset: 0x00023342
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0002514A File Offset: 0x0002334A
		public float FadeInTime { get; set; } = 0.7f;

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00025153 File Offset: 0x00023353
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0002515B File Offset: 0x0002335B
		public float StayTime { get; set; } = 3f;

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00025164 File Offset: 0x00023364
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x0002516C File Offset: 0x0002336C
		public float FadeOutTime { get; set; } = 0.7f;

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00025175 File Offset: 0x00023375
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x0002517D File Offset: 0x0002337D
		public float TimeSinceCreation { get; private set; }

		// Token: 0x06000D8E RID: 3470 RVA: 0x00025186 File Offset: 0x00023386
		public SingleplayerGeneralKillFeedItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000251BC File Offset: 0x000233BC
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._initialized)
			{
				this.Initialize();
				this._initialized = true;
			}
			if (!this.IsPaused)
			{
				this.TimeSinceCreation += dt * this._speedModifier;
			}
			if (this.TimeSinceCreation <= this.FadeInTime)
			{
				this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 0.5f, this.TimeSinceCreation / this.FadeInTime));
				return;
			}
			if (this.TimeSinceCreation - this.FadeInTime <= this.StayTime)
			{
				this.SetGlobalAlphaRecursively(0.5f);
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

		// Token: 0x06000D90 RID: 3472 RVA: 0x000252D0 File Offset: 0x000234D0
		private void Initialize()
		{
			this.SetGlobalAlphaRecursively(0f);
			Widget murdererTypeWidget = this.MurdererTypeWidget;
			Brush troopTypeIconBrush = this.TroopTypeIconBrush;
			Sprite sprite;
			if (troopTypeIconBrush == null)
			{
				sprite = null;
			}
			else
			{
				BrushLayer layer = troopTypeIconBrush.GetLayer(this.MurdererType);
				sprite = ((layer != null) ? layer.Sprite : null);
			}
			murdererTypeWidget.Sprite = sprite;
			Widget victimTypeWidget = this.VictimTypeWidget;
			Brush troopTypeIconBrush2 = this.TroopTypeIconBrush;
			Sprite sprite2;
			if (troopTypeIconBrush2 == null)
			{
				sprite2 = null;
			}
			else
			{
				BrushLayer layer2 = troopTypeIconBrush2.GetLayer(this.VictimType);
				sprite2 = ((layer2 != null) ? layer2.Sprite : null);
			}
			victimTypeWidget.Sprite = sprite2;
			this.ActionIconWidget.Sprite = this.ActionIconWidget.Context.SpriteData.GetSprite("General\\Mission\\PersonalKillfeed\\" + this.GetSpriteName());
			this.ActionIconWidget.Color = (this.IsUnconscious ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 0f, 0f, 1f));
			if (string.IsNullOrEmpty(this.VictimName))
			{
				this.VictimNameWidget.IsVisible = false;
				this.ActionIconWidget.MarginRight = 0f;
				this.VictimTypeWidget.MarginLeft = 5f;
			}
			if (string.IsNullOrEmpty(this.MurdererName))
			{
				this.MurdererNameWidget.IsVisible = false;
				this.ActionIconWidget.MarginLeft = 0f;
				this.MurdererTypeWidget.MarginRight = 5f;
			}
			if (this.IsSuicide)
			{
				this.MurdererNameWidget.IsVisible = false;
				this.MurdererTypeWidget.IsVisible = false;
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0002544F File Offset: 0x0002364F
		private string GetSpriteName()
		{
			if (this.IsDrowning)
			{
				return "drowning_kill_icon";
			}
			if (this.IsHeadshot)
			{
				return "headshot_kill_icon";
			}
			return "kill_feed_skull";
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00025472 File Offset: 0x00023672
		public void SetSpeedModifier(float newSpeed)
		{
			if (newSpeed > this._speedModifier)
			{
				this._speedModifier = newSpeed;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x00025484 File Offset: 0x00023684
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x0002548C File Offset: 0x0002368C
		[Editor(false)]
		public string MurdererName
		{
			get
			{
				return this._murdererName;
			}
			set
			{
				if (value != this._murdererName)
				{
					this._murdererName = value;
					base.OnPropertyChanged<string>(value, "MurdererName");
				}
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x000254AF File Offset: 0x000236AF
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x000254B7 File Offset: 0x000236B7
		[Editor(false)]
		public string MurdererType
		{
			get
			{
				return this._murdererType;
			}
			set
			{
				if (value != this._murdererType)
				{
					this._murdererType = value;
					base.OnPropertyChanged<string>(value, "MurdererType");
				}
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000254DA File Offset: 0x000236DA
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x000254E2 File Offset: 0x000236E2
		[Editor(false)]
		public string VictimName
		{
			get
			{
				return this._victimName;
			}
			set
			{
				if (value != this._victimName)
				{
					this._victimName = value;
					base.OnPropertyChanged<string>(value, "VictimName");
				}
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x00025505 File Offset: 0x00023705
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x0002550D File Offset: 0x0002370D
		[Editor(false)]
		public string VictimType
		{
			get
			{
				return this._victimType;
			}
			set
			{
				if (value != this._victimType)
				{
					this._victimType = value;
					base.OnPropertyChanged<string>(value, "VictimType");
				}
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00025530 File Offset: 0x00023730
		// (set) Token: 0x06000D9C RID: 3484 RVA: 0x00025538 File Offset: 0x00023738
		[Editor(false)]
		public bool IsUnconscious
		{
			get
			{
				return this._isUnconscious;
			}
			set
			{
				if (value != this._isUnconscious)
				{
					this._isUnconscious = value;
					base.OnPropertyChanged(value, "IsUnconscious");
				}
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00025556 File Offset: 0x00023756
		// (set) Token: 0x06000D9E RID: 3486 RVA: 0x0002555E File Offset: 0x0002375E
		[Editor(false)]
		public bool IsHeadshot
		{
			get
			{
				return this._isHeadshot;
			}
			set
			{
				if (value != this._isHeadshot)
				{
					this._isHeadshot = value;
					base.OnPropertyChanged(value, "IsHeadshot");
				}
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0002557C File Offset: 0x0002377C
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x00025584 File Offset: 0x00023784
		[Editor(false)]
		public bool IsSuicide
		{
			get
			{
				return this._isSuicide;
			}
			set
			{
				if (value != this._isSuicide)
				{
					this._isSuicide = value;
					base.OnPropertyChanged(value, "IsSuicide");
				}
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x000255A2 File Offset: 0x000237A2
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x000255AA File Offset: 0x000237AA
		[Editor(false)]
		public bool IsDrowning
		{
			get
			{
				return this._isDrowning;
			}
			set
			{
				if (value != this._isDrowning)
				{
					this._isDrowning = value;
					base.OnPropertyChanged(value, "IsDrowning");
				}
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x000255C8 File Offset: 0x000237C8
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x000255D0 File Offset: 0x000237D0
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

		// Token: 0x0400061F RID: 1567
		private float _speedModifier = 1f;

		// Token: 0x04000621 RID: 1569
		private bool _initialized;

		// Token: 0x04000622 RID: 1570
		private string _murdererName;

		// Token: 0x04000623 RID: 1571
		private string _murdererType;

		// Token: 0x04000624 RID: 1572
		private string _victimName;

		// Token: 0x04000625 RID: 1573
		private string _victimType;

		// Token: 0x04000626 RID: 1574
		private bool _isUnconscious;

		// Token: 0x04000627 RID: 1575
		private bool _isHeadshot;

		// Token: 0x04000628 RID: 1576
		private bool _isSuicide;

		// Token: 0x04000629 RID: 1577
		private bool _isDrowning;

		// Token: 0x0400062A RID: 1578
		private bool _isPaused;
	}
}
