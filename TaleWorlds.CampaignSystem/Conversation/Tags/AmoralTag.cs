using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200026B RID: 619
	public class AmoralTag : ConversationTag
	{
		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x0009E42B File Offset: 0x0009C62B
		public override string StringId
		{
			get
			{
				return "AmoralTag";
			}
		}

		// Token: 0x06002408 RID: 9224 RVA: 0x0009E432 File Offset: 0x0009C632
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetTraitLevel(DefaultTraits.Honor) + character.GetTraitLevel(DefaultTraits.Mercy) < 0;
		}

		// Token: 0x04000AAF RID: 2735
		public const string Id = "AmoralTag";
	}
}
