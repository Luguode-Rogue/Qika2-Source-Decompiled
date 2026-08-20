using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000290 RID: 656
	public class CalculatingTag : ConversationTag
	{
		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x0009EC27 File Offset: 0x0009CE27
		public override string StringId
		{
			get
			{
				return "CalculatingTag";
			}
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x0009EC2E File Offset: 0x0009CE2E
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Calculating) > 0;
		}

		// Token: 0x04000AD5 RID: 2773
		public const string Id = "CalculatingTag";
	}
}
