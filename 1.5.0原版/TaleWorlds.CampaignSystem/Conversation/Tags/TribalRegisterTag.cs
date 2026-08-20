using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000252 RID: 594
	public class TribalRegisterTag : ConversationTag
	{
		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x0009DE00 File Offset: 0x0009C000
		public override string StringId
		{
			get
			{
				return "TribalRegisterTag";
			}
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x0009DE07 File Offset: 0x0009C007
		public override bool IsApplicableTo(CharacterObject character)
		{
			return !ConversationTagHelper.UsesHighRegister(character) && !ConversationTagHelper.UsesLowRegister(character);
		}

		// Token: 0x04000A96 RID: 2710
		public const string Id = "TribalRegisterTag";
	}
}
