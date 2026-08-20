using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x02000486 RID: 1158
	public class CommentPregnancyBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AED RID: 19181 RVA: 0x00179883 File Offset: 0x00177A83
		public override void RegisterEvents()
		{
			CampaignEvents.OnChildConceivedEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnChildConceived));
		}

		// Token: 0x06004AEE RID: 19182 RVA: 0x0017989C File Offset: 0x00177A9C
		private void OnChildConceived(Hero mother)
		{
			LogEntry.AddLogEntry(new PregnancyLogEntry(mother));
		}

		// Token: 0x06004AEF RID: 19183 RVA: 0x001798A9 File Offset: 0x00177AA9
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
