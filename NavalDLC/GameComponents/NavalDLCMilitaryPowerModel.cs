using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000123 RID: 291
	public class NavalDLCMilitaryPowerModel : MilitaryPowerModel
	{
		// Token: 0x060014B6 RID: 5302 RVA: 0x00093CC8 File Offset: 0x00091EC8
		public override float GetPowerOfParty(PartyBase party, BattleSideEnum side, MapEvent.PowerCalculationContext context)
		{
			float num = base.BaseModel.GetPowerOfParty(party, side, context);
			if (context == MapEvent.PowerCalculationContext.SeaBattle || context == MapEvent.PowerCalculationContext.OpenSeaBattle || context == MapEvent.PowerCalculationContext.RiverBattle)
			{
				if (party.Ships.Count == 0)
				{
					return 0f;
				}
				float num2 = party.Ships.AverageQ((Ship x) => x.GetCombatFactor());
				num *= num2;
				num *= this.GetTroopAccommodationRatio(party);
			}
			else if (context == MapEvent.PowerCalculationContext.Estimated && party.IsMobile && party.MobileParty.IsCurrentlyAtSea)
			{
				num *= this.GetTroopAccommodationRatio(party);
			}
			return num;
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x00093D68 File Offset: 0x00091F68
		public override float GetContextModifier(CharacterObject troop, BattleSideEnum battleSideEnum, MapEvent.PowerCalculationContext context)
		{
			if (context == MapEvent.PowerCalculationContext.SeaBattle || context == MapEvent.PowerCalculationContext.OpenSeaBattle || context == MapEvent.PowerCalculationContext.RiverBattle)
			{
				return 0f;
			}
			if (context == MapEvent.PowerCalculationContext.NavalRaid)
			{
				if (battleSideEnum == BattleSideEnum.Defender)
				{
					if (troop.IsRanged)
					{
						return 0.1f;
					}
				}
				else if (battleSideEnum == BattleSideEnum.Attacker && troop.IsRanged && troop.HasMount())
				{
					return -0.5f;
				}
			}
			return base.BaseModel.GetContextModifier(troop, battleSideEnum, context);
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x00093DC8 File Offset: 0x00091FC8
		public override float GetContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (context == MapEvent.PowerCalculationContext.SeaBattle || context == MapEvent.PowerCalculationContext.OpenSeaBattle || context == MapEvent.PowerCalculationContext.RiverBattle)
			{
				switch (ship.ShipHull.Type)
				{
				case ShipHull.ShipType.Light:
					return this.GetLightShipContextModifier(ship, battleSide, context);
				case ShipHull.ShipType.Medium:
					return this.GetMediumShipContextModifier(ship, battleSide, context);
				case ShipHull.ShipType.Heavy:
					return this.GetHeavyShipContextModifier(ship, battleSide, context);
				default:
					Debug.FailedAssert("unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCMilitaryPowerModel.cs", "GetContextModifier", 136);
					break;
				}
			}
			return base.BaseModel.GetContextModifier(ship, battleSide, context);
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x00093E49 File Offset: 0x00092049
		public override MapEvent.PowerCalculationContext GetContextForPosition(CampaignVec2 position)
		{
			return base.BaseModel.GetContextForPosition(position);
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x00093E57 File Offset: 0x00092057
		public override float GetDefaultTroopPower(CharacterObject troop)
		{
			return base.BaseModel.GetDefaultTroopPower(troop);
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x00093E65 File Offset: 0x00092065
		public override float GetPowerModifierOfHero(Hero leaderHero)
		{
			return base.BaseModel.GetPowerModifierOfHero(leaderHero);
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x00093E74 File Offset: 0x00092074
		public override float GetTroopPower(CharacterObject troop, BattleSideEnum side, MapEvent.PowerCalculationContext context, float leaderModifier)
		{
			float num = base.BaseModel.GetTroopPower(troop, side, context, leaderModifier);
			if ((context == MapEvent.PowerCalculationContext.SeaBattle || context == MapEvent.PowerCalculationContext.NavalRaid) && !troop.IsHero && troop.IsMariner)
			{
				num *= 1.2f;
			}
			return num;
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x00093EB5 File Offset: 0x000920B5
		private float GetLightShipContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (battleSide != BattleSideEnum.Attacker)
			{
				return NavalDLCMilitaryPowerModel._lightShipDefenderModifiers[context];
			}
			return NavalDLCMilitaryPowerModel._lightShipAttackerModifiers[context];
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x00093ED2 File Offset: 0x000920D2
		private float GetMediumShipContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (battleSide != BattleSideEnum.Attacker)
			{
				return NavalDLCMilitaryPowerModel._mediumShipDefenderModifiers[context];
			}
			return NavalDLCMilitaryPowerModel._mediumShipAttackerModifiers[context];
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x00093EEF File Offset: 0x000920EF
		private float GetHeavyShipContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (battleSide != BattleSideEnum.Attacker)
			{
				return NavalDLCMilitaryPowerModel._heavyShipDefenderModifiers[context];
			}
			return NavalDLCMilitaryPowerModel._heavyShipAttackerModifiers[context];
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00093F0C File Offset: 0x0009210C
		private float GetTroopAccommodationRatio(PartyBase party)
		{
			float result = 1f;
			float num = (float)party.Ships.SumQ((Ship x) => x.TotalCrewCapacity);
			if ((float)party.NumberOfAllMembers > num)
			{
				result = num / (float)party.NumberOfAllMembers;
			}
			return result;
		}

		// Token: 0x04000B35 RID: 2869
		private const float MarinerTroopSeaBattlePowerBonus = 1.2f;

		// Token: 0x04000B36 RID: 2870
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _lightShipAttackerModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				MapEvent.PowerCalculationContext.SeaBattle,
				0.2f
			},
			{
				MapEvent.PowerCalculationContext.OpenSeaBattle,
				-0.2f
			},
			{
				MapEvent.PowerCalculationContext.RiverBattle,
				0.2f
			}
		};

		// Token: 0x04000B37 RID: 2871
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _lightShipDefenderModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				MapEvent.PowerCalculationContext.SeaBattle,
				0.2f
			},
			{
				MapEvent.PowerCalculationContext.OpenSeaBattle,
				-0.2f
			},
			{
				MapEvent.PowerCalculationContext.RiverBattle,
				0.2f
			}
		};

		// Token: 0x04000B38 RID: 2872
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _mediumShipAttackerModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				MapEvent.PowerCalculationContext.SeaBattle,
				0f
			},
			{
				MapEvent.PowerCalculationContext.OpenSeaBattle,
				0f
			},
			{
				MapEvent.PowerCalculationContext.RiverBattle,
				0f
			}
		};

		// Token: 0x04000B39 RID: 2873
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _mediumShipDefenderModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				MapEvent.PowerCalculationContext.SeaBattle,
				0f
			},
			{
				MapEvent.PowerCalculationContext.OpenSeaBattle,
				0f
			},
			{
				MapEvent.PowerCalculationContext.RiverBattle,
				0f
			}
		};

		// Token: 0x04000B3A RID: 2874
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _heavyShipAttackerModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				MapEvent.PowerCalculationContext.SeaBattle,
				-0.2f
			},
			{
				MapEvent.PowerCalculationContext.OpenSeaBattle,
				0.2f
			},
			{
				MapEvent.PowerCalculationContext.RiverBattle,
				-0.2f
			}
		};

		// Token: 0x04000B3B RID: 2875
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _heavyShipDefenderModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				MapEvent.PowerCalculationContext.SeaBattle,
				-0.2f
			},
			{
				MapEvent.PowerCalculationContext.OpenSeaBattle,
				0.2f
			},
			{
				MapEvent.PowerCalculationContext.RiverBattle,
				-0.2f
			}
		};
	}
}
