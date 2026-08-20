using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000251 RID: 593
	public class LowRegisterTag : ConversationTag
	{
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x0009DDD7 File Offset: 0x0009BFD7
		public override string StringId
		{
			get
			{
				return "LowRegisterTag";
			}
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x0009DDDE File Offset: 0x0009BFDE
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && !ConversationTagHelper.UsesHighRegister(character) && ConversationTagHelper.UsesLowRegister(character);
		}

		// Token: 0x04000A95 RID: 2709
		public const string Id = "LowRegisterTag";
	}
}
