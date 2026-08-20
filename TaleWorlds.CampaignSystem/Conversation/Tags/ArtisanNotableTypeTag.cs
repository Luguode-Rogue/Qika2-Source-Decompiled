using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200027F RID: 639
	public class ArtisanNotableTypeTag : ConversationTag
	{
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x0009E91A File Offset: 0x0009CB1A
		public override string StringId
		{
			get
			{
				return "ArtisanNotableTypeTag";
			}
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x0009E921 File Offset: 0x0009CB21
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.Occupation == Occupation.Artisan;
		}

		// Token: 0x04000AC4 RID: 2756
		public const string Id = "ArtisanNotableTypeTag";
	}
}
