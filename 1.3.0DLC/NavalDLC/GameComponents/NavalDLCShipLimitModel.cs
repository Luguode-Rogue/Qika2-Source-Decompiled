using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000139 RID: 313
	public class NavalDLCShipLimitModel : PartyShipLimitModel
	{
		// Token: 0x06001571 RID: 5489 RVA: 0x00097600 File Offset: 0x00095800
		public override int GetIdealShipNumber(MobileParty mobileParty)
		{
			if (mobileParty.IsCaravan)
			{
				return 3;
			}
			if (mobileParty.IsLordParty)
			{
				return 3;
			}
			if (mobileParty.IsBandit)
			{
				return 3;
			}
			Debug.FailedAssert("Unhandled case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCShipLimitModel.cs", "GetIdealShipNumber", 34);
			return base.BaseModel.GetIdealShipNumber(mobileParty);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0009764D File Offset: 0x0009584D
		public override int GetIdealShipNumber(Clan clan)
		{
			return clan.WarPartyComponents.Count * 3;
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0009765C File Offset: 0x0009585C
		public override float GetShipPriority(MobileParty mobileParty, Ship ship, bool isSelling)
		{
			if (mobileParty.IsBandit)
			{
				return MBMath.ClampFloat(ship.HitPoints / ship.MaxHitPoints, 0f, 1f);
			}
			if (!mobileParty.IsCaravan)
			{
				return 1f;
			}
			if (ship.ShipHull.Type != ShipHull.ShipType.Heavy && (ship.ShipHull.Type != ShipHull.ShipType.Medium || mobileParty.CaravanPartyComponent.IsElite))
			{
				float baseSpeed = ship.ShipHull.BaseSpeed;
				float inventoryCapacity = ship.InventoryCapacity;
				float num = (float)ship.SeaWorthiness;
				float maxHitPoints = ship.MaxHitPoints;
				return inventoryCapacity * 2f + baseSpeed * 10f + num + maxHitPoints * 0.1f;
			}
			if (!isSelling)
			{
				return float.MinValue;
			}
			return float.MaxValue;
		}

		// Token: 0x04000B63 RID: 2915
		private const int LordPartyShipBaseLimit = 3;

		// Token: 0x04000B64 RID: 2916
		private const int ConvoyPartyShipBaseLimit = 3;

		// Token: 0x04000B65 RID: 2917
		private const int BanditPartyShipBaseLimit = 3;

		// Token: 0x04000B66 RID: 2918
		private const float MustSellPriorityValue = 3.4028235E+38f;

		// Token: 0x04000B67 RID: 2919
		private const float MustDiscardPriorityValue = -3.4028235E+38f;
	}
}
