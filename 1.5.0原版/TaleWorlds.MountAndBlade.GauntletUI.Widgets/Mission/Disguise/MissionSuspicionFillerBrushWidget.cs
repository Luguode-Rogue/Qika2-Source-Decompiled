using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.Disguise
{
	// Token: 0x02000101 RID: 257
	public class MissionSuspicionFillerBrushWidget : Widget
	{
		// Token: 0x06000DD5 RID: 3541 RVA: 0x00026181 File Offset: 0x00024381
		public MissionSuspicionFillerBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0002618C File Offset: 0x0002438C
		private void UpdateBrushState(float suspicionRatio)
		{
			if (suspicionRatio >= 1f)
			{
				BrushWidget circleIcon = this.CircleIcon;
				if (circleIcon != null)
				{
					circleIcon.SetState("Full");
				}
				Widget detectionFillContainer = this.DetectionFillContainer;
				if (detectionFillContainer != null)
				{
					detectionFillContainer.SetState("Full");
				}
				BrushWidget exclamationMark = this.ExclamationMark;
				if (exclamationMark == null)
				{
					return;
				}
				exclamationMark.SetState("Full");
				return;
			}
			else if (suspicionRatio > this._currentSuspicionRatio)
			{
				BrushWidget circleIcon2 = this.CircleIcon;
				if (circleIcon2 != null)
				{
					circleIcon2.SetState("Increasing");
				}
				Widget detectionFillContainer2 = this.DetectionFillContainer;
				if (detectionFillContainer2 != null)
				{
					detectionFillContainer2.SetState("Increasing");
				}
				BrushWidget exclamationMark2 = this.ExclamationMark;
				if (exclamationMark2 == null)
				{
					return;
				}
				exclamationMark2.SetState("Increasing");
				return;
			}
			else
			{
				BrushWidget circleIcon3 = this.CircleIcon;
				if (circleIcon3 != null)
				{
					circleIcon3.SetState("Decreasing");
				}
				Widget detectionFillContainer3 = this.DetectionFillContainer;
				if (detectionFillContainer3 != null)
				{
					detectionFillContainer3.SetState("Decreasing");
				}
				BrushWidget exclamationMark3 = this.ExclamationMark;
				if (exclamationMark3 == null)
				{
					return;
				}
				exclamationMark3.SetState("Decreasing");
				return;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0002626F File Offset: 0x0002446F
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x00026277 File Offset: 0x00024477
		public float CurrentSuspicionRatio
		{
			get
			{
				return this._currentSuspicionRatio;
			}
			set
			{
				if (value != this._currentSuspicionRatio)
				{
					this.UpdateBrushState(value);
					this._currentSuspicionRatio = value;
					base.OnPropertyChanged(value, "CurrentSuspicionRatio");
				}
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0002629C File Offset: 0x0002449C
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x000262A4 File Offset: 0x000244A4
		public BrushWidget ExclamationMark
		{
			get
			{
				return this._exclamationMark;
			}
			set
			{
				if (value != this._exclamationMark)
				{
					this._exclamationMark = value;
					base.OnPropertyChanged<BrushWidget>(value, "ExclamationMark");
				}
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x000262C2 File Offset: 0x000244C2
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x000262CA File Offset: 0x000244CA
		public Widget DetectionFillContainer
		{
			get
			{
				return this._detectionFillContainer;
			}
			set
			{
				if (value != this._detectionFillContainer)
				{
					this._detectionFillContainer = value;
					base.OnPropertyChanged<Widget>(value, "DetectionFillContainer");
				}
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x000262E8 File Offset: 0x000244E8
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x000262F0 File Offset: 0x000244F0
		public BrushWidget CircleIcon
		{
			get
			{
				return this._circleIcon;
			}
			set
			{
				if (value != this._circleIcon)
				{
					this._circleIcon = value;
					base.OnPropertyChanged<BrushWidget>(value, "CircleIcon");
				}
			}
		}

		// Token: 0x04000644 RID: 1604
		private float _currentSuspicionRatio;

		// Token: 0x04000645 RID: 1605
		private BrushWidget _exclamationMark;

		// Token: 0x04000646 RID: 1606
		private Widget _detectionFillContainer;

		// Token: 0x04000647 RID: 1607
		private BrushWidget _circleIcon;
	}
}
