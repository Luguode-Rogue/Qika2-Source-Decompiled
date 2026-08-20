using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000293 RID: 659
	public class CautiousTag : ConversationTag
	{
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x0009ECB1 File Offset: 0x0009CEB1
		public override string StringId
		{
			get
			{
				return "CautiousTag";
			}
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x0009ECB8 File Offset: 0x0009CEB8
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Valor) < 0;
		}

		// Token: 0x04000AD8 RID: 2776
		public const string Id = "CautiousTag";
	}
}
