using System;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000392 RID: 914
	public static class TroopFilteringUtilities
	{
		// Token: 0x060034E4 RID: 13540 RVA: 0x000DA630 File Offset: 0x000D8830
		public static TroopTraitsMask GetFilter(bool isMounted, bool isRanged, bool isMelee, bool hasHeavyArmor, bool hasThrown, bool hasSpear, bool hasShield)
		{
			TroopTraitsMask troopTraitsMask = TroopTraitsMask.None;
			if (hasHeavyArmor)
			{
				troopTraitsMask |= TroopTraitsMask.Armor;
			}
			if (hasThrown)
			{
				troopTraitsMask |= TroopTraitsMask.Thrown;
			}
			if (hasSpear)
			{
				troopTraitsMask |= TroopTraitsMask.Spear;
			}
			if (hasShield)
			{
				troopTraitsMask |= TroopTraitsMask.Shield;
			}
			if (isMelee)
			{
				troopTraitsMask |= TroopTraitsMask.Melee;
			}
			if (isRanged)
			{
				troopTraitsMask |= TroopTraitsMask.Ranged;
			}
			if (isMounted)
			{
				troopTraitsMask |= TroopTraitsMask.Mount;
			}
			return troopTraitsMask;
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x000DA678 File Offset: 0x000D8878
		public static TroopTraitsMask GetFilter(params FormationClass[] formationClasses)
		{
			TroopTraitsMask result = TroopTraitsMask.None;
			if (formationClasses.Length == 1)
			{
				switch (formationClasses[0])
				{
				case FormationClass.Infantry:
					result = TroopTraitsMask.Melee;
					break;
				case FormationClass.Ranged:
					result = TroopTraitsMask.Ranged;
					break;
				case FormationClass.Cavalry:
					result = (TroopTraitsMask.Melee | TroopTraitsMask.Mount);
					break;
				case FormationClass.HorseArcher:
					result = (TroopTraitsMask.Ranged | TroopTraitsMask.Mount);
					break;
				}
			}
			else if (formationClasses.Length == 2)
			{
				if (formationClasses[0] == FormationClass.Infantry && formationClasses[1] == FormationClass.Ranged)
				{
					result = (TroopTraitsMask.Melee | TroopTraitsMask.Ranged);
				}
				if (formationClasses[0] == FormationClass.Cavalry && formationClasses[1] == FormationClass.HorseArcher)
				{
					result = (TroopTraitsMask.Melee | TroopTraitsMask.Ranged | TroopTraitsMask.Mount);
				}
			}
			return result;
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x000DA6DC File Offset: 0x000D88DC
		public static TroopTraitsMask GetFilter(params FormationFilterType[] filterTypes)
		{
			TroopTraitsMask troopTraitsMask = TroopTraitsMask.None;
			if (filterTypes.Length != 0)
			{
				if (filterTypes.Any((FormationFilterType f) => f == FormationFilterType.Heavy))
				{
					troopTraitsMask |= TroopTraitsMask.Armor;
				}
				if (filterTypes.Any((FormationFilterType f) => f == FormationFilterType.Shield))
				{
					troopTraitsMask |= TroopTraitsMask.Shield;
				}
				if (filterTypes.Any((FormationFilterType f) => f == FormationFilterType.Thrown))
				{
					troopTraitsMask |= TroopTraitsMask.Thrown;
				}
				if (filterTypes.Any((FormationFilterType f) => f == FormationFilterType.Spear))
				{
					troopTraitsMask |= TroopTraitsMask.Spear;
				}
				if (filterTypes.Any((FormationFilterType f) => f == FormationFilterType.HighTier))
				{
					troopTraitsMask |= TroopTraitsMask.HighTier;
				}
				if (filterTypes.Any((FormationFilterType f) => f == FormationFilterType.LowTier))
				{
					troopTraitsMask |= TroopTraitsMask.LowTier;
				}
			}
			return troopTraitsMask;
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x000DA800 File Offset: 0x000D8A00
		public static void GetPriorityFunction(TroopTraitsMask filter, out Func<Agent, int> priorityFunc)
		{
			priorityFunc = delegate(Agent agent)
			{
				if (agent == null || agent.Character == null)
				{
					return TroopFilteringUtilities.GetMaxPriority(filter);
				}
				return TroopFilteringUtilities.GetTroopPriority(agent.GetTraitsMask(), agent.Character.GetBattleTier(), filter);
			};
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x000DA828 File Offset: 0x000D8A28
		public static void GetPriorityFunction(TroopTraitsMask filter, out Func<IAgentOriginBase, int> priorityFunc)
		{
			priorityFunc = delegate(IAgentOriginBase agentOrigin)
			{
				if (agentOrigin == null || agentOrigin.Troop == null)
				{
					return TroopFilteringUtilities.GetMaxPriority(filter);
				}
				return TroopFilteringUtilities.GetTroopPriority(agentOrigin.GetTraitsMask(), agentOrigin.Troop.GetBattleTier(), filter);
			};
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x000DA850 File Offset: 0x000D8A50
		public static int GetTroopPriority(TroopTraitsMask troopMask, int battleTier, TroopTraitsMask filter)
		{
			int num = 1;
			if ((filter & TroopTraitsMask.HighTier) != TroopTraitsMask.None)
			{
				num += battleTier;
			}
			if ((filter & TroopTraitsMask.LowTier) != TroopTraitsMask.None)
			{
				num += 7 - battleTier;
			}
			TroopTraitsMask troopTraitsMask = filter & troopMask;
			if ((troopTraitsMask & TroopTraitsMask.Shield) != TroopTraitsMask.None)
			{
				num += 10;
			}
			if ((troopTraitsMask & TroopTraitsMask.Spear) != TroopTraitsMask.None)
			{
				num += 10;
			}
			if ((troopTraitsMask & TroopTraitsMask.Thrown) != TroopTraitsMask.None)
			{
				num += 10;
			}
			if ((troopTraitsMask & TroopTraitsMask.Armor) != TroopTraitsMask.None)
			{
				num += 10;
			}
			if ((troopTraitsMask & TroopTraitsMask.Melee) != TroopTraitsMask.None || (troopTraitsMask & TroopTraitsMask.Ranged) != TroopTraitsMask.None)
			{
				num += 100;
			}
			if ((troopTraitsMask & TroopTraitsMask.Mount) != TroopTraitsMask.None)
			{
				num += 1000;
			}
			return num;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x000DA8C8 File Offset: 0x000D8AC8
		public static int GetMaxPriority(TroopTraitsMask filter)
		{
			return 1 + (((filter & TroopTraitsMask.HighTier) != TroopTraitsMask.None) ? 7 : 0) + (((filter & TroopTraitsMask.LowTier) != TroopTraitsMask.None) ? 7 : 0) + (((filter & TroopTraitsMask.Shield) != TroopTraitsMask.None) ? 10 : 0) + (((filter & TroopTraitsMask.Spear) != TroopTraitsMask.None) ? 10 : 0) + (((filter & TroopTraitsMask.Thrown) != TroopTraitsMask.None) ? 10 : 0) + (((filter & TroopTraitsMask.Armor) != TroopTraitsMask.None) ? 10 : 0) + (((filter & TroopTraitsMask.Melee) != TroopTraitsMask.None || (filter & TroopTraitsMask.Ranged) != TroopTraitsMask.None) ? 100 : 0) + (((filter & TroopTraitsMask.Mount) != TroopTraitsMask.None) ? 1000 : 0);
		}

		// Token: 0x04001647 RID: 5703
		public const int MinPriority = 1;

		// Token: 0x04001648 RID: 5704
		public const int EquipmentPriority = 10;

		// Token: 0x04001649 RID: 5705
		public const int EngagementTypePriority = 100;

		// Token: 0x0400164A RID: 5706
		public const int MountedPriority = 1000;
	}
}
