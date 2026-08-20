using System;

namespace TaleWorlds.Core
{
	// Token: 0x020000D9 RID: 217
	public static class TroopTraitsMaskExtensions
	{
		// Token: 0x06000B46 RID: 2886 RVA: 0x00024BE2 File Offset: 0x00022DE2
		public static bool HasMelee(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Melee) > TroopTraitsMask.None;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00024BEA File Offset: 0x00022DEA
		public static bool HasRanged(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Ranged) > TroopTraitsMask.None;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00024BF2 File Offset: 0x00022DF2
		public static bool HasMount(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Mount) > TroopTraitsMask.None;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00024BFA File Offset: 0x00022DFA
		public static bool HasArmor(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Armor) > TroopTraitsMask.None;
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00024C02 File Offset: 0x00022E02
		public static bool HasThrown(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Thrown) > TroopTraitsMask.None;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00024C0B File Offset: 0x00022E0B
		public static bool HasSpear(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Spear) > TroopTraitsMask.None;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00024C14 File Offset: 0x00022E14
		public static bool HasShield(this TroopTraitsMask troopTraitsMask)
		{
			return (troopTraitsMask & TroopTraitsMask.Shield) > TroopTraitsMask.None;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00024C1D File Offset: 0x00022E1D
		public static bool HasLowTier(this TroopTraitsMask troopFilterMask)
		{
			return (troopFilterMask & TroopTraitsMask.LowTier) > TroopTraitsMask.None;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00024C29 File Offset: 0x00022E29
		public static bool HasHighTier(this TroopTraitsMask troopFilterMask)
		{
			return (troopFilterMask & TroopTraitsMask.HighTier) > TroopTraitsMask.None;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00024C38 File Offset: 0x00022E38
		public static string GetTroopTraitsText(this TroopTraitsMask troopTraitsMask)
		{
			string result = "";
			if (troopTraitsMask.HasMelee())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Melee, ref result);
			}
			else if (troopTraitsMask.HasRanged())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Ranged, ref result);
			}
			if (troopTraitsMask.HasMount())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Mount, ref result);
			}
			if (troopTraitsMask.HasArmor())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Armor, ref result);
			}
			if (troopTraitsMask.HasThrown())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Thrown, ref result);
			}
			if (troopTraitsMask.HasSpear())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Spear, ref result);
			}
			if (troopTraitsMask.HasShield())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Shield, ref result);
			}
			return result;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00024CC4 File Offset: 0x00022EC4
		public static string GetTraitsFilterText(this TroopTraitsMask troopTraitsFilter)
		{
			string result = "";
			if (troopTraitsFilter.HasArmor())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Armor, ref result);
			}
			if (troopTraitsFilter.HasThrown())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Thrown, ref result);
			}
			if (troopTraitsFilter.HasSpear())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Spear, ref result);
			}
			if (troopTraitsFilter.HasShield())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Shield, ref result);
			}
			if (troopTraitsFilter.HasLowTier())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.LowTier, ref result);
			}
			else if (troopTraitsFilter.HasHighTier())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.HighTier, ref result);
			}
			return result;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00024D48 File Offset: 0x00022F48
		public static string GetClassFilterText(this TroopTraitsMask troopTraitsFilter)
		{
			string result = "";
			if (troopTraitsFilter.HasMelee())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Melee, ref result);
			}
			if (troopTraitsFilter.HasRanged())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Ranged, ref result);
			}
			if (troopTraitsFilter.HasMount())
			{
				TroopTraitsMaskExtensions.AddFlagToText(TroopTraitsMask.Mount, ref result);
			}
			return result;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00024D8C File Offset: 0x00022F8C
		private static void AddFlagToText(TroopTraitsMask flag, ref string text)
		{
			if (text.Length > 0)
			{
				text += "|";
			}
			string str;
			if (flag <= TroopTraitsMask.Thrown)
			{
				switch (flag)
				{
				case TroopTraitsMask.Melee:
					str = "Melee";
					goto IL_B7;
				case TroopTraitsMask.Ranged:
					str = "Ranged";
					goto IL_B7;
				case TroopTraitsMask.Melee | TroopTraitsMask.Ranged:
					break;
				case TroopTraitsMask.Mount:
					str = "Mount";
					goto IL_B7;
				default:
					if (flag == TroopTraitsMask.Armor)
					{
						str = "Armor";
						goto IL_B7;
					}
					if (flag == TroopTraitsMask.Thrown)
					{
						str = "Thrown";
						goto IL_B7;
					}
					break;
				}
			}
			else if (flag <= TroopTraitsMask.Shield)
			{
				if (flag == TroopTraitsMask.Spear)
				{
					str = "Spear";
					goto IL_B7;
				}
				if (flag == TroopTraitsMask.Shield)
				{
					str = "Shield";
					goto IL_B7;
				}
			}
			else
			{
				if (flag == TroopTraitsMask.LowTier)
				{
					str = "Low Tier";
					goto IL_B7;
				}
				if (flag == TroopTraitsMask.HighTier)
				{
					str = "High Tier";
					goto IL_B7;
				}
			}
			str = "";
			IL_B7:
			text += str;
		}
	}
}
