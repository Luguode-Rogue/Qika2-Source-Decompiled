using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000285 RID: 645
	public class BattanianTag : ConversationTag
	{
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x0009EA55 File Offset: 0x0009CC55
		public override string StringId
		{
			get
			{
				return "BattanianTag";
			}
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x0009EA5C File Offset: 0x0009CC5C
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "battania";
		}

		// Token: 0x04000ACA RID: 2762
		public const string Id = "BattanianTag";
	}
}
