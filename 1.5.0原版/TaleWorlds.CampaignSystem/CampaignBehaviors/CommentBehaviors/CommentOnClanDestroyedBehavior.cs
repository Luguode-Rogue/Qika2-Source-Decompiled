using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x0200047C RID: 1148
	public class CommentOnClanDestroyedBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AC5 RID: 19141 RVA: 0x00179584 File Offset: 0x00177784
		public override void RegisterEvents()
		{
			CampaignEvents.OnClanDestroyedEvent.AddNonSerializedListener(this, new Action<Clan>(this.OnClanDestroyed));
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x0017959D File Offset: 0x0017779D
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x0017959F File Offset: 0x0017779F
		private void OnClanDestroyed(Clan destroyedClan)
		{
			LogEntry.AddLogEntry(new ClanDestroyedLogEntry(destroyedClan));
		}
	}
}
