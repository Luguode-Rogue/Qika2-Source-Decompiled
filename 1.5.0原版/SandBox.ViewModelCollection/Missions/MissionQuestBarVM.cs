using System;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Missions
{
	// Token: 0x0200002E RID: 46
	public class MissionQuestBarVM : ViewModel
	{
		// Token: 0x060003BE RID: 958 RVA: 0x00010248 File Offset: 0x0000E448
		public void UpdateQuestValues(float minDetectionLevel, float maxDetectionLevel, float currentDetectionLevel)
		{
			this.MinimumQuestLevel = minDetectionLevel;
			this.MaximumQuestLevel = maxDetectionLevel;
			this.CurrentQuestLevel = currentDetectionLevel;
			this.CurrentQuestLevelRatio = MBMath.InverseLerp(this.MinimumQuestLevel, this.MaximumQuestLevel, this.CurrentQuestLevel);
			this.HasQuestLevel = (this.CurrentQuestLevel > 0f);
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0001029A File Offset: 0x0000E49A
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x000102A2 File Offset: 0x0000E4A2
		[DataSourceProperty]
		public bool HasQuestLevel
		{
			get
			{
				return this._hasQuestLevel;
			}
			set
			{
				if (value != this._hasQuestLevel)
				{
					this._hasQuestLevel = value;
					base.OnPropertyChangedWithValue(value, "HasQuestLevel");
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000102C0 File Offset: 0x0000E4C0
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x000102C8 File Offset: 0x0000E4C8
		[DataSourceProperty]
		public float MinimumQuestLevel
		{
			get
			{
				return this._minimumQuestLevel;
			}
			set
			{
				if (value != this._minimumQuestLevel)
				{
					this._minimumQuestLevel = value;
					base.OnPropertyChangedWithValue(value, "MinimumQuestLevel");
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000102E6 File Offset: 0x0000E4E6
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x000102EE File Offset: 0x0000E4EE
		[DataSourceProperty]
		public float MaximumQuestLevel
		{
			get
			{
				return this._maximumQuestLevel;
			}
			set
			{
				if (value != this._maximumQuestLevel)
				{
					this._maximumQuestLevel = value;
					base.OnPropertyChangedWithValue(value, "MaximumQuestLevel");
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0001030C File Offset: 0x0000E50C
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00010314 File Offset: 0x0000E514
		[DataSourceProperty]
		public float CurrentQuestLevel
		{
			get
			{
				return this._currentQuestLevel;
			}
			set
			{
				if (value != this._currentQuestLevel)
				{
					this._currentQuestLevel = value;
					base.OnPropertyChangedWithValue(value, "CurrentQuestLevel");
				}
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00010332 File Offset: 0x0000E532
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0001033A File Offset: 0x0000E53A
		[DataSourceProperty]
		public float CurrentQuestLevelRatio
		{
			get
			{
				return this._currentQuestLevelRatio;
			}
			set
			{
				if (value != this._currentQuestLevelRatio)
				{
					this._currentQuestLevelRatio = value;
					base.OnPropertyChangedWithValue(value, "CurrentQuestLevelRatio");
				}
			}
		}

		// Token: 0x040001EB RID: 491
		private bool _hasQuestLevel;

		// Token: 0x040001EC RID: 492
		private float _minimumQuestLevel;

		// Token: 0x040001ED RID: 493
		private float _maximumQuestLevel;

		// Token: 0x040001EE RID: 494
		private float _currentQuestLevel;

		// Token: 0x040001EF RID: 495
		private float _currentQuestLevelRatio;
	}
}
