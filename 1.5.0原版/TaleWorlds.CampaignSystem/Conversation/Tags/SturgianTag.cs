using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000289 RID: 649
	public class SturgianTag : ConversationTag
	{
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x0009EAED File Offset: 0x0009CCED
		public override string StringId
		{
			get
			{
				return "SturgianTag";
			}
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x0009EAF4 File Offset: 0x0009CCF4
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "sturgia";
		}

		// Token: 0x04000ACE RID: 2766
		public const string Id = "SturgianTag";
	}
}
