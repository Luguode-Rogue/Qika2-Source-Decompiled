using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004EA RID: 1258
	public static class RepairShipAction
	{
		// Token: 0x06004DD1 RID: 19921 RVA: 0x00189553 File Offset: 0x00187753
		private static void ApplyInternal(Ship ship, float newHitpoints, Settlement repairPort = null)
		{
			SkillLevelingManager.OnShipRepaired(ship, newHitpoints - ship.HitPoints);
			ship.HitPoints = newHitpoints;
			CampaignEventDispatcher.Instance.OnShipRepaired(ship, repairPort);
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x00189578 File Offset: 0x00187778
		public static void Apply(Ship ship, Settlement repairPort)
		{
			PartyBase owner = ship.Owner;
			if (owner.IsMobile && (owner.MobileParty.IsCaravan || owner.MobileParty.IsLordParty))
			{
				int amount = (int)Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, owner);
				GiveGoldAction.ApplyForPartyToSettlement(owner, repairPort, amount, false);
			}
			RepairShipAction.ApplyInternal(ship, ship.MaxHitPoints, repairPort);
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x001895DC File Offset: 0x001877DC
		public static void ApplyForFree(Ship ship)
		{
			RepairShipAction.ApplyInternal(ship, ship.MaxHitPoints, null);
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x001895EB File Offset: 0x001877EB
		public static void ApplyForBanditShip(Ship ship)
		{
			if (ship.HitPoints < ship.MaxHitPoints * 0.8f)
			{
				RepairShipAction.ApplyInternal(ship, ship.MaxHitPoints * 0.8f, null);
			}
		}
	}
}
