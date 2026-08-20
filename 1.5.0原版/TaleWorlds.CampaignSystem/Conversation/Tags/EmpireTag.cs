using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000284 RID: 644
	public class EmpireTag : ConversationTag
	{
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x0009EA2F File Offset: 0x0009CC2F
		public override string StringId
		{
			get
			{
				return "EmpireTag";
			}
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x0009EA36 File Offset: 0x0009CC36
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "empire";
		}

		// Token: 0x04000AC9 RID: 2761
		public const string Id = "EmpireTag";
	}
}
