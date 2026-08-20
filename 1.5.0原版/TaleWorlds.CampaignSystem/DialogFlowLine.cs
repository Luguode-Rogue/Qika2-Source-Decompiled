using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000087 RID: 135
	internal class DialogFlowLine
	{
		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x00053DDC File Offset: 0x00051FDC
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x00053DD3 File Offset: 0x00051FD3
		public List<KeyValuePair<TextObject, List<GameTextManager.ChoiceTag>>> Variations { get; private set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x00053DE4 File Offset: 0x00051FE4
		public bool HasVariation
		{
			get
			{
				return this.Variations.Count > 0;
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00053DF4 File Offset: 0x00051FF4
		internal DialogFlowLine()
		{
			this.Variations = new List<KeyValuePair<TextObject, List<GameTextManager.ChoiceTag>>>();
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00053E07 File Offset: 0x00052007
		public void AddVariation(TextObject text, List<GameTextManager.ChoiceTag> list)
		{
			this.Variations.Add(new KeyValuePair<TextObject, List<GameTextManager.ChoiceTag>>(text, list));
		}

		// Token: 0x04000556 RID: 1366
		internal TextObject Text;

		// Token: 0x04000557 RID: 1367
		internal string InputToken;

		// Token: 0x04000558 RID: 1368
		internal string OutputToken;

		// Token: 0x04000559 RID: 1369
		internal bool ByPlayer;

		// Token: 0x0400055A RID: 1370
		internal ConversationSentence.OnConditionDelegate ConditionDelegate;

		// Token: 0x0400055B RID: 1371
		internal ConversationSentence.OnClickableConditionDelegate ClickableConditionDelegate;

		// Token: 0x0400055C RID: 1372
		internal ConversationSentence.OnConsequenceDelegate ConsequenceDelegate;

		// Token: 0x0400055D RID: 1373
		internal ConversationSentence.OnMultipleConversationConsequenceDelegate SpeakerDelegate;

		// Token: 0x0400055E RID: 1374
		internal ConversationSentence.OnMultipleConversationConsequenceDelegate ListenerDelegate;

		// Token: 0x0400055F RID: 1375
		internal bool IsRepeatable;

		// Token: 0x04000560 RID: 1376
		internal bool IsSpecialOption;

		// Token: 0x04000561 RID: 1377
		internal bool IsUsedOnce;
	}
}
