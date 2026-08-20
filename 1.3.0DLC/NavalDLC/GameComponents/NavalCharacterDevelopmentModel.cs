using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000109 RID: 265
	public class NavalCharacterDevelopmentModel : DefaultCharacterDevelopmentModel
	{
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x0008E983 File Offset: 0x0008CB83
		public override int MaxAttribute
		{
			get
			{
				return base.BaseModel.MaxAttribute;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0008E990 File Offset: 0x0008CB90
		public override int MaxFocusPerSkill
		{
			get
			{
				return base.BaseModel.MaxFocusPerSkill;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x0008E99D File Offset: 0x0008CB9D
		public override int MaxSkillRequiredForEpicPerkBonus
		{
			get
			{
				return base.BaseModel.MaxSkillRequiredForEpicPerkBonus;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x0008E9AA File Offset: 0x0008CBAA
		public override int MinSkillRequiredForEpicPerkBonus
		{
			get
			{
				return base.BaseModel.MinSkillRequiredForEpicPerkBonus;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x0008E9B7 File Offset: 0x0008CBB7
		public override int FocusPointsPerLevel
		{
			get
			{
				return base.BaseModel.FocusPointsPerLevel;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x0008E9C4 File Offset: 0x0008CBC4
		public override int FocusPointsAtStart
		{
			get
			{
				return base.BaseModel.FocusPointsAtStart + 6;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x0008E9D3 File Offset: 0x0008CBD3
		public override int AttributePointsAtStart
		{
			get
			{
				return base.BaseModel.AttributePointsAtStart;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x0008E9E0 File Offset: 0x0008CBE0
		public override int LevelsPerAttributePoint
		{
			get
			{
				return base.BaseModel.LevelsPerAttributePoint;
			}
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x0008E9ED File Offset: 0x0008CBED
		public override ExplainedNumber CalculateLearningLimit(IReadOnlyPropertyOwner<CharacterAttribute> characterAttributes, int focusValue, SkillObject skill, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateLearningLimit(characterAttributes, focusValue, skill, includeDescriptions);
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x0008E9FF File Offset: 0x0008CBFF
		public override ExplainedNumber CalculateLearningRate(IReadOnlyPropertyOwner<CharacterAttribute> characterAttributes, int focusValue, int skillValue, SkillObject skill, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateLearningRate(characterAttributes, focusValue, skillValue, skill, includeDescriptions);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x0008EA13 File Offset: 0x0008CC13
		public override int GetMaxSkillPoint()
		{
			return base.BaseModel.GetMaxSkillPoint();
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0008EA20 File Offset: 0x0008CC20
		public override CharacterAttribute GetNextAttributeToUpgrade(Hero hero)
		{
			return base.BaseModel.GetNextAttributeToUpgrade(hero);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x0008EA2E File Offset: 0x0008CC2E
		public override PerkObject GetNextPerkToChoose(Hero hero, PerkObject perk)
		{
			return base.BaseModel.GetNextPerkToChoose(hero, perk);
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0008EA3D File Offset: 0x0008CC3D
		public override SkillObject GetNextSkillToAddFocus(Hero hero)
		{
			return base.BaseModel.GetNextSkillToAddFocus(hero);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0008EA4B File Offset: 0x0008CC4B
		public override int GetSkillLevelChange(Hero hero, SkillObject skill, float skillXp)
		{
			return base.BaseModel.GetSkillLevelChange(hero, skill, skillXp);
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0008EA5B File Offset: 0x0008CC5B
		public override void GetTraitLevelForTraitXp(Hero hero, TraitObject trait, int newValue, out int traitLevel, out int traitXp)
		{
			base.BaseModel.GetTraitLevelForTraitXp(hero, trait, newValue, out traitLevel, out traitXp);
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0008EA6F File Offset: 0x0008CC6F
		public override int GetTraitXpRequiredForTraitLevel(TraitObject trait, int traitLevel)
		{
			return base.BaseModel.GetTraitXpRequiredForTraitLevel(trait, traitLevel);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0008EA7E File Offset: 0x0008CC7E
		public override int GetXpAmountForSkillLevelChange(Hero hero, SkillObject skill, int skillLevelChange)
		{
			return base.BaseModel.GetXpAmountForSkillLevelChange(hero, skill, skillLevelChange);
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0008EA8E File Offset: 0x0008CC8E
		public override int GetXpRequiredForSkillLevel(int skillLevel)
		{
			return base.BaseModel.GetXpRequiredForSkillLevel(skillLevel);
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x0008EA9C File Offset: 0x0008CC9C
		public override int SkillsRequiredForLevel(int level)
		{
			return base.BaseModel.SkillsRequiredForLevel(level);
		}

		// Token: 0x04000B12 RID: 2834
		public const int AdditionalFocusPointsAtStart = 6;
	}
}
