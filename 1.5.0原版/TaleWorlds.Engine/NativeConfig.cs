using System;
using TaleWorlds.Engine.Options;

namespace TaleWorlds.Engine
{
	// Token: 0x02000071 RID: 113
	public static class NativeConfig
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0000A924 File Offset: 0x00008B24
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0000A92B File Offset: 0x00008B2B
		public static bool CheatMode { get; private set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0000A933 File Offset: 0x00008B33
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0000A93A File Offset: 0x00008B3A
		public static bool IsDevelopmentMode { get; private set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0000A942 File Offset: 0x00008B42
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x0000A949 File Offset: 0x00008B49
		public static bool IsDetailedDebugMode { get; private set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0000A951 File Offset: 0x00008B51
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x0000A958 File Offset: 0x00008B58
		public static bool LocalizationDebugMode { get; private set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0000A960 File Offset: 0x00008B60
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x0000A967 File Offset: 0x00008B67
		public static bool GetUIDebugMode { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0000A96F File Offset: 0x00008B6F
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0000A976 File Offset: 0x00008B76
		public static bool DisableSound { get; private set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0000A97E File Offset: 0x00008B7E
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0000A985 File Offset: 0x00008B85
		public static bool EnableEditMode { get; private set; }

		// Token: 0x06000A6A RID: 2666 RVA: 0x0000A990 File Offset: 0x00008B90
		public static void OnConfigChanged()
		{
			NativeConfig.CheatMode = EngineApplicationInterface.IConfig.GetCheatMode();
			NativeConfig.IsDevelopmentMode = EngineApplicationInterface.IConfig.GetDevelopmentMode();
			NativeConfig.IsDetailedDebugMode = EngineApplicationInterface.IConfig.GetDetailedDebugMode();
			NativeConfig.GetUIDebugMode = EngineApplicationInterface.IConfig.GetUIDebugMode();
			NativeConfig.LocalizationDebugMode = EngineApplicationInterface.IConfig.GetLocalizationDebugMode();
			NativeConfig.EnableEditMode = EngineApplicationInterface.IConfig.GetEnableEditMode();
			NativeConfig.DisableSound = EngineApplicationInterface.IConfig.GetDisableSound();
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0000AA06 File Offset: 0x00008C06
		public static bool TableauCacheEnabled
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetTableauCacheMode();
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0000AA12 File Offset: 0x00008C12
		public static bool DoLocalizationCheckAtStartup
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetDoLocalizationCheckAtStartup();
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0000AA1E File Offset: 0x00008C1E
		public static bool EnableClothSimulation
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetEnableClothSimulation();
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0000AA2A File Offset: 0x00008C2A
		public static int CharacterDetail
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetCharacterDetail();
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0000AA36 File Offset: 0x00008C36
		public static bool InvertMouse
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetInvertMouse();
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0000AA42 File Offset: 0x00008C42
		public static string LastOpenedScene
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetLastOpenedScene();
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x0000AA4E File Offset: 0x00008C4E
		public static int AutoSaveInMinutes
		{
			get
			{
				return EngineApplicationInterface.IConfig.AutoSaveInMinutes();
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0000AA5A File Offset: 0x00008C5A
		public static bool GetUIDoNotUseGeneratedPrefabs
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetUIDoNotUseGeneratedPrefabs();
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0000AA66 File Offset: 0x00008C66
		public static string DebugLoginUsername
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetDebugLoginUserName();
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0000AA72 File Offset: 0x00008C72
		public static string DebugLogicPassword
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetDebugLoginPassword();
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0000AA7E File Offset: 0x00008C7E
		public static bool DisableGuiMessages
		{
			get
			{
				return EngineApplicationInterface.IConfig.GetDisableGuiMessages();
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0000AA8A File Offset: 0x00008C8A
		public static NativeOptions.ConfigQuality AutoGFXQuality
		{
			get
			{
				return (NativeOptions.ConfigQuality)EngineApplicationInterface.IConfig.GetAutoGFXQuality();
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0000AA96 File Offset: 0x00008C96
		public static void SetAutoConfigWrtHardware()
		{
			EngineApplicationInterface.IConfig.SetAutoConfigWrtHardware();
		}
	}
}
