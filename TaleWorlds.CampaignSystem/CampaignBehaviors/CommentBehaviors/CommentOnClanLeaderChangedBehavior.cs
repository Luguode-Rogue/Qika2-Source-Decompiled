using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x0200047D RID: 1149
	public class CommentOnClanLeaderChangedBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AC9 RID: 19145 RVA: 0x001795B4 File Offset: 0x001777B4
		public override void RegisterEvents()
		{
			CampaignEvents.OnClanLeaderChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero>(CommentOnClanLeaderChangedBehavior.OnClanLeaderChanged));
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x001795CD File Offset: 0x001777CD
		private static void OnClanLeaderChanged(Hero oldLeader, Hero newLeader)
		{
			LogEntry.AddLogEntry(new ClanLeaderChangedLogEntry(oldLeader, newLeader));
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x001795DB File Offset: 0x001777DB
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
