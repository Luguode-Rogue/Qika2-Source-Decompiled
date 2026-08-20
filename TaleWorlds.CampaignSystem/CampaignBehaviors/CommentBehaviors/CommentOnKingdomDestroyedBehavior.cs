using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x02000482 RID: 1154
	public class CommentOnKingdomDestroyedBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004ADD RID: 19165 RVA: 0x0017975A File Offset: 0x0017795A
		public override void RegisterEvents()
		{
			CampaignEvents.KingdomDestroyedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.OnKingdomDestroyed));
		}

		// Token: 0x06004ADE RID: 19166 RVA: 0x00179773 File Offset: 0x00177973
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004ADF RID: 19167 RVA: 0x00179775 File Offset: 0x00177975
		private void OnKingdomDestroyed(Kingdom destroyedKingdom)
		{
			LogEntry.AddLogEntry(new KingdomDestroyedLogEntry(destroyedKingdom));
		}
	}
}
