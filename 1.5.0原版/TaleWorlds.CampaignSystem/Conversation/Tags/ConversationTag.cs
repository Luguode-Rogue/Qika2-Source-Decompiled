using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000248 RID: 584
	public abstract class ConversationTag
	{
		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x0600239D RID: 9117
		public abstract string StringId { get; }

		// Token: 0x0600239E RID: 9118
		public abstract bool IsApplicableTo(CharacterObject character);

		// Token: 0x0600239F RID: 9119 RVA: 0x0009DBC8 File Offset: 0x0009BDC8
		public override string ToString()
		{
			return this.StringId;
		}
	}
}
