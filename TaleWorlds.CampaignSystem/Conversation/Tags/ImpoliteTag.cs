using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200026F RID: 623
	public class ImpoliteTag : ConversationTag
	{
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x0009E546 File Offset: 0x0009C746
		public override string StringId
		{
			get
			{
				return "ImpoliteTag";
			}
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x0009E550 File Offset: 0x0009C750
		public override bool IsApplicableTo(CharacterObject character)
		{
			if (!character.IsHero)
			{
				return false;
			}
			int heroRelation = CharacterRelationManager.GetHeroRelation(character.HeroObject, Hero.MainHero);
			return (character.HeroObject.IsLord || character.HeroObject.IsMerchant || character.HeroObject.IsGangLeader) && Clan.PlayerClan.Renown < 100f && heroRelation < 1 && character.GetTraitLevel(DefaultTraits.Mercy) + character.GetTraitLevel(DefaultTraits.Generosity) < 0;
		}

		// Token: 0x04000AB3 RID: 2739
		public const string Id = "ImpoliteTag";
	}
}
