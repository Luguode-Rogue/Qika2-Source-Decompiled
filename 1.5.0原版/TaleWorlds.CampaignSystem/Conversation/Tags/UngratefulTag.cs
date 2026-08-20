using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200028D RID: 653
	public class UngratefulTag : ConversationTag
	{
		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x0009EB9D File Offset: 0x0009CD9D
		public override string StringId
		{
			get
			{
				return "UngratefulTag";
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x0009EBA4 File Offset: 0x0009CDA4
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Generosity) < 0;
		}

		// Token: 0x04000AD2 RID: 2770
		public const string Id = "UngratefulTag";
	}
}
