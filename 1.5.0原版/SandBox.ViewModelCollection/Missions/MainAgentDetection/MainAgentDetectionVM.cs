using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.MainAgentDetection
{
	// Token: 0x02000041 RID: 65
	public class MainAgentDetectionVM : ViewModel
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x00011922 File Offset: 0x0000FB22
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.SuspicionFullText = new TextObject("{=KgTFCWG8}You are suspicious", null).ToString();
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00011940 File Offset: 0x0000FB40
		public void UpdateDetectionValues(float minDetectionLevel, float maxDetectionLevel, float currentDetectionLevel)
		{
			this.MinimumDetectionLevel = minDetectionLevel;
			this.MaximumDetectionLevel = maxDetectionLevel;
			this.CurrentDetectionLevel = currentDetectionLevel;
			this.CurrentDetectionLevelRatio = MBMath.InverseLerp(this.MinimumDetectionLevel, this.MaximumDetectionLevel, this.CurrentDetectionLevel);
			this.HasDetection = (this.CurrentDetectionLevel > 0f);
			this.HasReachedSuspicionTreshold = (this.CurrentDetectionLevel >= this.MaximumDetectionLevel);
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x000119A9 File Offset: 0x0000FBA9
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x000119B1 File Offset: 0x0000FBB1
		[DataSourceProperty]
		public bool HasDetection
		{
			get
			{
				return this._hasDetection;
			}
			set
			{
				if (value != this._hasDetection)
				{
					this._hasDetection = value;
					base.OnPropertyChangedWithValue(value, "HasDetection");
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000119CF File Offset: 0x0000FBCF
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x000119D7 File Offset: 0x0000FBD7
		[DataSourceProperty]
		public bool HasReachedSuspicionTreshold
		{
			get
			{
				return this._hasReachedSuspicionTreshold;
			}
			set
			{
				if (value != this._hasReachedSuspicionTreshold)
				{
					this._hasReachedSuspicionTreshold = value;
					base.OnPropertyChangedWithValue(value, "HasReachedSuspicionTreshold");
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000119F5 File Offset: 0x0000FBF5
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x000119FD File Offset: 0x0000FBFD
		[DataSourceProperty]
		public float MinimumDetectionLevel
		{
			get
			{
				return this._minimumDetectionLevel;
			}
			set
			{
				if (value != this._minimumDetectionLevel)
				{
					this._minimumDetectionLevel = value;
					base.OnPropertyChangedWithValue(value, "MinimumDetectionLevel");
				}
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00011A1B File Offset: 0x0000FC1B
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00011A23 File Offset: 0x0000FC23
		[DataSourceProperty]
		public float MaximumDetectionLevel
		{
			get
			{
				return this._maximumDetectionLevel;
			}
			set
			{
				if (value != this._maximumDetectionLevel)
				{
					this._maximumDetectionLevel = value;
					base.OnPropertyChangedWithValue(value, "MaximumDetectionLevel");
				}
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00011A41 File Offset: 0x0000FC41
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x00011A49 File Offset: 0x0000FC49
		[DataSourceProperty]
		public float CurrentDetectionLevel
		{
			get
			{
				return this._currentDetectionLevel;
			}
			set
			{
				if (value != this._currentDetectionLevel)
				{
					this._currentDetectionLevel = value;
					base.OnPropertyChangedWithValue(value, "CurrentDetectionLevel");
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00011A67 File Offset: 0x0000FC67
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00011A6F File Offset: 0x0000FC6F
		[DataSourceProperty]
		public float CurrentDetectionLevelRatio
		{
			get
			{
				return this._currentDetectionLevelRatio;
			}
			set
			{
				if (value != this._currentDetectionLevelRatio)
				{
					this._currentDetectionLevelRatio = value;
					base.OnPropertyChangedWithValue(value, "CurrentDetectionLevelRatio");
				}
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00011A8D File Offset: 0x0000FC8D
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00011A95 File Offset: 0x0000FC95
		[DataSourceProperty]
		public string SuspicionFullText
		{
			get
			{
				return this._suspicionFullText;
			}
			set
			{
				if (value != this._suspicionFullText)
				{
					this._suspicionFullText = value;
					base.OnPropertyChangedWithValue<string>(value, "SuspicionFullText");
				}
			}
		}

		// Token: 0x0400022D RID: 557
		private bool _hasDetection;

		// Token: 0x0400022E RID: 558
		private bool _hasReachedSuspicionTreshold;

		// Token: 0x0400022F RID: 559
		private float _minimumDetectionLevel;

		// Token: 0x04000230 RID: 560
		private float _maximumDetectionLevel;

		// Token: 0x04000231 RID: 561
		private float _currentDetectionLevel;

		// Token: 0x04000232 RID: 562
		private float _currentDetectionLevelRatio;

		// Token: 0x04000233 RID: 563
		private string _suspicionFullText;
	}
}
