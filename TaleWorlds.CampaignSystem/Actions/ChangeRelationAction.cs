using System;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004C7 RID: 1223
	public static class ChangeRelationAction
	{
		// Token: 0x06004D32 RID: 19762 RVA: 0x0018677C File Offset: 0x0018497C
		private static void ApplyInternal(Hero originalHero, Hero originalGainedRelationWith, int relationChange, bool showQuickNotification, ChangeRelationAction.ChangeRelationDetail detail)
		{
			relationChange = Campaign.Current.Models.DiplomacyModel.GetEffectiveRelationChange(originalHero, originalGainedRelationWith, relationChange);
			if (relationChange != 0)
			{
				Hero hero;
				Hero hero2;
				Campaign.Current.Models.DiplomacyModel.GetHeroesForEffectiveRelation(originalHero, originalGainedRelationWith, out hero, out hero2);
				int value = CharacterRelationManager.GetHeroRelation(hero, hero2) + relationChange;
				value = MBMath.ClampInt(value, -100, 100);
				hero.SetPersonalRelation(hero2, value);
				CampaignEventDispatcher.Instance.OnHeroRelationChanged(hero, hero2, relationChange, showQuickNotification, detail, originalHero, originalGainedRelationWith);
			}
		}

		// Token: 0x06004D33 RID: 19763 RVA: 0x001867F0 File Offset: 0x001849F0
		private static void ApplyInternalBySet(Hero originalHero, Hero originalGainedRelationWith, int relationAmount, bool showQuickNotification, ChangeRelationAction.ChangeRelationDetail detail)
		{
			Hero hero;
			Hero hero2;
			Campaign.Current.Models.DiplomacyModel.GetHeroesForEffectiveRelation(originalHero, originalGainedRelationWith, out hero, out hero2);
			int heroRelation = CharacterRelationManager.GetHeroRelation(hero, hero2);
			int num = relationAmount - heroRelation;
			if (num != 0)
			{
				hero.SetPersonalRelation(hero2, relationAmount);
				CampaignEventDispatcher.Instance.OnHeroRelationChanged(hero, hero2, num, showQuickNotification, detail, originalHero, originalGainedRelationWith);
			}
		}

		// Token: 0x06004D34 RID: 19764 RVA: 0x00186840 File Offset: 0x00184A40
		public static void ApplyPlayerRelation(Hero gainedRelationWith, int relation, bool affectRelatives = true, bool showQuickNotification = true)
		{
			ChangeRelationAction.ApplyInternal(Hero.MainHero, gainedRelationWith, relation, showQuickNotification, ChangeRelationAction.ChangeRelationDetail.Default);
		}

		// Token: 0x06004D35 RID: 19765 RVA: 0x00186850 File Offset: 0x00184A50
		public static void ApplyRelationChangeBetweenHeroes(Hero hero, Hero gainedRelationWith, int relationChange, bool showQuickNotification = true)
		{
			ChangeRelationAction.ApplyInternal(hero, gainedRelationWith, relationChange, showQuickNotification, ChangeRelationAction.ChangeRelationDetail.Default);
		}

		// Token: 0x06004D36 RID: 19766 RVA: 0x0018685C File Offset: 0x00184A5C
		public static void ApplyEmissaryRelation(Hero emissary, Hero gainedRelationWith, int relationChange, bool showQuickNotification = true)
		{
			ChangeRelationAction.ApplyInternal(emissary, gainedRelationWith, relationChange, showQuickNotification, ChangeRelationAction.ChangeRelationDetail.Emissary);
		}

		// Token: 0x06004D37 RID: 19767 RVA: 0x00186868 File Offset: 0x00184A68
		public static void SetRelationBetweenHeroes(Hero hero, Hero gainedRelationWith, int newRelation, bool showQuickNotification = true)
		{
			ChangeRelationAction.ApplyInternalBySet(hero, gainedRelationWith, newRelation, showQuickNotification, ChangeRelationAction.ChangeRelationDetail.Default);
		}

		// Token: 0x020008DC RID: 2268
		public enum ChangeRelationDetail
		{
			// Token: 0x04002655 RID: 9813
			Default,
			// Token: 0x04002656 RID: 9814
			Emissary
		}
	}
}
