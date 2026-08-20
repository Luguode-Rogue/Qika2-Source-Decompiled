using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200027E RID: 638
	public class MerchantNotableTypeTag : ConversationTag
	{
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002440 RID: 9280 RVA: 0x0009E8F5 File Offset: 0x0009CAF5
		public override string StringId
		{
			get
			{
				return "MerchantNotableTypeTag";
			}
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x0009E8FC File Offset: 0x0009CAFC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.Occupation == Occupation.Merchant;
		}

		// Token: 0x04000AC3 RID: 2755
		public const string Id = "MerchantNotableTypeTag";
	}
}
