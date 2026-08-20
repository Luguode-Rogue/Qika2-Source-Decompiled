using System;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x02000480 RID: 1152
	public class CommentOnDestroyMobilePartyBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AD5 RID: 19157 RVA: 0x0017968E File Offset: 0x0017788E
		public override void RegisterEvents()
		{
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x06004AD6 RID: 19158 RVA: 0x001796A7 File Offset: 0x001778A7
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004AD7 RID: 19159 RVA: 0x001796AC File Offset: 0x001778AC
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			Hero hero = (destroyerParty != null) ? destroyerParty.LeaderHero : null;
			IFaction faction = (destroyerParty != null) ? destroyerParty.MapFaction : null;
			if (hero == Hero.MainHero || mobileParty.LeaderHero == Hero.MainHero || (faction != null && mobileParty.MapFaction != null && faction.IsKingdomFaction && mobileParty.MapFaction.IsKingdomFaction))
			{
				LogEntry.AddLogEntry(new DestroyMobilePartyLogEntry(mobileParty, destroyerParty));
			}
		}
	}
}
