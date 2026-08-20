using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000263 RID: 611
	public class NpcIsMaleTag : ConversationTag
	{
		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x0009E1F5 File Offset: 0x0009C3F5
		public override string StringId
		{
			get
			{
				return "NpcIsMaleTag";
			}
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x0009E1FC File Offset: 0x0009C3FC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return !character.IsFemale;
		}

		// Token: 0x04000AA7 RID: 2727
		public const string Id = "NpcIsMaleTag";
	}
}
