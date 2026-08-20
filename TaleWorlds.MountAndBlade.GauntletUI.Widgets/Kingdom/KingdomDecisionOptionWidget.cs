using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x02000134 RID: 308
	public class KingdomDecisionOptionWidget : Widget
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x0002C351 File Offset: 0x0002A551
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x0002C359 File Offset: 0x0002A559
		public Widget SealVisualWidget { get; set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x0002C362 File Offset: 0x0002A562
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x0002C36A File Offset: 0x0002A56A
		public DecisionSupportStrengthListPanel StrengthWidget { get; set; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x0002C373 File Offset: 0x0002A573
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x0002C37B File Offset: 0x0002A57B
		public bool IsPlayerSupporter { get; set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0002C384 File Offset: 0x0002A584
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x0002C38C File Offset: 0x0002A58C
		public bool IsAbstain { get; set; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0002C395 File Offset: 0x0002A595
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x0002C39D File Offset: 0x0002A59D
		public float SealStartWidth { get; set; } = 232f;

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0002C3A6 File Offset: 0x0002A5A6
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x0002C3AE File Offset: 0x0002A5AE
		public float SealStartHeight { get; set; } = 232f;

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x0002C3B7 File Offset: 0x0002A5B7
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x0002C3BF File Offset: 0x0002A5BF
		public float SealEndWidth { get; set; } = 140f;

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x0002C3C8 File Offset: 0x0002A5C8
		// (set) Token: 0x06001013 RID: 4115 RVA: 0x0002C3D0 File Offset: 0x0002A5D0
		public float SealEndHeight { get; set; } = 140f;

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x0002C3D9 File Offset: 0x0002A5D9
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x0002C3E1 File Offset: 0x0002A5E1
		public float SealAnimLength { get; set; } = 0.2f;

		// Token: 0x06001016 RID: 4118 RVA: 0x0002C3EC File Offset: 0x0002A5EC
		public KingdomDecisionOptionWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0002C444 File Offset: 0x0002A644
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.StrengthWidget.IsVisible = (!this.IsAbstain && this.IsPlayerSupporter && this.IsOptionSelected && !this.IsKingsOption && !this._isKingsDecisionDone);
			if (this._animStartTime != -1f && base.EventManager.Time - this._animStartTime < this.SealAnimLength)
			{
				this.SealVisualWidget.IsVisible = true;
				float amount = (base.EventManager.Time - this._animStartTime) / this.SealAnimLength;
				this.SealVisualWidget.SuggestedWidth = Mathf.Lerp(this.SealStartWidth, this.SealEndWidth, amount);
				this.SealVisualWidget.SuggestedHeight = Mathf.Lerp(this.SealStartHeight, this.SealEndHeight, amount);
				this.SealVisualWidget.SetGlobalAlphaRecursively(Mathf.Lerp(0f, 1f, amount));
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0002C534 File Offset: 0x0002A734
		internal void OnKingsDecisionDone()
		{
			this._isKingsDecisionDone = true;
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0002C53D File Offset: 0x0002A73D
		internal void OnFinalDone()
		{
			this._isKingsDecisionDone = false;
			this._animStartTime = -1f;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0002C551 File Offset: 0x0002A751
		private void OnSelectionChange(bool value)
		{
			if (!this.IsPlayerSupporter)
			{
				this.SealVisualWidget.IsVisible = value;
				this.SealVisualWidget.SetGlobalAlphaRecursively(0.2f);
				return;
			}
			this.SealVisualWidget.IsVisible = false;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0002C584 File Offset: 0x0002A784
		private void HandleKingsOption()
		{
			this._animStartTime = base.EventManager.Time;
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x0002C597 File Offset: 0x0002A797
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x0002C59F File Offset: 0x0002A79F
		[Editor(false)]
		public bool IsOptionSelected
		{
			get
			{
				return this._isOptionSelected;
			}
			set
			{
				if (this._isOptionSelected != value)
				{
					this._isOptionSelected = value;
					base.OnPropertyChanged(value, "IsOptionSelected");
					this.OnSelectionChange(value);
					base.GamepadNavigationIndex = (value ? -1 : 0);
				}
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x0002C5D1 File Offset: 0x0002A7D1
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x0002C5D9 File Offset: 0x0002A7D9
		[Editor(false)]
		public bool IsKingsOption
		{
			get
			{
				return this._isKingsOption;
			}
			set
			{
				if (this._isKingsOption != value)
				{
					this._isKingsOption = value;
					base.OnPropertyChanged(value, "IsKingsOption");
					this.HandleKingsOption();
				}
			}
		}

		// Token: 0x0400074C RID: 1868
		private float _animStartTime = -1f;

		// Token: 0x0400074D RID: 1869
		private bool _isKingsDecisionDone;

		// Token: 0x0400074E RID: 1870
		private bool _isOptionSelected;

		// Token: 0x0400074F RID: 1871
		public bool _isKingsOption;
	}
}
