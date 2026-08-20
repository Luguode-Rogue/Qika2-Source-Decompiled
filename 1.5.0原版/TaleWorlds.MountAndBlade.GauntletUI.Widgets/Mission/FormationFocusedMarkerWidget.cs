using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000DE RID: 222
	public class FormationFocusedMarkerWidget : BrushWidget
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0001FDE9 File Offset: 0x0001DFE9
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0001FDF1 File Offset: 0x0001DFF1
		public int NormalSize { get; set; } = 55;

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0001FDFA File Offset: 0x0001DFFA
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x0001FE02 File Offset: 0x0001E002
		public int FocusedSize { get; set; } = 60;

		// Token: 0x06000B6C RID: 2924 RVA: 0x0001FE0B File Offset: 0x0001E00B
		public FormationFocusedMarkerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0001FE24 File Offset: 0x0001E024
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.UpdateVisibility();
			if (base.IsVisible)
			{
				this.UpdateSize();
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0001FE41 File Offset: 0x0001E041
		private void UpdateVisibility()
		{
			base.IsVisible = (this.IsTargetingAFormation || (this.IsFormationTargetRelevant && this.IsCenterOfFocus));
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0001FE68 File Offset: 0x0001E068
		private void UpdateSize()
		{
			float num4;
			if (this.IsCenterOfFocus)
			{
				float num = (float)(this.IsTargetingAFormation ? (this.FocusedSize + 3) : this.FocusedSize);
				float num2 = MathF.Sin(base.EventManager.Time * 5f);
				num2 = (num2 + 1f) / 2f;
				float num3 = (num - (float)this.NormalSize) * num2;
				num4 = (float)this.NormalSize + num3;
			}
			else
			{
				num4 = (float)this.NormalSize;
			}
			base.ScaledSuggestedHeight = num4 * base._scaleToUse;
			base.ScaledSuggestedWidth = num4 * base._scaleToUse;
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0001FEF5 File Offset: 0x0001E0F5
		private void UpdateState()
		{
			this.SetState(this.IsTargetingAFormation ? "Targeting" : "Default");
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0001FF11 File Offset: 0x0001E111
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0001FF19 File Offset: 0x0001E119
		public bool IsCenterOfFocus
		{
			get
			{
				return this._isCenterOfFocus;
			}
			set
			{
				if (this._isCenterOfFocus != value)
				{
					this._isCenterOfFocus = value;
					base.OnPropertyChanged(value, "IsCenterOfFocus");
				}
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0001FF37 File Offset: 0x0001E137
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x0001FF3F File Offset: 0x0001E13F
		public bool IsFormationTargetRelevant
		{
			get
			{
				return this._isFormationTargetRelevant;
			}
			set
			{
				if (this._isFormationTargetRelevant != value)
				{
					this._isFormationTargetRelevant = value;
					base.OnPropertyChanged(value, "IsFormationTargetRelevant");
				}
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0001FF5D File Offset: 0x0001E15D
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0001FF65 File Offset: 0x0001E165
		public bool IsTargetingAFormation
		{
			get
			{
				return this._isTargetingAFormation;
			}
			set
			{
				if (this._isTargetingAFormation != value)
				{
					this._isTargetingAFormation = value;
					base.OnPropertyChanged(value, "IsTargetingAFormation");
					this.UpdateState();
				}
			}
		}

		// Token: 0x04000527 RID: 1319
		private bool _isCenterOfFocus;

		// Token: 0x04000528 RID: 1320
		private bool _isFormationTargetRelevant;

		// Token: 0x04000529 RID: 1321
		private bool _isTargetingAFormation;
	}
}
