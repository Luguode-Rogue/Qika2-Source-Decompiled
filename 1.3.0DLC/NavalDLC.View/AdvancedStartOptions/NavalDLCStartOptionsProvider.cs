using System;
using JetBrains.Annotations;
using SandBox.AdvancedStartOptions;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.View.AdvancedStartOptions
{
	// Token: 0x0200003E RID: 62
	public static class NavalDLCStartOptionsProvider
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x0000E3D8 File Offset: 0x0000C5D8
		[UsedImplicitly]
		[StartOptionsProvider]
		private static void AddStartOptions(AdvancedStartOptions options)
		{
			ListAdvancedStartOption option = options.GetOption<ListAdvancedStartOption>("StartType");
			if (option != null)
			{
				option.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("fleetadmiral", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetFleetAdmiralCondition)));
				option.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("merchantventurer", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetMerchantVenturerCondition)));
			}
			else
			{
				Debug.FailedAssert("StartType option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 27);
			}
			ListAdvancedStartOption option2 = options.GetOption<ListAdvancedStartOption>("Scenario");
			if (option2 != null)
			{
				option2.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("nordinvasion", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetNordInvasionCondition)));
			}
			else
			{
				Debug.FailedAssert("scenario option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 37);
			}
			ListAdvancedStartOption option3 = options.GetOption<ListAdvancedStartOption>("KingdomId");
			if (option3 != null)
			{
				option3.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("nord", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetNordKingdomCondition)));
			}
			else
			{
				Debug.FailedAssert("KingdomId option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 47);
			}
			ListAdvancedStartOption option4 = options.GetOption<ListAdvancedStartOption>("LastStandKingdomId");
			if (option4 != null)
			{
				option4.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("nord", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetNordCultureCondition)));
			}
			else
			{
				Debug.FailedAssert("LastStandKingdomId option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 57);
			}
			ListAdvancedStartOption option5 = options.GetOption<ListAdvancedStartOption>("InvasionScenarioFactionId");
			if (option5 != null)
			{
				option5.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("nord", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetNordCultureCondition)));
			}
			else
			{
				Debug.FailedAssert("invaderFaction option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 67);
			}
			ListAdvancedStartOption option6 = options.GetOption<ListAdvancedStartOption>("TwoFactionWarFaction1Id");
			if (option6 != null)
			{
				option6.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("nord", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetNordFaction1Condition)));
			}
			else
			{
				Debug.FailedAssert("twoFaction1 option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 77);
			}
			ListAdvancedStartOption option7 = options.GetOption<ListAdvancedStartOption>("TwoFactionWarFaction2Id");
			if (option7 != null)
			{
				option7.AddItem(new ValueTuple<string, ListAdvancedStartOption.ListItemCondition>("nord", new ListAdvancedStartOption.ListItemCondition(NavalDLCStartOptionsProvider.GetNordFaction2Condition)));
			}
			else
			{
				Debug.FailedAssert("twoFaction2 option not found for naval contribution", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\AdvancedStartOptions\\NavalDLCStartOptionsProvider.cs", "AddStartOptions", 87);
			}
			options.Add(new BooleanAdvancedStartOption("PersonalShip", "globalmodifiers", new AdvancedStartOption.AdvancedStartOptionCondition(NavalDLCStartOptionsProvider.GetPersonalShipCondition), false));
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000E601 File Offset: 0x0000C801
		private static bool GetFleetAdmiralCondition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = NavalDLCStartOptionsProvider.GetVassalPlaythroughLockedReason();
			return !BannerlordConfig.CompletedVassalPlaythrough;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000E612 File Offset: 0x0000C812
		private static bool GetMerchantVenturerCondition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = NavalDLCStartOptionsProvider.GetTraderPlaythroughLockedReason();
			return !BannerlordConfig.CompletedTraderPlaythrough;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000E623 File Offset: 0x0000C823
		private static bool GetNordInvasionCondition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = null;
			return false;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000E629 File Offset: 0x0000C829
		private static bool GetNordCultureCondition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = null;
			return false;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000E62F File Offset: 0x0000C82F
		private static bool GetNordKingdomCondition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = null;
			return !(NavalDLCStartOptionsProvider.GetScenario(options) != "twofactionwar") && !("nord" == NavalDLCStartOptionsProvider.GetTwoFactionWarFaction1Id(options)) && !("nord" == NavalDLCStartOptionsProvider.GetTwoFactionWarFaction2Id(options));
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000E66D File Offset: 0x0000C86D
		private static bool GetNordFaction1Condition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = null;
			return NavalDLCStartOptionsProvider.GetTwoFactionWarFaction2Id(options) == "nord";
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000E682 File Offset: 0x0000C882
		private static bool GetNordFaction2Condition(AdvancedStartOptions options, out TextObject disabledText)
		{
			disabledText = null;
			return NavalDLCStartOptionsProvider.GetTwoFactionWarFaction1Id(options) == "nord";
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000E697 File Offset: 0x0000C897
		private static bool GetPersonalShipCondition(AdvancedStartOptions options)
		{
			return false;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000E69A File Offset: 0x0000C89A
		private static TextObject GetVassalPlaythroughLockedReason()
		{
			return Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_locked_reason", "vassal");
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000E6B5 File Offset: 0x0000C8B5
		private static TextObject GetTraderPlaythroughLockedReason()
		{
			return Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_locked_reason", "merchantventurer");
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
		private static string GetTwoFactionWarFaction1Id(AdvancedStartOptions options)
		{
			return options.GetOption("TwoFactionWarFaction1Id").GetValue<string>();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000E6E2 File Offset: 0x0000C8E2
		private static string GetTwoFactionWarFaction2Id(AdvancedStartOptions options)
		{
			return options.GetOption("TwoFactionWarFaction2Id").GetValue<string>();
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
		private static string GetScenario(AdvancedStartOptions options)
		{
			return options.GetOption("Scenario").GetValue<string>();
		}

		// Token: 0x040000D8 RID: 216
		private const string NordKingdomId = "nord";
	}
}
