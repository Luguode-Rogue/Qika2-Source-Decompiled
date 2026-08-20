using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Incidents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC
{
	// Token: 0x02000022 RID: 34
	public static class NavalIncidentEffects
	{
		// Token: 0x06000179 RID: 377 RVA: 0x00009D60 File Offset: 0x00007F60
		public static IncidentEffect FleetShipHitPointsChangeFactor(float factor)
		{
			return new IncidentEffect(() => MobileParty.MainParty.Ships.Count > 0, delegate()
			{
				for (int i = MobileParty.MainParty.Ships.Count - 1; i >= 0; i--)
				{
					MobileParty.MainParty.Ships[i].HitPoints += MobileParty.MainParty.Ships[i].MaxHitPoints * factor;
				}
				TextObject textObject = new TextObject("{=*}{?FACTOR > 0}Repaired{?}Damaged{\\?} each ship in your fleet by {ABS(FACTOR)}% of its hull.", null);
				textObject.SetTextVariable("FACTOR", MathF.Round(factor * 100f));
				return new List<TextObject>
				{
					textObject
				};
			}, delegate(IncidentEffect effect)
			{
				TextObject textObject;
				if (effect.ChanceToOccur >= 1f)
				{
					textObject = new TextObject("{=*}{?FACTOR > 0}Repair{?}Damage{\\?} each ship in your fleet by {ABS(FACTOR)}% of its hull", null);
				}
				else
				{
					textObject = new TextObject("{=*}{CHANCE}% chance of {?FACTOR > 0}repairing{?}damaging{\\?} each ship in your fleet by {ABS(FACTOR)}% of its hull", null);
					textObject.SetTextVariable("CHANCE", MathF.Round(effect.ChanceToOccur * 100f));
				}
				textObject.SetTextVariable("FACTOR", MathF.Round(factor * 100f));
				return new List<TextObject>
				{
					textObject
				};
			});
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00009DB8 File Offset: 0x00007FB8
		public static IncidentEffect FlagShipHitPointsChange(float factor)
		{
			return new IncidentEffect(() => MobileParty.MainParty.Party.FlagShip != null && MobileParty.MainParty.Party.FlagShip.HitPoints / MobileParty.MainParty.Party.FlagShip.MaxHitPoints > 0.2f, delegate()
			{
				Ship flagShip = MobileParty.MainParty.Party.FlagShip;
				float num = factor * flagShip.MaxHitPoints;
				flagShip.HitPoints += num;
				TextObject textObject = new TextObject("{=*}{SHIP} {?AMOUNT > 0}repaired{?}damaged{\\?} by {ABS(AMOUNT)}% of its hull.", null);
				textObject.SetTextVariable("SHIP", flagShip.Name);
				textObject.SetTextVariable("AMOUNT", MathF.Round(factor * 100f));
				return new List<TextObject>
				{
					textObject
				};
			}, delegate(IncidentEffect effect)
			{
				Ship flagShip = MobileParty.MainParty.Party.FlagShip;
				TextObject textObject;
				if (effect.ChanceToOccur >= 1f)
				{
					textObject = new TextObject("{=*}{?AMOUNT > 0}Repair{?}Damage{\\?} {SHIP} by {ABS(AMOUNT)}% of its hull", null);
				}
				else
				{
					textObject = new TextObject("{=*}{CHANCE}% chance of {?AMOUNT > 0}repairing{?}damaging{\\?} {SHIP} by {ABS(AMOUNT)}% of its hull", null);
					textObject.SetTextVariable("CHANCE", MathF.Round(effect.ChanceToOccur * 100f));
				}
				textObject.SetTextVariable("SHIP", flagShip.Name);
				textObject.SetTextVariable("AMOUNT", MathF.Round(factor * 100f));
				return new List<TextObject>
				{
					textObject
				};
			});
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00009E10 File Offset: 0x00008010
		public static IncidentEffect DestroyShipSiegeEngine(Func<Ship> shipGetter)
		{
			return new IncidentEffect(delegate()
			{
				Func<Ship> shipGetter2 = shipGetter;
				Ship ship = (shipGetter2 != null) ? shipGetter2() : null;
				return ship != null && ship.GetSiegeEngines().Count > 0;
			}, delegate()
			{
				Ship ship = shipGetter();
				List<TextObject> list = new List<TextObject>();
				foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
				{
					ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
					if (((pieceAtSlot != null) ? pieceAtSlot.SiegeEngine : null) != null)
					{
						ship.EquipUpgradePiece(keyValuePair.Key, null);
						TextObject textObject = new TextObject("{=*}The siege engine on {SHIP} was destroyed.", null);
						textObject.SetTextVariable("SHIP", ship.Name);
						list.Add(textObject);
						break;
					}
				}
				return list;
			}, delegate(IncidentEffect effect)
			{
				Ship ship = shipGetter();
				TextObject textObject;
				if (effect.ChanceToOccur >= 1f)
				{
					textObject = new TextObject("{=*}Destroy the ballista on {SHIP}", null);
				}
				else
				{
					textObject = new TextObject("{=*}{CHANCE}% chance of destroying the ballista on {SHIP}", null);
					textObject.SetTextVariable("CHANCE", MathF.Round(effect.ChanceToOccur * 100f));
				}
				textObject.SetTextVariable("SHIP", ship.Name);
				return new List<TextObject>
				{
					textObject
				};
			});
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00009E54 File Offset: 0x00008054
		public static IncidentEffect DestroyShip(Func<Ship> shipGetter)
		{
			return new IncidentEffect(delegate()
			{
				Func<Ship> shipGetter2 = shipGetter;
				return ((shipGetter2 != null) ? shipGetter2() : null) != null;
			}, delegate()
			{
				Ship ship = shipGetter();
				TextObject name = ship.Name;
				DestroyShipAction.Apply(ship);
				TextObject textObject = new TextObject("{=*}{SHIP} was lost.", null);
				textObject.SetTextVariable("SHIP", name);
				return new List<TextObject>
				{
					textObject
				};
			}, delegate(IncidentEffect effect)
			{
				Ship ship = shipGetter();
				TextObject textObject;
				if (effect.ChanceToOccur >= 1f)
				{
					textObject = new TextObject("{=*}{SHIP} is lost", null);
				}
				else
				{
					textObject = new TextObject("{=*}{CHANCE}% chance of losing {SHIP}", null);
					textObject.SetTextVariable("CHANCE", MathF.Round(effect.ChanceToOccur * 100f));
				}
				textObject.SetTextVariable("SHIP", ship.Name);
				return new List<TextObject>
				{
					textObject
				};
			});
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00009E98 File Offset: 0x00008098
		public static IncidentEffect UnlockFigurehead(Figurehead figurehead)
		{
			return new IncidentEffect(() => figurehead != null && !Campaign.Current.UnlockedFigureheadsByMainHero.Contains(figurehead), delegate()
			{
				Campaign.Current.UnlockFigurehead(figurehead);
				TextObject textObject = new TextObject("{=*}Unlocked the {FIGUREHEAD} figurehead.", null);
				textObject.SetTextVariable("FIGUREHEAD", figurehead.Name);
				return new List<TextObject>
				{
					textObject
				};
			}, delegate(IncidentEffect effect)
			{
				TextObject textObject;
				if (effect.ChanceToOccur >= 1f)
				{
					textObject = new TextObject("{=*}Unlock the {FIGUREHEAD} figurehead", null);
				}
				else
				{
					textObject = new TextObject("{=*}{CHANCE}% chance of unlocking the {FIGUREHEAD} figurehead", null);
					textObject.SetTextVariable("CHANCE", MathF.Round(effect.ChanceToOccur * 100f));
				}
				textObject.SetTextVariable("FIGUREHEAD", figurehead.Name);
				return new List<TextObject>
				{
					textObject
				};
			});
		}
	}
}
