using System;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000118 RID: 280
	public class NavalDLCCombatSimulationModel : CombatSimulationModel
	{
		// Token: 0x06001427 RID: 5159 RVA: 0x00091170 File Offset: 0x0008F370
		public override CampaignTime GetSimulationTickInterval(MapEvent mapEvent)
		{
			if (mapEvent.IsNavalMapEvent)
			{
				return CampaignTime.Minutes(60L);
			}
			return base.BaseModel.GetSimulationTickInterval(mapEvent);
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00091190 File Offset: 0x0008F390
		public override void GetBattleAdvantage(MapEvent mapEvent, out ExplainedNumber defenderAdvantage, out ExplainedNumber attackerAdvantage)
		{
			base.BaseModel.GetBattleAdvantage(mapEvent, out defenderAdvantage, out attackerAdvantage);
			if (mapEvent.IsNavalMapEvent)
			{
				PartyBase leaderParty = mapEvent.GetLeaderParty(BattleSideEnum.Defender);
				PartyBase leaderParty2 = mapEvent.GetLeaderParty(BattleSideEnum.Attacker);
				if (leaderParty.IsMobile)
				{
					SkillHelper.AddSkillBonusForParty(NavalSkillEffects.NavalAutoBattleSimulationAdvantage, leaderParty.MobileParty, ref defenderAdvantage);
					if (leaderParty2.IsMobile)
					{
						SkillHelper.AddSkillBonusForParty(NavalSkillEffects.NavalAutoBattleSimulationAdvantage, leaderParty.MobileParty, ref attackerAdvantage);
						if (leaderParty.MobileParty.IsBandit)
						{
							PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.PirateHunter, leaderParty2.MobileParty, true, ref attackerAdvantage);
						}
					}
				}
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00091215 File Offset: 0x0008F415
		public override int GetPursuitRoundCount(MapEvent mapEvent)
		{
			return base.BaseModel.GetPursuitRoundCount(mapEvent);
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00091223 File Offset: 0x0008F423
		public override float GetMaximumSiegeEquipmentProgress(Settlement settlement)
		{
			return base.BaseModel.GetMaximumSiegeEquipmentProgress(settlement);
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00091231 File Offset: 0x0008F431
		public override int GetNumberOfEquipmentsBuilt(Settlement settlement)
		{
			return base.BaseModel.GetNumberOfEquipmentsBuilt(settlement);
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0009123F File Offset: 0x0008F43F
		public override float GetSettlementAdvantage(Settlement settlement)
		{
			return base.BaseModel.GetSettlementAdvantage(settlement);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00091250 File Offset: 0x0008F450
		public override float GetShipSiegeEngineHitChance(Ship ship, SiegeEngineType siegeEngineType, BattleSideEnum battleSide)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(0.3f, false, null);
			ShipHull.ShipType type = ship.ShipHull.Type;
			if (!siegeEngineType.IsRanged)
			{
				if (battleSide == BattleSideEnum.Attacker)
				{
					if (type == ShipHull.ShipType.Light)
					{
						explainedNumber.Add(0.05f, null, null);
					}
					else if (type == ShipHull.ShipType.Heavy)
					{
						explainedNumber.Add(-0.05f, null, null);
					}
				}
				else if (type == ShipHull.ShipType.Light)
				{
					explainedNumber.Add(-0.05f, null, null);
				}
				else if (type == ShipHull.ShipType.Heavy)
				{
					explainedNumber.Add(0.05f, null, null);
				}
			}
			else if (battleSide == BattleSideEnum.Defender)
			{
				if (type == ShipHull.ShipType.Light)
				{
					explainedNumber.Add(-0.1f, null, null);
				}
				else if (type == ShipHull.ShipType.Heavy)
				{
					explainedNumber.Add(0.1f, null, null);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00091300 File Offset: 0x0008F500
		[return: TupleElementNames(new string[]
		{
			"defenderRounds",
			"attackerRounds"
		})]
		public override ValueTuple<int, int> GetSimulationTicksForBattleRound(MapEvent mapEvent)
		{
			if (mapEvent.IsNavalMapEvent)
			{
				MapEvent.BattleTypes eventType = mapEvent.EventType;
				Settlement mapEventSettlement = mapEvent.MapEventSettlement;
				int item = 0;
				int item2 = 0;
				if (!mapEvent.IsInvulnerable)
				{
					int totalCrewCapacity = this.GetTotalCrewCapacity(mapEvent.DefenderSide);
					int totalCrewCapacity2 = this.GetTotalCrewCapacity(mapEvent.AttackerSide);
					int num = Math.Min(mapEvent.DefenderSide.NumRemainingSimulationTroops, totalCrewCapacity);
					int num2 = Math.Min(mapEvent.AttackerSide.NumRemainingSimulationTroops, totalCrewCapacity2);
					if (eventType == MapEvent.BattleTypes.Siege && ((mapEventSettlement.IsTown && num > 100) || (mapEventSettlement.IsCastle && num > 30)))
					{
						float num3 = this.GetSettlementAdvantage(mapEventSettlement) * 0.7f;
						item2 = MathF.Round(1.5f + MathF.Pow((float)num, 0.3f)) * 2;
						item = MathF.Round(0.5f + MathF.Max(1f + MathF.Pow((float)num, 0.3f) * num3, (float)((num + 1) / (num2 + 1)))) * 2;
					}
					else if (num <= 10)
					{
						item = Math.Max(MathF.Round(MathF.Min((float)num2 * 3f, (float)num * 0.3f)), 1);
						item2 = Math.Max(MathF.Round(MathF.Min((float)num * 3f, (float)num2 * 0.3f)), 1);
					}
					else
					{
						item = MathF.Round(MathF.Min((float)num2 * 2f, MathF.Pow((float)num, 0.6f)));
						item2 = MathF.Round(MathF.Min((float)num * 2f, MathF.Pow((float)num2, 0.6f)));
					}
					if (mapEvent.RetreatingSide != BattleSideEnum.None)
					{
						if (mapEvent.RetreatingSide == BattleSideEnum.Attacker)
						{
							item2 = 0;
						}
						else
						{
							item = 0;
						}
					}
				}
				return new ValueTuple<int, int>(item, item2);
			}
			if (mapEvent.IsRaid)
			{
				MobileParty mobileParty = mapEvent.AttackerSide.LeaderParty.MobileParty;
				if (mobileParty != null && mobileParty.IsCurrentlyAtSea)
				{
					int totalCrewCapacity3 = this.GetTotalCrewCapacity(mapEvent.AttackerSide);
					int num4 = Math.Min(mapEvent.AttackerSide.NumRemainingSimulationTroops, totalCrewCapacity3);
					int numRemainingSimulationTroops = mapEvent.DefenderSide.NumRemainingSimulationTroops;
					int item3 = Math.Max(MathF.Round(MathF.Min((float)num4 * 3f, (float)numRemainingSimulationTroops * 0.3f)), 1);
					int item4 = Math.Max(MathF.Round(MathF.Min((float)numRemainingSimulationTroops * 3f, (float)num4 * 0.3f)), 1);
					if (mapEvent.RetreatingSide != BattleSideEnum.None)
					{
						if (mapEvent.RetreatingSide == BattleSideEnum.Attacker)
						{
							item4 = 0;
						}
						else
						{
							Debug.FailedAssert("Defender cant retreat in raid", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCombatSimulationModel.cs", "GetSimulationTicksForBattleRound", 204);
							item3 = 0;
						}
					}
					return new ValueTuple<int, int>(item3, item4);
				}
			}
			return base.BaseModel.GetSimulationTicksForBattleRound(mapEvent);
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x000915A0 File Offset: 0x0008F7A0
		public override ExplainedNumber SimulateHit(CharacterObject strikerTroop, CharacterObject struckTroop, PartyBase strikerParty, PartyBase struckParty, float strikerAdvantage, MapEvent battle, BattleEnvironment battleEnvironment, float strikerSideMorale, float struckSideMorale)
		{
			ExplainedNumber result = base.BaseModel.SimulateHit(strikerTroop, struckTroop, strikerParty, struckParty, strikerAdvantage, battle, battleEnvironment, strikerSideMorale, struckSideMorale);
			if (battle.IsNavalMapEvent)
			{
				float weightedShipCombatFactor = battle.GetMapEventSide(strikerParty.Side).WeightedShipCombatFactor;
				result.AddFactor(weightedShipCombatFactor, null);
			}
			return result;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x000915F0 File Offset: 0x0008F7F0
		public override ExplainedNumber SimulateHit(Ship strikerShip, Ship struckShip, PartyBase strikerParty, PartyBase struckParty, SiegeEngineType siegeEngine, float strikerAdvantage, MapEvent battle, out int troopCasualties)
		{
			troopCasualties = 0;
			ExplainedNumber result;
			if (siegeEngine.IsRanged)
			{
				result = new ExplainedNumber((float)siegeEngine.Damage, false, null);
				troopCasualties = 1;
			}
			else
			{
				int num = 1;
				switch (strikerShip.ShipHull.Type)
				{
				case ShipHull.ShipType.Light:
					num = 1;
					break;
				case ShipHull.ShipType.Medium:
					num = 2;
					break;
				case ShipHull.ShipType.Heavy:
					num = 3;
					break;
				default:
					Debug.FailedAssert("Unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCombatSimulationModel.cs", "SimulateHit", 256);
					break;
				}
				result = new ExplainedNumber((float)(siegeEngine.Damage * num), false, null);
				if (struckParty.IsMobile)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.SeaborneFortress, struckParty.MobileParty, true, ref result);
				}
			}
			Hero hero = null;
			if (strikerParty.IsMobile && strikerParty.MobileParty.HasPerk(DefaultPerks.Crossbow.Terror, out hero, false) && strikerParty.RandomFloatWithSeed((uint)battle.UpdateCount) < DefaultPerks.Crossbow.Terror.GetPrimaryBonus(strikerParty.MobileParty.CurrentBattleEnvironment))
			{
				troopCasualties++;
			}
			return result;
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x000916E8 File Offset: 0x0008F8E8
		private int GetTotalCrewCapacity(MapEventSide side)
		{
			int num = 0;
			for (int i = 0; i < side.SimulationShipList.Count; i++)
			{
				Ship ship = side.SimulationShipList[i];
				num += ship.MainDeckCrewCapacity;
			}
			return num;
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00091724 File Offset: 0x0008F924
		public override float GetBluntDamageChance(CharacterObject strikerTroop, CharacterObject strikedTroop, PartyBase strikerParty, PartyBase strikedParty, MapEvent battle)
		{
			return base.BaseModel.GetBluntDamageChance(strikerTroop, strikedTroop, strikerParty, strikedParty, battle);
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00091738 File Offset: 0x0008F938
		public override int GetParticipatingTroopCount(MapEventSide side)
		{
			int participatingTroopCount = base.BaseModel.GetParticipatingTroopCount(side);
			if (MapEventHelper.IsNavalRaid(side.MapEvent) && side.MissionSide == BattleSideEnum.Attacker && side.MapEvent.SimulationContext == MapEvent.PowerCalculationContext.NavalRaid)
			{
				return Math.Min(this.GetShallowShipDeckCrewCapacity(side), participatingTroopCount);
			}
			return participatingTroopCount;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00091788 File Offset: 0x0008F988
		public override float GetShipCombatImportance(Ship ship)
		{
			float num = MathF.Clamp(ship.HitPoints / ship.MaxHitPoints, 0f, 1f);
			float y = (num < 0.3f) ? 2f : 0.6f;
			return Campaign.Current.Models.CombatSimulationModel.GetShipCombatScore(ship) * MathF.Pow(num, y);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000917E4 File Offset: 0x0008F9E4
		public override float GetShipCombatScore(Ship ship)
		{
			float combatFactor = ship.GetCombatFactor();
			float num = MathF.Max(MathF.Clamp(ship.HitPoints / ship.MaxHitPoints, 0f, 1f), 0.7f);
			return combatFactor * num;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x00091820 File Offset: 0x0008FA20
		private int GetShallowShipDeckCrewCapacity(MapEventSide side)
		{
			int num = 0;
			foreach (MapEventParty mapEventParty in side.Parties)
			{
				foreach (Ship ship in mapEventParty.Ships)
				{
					if (ship.ShipHull.CanNavigateShallowWater)
					{
						num += ship.MainDeckCrewCapacity;
					}
				}
			}
			return num;
		}
	}
}
