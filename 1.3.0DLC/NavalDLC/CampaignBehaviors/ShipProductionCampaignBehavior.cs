using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200017D RID: 381
	public class ShipProductionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001922 RID: 6434 RVA: 0x000B1B04 File Offset: 0x000AFD04
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, new Action<Town>(this.DailyTickTown));
			CampaignEvents.OnShipCreatedEvent.AddNonSerializedListener(this, new Action<Ship, Settlement>(this.OnShipCreated));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000B1B9C File Offset: 0x000AFD9C
		private void Tick(float obj)
		{
			if (ShipProductionCampaignBehavior.DebugShipyards)
			{
				foreach (Town town in Town.AllTowns)
				{
					if (town.Settlement.HasPort)
					{
						Vec3 vec = town.Settlement.Position.AsVec3() + Vec3.Up * 3.75f;
						vec.x -= 1f;
						Building shipyard = town.GetShipyard();
						string str = string.Format("Ship Count: {0}\nShipyard level: {1}", town.AvailableShips.Count, shipyard.CurrentLevel);
						foreach (Ship ship in town.AvailableShips)
						{
							str = str + "\n" + ship.ShipHull.Name.ToString();
							vec = new Vec3(vec.x, vec.y + 0.25f, vec.z, -1f);
						}
					}
				}
				List<MobileParty> list = (from x in MobileParty.AllLordParties
				orderby x.Ships.Count descending
				select x).Take(5).ToMBList<MobileParty>();
				int num = 140;
				foreach (MobileParty mobileParty in list)
				{
					num += 20;
				}
			}
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x000B1D88 File Offset: 0x000AFF88
		private void DailyTickTown(Town town)
		{
			if (town.IsTown && !town.IsUnderSiege && town.Settlement.Party.MapEvent == null && town.Settlement.HasPort)
			{
				ExplainedNumber explainedNumber = new ExplainedNumber(0.5f, false, null);
				PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.StreamlinedOperations, town, false, ref explainedNumber);
				int maxShipCountForTown = ShipProductionCampaignBehavior.GetMaxShipCountForTown(town);
				if (town.AvailableShips.Count < maxShipCountForTown && MBRandom.RandomFloat < explainedNumber.ResultNumber)
				{
					int num = 0;
					while (num < 10 && town.AvailableShips.Count < maxShipCountForTown)
					{
						this.CreateShip(town);
						num++;
					}
				}
				int idealShipCountForTown = ShipProductionCampaignBehavior.GetIdealShipCountForTown(town);
				if (town.AvailableShips.Count >= idealShipCountForTown)
				{
					ShipProductionCampaignBehavior.TryRemoveExcessShipsFromTown(town);
				}
			}
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000B1E4C File Offset: 0x000B004C
		private static void TryRemoveExcessShipsFromTown(Town town)
		{
			int idealShipCountForTown = ShipProductionCampaignBehavior.GetIdealShipCountForTown(town);
			int num = town.AvailableShips.Count - idealShipCountForTown;
			if (num <= 0)
			{
				return;
			}
			List<Ship> shipsOfOtherCulture = (from x in town.AvailableShips
			where !town.Culture.AvailableShipHulls.Contains(x.ShipHull)
			select x).ToList<Ship>();
			foreach (Ship ship in shipsOfOtherCulture)
			{
				if (MBRandom.RandomFloat < 0.7f)
				{
					DestroyShipAction.Apply(ship);
					num--;
					if (num < 0)
					{
						break;
					}
				}
			}
			if (num > 0)
			{
				foreach (Ship ship2 in (from x in town.AvailableShips
				where !shipsOfOtherCulture.Contains(x)
				select x).ToList<Ship>())
				{
					if (MBRandom.RandomFloat < 0.3f)
					{
						DestroyShipAction.Apply(ship2);
						num--;
						if (num < 0)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x000B1F88 File Offset: 0x000B0188
		private void CreateShip(Town town)
		{
			ShipHull randomShipHull = this.GetRandomShipHull(town);
			if (randomShipHull != null)
			{
				Ship ship = new Ship(randomShipHull);
				List<ShipUpgradePiece> availableShipUpgradePieces = town.GetAvailableShipUpgradePieces();
				availableShipUpgradePieces.Shuffle<ShipUpgradePiece>();
				foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
				{
					if (MBRandom.RandomFloat > 0.5f)
					{
						int num = MBRandom.RandomInt(availableShipUpgradePieces.Count);
						for (int i = 0; i < availableShipUpgradePieces.Count; i++)
						{
							ShipUpgradePiece shipUpgradePiece = availableShipUpgradePieces[(i + num) % availableShipUpgradePieces.Count];
							if (shipUpgradePiece.DoesPieceMatchSlot(keyValuePair.Value))
							{
								ship.EquipUpgradePiece(keyValuePair.Key, shipUpgradePiece);
								break;
							}
						}
					}
				}
				ChangeShipOwnerAction.ApplyByProduction(town.Settlement.Party, ship);
				CampaignEventDispatcher.Instance.OnShipCreated(ship, town.Settlement);
			}
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x000B2084 File Offset: 0x000B0284
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail changeDetail)
		{
			PartyBase owner = ship.Owner;
			if (owner != null && owner.IsSettlement)
			{
				RepairShipAction.ApplyForFree(ship);
			}
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000B20A0 File Offset: 0x000B02A0
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			foreach (Town town in Town.AllTowns)
			{
				this.DailyTickTown(town);
			}
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000B20F4 File Offset: 0x000B02F4
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000B20F8 File Offset: 0x000B02F8
		private void OnShipCreated(Ship ship, Settlement settlement)
		{
			if (settlement.IsFortification && settlement.Town.Governor != null && settlement.Town.Governor.GetPerkValue(NavalPerks.Boatswain.MerchantFleet))
			{
				float secondaryBonus = NavalPerks.Boatswain.MerchantFleet.SecondaryBonus;
				if (secondaryBonus > 0f)
				{
					GainKingdomInfluenceAction.ApplyForDefault(settlement.Owner, secondaryBonus);
				}
			}
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000B2150 File Offset: 0x000B0350
		private void OnShipDestroyed(PartyBase party, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			Hero hero = null;
			if (detail == DestroyShipAction.ShipDestroyDetail.ApplyByDiscard && party.IsMobile && party.MobileParty.HasPerk(NavalPerks.Boatswain.Salvage, out hero, false))
			{
				float num = ship.HitPoints * 0.01f;
				if (num > 0f)
				{
					GainKingdomInfluenceAction.ApplyForDefault(party.LeaderHero, num);
				}
			}
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000B21A1 File Offset: 0x000B03A1
		private ShipHull GetRandomShipHull(Town town)
		{
			MBList<ValueTuple<ShipHull, float>> availableShipHullsForTown = this.GetAvailableShipHullsForTown(town);
			if (availableShipHullsForTown.Count == 0)
			{
				Debug.FailedAssert("Could not find ships to create.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\ShipProductionCampaignBehavior.cs", "GetRandomShipHull", 242);
			}
			return MBRandom.ChooseWeighted<ShipHull>(availableShipHullsForTown);
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000B21D0 File Offset: 0x000B03D0
		private MBList<ValueTuple<ShipHull, float>> GetAvailableShipHullsForTown(Town town)
		{
			MBList<ValueTuple<ShipHull, float>> mblist = new MBList<ValueTuple<ShipHull, float>>();
			foreach (ShipHull shipHull in town.Culture.AvailableShipHulls)
			{
				if (this.CanTownCreateShipFromHull(town, shipHull))
				{
					mblist.Add(new ValueTuple<ShipHull, float>(shipHull, shipHull.ProductionBuildWeight));
				}
			}
			return mblist;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x000B2244 File Offset: 0x000B0444
		private bool CanTownCreateShipFromHull(Town town, ShipHull shipHull)
		{
			switch (shipHull.Type)
			{
			case ShipHull.ShipType.Light:
				return town.GetShipyard().CurrentLevel > 0;
			case ShipHull.ShipType.Medium:
				return town.GetShipyard().CurrentLevel > 1;
			case ShipHull.ShipType.Heavy:
				return town.GetShipyard().CurrentLevel == 3;
			default:
				return false;
			}
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000B229C File Offset: 0x000B049C
		private static int GetMaxShipCountForTown(Town town)
		{
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			town.AddEffectOfBuildings(BuildingEffectEnum.MaximumShipCount, ref explainedNumber);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x000B22C3 File Offset: 0x000B04C3
		private static int GetIdealShipCountForTown(Town town)
		{
			return MathF.Max(ShipProductionCampaignBehavior.GetMaxShipCountForTown(town) - 2, 0);
		}

		// Token: 0x04000C7F RID: 3199
		private const float ShipGenerationChance = 0.5f;

		// Token: 0x04000C80 RID: 3200
		private const float ShipGenerationUpgradePieceAddingChance = 0.5f;

		// Token: 0x04000C81 RID: 3201
		private const int ShipGenerationDailyCount = 10;

		// Token: 0x04000C82 RID: 3202
		public static bool DebugShipyards;
	}
}
