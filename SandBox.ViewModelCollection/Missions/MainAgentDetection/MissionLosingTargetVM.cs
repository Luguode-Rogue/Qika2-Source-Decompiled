using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.MainAgentDetection
{
	// Token: 0x02000044 RID: 68
	public class MissionLosingTargetVM : ViewModel
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x00011EBF File Offset: 0x000100BF
		public MissionLosingTargetVM()
		{
			this.RefreshValues();
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00011ECD File Offset: 0x000100CD
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.LosingTargetWarningText = new TextObject("{=kXy4R7ca}You are about to lose the target.", null).ToString();
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00011EEB File Offset: 0x000100EB
		public void UpdateLosingTargetValues(bool isLosingTarget, float losingTargetTimer, float losingTargetTreshold)
		{
			this.IsLosingTarget = isLosingTarget;
			this.LosingTargetRatio = MathF.Clamp(losingTargetTimer / losingTargetTreshold * 100f, 0f, 100f);
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00011F12 File Offset: 0x00010112
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00011F1A File Offset: 0x0001011A
		[DataSourceProperty]
		public bool IsLosingTarget
		{
			get
			{
				return this._isLosingTarget;
			}
			set
			{
				if (value != this._isLosingTarget)
				{
					this._isLosingTarget = value;
					base.OnPropertyChangedWithValue(value, "IsLosingTarget");
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00011F38 File Offset: 0x00010138
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00011F40 File Offset: 0x00010140
		[DataSourceProperty]
		public float LosingTargetRatio
		{
			get
			{
				return this._losingTargetRatio;
			}
			set
			{
				if (value != this._losingTargetRatio)
				{
					this._losingTargetRatio = value;
					base.OnPropertyChangedWithValue(value, "LosingTargetRatio");
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00011F5E File Offset: 0x0001015E
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00011F66 File Offset: 0x00010166
		[DataSourceProperty]
		public string LosingTargetWarningText
		{
			get
			{
				return this._losingTargetWarningText;
			}
			set
			{
				if (value != this._losingTargetWarningText)
				{
					this._losingTargetWarningText = value;
					base.OnPropertyChangedWithValue<string>(value, "LosingTargetWarningText");
				}
			}
		}

		// Token: 0x04000243 RID: 579
		private bool _isLosingTarget;

		// Token: 0x04000244 RID: 580
		private float _losingTargetRatio;

		// Token: 0x04000245 RID: 581
		private string _losingTargetWarningText;
	}
}
