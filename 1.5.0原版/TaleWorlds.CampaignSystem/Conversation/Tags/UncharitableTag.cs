using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200026A RID: 618
	public class UncharitableTag : ConversationTag
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002404 RID: 9220 RVA: 0x0009E400 File Offset: 0x0009C600
		public override string StringId
		{
			get
			{
				return "UncharitableTag";
			}
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0009E407 File Offset: 0x0009C607
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetTraitLevel(DefaultTraits.Generosity) + character.GetTraitLevel(DefaultTraits.Mercy) < 0;
		}

		// Token: 0x04000AAE RID: 2734
		public const string Id = "UncharitableTag";
	}
}
