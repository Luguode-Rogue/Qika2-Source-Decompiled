using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.View
{
	// Token: 0x02000004 RID: 4
	public static class NavalTooltipRefresherCollection
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002058 File Offset: 0x00000258
		public static void RefreshShipTooltip(PropertyBasedTooltipVM propertyBasedTooltipVM, object[] args)
		{
			if (args == null || args.Length == 0)
			{
				Debug.FailedAssert("Invalid ship arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshShipTooltip", 28);
				return;
			}
			Ship ship;
			if ((ship = (args[0] as Ship)) == null)
			{
				Debug.FailedAssert("Invalid ship arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshShipTooltip", 34);
				return;
			}
			propertyBasedTooltipVM.Mode = 1;
			propertyBasedTooltipVM.AddProperty(ship.Name.ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.Title);
			propertyBasedTooltipVM.AddProperty(new TextObject("{=wEmx6fZi}Hull", null).ToString(), ship.ShipHull.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			if (ship.Owner != null)
			{
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_owner", null).ToString(), ship.Owner.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			propertyBasedTooltipVM.AddProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", ship.ShipHull.Type.ToString().ToLowerInvariant()).ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			string value = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)ship.HitPoints).SetTextVariable("RIGHT", (int)ship.MaxHitPoints).ToString();
			propertyBasedTooltipVM.AddProperty(new TextObject("{=UbZL2BJQ}Hitpoints", null).ToString(), value, 0, TooltipProperty.TooltipPropertyFlags.None);
			int num = ship.TotalCrewCapacity - ship.MainDeckCrewCapacity;
			string value2;
			if (num > 0)
			{
				value2 = new TextObject("{=r2fvxfwZ}{TOTAL} ({MAIN_DECK}+{RESERVE})", null).SetTextVariable("TOTAL", ship.TotalCrewCapacity.ToString()).SetTextVariable("MAIN_DECK", ship.MainDeckCrewCapacity.ToString()).SetTextVariable("RESERVE", num.ToString()).ToString();
			}
			else
			{
				value2 = ship.TotalCrewCapacity.ToString();
			}
			propertyBasedTooltipVM.AddProperty(new TextObject("{=oqVVGxgb}Crew Capacity", null).ToString(), value2, 0, TooltipProperty.TooltipPropertyFlags.None);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002244 File Offset: 0x00000444
		public static void RefreshShipHullTooltip(PropertyBasedTooltipVM propertyBasedTooltipVM, object[] args)
		{
			if (args == null || args.Length == 0)
			{
				Debug.FailedAssert("Invalid ship hull arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshShipHullTooltip", 74);
				return;
			}
			ShipHull shipHull;
			if ((shipHull = (args[0] as ShipHull)) == null)
			{
				Debug.FailedAssert("Invalid ship hull arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshShipHullTooltip", 80);
				return;
			}
			propertyBasedTooltipVM.Mode = 1;
			propertyBasedTooltipVM.AddProperty(shipHull.Name.ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.Title);
			propertyBasedTooltipVM.AddProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", shipHull.Type.ToString().ToLowerInvariant()).ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			propertyBasedTooltipVM.AddProperty(new TextObject("{=UbZL2BJQ}Hitpoints", null).ToString(), shipHull.MaxHitPoints.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			int num = shipHull.TotalCrewCapacity - shipHull.MainDeckCrewCapacity;
			string value;
			if (num > 0)
			{
				value = new TextObject("{=r2fvxfwZ}{TOTAL} ({MAIN_DECK}+{RESERVE})", null).SetTextVariable("TOTAL", shipHull.TotalCrewCapacity.ToString()).SetTextVariable("MAIN_DECK", shipHull.MainDeckCrewCapacity.ToString()).SetTextVariable("RESERVE", num.ToString()).ToString();
			}
			else
			{
				value = shipHull.TotalCrewCapacity.ToString();
			}
			propertyBasedTooltipVM.AddProperty(new TextObject("{=oqVVGxgb}Crew Capacity", null).ToString(), value, 0, TooltipProperty.TooltipPropertyFlags.None);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000023B0 File Offset: 0x000005B0
		public static void RefreshShipPieceTooltip(PropertyBasedTooltipVM propertyBasedTooltipVM, object[] args)
		{
			if (args == null || args.Length == 0)
			{
				Debug.FailedAssert("Invalid ship piece arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshShipPieceTooltip", 112);
				return;
			}
			ShipUpgradePiece shipUpgradePiece = args[0] as ShipUpgradePiece;
			if (shipUpgradePiece == null)
			{
				Debug.FailedAssert("Invalid ship piece arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshShipPieceTooltip", 119);
				return;
			}
			bool flag = false;
			object obj;
			if (args.Length > 1 && (obj = args[1]) is bool)
			{
				bool flag2 = (bool)obj;
				flag = flag2;
			}
			propertyBasedTooltipVM.Mode = 1;
			propertyBasedTooltipVM.AddProperty(shipUpgradePiece.GetName().ToString(), "", 0, TooltipProperty.TooltipPropertyFlags.Title);
			if (flag)
			{
				if (shipUpgradePiece.RequiredCulture1 != null && shipUpgradePiece.RequiredCulture2 != null)
				{
					TextObject commaSeparatedText = CampaignUIHelper.GetCommaSeparatedText(null, new TextObject[]
					{
						shipUpgradePiece.RequiredCulture1.Name,
						shipUpgradePiece.RequiredCulture2.Name
					});
					propertyBasedTooltipVM.AddProperty(new TextObject("{=n0R6yfth}Required Cultures", null).ToString(), commaSeparatedText.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				else if (shipUpgradePiece.RequiredCulture1 != null || shipUpgradePiece.RequiredCulture2 != null)
				{
					BasicCultureObject basicCultureObject = shipUpgradePiece.RequiredCulture1 ?? shipUpgradePiece.RequiredCulture2;
					propertyBasedTooltipVM.AddProperty(new TextObject("{=11c9lb6E}Required Culture", null).ToString(), basicCultureObject.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				propertyBasedTooltipVM.AddProperty(new TextObject("{=gGWVrUPh}Required Port Level", null).ToString(), shipUpgradePiece.RequiredPortLevel.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				return;
			}
			TextObject textObject = GameTexts.FindText("str_plus_with_number", null);
			if (shipUpgradePiece.SeaWorthinessBonus != 0)
			{
				textObject.SetTextVariable("NUMBER", shipUpgradePiece.SeaWorthinessBonus);
				propertyBasedTooltipVM.AddProperty(new TextObject("{=cN03zpII}Seaworthiness", null).ToString(), textObject.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.AdditionalAmmoBonus != 0)
			{
				textObject.SetTextVariable("NUMBER", shipUpgradePiece.AdditionalAmmoBonus);
				propertyBasedTooltipVM.AddProperty(new TextObject("{=pJz8SBGB}Additional Ammo Bonus", null).ToString(), textObject.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.ArcherQuiverBonus != 0)
			{
				textObject.SetTextVariable("NUMBER", shipUpgradePiece.ArcherQuiverBonus);
				propertyBasedTooltipVM.AddProperty(new TextObject("{=EqJiCbQL}Quivers", null).ToString(), textObject.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.ThrowingWeaponStackBonus != 0)
			{
				textObject.SetTextVariable("NUMBER", shipUpgradePiece.ThrowingWeaponStackBonus);
				propertyBasedTooltipVM.AddProperty(new TextObject("{=bbAzBnhC}Throwing Weapon Stacks", null).ToString(), textObject.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			TextObject textObject2 = GameTexts.FindText("str_NUMBER_percent", null);
			if (shipUpgradePiece.CrewCapacityBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.CrewCapacityBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=oqVVGxgb}Crew Capacity", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.ShipWeightBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.ShipWeightBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=4Dd2xgPm}Weight", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.DecreaseForwardDragMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.DecreaseForwardDragMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=AOpCa0ZB}Top Speed", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.CampaignSpeedBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.CampaignSpeedBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=DbERaPfF}Travel Speed", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.MaxHitPointsBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.MaxHitPointsBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=lfEJZZfG}Ship Hitpoints", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.MaxSailHitPointsBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.MaxSailHitPointsBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=EAnQtOuG}Sail Hitpoints", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.CrewShieldHitPointsBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.CrewShieldHitPointsBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=4ZbgDw60}Crew Shield Hitpoints", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.InventoryCapacityBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.InventoryCapacityBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=IE1KbkaH}Cargo Capacity", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.MaxOarPowerBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.MaxOarPowerBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=VLugPMkM}Oar Speed", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.MaxOarForceBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.MaxOarForceBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=gOM8Eibs}Oar Power", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.SailForceBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.SailForceBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=ruAdMru6}Sail Power", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.CrewMeleeDamageBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.CrewMeleeDamageBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=vGqCgA6v}Crew Melee Damage", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.SailRotationSpeedBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.SailRotationSpeedBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=idjVMLKe}Sail Rotation Speed", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.RudderSurfaceAreaBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.RudderSurfaceAreaBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=b6dbh1uN}Rudder Effectiveness", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (shipUpgradePiece.MaxRudderForceBonusMultiplier != 0f)
			{
				textObject2.SetTextVariable("NUMBER", (shipUpgradePiece.MaxRudderForceBonusMultiplier * 100f).ToString("#"));
				propertyBasedTooltipVM.AddProperty(new TextObject("{=djdlcniG}Rudder Power", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002AEC File Offset: 0x00000CEC
		public static void RefreshFigureheadTooltip(PropertyBasedTooltipVM propertyBasedTooltipVM, object[] args)
		{
			Figurehead figurehead;
			if (args == null || args.Length == 0 || (figurehead = (args[0] as Figurehead)) == null)
			{
				Debug.FailedAssert("Invalid arguments for figurehead tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshFigureheadTooltip", 295);
				return;
			}
			propertyBasedTooltipVM.Mode = 1;
			propertyBasedTooltipVM.AddProperty(figurehead.Name.ToString(), "", 0, TooltipProperty.TooltipPropertyFlags.Title);
			if (figurehead.Culture != null)
			{
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_culture", null).ToString(), figurehead.Culture.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			StringHelpers.SetEffectIncrementTypeTextVariable("EFFECT_AMOUNT", figurehead.Description, figurehead.EffectAmount, figurehead.EffectIncrementType);
			propertyBasedTooltipVM.AddProperty(new TextObject("{=opVqBNLh}Effect", null).ToString(), figurehead.Description.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002BB8 File Offset: 0x00000DB8
		public static void RefreshAnchorPointTooltip(PropertyBasedTooltipVM propertyBasedTooltipVM, object[] args)
		{
			AnchorPoint anchorPoint;
			if (args == null || args.Length == 0 || (anchorPoint = (args[0] as AnchorPoint)) == null)
			{
				Debug.FailedAssert("Invalid anchor arguments for tooltip", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshAnchorPointTooltip", 319);
				return;
			}
			if (!anchorPoint.IsValid)
			{
				Debug.FailedAssert("Anchor tooltip should not be visible when its not at a valid position", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalTooltipRefresherCollection.cs", "RefreshAnchorPointTooltip", 325);
				return;
			}
			propertyBasedTooltipVM.Mode = 1;
			propertyBasedTooltipVM.AddProperty(anchorPoint.Name.ToString(), "", 0, TooltipProperty.TooltipPropertyFlags.Title);
			if (!anchorPoint.IsMovingToPoint)
			{
				MBReadOnlyList<Settlement> all = Settlement.All;
				Settlement settlement = null;
				for (int i = 0; i < all.Count; i++)
				{
					if (all[i].HasPort && anchorPoint.IsAtSettlement(all[i]))
					{
						settlement = all[i];
						break;
					}
				}
				if (settlement != null)
				{
					TextObject textObject = new TextObject("{=a6vEx1tM}Anchored at {SETTLEMENT}", null).SetTextVariable("SETTLEMENT", settlement.Name.ToString());
					propertyBasedTooltipVM.AddProperty("", textObject.ToString(), 0, TooltipProperty.TooltipPropertyFlags.MultiLine);
				}
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public static void RefreshSettlementTooltip(PropertyBasedTooltipVM propertyBasedTooltipVM, object[] args)
		{
			Settlement settlement = args[0] as Settlement;
			PartyBase settlementAsParty = settlement.Party;
			if (settlementAsParty == null)
			{
				return;
			}
			if (FactionManager.IsAtWarAgainstFaction(settlementAsParty.MapFaction, PartyBase.MainParty.MapFaction))
			{
				propertyBasedTooltipVM.Mode = 3;
			}
			else if (settlementAsParty.MapFaction == PartyBase.MainParty.MapFaction || DiplomacyHelper.IsSameFactionAndNotEliminated(settlementAsParty.MapFaction, PartyBase.MainParty.MapFaction))
			{
				propertyBasedTooltipVM.Mode = 2;
			}
			else
			{
				propertyBasedTooltipVM.Mode = 1;
			}
			if (Game.Current.IsDevelopmentMode)
			{
				string text = settlement.Name.ToString();
				int upgradeLevel = 1;
				string text2 = "";
				if (settlement.IsHideout)
				{
					text2 = settlement.LocationComplex.GetScene("hideout_center", upgradeLevel);
					propertyBasedTooltipVM.AddProperty("", string.Concat(new string[]
					{
						text,
						"( id: ",
						settlementAsParty.Id,
						")\n(Scene: ",
						text2,
						")"
					}), 1, TooltipProperty.TooltipPropertyFlags.None);
				}
				else
				{
					if (settlement.IsFortification)
					{
						upgradeLevel = settlement.Town.GetWallLevel();
						text2 = settlement.LocationComplex.GetScene("center", upgradeLevel);
					}
					else if (settlement.IsVillage)
					{
						text2 = settlement.LocationComplex.GetScene("village_center", upgradeLevel);
					}
					propertyBasedTooltipVM.AddProperty("", text + " (" + text2 + ")", 0, TooltipProperty.TooltipPropertyFlags.Title);
				}
				if (settlement.IsFortification)
				{
					propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.RundownSeperator);
					string text3 = "[DEBUG WALL DATA]\n";
					text3 = string.Concat(new object[]
					{
						text3,
						"Current wall level: ",
						settlement.Town.GetWallLevel(),
						"\n"
					});
					text3 = string.Concat(new object[]
					{
						text3,
						"Current wall hp: ",
						settlement.SettlementTotalWallHitPoints,
						"\n"
					});
					text3 = string.Concat(new object[]
					{
						text3,
						"Max wall hp: ",
						settlement.MaxWallHitPoints,
						"\n"
					});
					propertyBasedTooltipVM.AddProperty("", text3, 0, TooltipProperty.TooltipPropertyFlags.Title);
				}
			}
			else
			{
				propertyBasedTooltipVM.AddProperty("", settlement.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.Title);
			}
			TextObject textObject;
			bool flag = !CampaignUIHelper.IsSettlementInformationHidden(settlement, out textObject);
			propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
			propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_owner", null).ToString(), " ", 0, TooltipProperty.TooltipPropertyFlags.None);
			propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.RundownSeperator);
			TextObject textObject2 = new TextObject("{=!}{PARTY_OWNERS_FACTION}", null);
			TextObject variable = (settlement.OwnerClan == null) ? new TextObject("{=3PzgpFGq}Neutral", null) : settlement.OwnerClan.Name;
			textObject2.SetTextVariable("PARTY_OWNERS_FACTION", variable);
			propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_clan", null).ToString(), textObject2.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			if (settlementAsParty.MapFaction != null)
			{
				TextObject textObject3 = new TextObject("{=!}{MAP_FACTION}", null);
				TextObject textObject4 = textObject3;
				string tag = "MAP_FACTION";
				IFaction mapFaction = settlementAsParty.MapFaction;
				textObject4.SetTextVariable(tag, ((mapFaction != null) ? mapFaction.Name : null) ?? new TextObject("{=!}ERROR", null));
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_faction", null).ToString(), textObject3.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (settlement.Culture != null && !TextObject.IsNullOrEmpty(settlement.Culture.Name))
			{
				TextObject textObject5 = new TextObject("{=!}{CULTURE}", null);
				textObject5.SetTextVariable("CULTURE", settlement.Culture.Name);
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_culture", null).ToString(), textObject5.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (flag)
			{
				if (settlementAsParty.IsSettlement && (settlementAsParty.Settlement.IsVillage || settlementAsParty.Settlement.IsTown || settlementAsParty.Settlement.IsCastle))
				{
					propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
					propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_information", null).ToString(), " ", 0, TooltipProperty.TooltipPropertyFlags.None);
					propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.RundownSeperator);
				}
				if (settlement.IsFortification)
				{
					int wallLevel = settlementAsParty.Settlement.Town.GetWallLevel();
					propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_map_tooltip_wall_level", null).ToString(), wallLevel.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				Town town = settlement.Town;
				Building building = (town != null) ? town.GetShipyard() : null;
				if (building != null)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=NfhYN9yt}Shipyard Level", null).ToString(), building.CurrentLevel.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				if (settlement.IsFortification)
				{
					Func<string> value = delegate()
					{
						int num4 = (int)settlementAsParty.Settlement.Town.FoodChange;
						int variable2 = (int)settlementAsParty.Settlement.Town.FoodStocks;
						TextObject textObject8 = new TextObject("{=Jyfkahka}{VALUE} ({?POSITIVE}+{?}{\\?}{DELTA_VALUE})", null);
						textObject8.SetTextVariable("VALUE", variable2);
						textObject8.SetTextVariable("POSITIVE", (num4 > 0) ? 1 : 0);
						textObject8.SetTextVariable("DELTA_VALUE", num4);
						return textObject8.ToString();
					};
					propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_map_tooltip_food_stocks", null).ToString(), value, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				if (settlement.IsVillage || settlement.IsFortification)
				{
					Func<string> value2 = delegate()
					{
						float num4 = settlementAsParty.Settlement.IsFortification ? settlementAsParty.Settlement.Town.ProsperityChange : settlementAsParty.Settlement.Village.HearthChange;
						int variable2 = (int)(settlementAsParty.Settlement.IsFortification ? settlementAsParty.Settlement.Town.Prosperity : settlementAsParty.Settlement.Village.Hearth);
						TextObject textObject8 = new TextObject("{=Jyfkahka}{VALUE} ({?POSITIVE}+{?}{\\?}{DELTA_VALUE})", null);
						textObject8.SetTextVariable("VALUE", variable2);
						textObject8.SetTextVariable("POSITIVE", (num4 > 0f) ? 1 : 0);
						textObject8.SetTextVariable("DELTA_VALUE", num4, 2);
						return textObject8.ToString();
					};
					propertyBasedTooltipVM.AddProperty(settlementAsParty.Settlement.IsFortification ? GameTexts.FindText("str_map_tooltip_prosperity", null).ToString() : GameTexts.FindText("str_map_tooltip_hearths", null).ToString(), value2, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				if (settlement.IsFortification)
				{
					Func<string> value3 = delegate()
					{
						TextObject textObject8 = new TextObject("{=Jyfkahka}{VALUE} ({?POSITIVE}+{?}{\\?}{DELTA_VALUE})", null);
						textObject8.SetTextVariable("VALUE", settlement.Town.Loyalty, 2);
						textObject8.SetTextVariable("POSITIVE", (settlement.Town.LoyaltyChange > 0f) ? 1 : 0);
						textObject8.SetTextVariable("DELTA_VALUE", settlement.Town.LoyaltyChange, 2);
						return textObject8.ToString();
					};
					propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_loyalty", null).ToString(), value3, 0, TooltipProperty.TooltipPropertyFlags.None);
					Func<string> value4 = delegate()
					{
						TextObject textObject8 = new TextObject("{=Jyfkahka}{VALUE} ({?POSITIVE}+{?}{\\?}{DELTA_VALUE})", null);
						textObject8.SetTextVariable("VALUE", settlement.Town.Security, 2);
						textObject8.SetTextVariable("POSITIVE", (settlement.Town.SecurityChange > 0f) ? 1 : 0);
						textObject8.SetTextVariable("DELTA_VALUE", settlement.Town.SecurityChange, 2);
						return textObject8.ToString();
					};
					propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_security", null).ToString(), value4, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
			}
			if (settlement.IsVillage)
			{
				string definition = GameTexts.FindText("str_bound_settlement", null).ToString();
				string value5 = settlementAsParty.Settlement.Village.Bound.Name.ToString();
				propertyBasedTooltipVM.AddProperty(definition, value5, 0, TooltipProperty.TooltipPropertyFlags.None);
				if (settlementAsParty.Settlement.Village.TradeBound != null)
				{
					string definition2 = GameTexts.FindText("str_trade_bound_settlement", null).ToString();
					string value6 = settlementAsParty.Settlement.Village.TradeBound.Name.ToString();
					propertyBasedTooltipVM.AddProperty(definition2, value6, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				ItemObject primaryProduction = settlementAsParty.Settlement.Village.VillageType.PrimaryProduction;
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_primary_production", null).ToString(), primaryProduction.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (settlement.BoundVillages.Count > 0)
			{
				string definition3 = GameTexts.FindText("str_bound_village", null).ToString();
				IEnumerable<TextObject> texts = from x in settlementAsParty.Settlement.BoundVillages
				select x.Name;
				propertyBasedTooltipVM.AddProperty(definition3, CampaignUIHelper.GetCommaNewlineSeparatedText(TextObject.GetEmpty(), texts).ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				if (propertyBasedTooltipVM.IsExtended && settlement.IsTown && settlement.Town.TradeBoundVillages.Count > 0)
				{
					string definition4 = GameTexts.FindText("str_trade_bound_village", null).ToString();
					IEnumerable<TextObject> texts2 = from x in settlement.Town.TradeBoundVillages
					select x.Name;
					propertyBasedTooltipVM.AddProperty(definition4, CampaignUIHelper.GetCommaNewlineSeparatedText(TextObject.GetEmpty(), texts2).ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
			}
			if (Game.Current.IsDevelopmentMode && settlement.IsTown)
			{
				propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.AddProperty("[DEV] " + GameTexts.FindText("str_shops", null).ToString(), " ", 0, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.RundownSeperator);
				int num = 1;
				foreach (Workshop workshop in settlementAsParty.Settlement.Town.Workshops)
				{
					if (workshop.WorkshopType != null)
					{
						propertyBasedTooltipVM.AddProperty("[DEV] Shop " + num.ToString(), workshop.WorkshopType.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
						num++;
					}
				}
			}
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
			TroopRoster.CreateDummyTroopRoster();
			Func<TroopRoster> func = delegate()
			{
				TroopRoster troopRoster3 = TroopRoster.CreateDummyTroopRoster();
				foreach (MobileParty mobileParty4 in settlement.Parties)
				{
					if (!FactionManager.IsAtWarAgainstFaction(mobileParty4.MapFaction, settlementAsParty.MapFaction) && (mobileParty4.Aggressiveness >= 0.01f || mobileParty4.IsGarrison || mobileParty4.IsMilitia) && !mobileParty4.IsMainParty)
					{
						for (int k = 0; k < mobileParty4.MemberRoster.Count; k++)
						{
							TroopRosterElement elementCopyAtIndex = mobileParty4.MemberRoster.GetElementCopyAtIndex(k);
							troopRoster3.AddToCounts(elementCopyAtIndex.Character, elementCopyAtIndex.Number, false, elementCopyAtIndex.WoundedNumber, 0, true, -1);
						}
					}
				}
				return troopRoster3;
			};
			Func<TroopRoster> func2 = delegate()
			{
				TroopRoster troopRoster3 = TroopRoster.CreateDummyTroopRoster();
				foreach (MobileParty mobileParty4 in settlement.Parties)
				{
					if (!mobileParty4.IsMainParty && !FactionManager.IsAtWarAgainstFaction(mobileParty4.MapFaction, settlementAsParty.MapFaction))
					{
						for (int k = 0; k < mobileParty4.PrisonRoster.Count; k++)
						{
							TroopRosterElement elementCopyAtIndex = mobileParty4.PrisonRoster.GetElementCopyAtIndex(k);
							troopRoster3.AddToCounts(elementCopyAtIndex.Character, elementCopyAtIndex.Number, false, elementCopyAtIndex.WoundedNumber, 0, true, -1);
						}
					}
				}
				for (int l = 0; l < settlementAsParty.PrisonRoster.Count; l++)
				{
					TroopRosterElement elementCopyAtIndex2 = settlementAsParty.PrisonRoster.GetElementCopyAtIndex(l);
					troopRoster3.AddToCounts(elementCopyAtIndex2.Character, elementCopyAtIndex2.Number, false, elementCopyAtIndex2.WoundedNumber, 0, true, -1);
				}
				return troopRoster3;
			};
			troopRoster2 = func2();
			if (!settlement.IsHideout && propertyBasedTooltipVM.IsExtended)
			{
				troopRoster = func();
				if (troopRoster.Count > 0)
				{
					NavalTooltipRefresherCollection.AddPartyTroopProperties(propertyBasedTooltipVM, troopRoster, GameTexts.FindText("str_map_tooltip_troops", null), flag, func);
				}
			}
			else if (!settlement.IsHideout)
			{
				propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
				if (flag)
				{
					List<MobileParty> list = new List<MobileParty>();
					Town town2 = settlement.Town;
					bool flag2 = town2 == null || !town2.InRebelliousState;
					for (int j = 0; j < settlement.Parties.Count; j++)
					{
						MobileParty mobileParty = settlement.Parties[j];
						bool flag3 = flag2 && mobileParty.IsMilitia;
						if (DiplomacyHelper.IsSameFactionAndNotEliminated(settlementAsParty.MapFaction, mobileParty.MapFaction) && (mobileParty.IsLordParty || flag3 || mobileParty.IsGarrison))
						{
							list.Add(mobileParty);
						}
					}
					list.Sort(CampaignUIHelper.MobilePartyPrecedenceComparerInstance);
					List<MobileParty> list2 = (from p in settlement.Parties
					where !p.IsLordParty && !p.IsMilitia && !p.IsGarrison
					select p).ToList<MobileParty>();
					list2.Sort(CampaignUIHelper.MobilePartyPrecedenceComparerInstance);
					if (list.Count > 0)
					{
						int num2 = list.Sum((MobileParty p) => p.Party.NumberOfHealthyMembers);
						int num3 = list.Sum((MobileParty p) => p.Party.NumberOfWoundedTotalMembers);
						string value7 = num2 + ((num3 > 0) ? ("+" + num3 + GameTexts.FindText("str_party_nameplate_wounded_abbr", null).ToString()) : "");
						propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_map_tooltip_defenders", null).ToString(), value7, 0, TooltipProperty.TooltipPropertyFlags.None);
						propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.RundownSeperator);
						foreach (MobileParty mobileParty2 in list)
						{
							propertyBasedTooltipVM.AddProperty(mobileParty2.Name.ToString(), CampaignUIHelper.GetPartyNameplateText(mobileParty2, false), 0, TooltipProperty.TooltipPropertyFlags.None);
						}
						propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
					}
					if (list2.Count <= 0)
					{
						goto IL_C73;
					}
					propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.DefaultSeperator);
					using (List<MobileParty>.Enumerator enumerator = list2.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							MobileParty mobileParty3 = enumerator.Current;
							propertyBasedTooltipVM.AddProperty(mobileParty3.Name.ToString(), CampaignUIHelper.GetPartyNameplateText(mobileParty3, false), 0, TooltipProperty.TooltipPropertyFlags.None);
						}
						goto IL_C73;
					}
				}
				string value8 = GameTexts.FindText("str_missing_info_indicator", null).ToString();
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_map_tooltip_parties", null).ToString(), value8, 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			IL_C73:
			if (!settlement.IsHideout && troopRoster2.Count > 0 && flag)
			{
				NavalTooltipRefresherCollection.AddPartyTroopProperties(propertyBasedTooltipVM, troopRoster2, GameTexts.FindText("str_map_tooltip_prisoners", null), flag, func2);
			}
			if (settlement.IsFortification && settlement.Town.InRebelliousState)
			{
				propertyBasedTooltipVM.AddProperty(string.Empty, GameTexts.FindText("str_settlement_rebellious_state", null).ToString(), -1, TooltipProperty.TooltipPropertyFlags.None);
			}
			propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
			if (!settlement.IsHideout && !propertyBasedTooltipVM.IsExtended && flag)
			{
				TextObject textObject6 = GameTexts.FindText("str_map_tooltip_info", null);
				textObject6.SetTextVariable("EXTEND_KEY", propertyBasedTooltipVM.GetKeyText(NavalTooltipRefresherCollection.ExtendKeyId));
				propertyBasedTooltipVM.AddProperty(string.Empty, textObject6.ToString(), -1, TooltipProperty.TooltipPropertyFlags.None);
			}
			if (Campaign.Current.Models.EncounterModel.CanMainHeroDoParleyWithParty(settlementAsParty, out textObject))
			{
				TextObject textObject7 = new TextObject("{=uEeLvYXT}Press '{MODIFIER_KEY}' + '{CLICK_KEY}' to parley.", null);
				textObject7.SetTextVariable("MODIFIER_KEY", propertyBasedTooltipVM.GetKeyText(NavalTooltipRefresherCollection.FollowModifierKeyId));
				textObject7.SetTextVariable("CLICK_KEY", propertyBasedTooltipVM.GetKeyText(NavalTooltipRefresherCollection.MapClickKeyId));
				propertyBasedTooltipVM.AddProperty(string.Empty, textObject7.ToString(), -1, TooltipProperty.TooltipPropertyFlags.None);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00003A9C File Offset: 0x00001C9C
		private static void AddPartyTroopProperties(PropertyBasedTooltipVM propertyBasedTooltipVM, TroopRoster troopRoster, TextObject title, bool isInspected, Func<TroopRoster> funcToDoBeforeLambda = null)
		{
			propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
			propertyBasedTooltipVM.AddProperty(title.ToString(), delegate()
			{
				TroopRoster troopRoster2 = (funcToDoBeforeLambda != null) ? funcToDoBeforeLambda() : troopRoster;
				int num = 0;
				int num2 = 0;
				for (int l = 0; l < troopRoster2.Count; l++)
				{
					TroopRosterElement elementCopyAtIndex3 = troopRoster2.GetElementCopyAtIndex(l);
					num += elementCopyAtIndex3.Number - elementCopyAtIndex3.WoundedNumber;
					num2 += elementCopyAtIndex3.WoundedNumber;
				}
				TextObject textObject3 = new TextObject("{=iXXTONWb} ({PARTY_SIZE})", null);
				textObject3.SetTextVariable("PARTY_SIZE", PartyBaseHelper.GetPartySizeText(num, num2, isInspected));
				return textObject3.ToString();
			}, 0, TooltipProperty.TooltipPropertyFlags.None);
			if (isInspected)
			{
				propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.RundownSeperator);
			}
			if (isInspected)
			{
				Dictionary<FormationClass, Tuple<int, int>> dictionary = new Dictionary<FormationClass, Tuple<int, int>>();
				for (int i = 0; i < troopRoster.Count; i++)
				{
					TroopRosterElement elementCopyAtIndex = troopRoster.GetElementCopyAtIndex(i);
					if (dictionary.ContainsKey(elementCopyAtIndex.Character.DefaultFormationClass))
					{
						Tuple<int, int> tuple = dictionary[elementCopyAtIndex.Character.DefaultFormationClass];
						dictionary[elementCopyAtIndex.Character.DefaultFormationClass] = new Tuple<int, int>(tuple.Item1 + elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber, tuple.Item2 + elementCopyAtIndex.WoundedNumber);
					}
					else
					{
						dictionary.Add(elementCopyAtIndex.Character.DefaultFormationClass, new Tuple<int, int>(elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber, elementCopyAtIndex.WoundedNumber));
					}
				}
				foreach (KeyValuePair<FormationClass, Tuple<int, int>> keyValuePair in from x in dictionary
				orderby x.Key
				select x)
				{
					TextObject textObject = new TextObject("{=Dqydb21E} {PARTY_SIZE}", null);
					textObject.SetTextVariable("PARTY_SIZE", PartyBaseHelper.GetPartySizeText(keyValuePair.Value.Item1, keyValuePair.Value.Item2, true));
					TextObject textObject2 = GameTexts.FindText("str_troop_type_name", keyValuePair.Key.GetName());
					propertyBasedTooltipVM.AddProperty(textObject2.ToString(), textObject.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
			}
			if (propertyBasedTooltipVM.IsExtended & isInspected)
			{
				propertyBasedTooltipVM.AddProperty(string.Empty, string.Empty, -1, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.AddProperty(GameTexts.FindText("str_troop_types", null).ToString(), " ", 0, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.AddProperty("", "", 0, TooltipProperty.TooltipPropertyFlags.DefaultSeperator);
				for (int j = 0; j < troopRoster.Count; j++)
				{
					TroopRosterElement elementCopyAtIndex2 = troopRoster.GetElementCopyAtIndex(j);
					if (elementCopyAtIndex2.Character.IsHero)
					{
						CharacterObject hero = elementCopyAtIndex2.Character;
						propertyBasedTooltipVM.AddProperty(elementCopyAtIndex2.Character.Name.ToString(), delegate()
						{
							TroopRoster troopRoster2 = (funcToDoBeforeLambda != null) ? funcToDoBeforeLambda() : troopRoster;
							int num = troopRoster2.FindIndexOfTroop(hero);
							if (num == -1)
							{
								return string.Empty;
							}
							TroopRosterElement elementCopyAtIndex3 = troopRoster2.GetElementCopyAtIndex(num);
							TextObject textObject3 = GameTexts.FindText("str_NUMBER_percent", null);
							textObject3.SetTextVariable("NUMBER", elementCopyAtIndex3.Character.HeroObject.HitPoints * 100 / elementCopyAtIndex3.Character.MaxHitPoints());
							return textObject3.ToString();
						}, 0, TooltipProperty.TooltipPropertyFlags.None);
					}
				}
				for (int k = 0; k < troopRoster.Count; k++)
				{
					int index = k;
					CharacterObject character = troopRoster.GetElementCopyAtIndex(index).Character;
					if (!character.IsHero)
					{
						propertyBasedTooltipVM.AddProperty(character.Name.ToString(), delegate()
						{
							TroopRoster troopRoster2 = (funcToDoBeforeLambda != null) ? funcToDoBeforeLambda() : troopRoster;
							CharacterObject character;
							int num = troopRoster2.FindIndexOfTroop(character);
							if (num != -1)
							{
								if (num > troopRoster2.Count)
								{
									return string.Empty;
								}
								TroopRosterElement elementCopyAtIndex3 = troopRoster2.GetElementCopyAtIndex(num);
								if (elementCopyAtIndex3.Character == null)
								{
									return string.Empty;
								}
								character = elementCopyAtIndex3.Character;
								if (character != null && !character.IsHero)
								{
									TextObject textObject3 = new TextObject("{=!}{PARTY_SIZE}", null);
									textObject3.SetTextVariable("PARTY_SIZE", PartyBaseHelper.GetPartySizeText(elementCopyAtIndex3.Number - elementCopyAtIndex3.WoundedNumber, elementCopyAtIndex3.WoundedNumber, true));
									return textObject3.ToString();
								}
							}
							return string.Empty;
						}, 0, TooltipProperty.TooltipPropertyFlags.None);
					}
				}
			}
		}

		// Token: 0x04000001 RID: 1
		private static string ExtendKeyId = "ExtendModifier";

		// Token: 0x04000002 RID: 2
		private static string FollowModifierKeyId = "FollowModifier";

		// Token: 0x04000003 RID: 3
		private static string MapClickKeyId = "MapClick";
	}
}
