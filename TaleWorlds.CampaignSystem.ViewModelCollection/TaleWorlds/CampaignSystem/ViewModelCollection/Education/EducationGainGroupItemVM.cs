using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Education
{
	// Token: 0x020000F7 RID: 247
	public class EducationGainGroupItemVM : ViewModel
	{
		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x00057624 File Offset: 0x00055824
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x0005762C File Offset: 0x0005582C
		public CharacterAttribute AttributeObj { get; private set; }

		// Token: 0x06001633 RID: 5683 RVA: 0x00057638 File Offset: 0x00055838
		public EducationGainGroupItemVM(CharacterAttribute attributeObj)
		{
			this.AttributeObj = attributeObj;
			this.Skills = new MBBindingList<EducationGainedSkillItemVM>();
			this.Attribute = new EducationGainedAttributeItemVM(this.AttributeObj);
			List<SkillObject> list = TaleWorlds.CampaignSystem.Extensions.Skills.All.ToList<SkillObject>();
			list.Sort(CampaignUIHelper.SkillObjectComparerInstance);
			using (List<SkillObject>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SkillObject skill = enumerator.Current;
					if (!CampaignUIHelper.GetIsNavalSkill(skill) && skill.Attributes.FirstOrDefault<CharacterAttribute>() == this.AttributeObj && !this.Skills.Any((EducationGainedSkillItemVM s) => s.SkillObj == skill))
					{
						this.Skills.Add(new EducationGainedSkillItemVM(skill));
					}
				}
			}
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x0005771C File Offset: 0x0005591C
		public void ResetValues()
		{
			this.Attribute.ResetValues();
			this.Skills.ApplyActionOnAllItems(delegate(EducationGainedSkillItemVM s)
			{
				s.ResetValues();
			});
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x00057753 File Offset: 0x00055953
		// (set) Token: 0x06001636 RID: 5686 RVA: 0x0005775B File Offset: 0x0005595B
		[DataSourceProperty]
		public MBBindingList<EducationGainedSkillItemVM> Skills
		{
			get
			{
				return this._skills;
			}
			set
			{
				if (value != this._skills)
				{
					this._skills = value;
					base.OnPropertyChangedWithValue<MBBindingList<EducationGainedSkillItemVM>>(value, "Skills");
				}
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x00057779 File Offset: 0x00055979
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x00057781 File Offset: 0x00055981
		[DataSourceProperty]
		public EducationGainedAttributeItemVM Attribute
		{
			get
			{
				return this._attribute;
			}
			set
			{
				if (value != this._attribute)
				{
					this._attribute = value;
					base.OnPropertyChangedWithValue<EducationGainedAttributeItemVM>(value, "Attribute");
				}
			}
		}

		// Token: 0x04000A0D RID: 2573
		private MBBindingList<EducationGainedSkillItemVM> _skills;

		// Token: 0x04000A0E RID: 2574
		private EducationGainedAttributeItemVM _attribute;
	}
}
