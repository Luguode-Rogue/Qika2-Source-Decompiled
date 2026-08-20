using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000283 RID: 643
	public class NonviolentProfessionTag : ConversationTag
	{
		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x0009E9F4 File Offset: 0x0009CBF4
		public override string StringId
		{
			get
			{
				return "NonviolentProfessionTag";
			}
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x0009E9FB File Offset: 0x0009CBFB
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && (character.Occupation == Occupation.Artisan || character.Occupation == Occupation.Merchant || character.Occupation == Occupation.Headman);
		}

		// Token: 0x04000AC8 RID: 2760
		public const string Id = "NonviolentProfessionTag";
	}
}
