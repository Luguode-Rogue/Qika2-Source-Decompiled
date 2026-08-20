using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000172 RID: 370
	public class NavalNimbleSurgeCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x06001874 RID: 6260 RVA: 0x000AAA53 File Offset: 0x000A8C53
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x000AAA83 File Offset: 0x000A8C83
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			this._lastTimeEntered.Remove(mobileParty);
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x000AAA92 File Offset: 0x000A8C92
		public override void SyncData(IDataStore dataStore)
		{
			this.DoCleanUp();
			dataStore.SyncData<Dictionary<MobileParty, Dictionary<Settlement, CampaignTime>>>("_lastTimeEntered", ref this._lastTimeEntered);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000AAAAC File Offset: 0x000A8CAC
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsCaravan && mobileParty.HasNavalNavigationCapability && settlement.IsFortification && settlement.Town.Governor != null && settlement.Town.BuildingsInProgress.Count > 0)
			{
				Town town = settlement.Town;
				if (town.Governor.GetPerkValue(NavalPerks.Shipmaster.FavorableTide) && (!this._lastTimeEntered.ContainsKey(mobileParty) || !this._lastTimeEntered[mobileParty].ContainsKey(settlement) || this._lastTimeEntered[mobileParty][settlement].ElapsedDaysUntilNow > 1f))
				{
					if (!this._lastTimeEntered.ContainsKey(mobileParty))
					{
						this._lastTimeEntered[mobileParty] = new Dictionary<Settlement, CampaignTime>();
					}
					this._lastTimeEntered[mobileParty][settlement] = CampaignTime.Now;
					float secondaryBonus = NavalPerks.Shipmaster.FavorableTide.SecondaryBonus;
					town.CurrentBuilding.BuildingProgress += secondaryBonus;
					BuildingHelper.CheckIfBuildingIsComplete(town.CurrentBuilding);
				}
			}
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000AABC4 File Offset: 0x000A8DC4
		private void DoCleanUp()
		{
			foreach (KeyValuePair<MobileParty, Dictionary<Settlement, CampaignTime>> keyValuePair in this._lastTimeEntered)
			{
				List<Settlement> list = new List<Settlement>();
				foreach (KeyValuePair<Settlement, CampaignTime> keyValuePair2 in keyValuePair.Value)
				{
					if (keyValuePair2.Value.ElapsedDaysUntilNow > 1f)
					{
						list.Add(keyValuePair2.Key);
					}
				}
				foreach (Settlement key in list)
				{
					keyValuePair.Value.Remove(key);
				}
			}
			List<MobileParty> list2 = new List<MobileParty>();
			foreach (KeyValuePair<MobileParty, Dictionary<Settlement, CampaignTime>> keyValuePair3 in this._lastTimeEntered)
			{
				if (this._lastTimeEntered[keyValuePair3.Key] == null || this._lastTimeEntered[keyValuePair3.Key].Count == 0)
				{
					list2.Add(keyValuePair3.Key);
				}
			}
			foreach (MobileParty key2 in list2)
			{
				this._lastTimeEntered.Remove(key2);
			}
		}

		// Token: 0x04000C69 RID: 3177
		private Dictionary<MobileParty, Dictionary<Settlement, CampaignTime>> _lastTimeEntered = new Dictionary<MobileParty, Dictionary<Settlement, CampaignTime>>();
	}
}
