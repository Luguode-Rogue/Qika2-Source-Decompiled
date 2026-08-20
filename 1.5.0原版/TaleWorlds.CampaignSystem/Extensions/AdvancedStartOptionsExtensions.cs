using System;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000172 RID: 370
	public static class AdvancedStartOptionsExtensions
	{
		// Token: 0x06001BBF RID: 7103 RVA: 0x0008FFB0 File Offset: 0x0008E1B0
		public static TextObject GetSelectedScenarioName(this AdvancedStartOptionsData options)
		{
			if (options.GetOption("Scenario") != null)
			{
				return options.GetDisplayName("Scenario");
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x0008FFD0 File Offset: 0x0008E1D0
		public static string GetStartType(this AdvancedStartOptionsData options)
		{
			if (options.HasValue("StartType"))
			{
				return options.GetValue<string>("StartType");
			}
			return string.Empty;
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0008FFF0 File Offset: 0x0008E1F0
		public static string GetKingdomId(this AdvancedStartOptionsData options)
		{
			if (options.HasValue("KingdomId"))
			{
				return options.GetValue<string>("KingdomId");
			}
			return string.Empty;
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x00090010 File Offset: 0x0008E210
		public static bool IsFastModeEnabled(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("EnableFastMode");
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x0009001D File Offset: 0x0008E21D
		public static string GetScenario(this AdvancedStartOptionsData options)
		{
			if (options.HasValue("Scenario"))
			{
				return options.GetValue<string>("Scenario");
			}
			return string.Empty;
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0009003D File Offset: 0x0008E23D
		public static string GetLastStandKingdom(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("LastStandKingdomId");
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x0009004A File Offset: 0x0008E24A
		public static string GetUnitedEmpireUnifierKingdomId(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("UnitedEmpireUnifierKingdomId");
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x00090057 File Offset: 0x0008E257
		public static string GetTwoFactionWarFaction1Id(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("TwoFactionWarFaction1Id");
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00090064 File Offset: 0x0008E264
		public static string GetTwoFactionWarFaction2Id(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("TwoFactionWarFaction2Id");
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00090071 File Offset: 0x0008E271
		public static string GetInvasionScenarioFactionId(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("InvasionScenarioFactionId");
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x0009007E File Offset: 0x0008E27E
		public static bool IsRisenBanditsEnabled(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("RisenBanditsMultiplier");
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0009008B File Offset: 0x0008E28B
		public static bool IsHighRebellionEnabled(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("HighRebellion");
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00090098 File Offset: 0x0008E298
		public static bool TryGetSeed(this AdvancedStartOptionsData options, out uint seed)
		{
			seed = 0U;
			bool result = false;
			if (options.HasValue("Seed"))
			{
				result = true;
				seed = (options.GetValue<uint>("Seed") ^ 2654435761U);
			}
			return result;
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000900CD File Offset: 0x0008E2CD
		public static string GetAlternativeCalradiaVariant(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("AlternativeCalradiaVariantId");
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x000900DA File Offset: 0x0008E2DA
		public static bool IsRecruitmentRateModifierEnabled(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("RecruitmentRate");
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000900E7 File Offset: 0x0008E2E7
		public static bool IsIncreasedGlobalMovementSpeedEnabled(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("IncreasedGlobalMovementSpeed");
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000900F4 File Offset: 0x0008E2F4
		public static bool IsPersonalShipEnabled(this AdvancedStartOptionsData options)
		{
			return options.TryGetValue("PersonalShip");
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x00090104 File Offset: 0x0008E304
		private static T TryGetValue<T>(this AdvancedStartOptionsData options, string key)
		{
			if (options.HasValue(key))
			{
				return options.GetValue<T>(key);
			}
			return default(T);
		}

		// Token: 0x04000948 RID: 2376
		private const uint Prime = 2654435761U;
	}
}
