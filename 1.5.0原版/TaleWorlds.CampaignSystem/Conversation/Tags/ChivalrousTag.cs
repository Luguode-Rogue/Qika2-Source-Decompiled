using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200026C RID: 620
	public class ChivalrousTag : ConversationTag
	{
		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x0009E456 File Offset: 0x0009C656
		public override string StringId
		{
			get
			{
				return "ChivalrousTag";
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x0009E45D File Offset: 0x0009C65D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetTraitLevel(DefaultTraits.Honor) + character.GetTraitLevel(DefaultTraits.Valor) > 0;
		}

		// Token: 0x04000AB0 RID: 2736
		public const string Id = "ChivalrousTag";
	}
}
