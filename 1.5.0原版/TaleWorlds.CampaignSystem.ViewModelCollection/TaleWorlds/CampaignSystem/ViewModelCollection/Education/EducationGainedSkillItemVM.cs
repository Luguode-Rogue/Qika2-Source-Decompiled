using System;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Education
{
	// Token: 0x020000F8 RID: 248
	public class EducationGainedSkillItemVM : ViewModel
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x0005779F File Offset: 0x0005599F
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x000577A7 File Offset: 0x000559A7
		public SkillObject SkillObj { get; private set; }

		// Token: 0x0600163B RID: 5691 RVA: 0x000577B0 File Offset: 0x000559B0
		public EducationGainedSkillItemVM(SkillObject skill)
		{
			this.FocusPointGainList = new MBBindingList<BoolItemWithActionVM>();
			this.SkillObj = skill;
			this.SkillId = this.SkillObj.StringId;
			this.Skill = new EncyclopediaSkillVM(skill, 0);
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000577E8 File Offset: 0x000559E8
		public void SetFocusValue(int gainedFromOtherStages, int gainedFromCurrentStage)
		{
			this.FocusPointGainList.Clear();
			for (int i = 0; i < gainedFromOtherStages; i++)
			{
				this.FocusPointGainList.Add(new BoolItemWithActionVM(null, false, null));
			}
			for (int j = 0; j < gainedFromCurrentStage; j++)
			{
				this.FocusPointGainList.Add(new BoolItemWithActionVM(null, true, null));
			}
			this.HasFocusIncreasedInCurrentStage = (gainedFromCurrentStage > 0);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00057848 File Offset: 0x00055A48
		public void SetSkillValue(int gaintedFromOtherStages, int gainedFromCurrentStage)
		{
			this.SkillValueInt = gaintedFromOtherStages + gainedFromCurrentStage;
			this.HasSkillValueIncreasedInCurrentStage = (gainedFromCurrentStage > 0);
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0005785D File Offset: 0x00055A5D
		internal void ResetValues()
		{
			this.SetFocusValue(0, 0);
			this.SetSkillValue(0, 0);
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x0005786F File Offset: 0x00055A6F
		// (set) Token: 0x06001640 RID: 5696 RVA: 0x00057877 File Offset: 0x00055A77
		[DataSourceProperty]
		public string SkillId
		{
			get
			{
				return this._skillId;
			}
			set
			{
				if (value != this._skillId)
				{
					this._skillId = value;
					base.OnPropertyChangedWithValue<string>(value, "SkillId");
				}
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001641 RID: 5697 RVA: 0x0005789A File Offset: 0x00055A9A
		// (set) Token: 0x06001642 RID: 5698 RVA: 0x000578A2 File Offset: 0x00055AA2
		[DataSourceProperty]
		public int SkillValueInt
		{
			get
			{
				return this._skillValueInt;
			}
			set
			{
				if (value != this._skillValueInt)
				{
					this._skillValueInt = value;
					base.OnPropertyChangedWithValue(value, "SkillValueInt");
				}
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001643 RID: 5699 RVA: 0x000578C0 File Offset: 0x00055AC0
		// (set) Token: 0x06001644 RID: 5700 RVA: 0x000578C8 File Offset: 0x00055AC8
		[DataSourceProperty]
		public EncyclopediaSkillVM Skill
		{
			get
			{
				return this._skill;
			}
			set
			{
				if (value != this._skill)
				{
					this._skill = value;
					base.OnPropertyChangedWithValue<EncyclopediaSkillVM>(value, "Skill");
				}
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x000578E6 File Offset: 0x00055AE6
		// (set) Token: 0x06001646 RID: 5702 RVA: 0x000578EE File Offset: 0x00055AEE
		[DataSourceProperty]
		public bool HasFocusIncreasedInCurrentStage
		{
			get
			{
				return this._hasFocusIncreasedInCurrentStage;
			}
			set
			{
				if (value != this._hasFocusIncreasedInCurrentStage)
				{
					this._hasFocusIncreasedInCurrentStage = value;
					base.OnPropertyChangedWithValue(value, "HasFocusIncreasedInCurrentStage");
				}
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x0005790C File Offset: 0x00055B0C
		// (set) Token: 0x06001648 RID: 5704 RVA: 0x00057914 File Offset: 0x00055B14
		[DataSourceProperty]
		public bool HasSkillValueIncreasedInCurrentStage
		{
			get
			{
				return this._hasSkillValueIncreasedInCurrentStage;
			}
			set
			{
				if (value != this._hasSkillValueIncreasedInCurrentStage)
				{
					this._hasSkillValueIncreasedInCurrentStage = value;
					base.OnPropertyChangedWithValue(value, "HasSkillValueIncreasedInCurrentStage");
				}
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x00057932 File Offset: 0x00055B32
		// (set) Token: 0x0600164A RID: 5706 RVA: 0x0005793A File Offset: 0x00055B3A
		[DataSourceProperty]
		public MBBindingList<BoolItemWithActionVM> FocusPointGainList
		{
			get
			{
				return this._focusPointGainList;
			}
			set
			{
				if (value != this._focusPointGainList)
				{
					this._focusPointGainList = value;
					base.OnPropertyChangedWithValue<MBBindingList<BoolItemWithActionVM>>(value, "FocusPointGainList");
				}
			}
		}

		// Token: 0x04000A10 RID: 2576
		private string _skillId;

		// Token: 0x04000A11 RID: 2577
		private EncyclopediaSkillVM _skill;

		// Token: 0x04000A12 RID: 2578
		private bool _hasFocusIncreasedInCurrentStage;

		// Token: 0x04000A13 RID: 2579
		private bool _hasSkillValueIncreasedInCurrentStage;

		// Token: 0x04000A14 RID: 2580
		private int _skillValueInt;

		// Token: 0x04000A15 RID: 2581
		private MBBindingList<BoolItemWithActionVM> _focusPointGainList;
	}
}
