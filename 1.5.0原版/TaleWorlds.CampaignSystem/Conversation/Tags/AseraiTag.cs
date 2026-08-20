using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000288 RID: 648
	public class AseraiTag : ConversationTag
	{
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x0009EAC7 File Offset: 0x0009CCC7
		public override string StringId
		{
			get
			{
				return "AseraiTag";
			}
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x0009EACE File Offset: 0x0009CCCE
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "aserai";
		}

		// Token: 0x04000ACD RID: 2765
		public const string Id = "AseraiTag";
	}
}
