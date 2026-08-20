using System;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x02000245 RID: 581
	public struct ConversationSentenceOption
	{
		// Token: 0x04000A66 RID: 2662
		public int SentenceNo;

		// Token: 0x04000A67 RID: 2663
		public string Id;

		// Token: 0x04000A68 RID: 2664
		public object RepeatObject;

		// Token: 0x04000A69 RID: 2665
		public TextObject Text;

		// Token: 0x04000A6A RID: 2666
		public string DebugInfo;

		// Token: 0x04000A6B RID: 2667
		public bool IsClickable;

		// Token: 0x04000A6C RID: 2668
		public bool HasPersuasion;

		// Token: 0x04000A6D RID: 2669
		public string SkillName;

		// Token: 0x04000A6E RID: 2670
		public string TraitName;

		// Token: 0x04000A6F RID: 2671
		public bool IsSpecial;

		// Token: 0x04000A70 RID: 2672
		public bool IsUsedOnce;

		// Token: 0x04000A71 RID: 2673
		public TextObject HintText;

		// Token: 0x04000A72 RID: 2674
		public PersuasionOptionArgs PersuationOptionArgs;
	}
}
