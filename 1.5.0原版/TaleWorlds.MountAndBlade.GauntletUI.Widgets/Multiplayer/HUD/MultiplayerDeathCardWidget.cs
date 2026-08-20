using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.HUD
{
	// Token: 0x020000C7 RID: 199
	public class MultiplayerDeathCardWidget : Widget
	{
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0001D7DF File Offset: 0x0001B9DF
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0001D7E7 File Offset: 0x0001B9E7
		public TextWidget WeaponTextWidget { get; set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0001D7F0 File Offset: 0x0001B9F0
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x0001D7F8 File Offset: 0x0001B9F8
		public TextWidget TitleTextWidget { get; set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0001D801 File Offset: 0x0001BA01
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x0001D809 File Offset: 0x0001BA09
		public ScrollingRichTextWidget KillerNameTextWidget { get; set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x0001D812 File Offset: 0x0001BA12
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x0001D81A File Offset: 0x0001BA1A
		public Widget KillCountContainer { get; set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0001D823 File Offset: 0x0001BA23
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x0001D82B File Offset: 0x0001BA2B
		public Brush SelfInflictedTitleBrush { get; set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0001D834 File Offset: 0x0001BA34
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x0001D83C File Offset: 0x0001BA3C
		public Brush NormalBrushTitleBrush { get; set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x0001D845 File Offset: 0x0001BA45
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x0001D84D File Offset: 0x0001BA4D
		public float FadeInModifier { get; set; } = 2f;

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0001D856 File Offset: 0x0001BA56
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x0001D85E File Offset: 0x0001BA5E
		public float FadeOutModifier { get; set; } = 10f;

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0001D867 File Offset: 0x0001BA67
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x0001D86F File Offset: 0x0001BA6F
		public float StayTime { get; set; } = 7f;

		// Token: 0x06000A84 RID: 2692 RVA: 0x0001D878 File Offset: 0x0001BA78
		public MultiplayerDeathCardWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0001D8A4 File Offset: 0x0001BAA4
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this._initialized = true;
				base.IsEnabled = false;
				this._initAlpha = base.AlphaFactor;
				this.SetGlobalAlphaRecursively(this._targetAlpha);
			}
			if (Math.Abs(base.AlphaFactor - this._targetAlpha) > 1E-45f)
			{
				float num = (base.AlphaFactor > this._targetAlpha) ? this.FadeOutModifier : this.FadeInModifier;
				float alphaFactor = Mathf.Lerp(base.AlphaFactor, this._targetAlpha, dt * num);
				this.SetGlobalAlphaRecursively(alphaFactor);
			}
			if ((this.IsActive && base.AlphaFactor < 1E-45f) || base.Context.EventManager.Time - this._activeTimeStart > this.StayTime)
			{
				this.IsActive = false;
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0001D974 File Offset: 0x0001BB74
		private void HandleIsActiveToggle(bool isActive)
		{
			this._targetAlpha = (isActive ? 1f : 0f);
			if (isActive)
			{
				this._activeTimeStart = base.Context.EventManager.Time;
			}
			this.KillCountContainer.IsVisible = (!this.IsSelfInflicted && this.KillCountsEnabled);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0001D9CC File Offset: 0x0001BBCC
		private void HandleSelfInflictedToggle(bool isSelfInflicted)
		{
			this.TitleTextWidget.IsVisible = true;
			this.TitleTextWidget.Brush = (isSelfInflicted ? this.SelfInflictedTitleBrush : this.NormalBrushTitleBrush);
			this.KillerNameTextWidget.IsVisible = !isSelfInflicted;
			this.WeaponTextWidget.IsVisible = !isSelfInflicted;
			this.KillCountContainer.IsVisible = (!this.IsSelfInflicted && this.KillCountsEnabled);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0001DA3B File Offset: 0x0001BC3B
		private void HandleKillCountsEnabledSwitch(bool killCountsEnabled)
		{
			this.KillCountContainer.IsVisible = killCountsEnabled;
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0001DA49 File Offset: 0x0001BC49
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x0001DA51 File Offset: 0x0001BC51
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (value != this._isActive)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
					this.HandleIsActiveToggle(value);
				}
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0001DA76 File Offset: 0x0001BC76
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0001DA7E File Offset: 0x0001BC7E
		public bool IsSelfInflicted
		{
			get
			{
				return this._isSelfInflicted;
			}
			set
			{
				if (value != this._isSelfInflicted)
				{
					this._isSelfInflicted = value;
					base.OnPropertyChanged(value, "IsSelfInflicted");
					this.HandleSelfInflictedToggle(value);
				}
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0001DAA3 File Offset: 0x0001BCA3
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x0001DAAB File Offset: 0x0001BCAB
		public bool KillCountsEnabled
		{
			get
			{
				return this._killCountsEnabled;
			}
			set
			{
				if (value != this._killCountsEnabled)
				{
					this._killCountsEnabled = value;
					base.OnPropertyChanged(value, "KillCountsEnabled");
					this.HandleKillCountsEnabledSwitch(value);
				}
			}
		}

		// Token: 0x040004C8 RID: 1224
		private float _targetAlpha;

		// Token: 0x040004C9 RID: 1225
		private float _initAlpha;

		// Token: 0x040004CD RID: 1229
		private float _activeTimeStart;

		// Token: 0x040004CE RID: 1230
		private bool _initialized;

		// Token: 0x040004CF RID: 1231
		private bool _isActive;

		// Token: 0x040004D0 RID: 1232
		private bool _isSelfInflicted;

		// Token: 0x040004D1 RID: 1233
		private bool _killCountsEnabled;
	}
}
