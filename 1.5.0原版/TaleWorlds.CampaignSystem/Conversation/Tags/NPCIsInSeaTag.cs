using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000296 RID: 662
	public class NPCIsInSeaTag : ConversationTag
	{
		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x0009ED87 File Offset: 0x0009CF87
		public override string StringId
		{
			get
			{
				return "NPCIsInSeaTag";
			}
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x0009ED90 File Offset: 0x0009CF90
		public override bool IsApplicableTo(CharacterObject character)
		{
			bool result = false;
			if (character.IsHero)
			{
				result = (character.HeroObject.IsPrisoner ? character.HeroObject.PartyBelongedToAsPrisoner.MobileParty : character.HeroObject.PartyBelongedTo).IsCurrentlyAtSea;
			}
			return result;
		}

		// Token: 0x04000ADB RID: 2779
		public const string Id = "NPCIsInSeaTag";
	}
}
