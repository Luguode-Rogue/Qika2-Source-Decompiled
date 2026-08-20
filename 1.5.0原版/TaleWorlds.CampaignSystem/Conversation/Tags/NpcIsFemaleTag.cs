using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000262 RID: 610
	public class NpcIsFemaleTag : ConversationTag
	{
		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x0009E1DE File Offset: 0x0009C3DE
		public override string StringId
		{
			get
			{
				return "NpcIsFemaleTag";
			}
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x0009E1E5 File Offset: 0x0009C3E5
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsFemale;
		}

		// Token: 0x04000AA6 RID: 2726
		public const string Id = "NpcIsFemaleTag";
	}
}
