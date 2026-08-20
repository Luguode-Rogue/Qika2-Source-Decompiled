using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Quests
{
	// Token: 0x02000024 RID: 36
	public class QuestStageTaskVM : ViewModel
	{
		// Token: 0x0600023C RID: 572 RVA: 0x0001390B File Offset: 0x00011B0B
		public QuestStageTaskVM(TextObject taskName, int currentProgress, int targetProgress, LogType type)
		{
			this._taskNameObj = taskName;
			this.CurrentProgress = currentProgress;
			this.TargetProgress = targetProgress;
			base.OnPropertyChanged("NegativeTargetProgress");
			this.ProgressType = (int)type;
			this.RefreshValues();
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00013941 File Offset: 0x00011B41
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TaskName = this._taskNameObj.ToString();
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0001395A File Offset: 0x00011B5A
		public void ExecuteLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0001396C File Offset: 0x00011B6C
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00013974 File Offset: 0x00011B74
		[DataSourceProperty]
		public string TaskName
		{
			get
			{
				return this._taskName;
			}
			set
			{
				if (value != this._taskName)
				{
					this._taskName = value;
					base.OnPropertyChangedWithValue<string>(value, "TaskName");
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00013997 File Offset: 0x00011B97
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0001399F File Offset: 0x00011B9F
		[DataSourceProperty]
		public bool IsValid
		{
			get
			{
				return this._isValid;
			}
			set
			{
				if (value != this._isValid)
				{
					this._isValid = value;
					base.OnPropertyChangedWithValue(value, "IsValid");
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000243 RID: 579 RVA: 0x000139BD File Offset: 0x00011BBD
		// (set) Token: 0x06000244 RID: 580 RVA: 0x000139C5 File Offset: 0x00011BC5
		[DataSourceProperty]
		public int CurrentProgress
		{
			get
			{
				return this._currentProgress;
			}
			set
			{
				if (value != this._currentProgress)
				{
					this._currentProgress = value;
					base.OnPropertyChangedWithValue(value, "CurrentProgress");
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000139E3 File Offset: 0x00011BE3
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000139EB File Offset: 0x00011BEB
		[DataSourceProperty]
		public int TargetProgress
		{
			get
			{
				return this._targetProgress;
			}
			set
			{
				if (value != this._targetProgress)
				{
					this._targetProgress = value;
					base.OnPropertyChangedWithValue(value, "TargetProgress");
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00013A09 File Offset: 0x00011C09
		[DataSourceProperty]
		public int NegativeTargetProgress
		{
			get
			{
				return this._targetProgress * -1;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00013A13 File Offset: 0x00011C13
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00013A1B File Offset: 0x00011C1B
		[DataSourceProperty]
		public int ProgressType
		{
			get
			{
				return this._progressType;
			}
			set
			{
				if (value != this._progressType)
				{
					this._progressType = value;
					base.OnPropertyChangedWithValue(value, "ProgressType");
				}
			}
		}

		// Token: 0x04000104 RID: 260
		private readonly TextObject _taskNameObj;

		// Token: 0x04000105 RID: 261
		private string _taskName;

		// Token: 0x04000106 RID: 262
		private int _currentProgress;

		// Token: 0x04000107 RID: 263
		private int _targetProgress;

		// Token: 0x04000108 RID: 264
		private int _progressType;

		// Token: 0x04000109 RID: 265
		private bool _isValid;
	}
}
