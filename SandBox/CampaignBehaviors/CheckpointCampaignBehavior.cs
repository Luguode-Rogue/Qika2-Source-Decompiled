using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace SandBox.CampaignBehaviors
{
	// Token: 0x020000D4 RID: 212
	public class CheckpointCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000958 RID: 2392 RVA: 0x00043B90 File Offset: 0x00041D90
		public override void RegisterEvents()
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00043B92 File Offset: 0x00041D92
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>("LastUsedMissionCheckpointId", ref this.LastUsedMissionCheckpointId);
			dataStore.SyncData<List<AgentSaveData>>("CorpseList", ref this.CorpseList);
		}

		// Token: 0x0400047C RID: 1148
		public int LastUsedMissionCheckpointId = -1;

		// Token: 0x0400047D RID: 1149
		public List<AgentSaveData> CorpseList = new List<AgentSaveData>();
	}
}
