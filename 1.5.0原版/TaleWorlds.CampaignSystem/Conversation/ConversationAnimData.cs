using System;
using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x0200023E RID: 574
	public class ConversationAnimData
	{
		// Token: 0x060022F1 RID: 8945 RVA: 0x0009A71F File Offset: 0x0009891F
		public ConversationAnimData()
		{
			this.Reactions = new Dictionary<string, string>();
		}

		// Token: 0x04000A25 RID: 2597
		[SaveableField(0)]
		public string IdleAnimStart;

		// Token: 0x04000A26 RID: 2598
		[SaveableField(1)]
		public string IdleAnimLoop;

		// Token: 0x04000A27 RID: 2599
		[SaveableField(2)]
		public int FamilyType;

		// Token: 0x04000A28 RID: 2600
		[SaveableField(3)]
		public int MountFamilyType;

		// Token: 0x04000A29 RID: 2601
		[SaveableField(4)]
		public Dictionary<string, string> Reactions;
	}
}
