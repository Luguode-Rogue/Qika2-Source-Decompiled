using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200013E RID: 318
	public class NavalDLCTroopSacrificeModel : TroopSacrificeModel
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x00097D3B File Offset: 0x00095F3B
		public override int BreakOutArmyLeaderRelationPenalty
		{
			get
			{
				return base.BaseModel.BreakOutArmyLeaderRelationPenalty;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x00097D48 File Offset: 0x00095F48
		public override int BreakOutArmyMemberRelationPenalty
		{
			get
			{
				return base.BaseModel.BreakOutArmyMemberRelationPenalty;
			}
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x00097D58 File Offset: 0x00095F58
		public override ExplainedNumber GetLostTroopCountForBreakingInBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent)
		{
			ExplainedNumber lostTroopCountForBreakingInBesiegedSettlement = base.BaseModel.GetLostTroopCountForBreakingInBesiegedSettlement(party, siegeEvent);
			Hero hero = null;
			if (party.HasPerk(NavalPerks.Shipmaster.GhostShip, out hero, false))
			{
				lostTroopCountForBreakingInBesiegedSettlement.AddFactor(NavalPerks.Shipmaster.GhostShip.PrimaryBonus * -1f, NavalPerks.Shipmaster.GhostShip.Name);
			}
			return lostTroopCountForBreakingInBesiegedSettlement;
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x00097DA8 File Offset: 0x00095FA8
		public override ExplainedNumber GetLostTroopCountForBreakingOutOfBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent, bool isBreakingOutFromPort)
		{
			ExplainedNumber lostTroopCountForBreakingOutOfBesiegedSettlement = base.BaseModel.GetLostTroopCountForBreakingOutOfBesiegedSettlement(party, siegeEvent, isBreakingOutFromPort);
			Hero hero = null;
			if (isBreakingOutFromPort && party.HasPerk(NavalPerks.Shipmaster.GhostShip, out hero, false))
			{
				lostTroopCountForBreakingOutOfBesiegedSettlement.AddFactor(NavalPerks.Shipmaster.GhostShip.PrimaryBonus * -1f, NavalPerks.Shipmaster.GhostShip.Name);
			}
			return lostTroopCountForBreakingOutOfBesiegedSettlement;
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x00097DFB File Offset: 0x00095FFB
		public override int GetNumberOfTroopsSacrificedForTryingToGetAway(BattleSideEnum battleSide, MapEvent mapEvent)
		{
			return base.BaseModel.GetNumberOfTroopsSacrificedForTryingToGetAway(battleSide, mapEvent);
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00097E0C File Offset: 0x0009600C
		private static bool CanPlayerSideTryToGetAwayWithTheirShipStats(out float totalDamageToApply)
		{
			totalDamageToApply = 0f;
			BattleSideEnum playerSide = PlayerEncounter.Current.PlayerSide;
			MapEvent battle = PlayerEncounter.Battle;
			float num = 0f;
			foreach (MapEventParty mapEventParty in battle.PartiesOnSide(playerSide))
			{
				foreach (Ship ship in mapEventParty.Ships)
				{
					num += ship.HitPoints;
				}
			}
			float num2 = 0f;
			foreach (MapEventParty mapEventParty2 in battle.PartiesOnSide(playerSide.GetOppositeSide()))
			{
				foreach (Ship ship2 in mapEventParty2.Ships)
				{
					num2 += ship2.HitPoints;
				}
			}
			float a = num2 / num;
			totalDamageToApply = num * MathF.Pow(MathF.Min(a, 3f), 1.3f) * 0.1f;
			if (totalDamageToApply > 0f)
			{
				ExplainedNumber explainedNumber = new ExplainedNumber(totalDamageToApply, false, null);
				SkillHelper.AddSkillBonusForParty(NavalSkillEffects.ShipDamageReduction, MobileParty.MainParty, ref explainedNumber);
				float num3 = explainedNumber.ResultNumber;
				Hero hero = null;
				if (MobileParty.MainParty.HasPerk(NavalPerks.Shipmaster.GhostShip, out hero, false))
				{
					num3 -= num3 * 0.5f;
				}
				ExplainedNumber explainedNumber2 = Campaign.Current.Models.PartySpeedCalculatingModel.CalculateBaseSpeed(MobileParty.MainParty, false, 0, 0);
				PartyBase leaderParty = battle.GetLeaderParty(playerSide.GetOppositeSide());
				ExplainedNumber explainedNumber3 = Campaign.Current.Models.PartySpeedCalculatingModel.CalculateBaseSpeed(leaderParty.MobileParty, false, 0, 0);
				if (explainedNumber2.ResultNumber > explainedNumber3.ResultNumber)
				{
					float num4 = MBMath.ClampFloat(explainedNumber2.ResultNumber / explainedNumber3.ResultNumber, 1f, 5f) * 0.1f;
					num3 -= num3 * num4;
				}
				totalDamageToApply = num3;
			}
			return totalDamageToApply < num;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0009805C File Offset: 0x0009625C
		public override void GetShipsToSacrificeForTryingToGetAway(BattleSideEnum playerBattleSide, MapEvent mapEvent, out MBList<Ship> shipsToCapture, out Ship shipToTakeDamage, out float damageToApplyForLastShip)
		{
			damageToApplyForLastShip = float.MinValue;
			shipsToCapture = new MBList<Ship>();
			shipToTakeDamage = null;
			List<MapEventParty> list = mapEvent.PartiesOnSide(playerBattleSide);
			mapEvent.RecalculateStrengthOfSides();
			List<Ship> list2 = new List<Ship>();
			foreach (MapEventParty mapEventParty in list)
			{
				foreach (Ship item in mapEventParty.Ships)
				{
					list2.Add(item);
				}
			}
			float num;
			if (!NavalDLCTroopSacrificeModel.CanPlayerSideTryToGetAwayWithTheirShipStats(out num))
			{
				Debug.FailedAssert("This can't be possible anymore (Should already handled in previous menu)", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCTroopSacrificeModel.cs", "GetShipsToSacrificeForTryingToGetAway", 198);
				return;
			}
			float maxHitPoints = list2.MaxBy((Ship x) => x.MaxHitPoints).MaxHitPoints;
			if (num <= list2.MinBy((Ship x) => x.HitPoints).HitPoints)
			{
				shipsToCapture.Add(list2.MinBy((Ship x) => x.HitPoints));
				return;
			}
			while (num > 0f)
			{
				Ship shipToSacrifice = NavalDLCTroopSacrificeModel.GetShipToSacrifice(maxHitPoints, list2);
				if (num < shipToSacrifice.HitPoints)
				{
					shipToTakeDamage = shipToSacrifice;
					damageToApplyForLastShip = num;
					num = 0f;
					return;
				}
				shipsToCapture.Add(shipToSacrifice);
				num -= shipToSacrifice.HitPoints;
				list2.Remove(shipToSacrifice);
			}
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x00098200 File Offset: 0x00096400
		private static Ship GetShipToSacrifice(float maxHitPointScore, List<Ship> shipsToSacrifice)
		{
			Dictionary<PartyBase, int> partyShipCounts = new Dictionary<PartyBase, int>();
			foreach (Ship ship in shipsToSacrifice)
			{
				int num;
				if (partyShipCounts.TryGetValue(ship.Owner, out num))
				{
					Dictionary<PartyBase, int> partyShipCounts2 = partyShipCounts;
					PartyBase owner = ship.Owner;
					partyShipCounts2[owner]++;
				}
				else
				{
					partyShipCounts.Add(ship.Owner, 1);
				}
			}
			int maxOwnedShipCount = partyShipCounts.MaxBy((KeyValuePair<PartyBase, int> x) => x.Value).Value;
			return shipsToSacrifice.MinBy((Ship x) => NavalDLCTroopSacrificeModel.GetShipSacrificeScore(x, maxOwnedShipCount, partyShipCounts[x.Owner], maxHitPointScore));
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x000982F8 File Offset: 0x000964F8
		private static float GetShipSacrificeScore(Ship shipToConsider, int maxOwnedShipCount, int ownerCurrentShipCount, float maxHitPointScore)
		{
			float num = shipToConsider.HitPoints;
			num += (float)(maxOwnedShipCount - ownerCurrentShipCount) * maxHitPointScore;
			if (shipToConsider.Owner.MobileParty.LeaderHero.IsKingdomLeader)
			{
				num += 50000f;
			}
			else if (shipToConsider.Owner.MobileParty.LeaderHero.IsClanLeader)
			{
				num += 20000f;
			}
			return num;
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00098358 File Offset: 0x00096558
		public override bool CanPlayerGetAwayFromEncounter(out TextObject explanation)
		{
			if (!base.BaseModel.CanPlayerGetAwayFromEncounter(out explanation))
			{
				return false;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				int num = MobileParty.MainParty.Ships.Count;
				if (MobileParty.MainParty.Army != null && (MobileParty.MainParty.Army.LeaderParty == MobileParty.MainParty || MobileParty.MainParty.AttachedTo != null))
				{
					foreach (MobileParty mobileParty in MobileParty.MainParty.Army.LeaderParty.AttachedParties)
					{
						num += mobileParty.Ships.Count;
					}
				}
				float num2;
				if (num < 2 || !NavalDLCTroopSacrificeModel.CanPlayerSideTryToGetAwayWithTheirShipStats(out num2))
				{
					explanation = new TextObject("{=uafBbokT}You don't have enough room on your surviving ships to escape.", null);
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000B68 RID: 2920
		private const int MinNumberOfShipsForSacrificeShips = 2;
	}
}
