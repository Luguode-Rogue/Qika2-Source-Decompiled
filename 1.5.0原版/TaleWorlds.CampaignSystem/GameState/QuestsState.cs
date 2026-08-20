using System;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B8 RID: 952
	public class QuestsState : GameState
	{
		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x000DF9B0 File Offset: 0x000DDBB0
		// (set) Token: 0x06003756 RID: 14166 RVA: 0x000DF9B8 File Offset: 0x000DDBB8
		public IssueBase InitialSelectedIssue { get; private set; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06003757 RID: 14167 RVA: 0x000DF9C1 File Offset: 0x000DDBC1
		// (set) Token: 0x06003758 RID: 14168 RVA: 0x000DF9C9 File Offset: 0x000DDBC9
		public QuestBase InitialSelectedQuest { get; private set; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06003759 RID: 14169 RVA: 0x000DF9D2 File Offset: 0x000DDBD2
		// (set) Token: 0x0600375A RID: 14170 RVA: 0x000DF9DA File Offset: 0x000DDBDA
		public JournalLogEntry InitialSelectedLog { get; private set; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x0600375B RID: 14171 RVA: 0x000DF9E3 File Offset: 0x000DDBE3
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x000DF9E6 File Offset: 0x000DDBE6
		// (set) Token: 0x0600375D RID: 14173 RVA: 0x000DF9EE File Offset: 0x000DDBEE
		public IQuestsStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000DF9F7 File Offset: 0x000DDBF7
		public QuestsState()
		{
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x000DF9FF File Offset: 0x000DDBFF
		public QuestsState(IssueBase initialSelectedIssue)
		{
			this.InitialSelectedIssue = initialSelectedIssue;
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x000DFA0E File Offset: 0x000DDC0E
		public QuestsState(QuestBase initialSelectedQuest)
		{
			this.InitialSelectedQuest = initialSelectedQuest;
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000DFA1D File Offset: 0x000DDC1D
		public QuestsState(JournalLogEntry initialSelectedLog)
		{
			this.InitialSelectedLog = initialSelectedLog;
		}

		// Token: 0x04000F83 RID: 3971
		private IQuestsStateHandler _handler;
	}
}
