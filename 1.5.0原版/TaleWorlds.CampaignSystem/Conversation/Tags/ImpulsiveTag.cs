using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000291 RID: 657
	public class ImpulsiveTag : ConversationTag
	{
		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06002479 RID: 9337 RVA: 0x0009EC55 File Offset: 0x0009CE55
		public override string StringId
		{
			get
			{
				return "ImpulsiveTag";
			}
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x0009EC5C File Offset: 0x0009CE5C
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Calculating) < 0;
		}

		// Token: 0x04000AD6 RID: 2774
		public const string Id = "ImpulsiveTag";
	}
}
