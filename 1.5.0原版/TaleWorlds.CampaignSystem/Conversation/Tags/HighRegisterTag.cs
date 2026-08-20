using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000250 RID: 592
	public class HighRegisterTag : ConversationTag
	{
		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x0009DDB6 File Offset: 0x0009BFB6
		public override string StringId
		{
			get
			{
				return "HighRegisterTag";
			}
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x0009DDBD File Offset: 0x0009BFBD
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && ConversationTagHelper.UsesHighRegister(character);
		}

		// Token: 0x04000A94 RID: 2708
		public const string Id = "HighRegisterTag";
	}
}
