using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000168 RID: 360
	public class NavalAdvancedStartingPlayerOptionsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001774 RID: 6004 RVA: 0x0009FC56 File Offset: 0x0009DE56
		public override void RegisterEvents()
		{
			CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, new Action<int>(this.OnCharacterCreationIsOver));
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0009FC6F File Offset: 0x0009DE6F
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0009FC74 File Offset: 0x0009DE74
		private void OnCharacterCreationIsOver(int index)
		{
			if (index == 8)
			{
				string startType = Campaign.Current.AdvancedStartData.GetStartType();
				if (!(startType == "fleetadmiral"))
				{
					if (startType == "merchantventurer")
					{
						this.StartGameAsMerchantVenturer();
					}
				}
				else
				{
					this.StartGameAsFleetAdmiral(Campaign.Current.AdvancedStartData.GetKingdomId());
				}
				if (Campaign.Current.AdvancedStartData.IsPersonalShipEnabled())
				{
					this.GivePersonalShip();
				}
				MobileParty.MainParty.MemberRoster.UpdateVersion();
			}
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x0009FCF4 File Offset: 0x0009DEF4
		private void StartGameAsFleetAdmiral(string kingdomId)
		{
			MobileParty.MainParty.ItemRoster.Clear();
			MBFastRandom mbfastRandom = new MBFastRandom(Campaign.Current.Options.Seed ^ 2311779433U);
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.EnsureMinimumClanTier(2);
			Kingdom kingdom = CampaignAdvancedStartingPlayerOptionsCampaignBehavior.ResolveKingdom(kingdomId);
			ChangeKingdomAction.ApplyByJoinToKingdom(Clan.PlayerClan, kingdom, default(CampaignTime), false);
			int gold = mbfastRandom.Next(25000, 75001);
			Hero.MainHero.Gold = gold;
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.AdjustStartingFood(mbfastRandom, 75, 100, kingdom.Culture);
			Equipment suitableEquipmentSet = CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GetSuitableEquipmentSet(Hero.MainHero, kingdom.Culture, EquipmentCategories.IsLordTemplate, Equipment.EquipmentType.Battle, mbfastRandom);
			Equipment suitableEquipmentSet2 = CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GetSuitableEquipmentSet(Hero.MainHero, kingdom.Culture, EquipmentCategories.IsLordTemplate, Equipment.EquipmentType.Civilian, mbfastRandom);
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.AssignMainHeroEquipmentKeepingHorse(suitableEquipmentSet);
			EquipmentHelper.AssignHeroEquipmentFromEquipment(Hero.MainHero, suitableEquipmentSet2);
			this.GiveTroopsFromTree(new List<CharacterObject>
			{
				kingdom.BasicTroop
			}, NavalAdvancedStartingPlayerOptionsCampaignBehavior.FleetAdmiralNormalTroopCounts, false, mbfastRandom);
			this.GiveTroopsFromTree(new List<CharacterObject>
			{
				kingdom.BasicTroop
			}, NavalAdvancedStartingPlayerOptionsCampaignBehavior.FleetAdmiralMarinerTroopCounts, true, mbfastRandom);
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GiveStartingCompanions(2, mbfastRandom);
			Settlement settlement3 = null;
			if (Campaign.Current.AdvancedStartData.GetScenario() != "LastStand")
			{
				settlement3 = CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GiveStartingFiefs(1, mbfastRandom, (Settlement settlement) => settlement.IsCastle && settlement.OwnerClan.MapFaction == kingdom && settlement.HasPort);
			}
			if (settlement3 == null)
			{
				settlement3 = CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GiveStartingFiefs(1, mbfastRandom, (Settlement settlement) => settlement.IsCastle && settlement.OwnerClan.MapFaction == kingdom);
			}
			if (settlement3 == null)
			{
				settlement3 = CampaignAdvancedStartingPlayerOptionsCampaignBehavior.FindFallbackStartingTown(mbfastRandom, false);
			}
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.UpdateMainHeroHomeSettlement(settlement3);
			this.GiveRandomShipsByType(2, ShipHull.ShipType.Medium, kingdom.Culture, mbfastRandom);
			this.GiveRandomShipsByType(1, ShipHull.ShipType.Light, kingdom.Culture, mbfastRandom);
			if (settlement3.HasPort)
			{
				MobileParty.MainParty.SetSailAtPosition(settlement3.PortPosition);
				return;
			}
			CampaignVec2 gatePosition = settlement3.GatePosition;
			Settlement settlement2 = SettlementHelper.FindNearestSettlementToPoint(gatePosition, (Settlement s) => s.HasPort && s.OwnerClan.MapFaction == kingdom);
			if (settlement2 != null)
			{
				MobileParty.MainParty.SetSailAtPosition(settlement2.PortPosition);
				return;
			}
			MobileParty.MainParty.Position = settlement3.GatePosition;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x0009FF08 File Offset: 0x0009E108
		private void StartGameAsMerchantVenturer()
		{
			MobileParty.MainParty.ItemRoster.Clear();
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.EnsureMinimumClanTier(1);
			MBFastRandom mbfastRandom = new MBFastRandom(Campaign.Current.Options.Seed ^ 4042565843U);
			List<Town> list = (from s in Town.AllTowns
			where s.Settlement.HasPort
			select s).ToList<Town>();
			Town town = list[mbfastRandom.Next(0, list.Count)];
			Kingdom kingdom = town.Settlement.OwnerClan.Kingdom;
			Hero.MainHero.BornSettlement = town.Settlement;
			Hero.MainHero.UpdateHomeSettlement();
			int gold = mbfastRandom.Next(5000, 10001);
			Hero.MainHero.Gold = gold;
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.AdjustStartingFood(mbfastRandom, 30, 50, kingdom.Culture);
			List<Workshop> list2 = (from w in town.Workshops
			where !w.WorkshopType.IsHidden
			select w).ToList<Workshop>();
			ChangeOwnerOfWorkshopAction.ApplyByFree(list2[mbfastRandom.Next(0, list2.Count)], Hero.MainHero);
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GiveStartingCompanions(1, mbfastRandom);
			Hero caravanLeader = Clan.PlayerClan.Companions[mbfastRandom.Next(0, Clan.PlayerClan.Companions.Count)];
			PartyTemplateObject randomCaravanTemplate = CaravanHelper.GetRandomCaravanTemplate(Hero.MainHero.Culture, false, false);
			CaravanPartyComponent.CreateCaravanParty(Hero.MainHero, town.Settlement, randomCaravanTemplate, true, caravanLeader, null, false);
			List<CharacterObject> list3 = (from t in kingdom.Culture.NotableTemplates
			where t.IsFemale == Hero.MainHero.IsFemale
			select t).ToList<CharacterObject>();
			CharacterObject characterObject = list3[mbfastRandom.Next(0, list3.Count)];
			List<Equipment> list4 = characterObject.BattleEquipments.ToList<Equipment>();
			List<Equipment> list5 = characterObject.CivilianEquipments.ToList<Equipment>();
			EquipmentHelper.AssignHeroEquipmentFromEquipment(Hero.MainHero, list4[mbfastRandom.Next(0, list4.Count)].Clone(false));
			EquipmentHelper.AssignHeroEquipmentFromEquipment(Hero.MainHero, list5[mbfastRandom.Next(0, list5.Count)].Clone(false));
			NavalAdvancedStartingPlayerOptionsCampaignBehavior.GiveTroopsToMainPartyFromCaravanTemplate(kingdom.Culture, mbfastRandom);
			ShipHull @object = MBObjectManager.Instance.GetObject<ShipHull>("eastern_trade_ship");
			Ship ship = new Ship(@object);
			ChangeShipOwnerAction.ApplyByProduction(PartyBase.MainParty, ship);
			Ship ship2 = new Ship(@object);
			ChangeShipOwnerAction.ApplyByProduction(PartyBase.MainParty, ship2);
			PartyBase mainParty = PartyBase.MainParty;
			if (mainParty != null)
			{
				MobileParty mobileParty = mainParty.MobileParty;
				if (mobileParty != null)
				{
					mobileParty.SetNavalVisualAsDirty();
				}
			}
			MobileParty.MainParty.SetSailAtPosition(town.Settlement.PortPosition);
			CampaignAdvancedStartingPlayerOptionsCampaignBehavior.GiveTradeGoods(kingdom.Culture, 1500, 5000, 1, mbfastRandom);
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x000A01C4 File Offset: 0x0009E3C4
		private void GivePersonalShip()
		{
			MBFastRandom mbfastRandom = new MBFastRandom(Campaign.Current.Options.Seed ^ 2125681889U);
			string objectName = NavalAdvancedStartingPlayerOptionsCampaignBehavior.PersonalShipHullIds[mbfastRandom.Next(0, NavalAdvancedStartingPlayerOptionsCampaignBehavior.PersonalShipHullIds.Length)];
			Ship ship = new Ship(MBObjectManager.Instance.GetObject<ShipHull>(objectName));
			ChangeShipOwnerAction.ApplyByProduction(PartyBase.MainParty, ship);
			MobileParty.MainParty.SetNavalVisualAsDirty();
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x000A0228 File Offset: 0x0009E428
		private void GiveRandomShipsByType(int count, ShipHull.ShipType shipType, CultureObject culture, MBFastRandom random)
		{
			List<ShipHull> list = new List<ShipHull>();
			foreach (ShipHull shipHull in culture.AvailableShipHulls)
			{
				if (shipHull.Type == shipType)
				{
					list.Add(shipHull);
				}
			}
			if (list.Count == 0)
			{
				list.AddRange(culture.AvailableShipHulls);
			}
			for (int i = 0; i < count; i++)
			{
				Ship ship = new Ship(list[random.Next(0, list.Count)]);
				ChangeShipOwnerAction.ApplyByProduction(PartyBase.MainParty, ship);
				MobileParty.MainParty.SetNavalVisualAsDirty();
			}
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x000A02DC File Offset: 0x0009E4DC
		private void GiveTroopsFromTree(List<CharacterObject> baseTroops, Dictionary<int, ValueTuple<int, int>> tierList, bool giveMarinerTroops, MBFastRandom random)
		{
			foreach (KeyValuePair<int, ValueTuple<int, int>> keyValuePair in tierList)
			{
				List<CharacterObject> list = this.CollectTroops(baseTroops, keyValuePair.Key, giveMarinerTroops);
				if (list.Count == 0)
				{
					list = this.CollectTroops(baseTroops, keyValuePair.Key + 1, giveMarinerTroops);
				}
				if (list.Count == 0 && keyValuePair.Key > 1)
				{
					list = this.CollectTroops(baseTroops, keyValuePair.Key - 1, giveMarinerTroops);
				}
				if (list.Count != 0)
				{
					int num = random.Next(keyValuePair.Value.Item1, keyValuePair.Value.Item2 + 1);
					for (int i = 0; i < num; i++)
					{
						CharacterObject character = list[random.Next(0, list.Count)];
						MobileParty.MainParty.MemberRoster.AddToCounts(character, 1, false, 0, 0, true, -1);
					}
				}
			}
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x000A03E0 File Offset: 0x0009E5E0
		private List<CharacterObject> CollectTroops(List<CharacterObject> baseTroops, int tier, bool giveMarinerTroops)
		{
			List<CharacterObject> list = new List<CharacterObject>();
			List<CharacterObject> list2 = new List<CharacterObject>();
			foreach (CharacterObject baseTroop in baseTroops)
			{
				foreach (CharacterObject characterObject in CharacterHelper.GetTroopTree(baseTroop, (float)tier, (float)tier))
				{
					if (giveMarinerTroops)
					{
						if (characterObject.IsMariner)
						{
							list.Add(characterObject);
						}
						else
						{
							list2.Add(characterObject);
						}
					}
					else if (!characterObject.IsMariner)
					{
						list.Add(characterObject);
					}
					else
					{
						list2.Add(characterObject);
					}
				}
			}
			if (list.Count <= 0)
			{
				return list2;
			}
			return list;
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x000A04B4 File Offset: 0x0009E6B4
		private static void GiveTroopsToMainPartyFromCaravanTemplate(CultureObject culture, MBFastRandom random)
		{
			List<PartyTemplateObject> list = new List<PartyTemplateObject>();
			foreach (PartyTemplateObject partyTemplateObject in culture.CaravanPartyTemplates)
			{
				if (partyTemplateObject.ShipHulls.Count > 0)
				{
					list.Add(partyTemplateObject);
				}
			}
			PartyTemplateObject partyTemplateObject2 = list[random.Next(0, list.Count)];
			List<ValueTuple<CharacterObject, int>> list2 = new List<ValueTuple<CharacterObject, int>>();
			int num = 0;
			foreach (KeyValuePair<int, ValueTuple<int, int>> keyValuePair in NavalAdvancedStartingPlayerOptionsCampaignBehavior.MerchantVenturerTroopCounts)
			{
				CharacterObject character = partyTemplateObject2.Stacks[keyValuePair.Key].Character;
				int num2 = random.Next(keyValuePair.Value.Item1, keyValuePair.Value.Item2 + 1);
				list2.Add(new ValueTuple<CharacterObject, int>(character, num2));
				num += num2;
			}
			int num3 = 30 - MobileParty.MainParty.Party.NumberOfAllMembers;
			if (num > num3 && num > 0 && num3 > 0)
			{
				int num4 = 0;
				for (int i = 0; i < partyTemplateObject2.Stacks.Count; i++)
				{
					num4 += partyTemplateObject2.Stacks[i].MinValue;
				}
				if (num3 <= num4)
				{
					float num5 = (num4 > 0) ? ((float)num3 / (float)num4) : 0f;
					for (int j = 0; j < list2.Count; j++)
					{
						list2[j] = new ValueTuple<CharacterObject, int>(list2[j].Item1, (int)((float)partyTemplateObject2.Stacks[j].MinValue * num5));
					}
				}
				else
				{
					float num6 = (float)(num3 - num4);
					int num7 = num - num4;
					float num8 = num6 / (float)num7;
					for (int k = 0; k < list2.Count; k++)
					{
						int num9 = list2[k].Item2 - partyTemplateObject2.Stacks[k].MinValue;
						list2[k] = new ValueTuple<CharacterObject, int>(list2[k].Item1, partyTemplateObject2.Stacks[k].MinValue + (int)((float)num9 * num8));
					}
				}
			}
			foreach (ValueTuple<CharacterObject, int> valueTuple in list2)
			{
				CharacterObject item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				if (item2 > 0)
				{
					MobileParty.MainParty.MemberRoster.AddToCounts(item, item2, false, 0, 0, true, -1);
				}
			}
		}

		// Token: 0x04000C26 RID: 3110
		private const uint FleetAdmiralSeed = 2311779433U;

		// Token: 0x04000C27 RID: 3111
		private const uint MerchantVenturerSeed = 4042565843U;

		// Token: 0x04000C28 RID: 3112
		private const uint PersonalShipSeed = 2125681889U;

		// Token: 0x04000C29 RID: 3113
		private const int FleetAdmiralMinimumClanTier = 2;

		// Token: 0x04000C2A RID: 3114
		private const int FleetAdmiralStartingCompanionCount = 2;

		// Token: 0x04000C2B RID: 3115
		private const int FleetAdmiralCastleCount = 1;

		// Token: 0x04000C2C RID: 3116
		private const int FleetAdmiralStartingGoldMin = 25000;

		// Token: 0x04000C2D RID: 3117
		private const int FleetAdmiralStartingGoldMax = 75000;

		// Token: 0x04000C2E RID: 3118
		private const int FleetAdmiralStartingFoodMin = 75;

		// Token: 0x04000C2F RID: 3119
		private const int FleetAdmiralStartingFoodMax = 100;

		// Token: 0x04000C30 RID: 3120
		private const int FleetAdmiralMediumShipCount = 2;

		// Token: 0x04000C31 RID: 3121
		private const int FleetAdmiralLightShipCount = 1;

		// Token: 0x04000C32 RID: 3122
		[TupleElementNames(new string[]
		{
			"min",
			"max"
		})]
		private static readonly Dictionary<int, ValueTuple<int, int>> FleetAdmiralMarinerTroopCounts = new Dictionary<int, ValueTuple<int, int>>
		{
			{
				3,
				new ValueTuple<int, int>(15, 19)
			},
			{
				4,
				new ValueTuple<int, int>(5, 10)
			},
			{
				5,
				new ValueTuple<int, int>(5, 10)
			}
		};

		// Token: 0x04000C33 RID: 3123
		[TupleElementNames(new string[]
		{
			"min",
			"max"
		})]
		private static readonly Dictionary<int, ValueTuple<int, int>> FleetAdmiralNormalTroopCounts = new Dictionary<int, ValueTuple<int, int>>
		{
			{
				1,
				new ValueTuple<int, int>(15, 29)
			}
		};

		// Token: 0x04000C34 RID: 3124
		private const int MerchantVenturerClanTier = 1;

		// Token: 0x04000C35 RID: 3125
		private const int MerchantVenturerStartingCompanionCount = 1;

		// Token: 0x04000C36 RID: 3126
		private const int MerchantVenturerStartingGoldMin = 5000;

		// Token: 0x04000C37 RID: 3127
		private const int MerchantVenturerStartingGoldMax = 10000;

		// Token: 0x04000C38 RID: 3128
		private const int MerchantVenturerStartingFoodMin = 30;

		// Token: 0x04000C39 RID: 3129
		private const int MerchantVenturerStartingFoodMax = 50;

		// Token: 0x04000C3A RID: 3130
		private const int MerchantVenturerTradeGoodsGoldMin = 1500;

		// Token: 0x04000C3B RID: 3131
		private const int MerchantVenturerTradeGoodsGoldMax = 5000;

		// Token: 0x04000C3C RID: 3132
		private const int MerchantVenturerTradeGoodTypeCount = 1;

		// Token: 0x04000C3D RID: 3133
		private const int MerchantVenturerMaximumTroopCount = 30;

		// Token: 0x04000C3E RID: 3134
		private const string MerchantVenturerShipId = "eastern_trade_ship";

		// Token: 0x04000C3F RID: 3135
		[TupleElementNames(new string[]
		{
			"min",
			"max"
		})]
		private static readonly Dictionary<int, ValueTuple<int, int>> MerchantVenturerTroopCounts = new Dictionary<int, ValueTuple<int, int>>
		{
			{
				0,
				new ValueTuple<int, int>(12, 15)
			},
			{
				1,
				new ValueTuple<int, int>(5, 9)
			},
			{
				2,
				new ValueTuple<int, int>(3, 4)
			}
		};

		// Token: 0x04000C40 RID: 3136
		private static readonly string[] PersonalShipHullIds = new string[]
		{
			"eastern_trade_ship",
			"northern_trade_ship"
		};
	}
}
