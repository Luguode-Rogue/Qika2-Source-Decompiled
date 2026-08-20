using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000295 RID: 661
	public class NordTag : ConversationTag
	{
		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x0009ED61 File Offset: 0x0009CF61
		public override string StringId
		{
			get
			{
				return "NordTag";
			}
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0009ED68 File Offset: 0x0009CF68
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "nord";
		}

		// Token: 0x04000ADA RID: 2778
		public const string Id = "NordTag";
	}
}
