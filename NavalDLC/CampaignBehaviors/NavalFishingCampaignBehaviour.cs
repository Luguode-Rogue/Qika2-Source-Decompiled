using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200016D RID: 365
	public class NavalFishingCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x0600182B RID: 6187 RVA: 0x000A5321 File Offset: 0x000A3521
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnDailyTickSettlement));
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x000A5354 File Offset: 0x000A3554
		private void OnDailyTickSettlement(Settlement settlement)
		{
			if (settlement.IsVillage && settlement.Village.TradeBound != null)
			{
				ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
				PerkHelper.AddPerkBonusForTown(NavalPerks.Shipmaster.NightRaider, settlement.Village.TradeBound.Town, false, ref explainedNumber);
				if (explainedNumber.RoundedResultNumber > 0)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("fish");
					int roundedResultNumber = explainedNumber.RoundedResultNumber;
					settlement.Village.Owner.ItemRoster.AddToCounts(@object, roundedResultNumber);
					CampaignEventDispatcher.Instance.OnItemProduced(@object, settlement.Village.Owner.Settlement, roundedResultNumber);
				}
			}
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x000A5400 File Offset: 0x000A3600
		private void OnHourlyTickParty(MobileParty party)
		{
			Hero hero = null;
			if (party.HasPerk(NavalPerks.Shipmaster.MasterAngler, out hero, false))
			{
				float primaryBonus = NavalPerks.Shipmaster.MasterAngler.PrimaryBonus;
				if (MBRandom.RandomFloat < primaryBonus)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("fish");
					int number = 1;
					party.ItemRoster.AddToCounts(@object, number);
				}
			}
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x000A5452 File Offset: 0x000A3652
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
