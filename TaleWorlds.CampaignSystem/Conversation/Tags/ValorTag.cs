using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000292 RID: 658
	public class ValorTag : ConversationTag
	{
		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x0009EC83 File Offset: 0x0009CE83
		public override string StringId
		{
			get
			{
				return "ValorTag";
			}
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x0009EC8A File Offset: 0x0009CE8A
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Valor) > 0;
		}

		// Token: 0x04000AD7 RID: 2775
		public const string Id = "ValorTag";
	}
}
