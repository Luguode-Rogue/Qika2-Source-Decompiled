using System;
using TaleWorlds.CampaignSystem.MapNotificationTypes;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200046C RID: 1132
	public class TributesCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x0600493E RID: 18750 RVA: 0x0016ED1A File Offset: 0x0016CF1A
		public override void RegisterEvents()
		{
			CampaignEvents.OnClanEarnedGoldFromTributeEvent.AddNonSerializedListener(this, new Action<Clan, IFaction>(TributesCampaignBehaviour.OnClanEarnedGoldFromTribute));
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x0016ED34 File Offset: 0x0016CF34
		private static void OnClanEarnedGoldFromTribute(Clan clan, IFaction payerFaction)
		{
			StanceLink stanceWith = clan.MapFaction.GetStanceWith(payerFaction);
			if ((clan == Clan.PlayerClan || payerFaction == Clan.PlayerClan.MapFaction) && stanceWith.GetRemainingTributePaymentCount() == 0)
			{
				bool flag = payerFaction == Clan.PlayerClan.MapFaction;
				TextObject textObject = flag ? new TextObject("{=LJFXfmpn}The tribute your kingdom owed to {ENEMY_FACTION} is now complete.", null) : new TextObject("{=aod7KVc8}The tribute {ENEMY_FACTION} owed to your kingdom is now complete.", null);
				IFaction faction = flag ? clan.MapFaction : payerFaction;
				textObject.SetTextVariable("ENEMY_FACTION", faction.Name);
				Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new TributeFinishedMapNotification(textObject, faction));
			}
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x0016EDCD File Offset: 0x0016CFCD
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
