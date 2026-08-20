using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A8 RID: 680
	public static class ConversationTagHelper
	{
		// Token: 0x060024BE RID: 9406 RVA: 0x0009F076 File Offset: 0x0009D276
		public static bool UsesHighRegister(CharacterObject character)
		{
			return ConversationTagHelper.EducatedClass(character) && !ConversationTagHelper.TribalVoiceGroup(character);
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x0009F08B File Offset: 0x0009D28B
		public static bool UsesLowRegister(CharacterObject character)
		{
			return !ConversationTagHelper.EducatedClass(character) && !ConversationTagHelper.TribalVoiceGroup(character);
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x0009F0A0 File Offset: 0x0009D2A0
		public static bool TribalVoiceGroup(CharacterObject character)
		{
			return character.Culture.StringId == "sturgia" || character.Culture.StringId == "aserai" || character.Culture.StringId == "khuzait" || character.Culture.StringId == "battania" || character.Culture.StringId == "vlandia" || character.Culture.StringId == "nord" || character.Culture.StringId == "vakken";
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x0009F154 File Offset: 0x0009D354
		public static bool EducatedClass(CharacterObject character)
		{
			bool result = false;
			if (character.HeroObject != null)
			{
				Clan clan = character.HeroObject.Clan;
				if (clan != null && clan.IsNoble)
				{
					result = true;
				}
				if (character.HeroObject.IsMerchant)
				{
					result = true;
				}
				if (character.HeroObject.GetTraitLevel(DefaultTraits.Siegecraft) >= 5 || character.HeroObject.GetTraitLevel(DefaultTraits.Surgery) >= 5)
				{
					result = true;
				}
				if (character.HeroObject.IsGangLeader)
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x0009F1D0 File Offset: 0x0009D3D0
		public static int TraitCompatibility(Hero hero1, Hero hero2, TraitObject trait)
		{
			int traitLevel = hero1.GetTraitLevel(trait);
			int traitLevel2 = hero2.GetTraitLevel(trait);
			if (traitLevel > 0 && traitLevel2 > 0)
			{
				return 1;
			}
			if (traitLevel < 0 || traitLevel2 < 0)
			{
				return MathF.Abs(traitLevel - traitLevel2) * -1;
			}
			return 0;
		}
	}
}
