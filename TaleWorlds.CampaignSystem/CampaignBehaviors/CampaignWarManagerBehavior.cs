using System;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x020003F5 RID: 1013
	public class CampaignWarManagerBehavior : CampaignBehaviorBase
	{
		// Token: 0x06003DA4 RID: 15780 RVA: 0x00101D36 File Offset: 0x000FFF36
		public override void RegisterEvents()
		{
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
			CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, new Action<BattleSideEnum, RaidEventComponent>(this.OnRaidCompleted));
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x00101D68 File Offset: 0x000FFF68
		private void OnRaidCompleted(BattleSideEnum winnerSide, RaidEventComponent raidEvent)
		{
			if (raidEvent.AttackerSide.LeaderParty.MapFaction != null && !raidEvent.AttackerSide.LeaderParty.MapFaction.IsBanditFaction && raidEvent.DefenderSide.LeaderParty.MapFaction != null && !raidEvent.DefenderSide.LeaderParty.MapFaction.IsBanditFaction)
			{
				IFaction mapFaction = raidEvent.AttackerSide.MapFaction;
				IFaction mapFaction2 = raidEvent.DefenderSide.MapFaction;
				if (mapFaction.MapFaction != mapFaction2.MapFaction)
				{
					StanceLink stanceWith = mapFaction.GetStanceWith(mapFaction2);
					if (raidEvent.MapEventSettlement != null && raidEvent.BattleState == BattleState.AttackerVictory && raidEvent.MapEventSettlement.IsVillage && raidEvent.MapEventSettlement.Village.VillageState == Village.VillageStates.Looted)
					{
						int num;
						if (mapFaction == stanceWith.Faction1)
						{
							StanceLink stanceLink = stanceWith;
							num = stanceLink.SuccessfulRaids1;
							stanceLink.SuccessfulRaids1 = num + 1;
							return;
						}
						StanceLink stanceLink2 = stanceWith;
						num = stanceLink2.SuccessfulRaids2;
						stanceLink2.SuccessfulRaids2 = num + 1;
					}
				}
			}
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x00101E5C File Offset: 0x0010005C
		private void MapEventEnded(MapEvent mapEvent)
		{
			if (mapEvent.AttackerSide.LeaderParty.MapFaction != null && !mapEvent.AttackerSide.LeaderParty.MapFaction.IsBanditFaction && mapEvent.DefenderSide.LeaderParty.MapFaction != null && !mapEvent.DefenderSide.LeaderParty.MapFaction.IsBanditFaction)
			{
				IFaction mapFaction = mapEvent.AttackerSide.MapFaction;
				IFaction mapFaction2 = mapEvent.DefenderSide.MapFaction;
				if (mapFaction.MapFaction != mapFaction2.MapFaction)
				{
					StanceLink stanceWith = mapFaction.GetStanceWith(mapFaction2);
					stanceWith.TroopCasualties1 += ((stanceWith.Faction1 == mapFaction) ? mapEvent.AttackerSide.TroopCasualties : mapEvent.DefenderSide.TroopCasualties);
					stanceWith.TroopCasualties2 += ((stanceWith.Faction2 == mapFaction) ? mapEvent.AttackerSide.TroopCasualties : mapEvent.DefenderSide.TroopCasualties);
					stanceWith.ShipCasualties1 += ((stanceWith.Faction1 == mapFaction) ? mapEvent.AttackerSide.ShipCasualties : mapEvent.DefenderSide.ShipCasualties);
					stanceWith.ShipCasualties2 += ((stanceWith.Faction2 == mapFaction) ? mapEvent.AttackerSide.ShipCasualties : mapEvent.DefenderSide.ShipCasualties);
					if (mapEvent.MapEventSettlement != null && mapEvent.MapEventSettlement.IsFortification)
					{
						if (mapEvent.EventType == MapEvent.BattleTypes.Siege && mapEvent.BattleState == BattleState.AttackerVictory)
						{
							this.IncreaseSuccessfulSiegeCount(mapFaction, stanceWith, mapEvent);
							return;
						}
						if (mapEvent.EventType == MapEvent.BattleTypes.SallyOut && mapEvent.BattleState == BattleState.DefenderVictory)
						{
							this.IncreaseSuccessfulSiegeCount(mapFaction2, stanceWith, mapEvent);
						}
					}
				}
			}
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x00101FFC File Offset: 0x001001FC
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x00102000 File Offset: 0x00100200
		private void IncreaseSuccessfulSiegeCount(IFaction faction, StanceLink stance, MapEvent mapEvent)
		{
			if (faction == stance.Faction1)
			{
				int num = stance.SuccessfulSieges1;
				stance.SuccessfulSieges1 = num + 1;
				if (mapEvent.MapEventSettlement.IsTown)
				{
					num = stance.SuccessfulTownSieges1;
					stance.SuccessfulTownSieges1 = num + 1;
					return;
				}
			}
			else
			{
				int num = stance.SuccessfulSieges2;
				stance.SuccessfulSieges2 = num + 1;
				if (mapEvent.MapEventSettlement.IsTown)
				{
					num = stance.SuccessfulTownSieges2;
					stance.SuccessfulTownSieges2 = num + 1;
				}
			}
		}
	}
}
