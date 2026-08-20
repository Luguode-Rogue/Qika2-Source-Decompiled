using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000138 RID: 312
	public class NavalDLCShipDistributionModel : ShipDistributionModel
	{
		// Token: 0x0600156D RID: 5485 RVA: 0x00097335 File Offset: 0x00095535
		public override bool CanPartyTakeShip(PartyBase party, Ship ship)
		{
			return !party.IsMobile || !party.MobileParty.IsBandit || ship.ShipHull.Type != ShipHull.ShipType.Heavy;
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00097360 File Offset: 0x00095560
		public override bool CanSendShipToParty(Ship ship, MobileParty mobileParty)
		{
			if (mobileParty != MobileParty.MainParty && mobileParty.IsActive && (!mobileParty.IsCurrentlyAtSea || mobileParty.MapEvent == null) && !mobileParty.IsDisbanding && !mobileParty.IsCaravan && !mobileParty.IsCurrentlyUsedByAQuest && !mobileParty.IsMilitia && !mobileParty.IsPatrolParty && !mobileParty.IsVillager)
			{
				Hero leaderHero = mobileParty.LeaderHero;
				return leaderHero == null || leaderHero.CanHaveFleet;
			}
			return false;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000973D0 File Offset: 0x000955D0
		public override float GetScoreForPartyShipComposition(MobileParty party, MBReadOnlyList<Ship> shipsToConsider)
		{
			if (shipsToConsider.Count == 0)
			{
				return 0f;
			}
			float num = 1f;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			CultureObject cultureObject = null;
			if (party.ActualClan != null)
			{
				cultureObject = party.ActualClan.Culture;
			}
			else if (party.MapFaction != null)
			{
				cultureObject = party.MapFaction.Culture;
			}
			foreach (Ship ship in shipsToConsider)
			{
				if (!cultureObject.AvailableShipHulls.ContainsQ(ship.ShipHull))
				{
					num *= 0.96f;
				}
				switch (ship.ShipHull.Type)
				{
				case ShipHull.ShipType.Light:
					num2++;
					break;
				case ShipHull.ShipType.Medium:
					num3++;
					break;
				case ShipHull.ShipType.Heavy:
					num4++;
					break;
				}
			}
			if (num2 < 1)
			{
				num *= 0.85f;
			}
			if (num3 < 1)
			{
				num *= 0.9f;
			}
			if (num4 < 1)
			{
				num *= 0.95f;
			}
			int num5 = shipsToConsider.SumQ((Ship x) => x.SkeletalCrewCapacity);
			int num6 = (int)Campaign.Current.Models.PartySizeLimitModel.GetPartyMemberSizeLimit(party.Party, false).ResultNumber;
			float num7 = (float)num6 * 0.5f;
			int idealShipNumber = Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(party);
			if (num7 < (float)num5)
			{
				float num8 = 1f - ((float)num5 - num7) / (float)num5 * 0.5f;
				num *= num8;
			}
			else if (shipsToConsider.Count > idealShipNumber)
			{
				num *= 2f / (float)(shipsToConsider.Count - idealShipNumber + 1);
			}
			int num9 = shipsToConsider.SumQ((Ship x) => x.ShipHull.TotalCrewCapacity);
			if ((float)num9 < (float)num6 * 0.85f)
			{
				num *= (float)num9 / (float)num6 * 15f / 85f + 0.85f;
			}
			else if ((float)num9 > (float)num6 * 1.3f)
			{
				num *= 0.8f;
			}
			return num;
		}

		// Token: 0x04000B62 RID: 2914
		private const float CulturePenalty = 0.96f;
	}
}
