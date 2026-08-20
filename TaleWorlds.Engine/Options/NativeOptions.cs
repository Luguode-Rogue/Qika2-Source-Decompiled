using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.Engine.Options
{
	// Token: 0x020000AB RID: 171
	public class NativeOptions
	{
		// Token: 0x06000F6E RID: 3950 RVA: 0x000125B0 File Offset: 0x000107B0
		public static string GetGFXPresetName(NativeOptions.ConfigQuality presetIndex)
		{
			switch (presetIndex)
			{
			case NativeOptions.ConfigQuality.GFXVeryLow:
				return "1";
			case NativeOptions.ConfigQuality.GFXLow:
				return "2";
			case NativeOptions.ConfigQuality.GFXMedium:
				return "3";
			case NativeOptions.ConfigQuality.GFXHigh:
				return "4";
			case NativeOptions.ConfigQuality.GFXVeryHigh:
				return "5";
			case NativeOptions.ConfigQuality.GFXCustom:
				return "Custom";
			default:
				return "Unknown";
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00012606 File Offset: 0x00010806
		public static bool IsGFXOptionChangeable(NativeOptions.ConfigQuality config)
		{
			return config < NativeOptions.ConfigQuality.GFXCustom;
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0001260C File Offset: 0x0001080C
		private static void CorrectSelection(List<NativeOptionData> audioOptions)
		{
			foreach (NativeOptionData nativeOptionData in audioOptions)
			{
				if (nativeOptionData.Type == NativeOptions.NativeOptionsType.SoundDevice)
				{
					int num = 0;
					for (int i = 0; i < NativeOptions.GetSoundDeviceCount(); i++)
					{
						if (NativeOptions.GetSoundDeviceName(i) != "")
						{
							num = i;
						}
					}
					if (nativeOptionData.GetValue(false) > (float)num)
					{
						NativeOptions.SetConfig(NativeOptions.NativeOptionsType.SoundDevice, 0f);
						nativeOptionData.SetValue(0f);
					}
				}
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000F71 RID: 3953 RVA: 0x000126A4 File Offset: 0x000108A4
		// (remove) Token: 0x06000F72 RID: 3954 RVA: 0x000126D8 File Offset: 0x000108D8
		public static event Action OnNativeOptionsApplied;

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x0001270C File Offset: 0x0001090C
		public static List<NativeOptionData> VideoOptions
		{
			get
			{
				if (NativeOptions._videoOptions == null)
				{
					NativeOptions._videoOptions = new List<NativeOptionData>();
					for (NativeOptions.NativeOptionsType nativeOptionsType = NativeOptions.NativeOptionsType.None; nativeOptionsType < NativeOptions.NativeOptionsType.TotalOptions; nativeOptionsType++)
					{
						if (nativeOptionsType - NativeOptions.NativeOptionsType.DisplayMode <= 7 || nativeOptionsType == NativeOptions.NativeOptionsType.SharpenAmount)
						{
							NativeOptions._videoOptions.Add(new NativeNumericOptionData(nativeOptionsType));
						}
					}
				}
				return NativeOptions._videoOptions;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x00012758 File Offset: 0x00010958
		public static List<NativeOptionData> GraphicsOptions
		{
			get
			{
				if (NativeOptions._graphicsOptions == null)
				{
					NativeOptions._graphicsOptions = new List<NativeOptionData>();
					for (NativeOptions.NativeOptionsType nativeOptionsType = NativeOptions.NativeOptionsType.None; nativeOptionsType < NativeOptions.NativeOptionsType.TotalOptions; nativeOptionsType++)
					{
						switch (nativeOptionsType)
						{
						case NativeOptions.NativeOptionsType.MaxSimultaneousSoundEventCount:
						case NativeOptions.NativeOptionsType.OverAll:
						case NativeOptions.NativeOptionsType.ShaderQuality:
						case NativeOptions.NativeOptionsType.TextureBudget:
						case NativeOptions.NativeOptionsType.TextureQuality:
						case NativeOptions.NativeOptionsType.ShadowmapResolution:
						case NativeOptions.NativeOptionsType.ShadowmapType:
						case NativeOptions.NativeOptionsType.ShadowmapFiltering:
						case NativeOptions.NativeOptionsType.ParticleDetail:
						case NativeOptions.NativeOptionsType.ParticleQuality:
						case NativeOptions.NativeOptionsType.FoliageQuality:
						case NativeOptions.NativeOptionsType.CharacterDetail:
						case NativeOptions.NativeOptionsType.EnvironmentDetail:
						case NativeOptions.NativeOptionsType.TerrainQuality:
						case NativeOptions.NativeOptionsType.NumberOfRagDolls:
						case NativeOptions.NativeOptionsType.AnimationSamplingQuality:
						case NativeOptions.NativeOptionsType.Occlusion:
						case NativeOptions.NativeOptionsType.TextureFiltering:
						case NativeOptions.NativeOptionsType.WaterQuality:
						case NativeOptions.NativeOptionsType.SSRQuality:
						case NativeOptions.NativeOptionsType.Antialiasing:
						case NativeOptions.NativeOptionsType.LightingQuality:
						case NativeOptions.NativeOptionsType.DecalQuality:
						case NativeOptions.NativeOptionsType.PhysicsTickRate:
							NativeOptions._graphicsOptions.Add(new NativeSelectionOptionData(nativeOptionsType));
							break;
						case NativeOptions.NativeOptionsType.DLSS:
							if (NativeOptions.GetIsDLSSAvailable())
							{
								NativeOptions._graphicsOptions.Add(new NativeSelectionOptionData(nativeOptionsType));
							}
							break;
						case NativeOptions.NativeOptionsType.DepthOfField:
						case NativeOptions.NativeOptionsType.SSR:
						case NativeOptions.NativeOptionsType.ClothSimulation:
						case NativeOptions.NativeOptionsType.InteractiveGrass:
						case NativeOptions.NativeOptionsType.SunShafts:
						case NativeOptions.NativeOptionsType.SSSSS:
						case NativeOptions.NativeOptionsType.Tesselation:
						case NativeOptions.NativeOptionsType.Bloom:
						case NativeOptions.NativeOptionsType.FilmGrain:
						case NativeOptions.NativeOptionsType.MotionBlur:
						case NativeOptions.NativeOptionsType.DynamicResolution:
							NativeOptions._graphicsOptions.Add(new NativeBooleanOptionData(nativeOptionsType));
							break;
						case NativeOptions.NativeOptionsType.PostFXLensFlare:
							if (EngineApplicationInterface.IConfig.CheckGFXSupportStatus(62))
							{
								NativeOptions._graphicsOptions.Add(new NativeBooleanOptionData(nativeOptionsType));
							}
							break;
						case NativeOptions.NativeOptionsType.PostFXStreaks:
							if (EngineApplicationInterface.IConfig.CheckGFXSupportStatus(63))
							{
								NativeOptions._graphicsOptions.Add(new NativeBooleanOptionData(nativeOptionsType));
							}
							break;
						case NativeOptions.NativeOptionsType.PostFXChromaticAberration:
							if (EngineApplicationInterface.IConfig.CheckGFXSupportStatus(64))
							{
								NativeOptions._graphicsOptions.Add(new NativeBooleanOptionData(nativeOptionsType));
							}
							break;
						case NativeOptions.NativeOptionsType.PostFXVignette:
							if (EngineApplicationInterface.IConfig.CheckGFXSupportStatus(65))
							{
								NativeOptions._graphicsOptions.Add(new NativeBooleanOptionData(nativeOptionsType));
							}
							break;
						case NativeOptions.NativeOptionsType.PostFXHexagonVignette:
							if (EngineApplicationInterface.IConfig.CheckGFXSupportStatus(66))
							{
								NativeOptions._graphicsOptions.Add(new NativeBooleanOptionData(nativeOptionsType));
							}
							break;
						case NativeOptions.NativeOptionsType.DynamicResolutionTarget:
							NativeOptions._graphicsOptions.Add(new NativeNumericOptionData(nativeOptionsType));
							break;
						}
					}
				}
				return NativeOptions._graphicsOptions;
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000129B4 File Offset: 0x00010BB4
		public static void ReadRGLConfigFiles()
		{
			EngineApplicationInterface.IConfig.ReadRGLConfigFiles();
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000129C0 File Offset: 0x00010BC0
		public static float GetConfig(NativeOptions.NativeOptionsType type)
		{
			return EngineApplicationInterface.IConfig.GetRGLConfig((int)type);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x000129CD File Offset: 0x00010BCD
		public static float GetDefaultConfig(NativeOptions.NativeOptionsType type)
		{
			return EngineApplicationInterface.IConfig.GetDefaultRGLConfig((int)type);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x000129DA File Offset: 0x00010BDA
		public static float GetDefaultConfigForOverallSettings(NativeOptions.NativeOptionsType type, int config)
		{
			return EngineApplicationInterface.IConfig.GetRGLConfigForDefaultSettings((int)type, config);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000129E8 File Offset: 0x00010BE8
		public static int GetGameKeys(int keyType, int i)
		{
			Debug.FailedAssert("This is not implemented. Changed from Exception to not cause crash.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\Options\\NativeOptions\\NativeOptions.cs", "GetGameKeys", 330);
			return 0;
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00012A04 File Offset: 0x00010C04
		public static string GetSoundDeviceName(int i)
		{
			return EngineApplicationInterface.IConfig.GetSoundDeviceName(i);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00012A11 File Offset: 0x00010C11
		public static string GetMonitorDeviceName(int i)
		{
			return EngineApplicationInterface.IConfig.GetMonitorDeviceName(i);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00012A1E File Offset: 0x00010C1E
		public static string GetVideoDeviceName(int i)
		{
			return EngineApplicationInterface.IConfig.GetVideoDeviceName(i);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00012A2B File Offset: 0x00010C2B
		public static int GetSoundDeviceCount()
		{
			return EngineApplicationInterface.IConfig.GetSoundDeviceCount();
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00012A37 File Offset: 0x00010C37
		public static int GetMonitorDeviceCount()
		{
			return EngineApplicationInterface.IConfig.GetMonitorDeviceCount();
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00012A43 File Offset: 0x00010C43
		public static int GetVideoDeviceCount()
		{
			return EngineApplicationInterface.IConfig.GetVideoDeviceCount();
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00012A4F File Offset: 0x00010C4F
		public static int GetResolutionCount()
		{
			return EngineApplicationInterface.IConfig.GetResolutionCount();
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00012A5B File Offset: 0x00010C5B
		public static void RefreshOptionsData()
		{
			EngineApplicationInterface.IConfig.RefreshOptionsData();
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00012A67 File Offset: 0x00010C67
		public static int GetRefreshRateCount()
		{
			return EngineApplicationInterface.IConfig.GetRefreshRateCount();
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00012A73 File Offset: 0x00010C73
		public static int GetRefreshRateAtIndex(int index)
		{
			return EngineApplicationInterface.IConfig.GetRefreshRateAtIndex(index);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00012A80 File Offset: 0x00010C80
		public static void SetCustomResolution(int width, int height)
		{
			EngineApplicationInterface.IConfig.SetCustomResolution(width, height);
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00012A8E File Offset: 0x00010C8E
		public static void GetResolution(ref int width, ref int height)
		{
			EngineApplicationInterface.IConfig.GetDesktopResolution(ref width, ref height);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00012A9C File Offset: 0x00010C9C
		public static void GetDesktopResolution(ref int width, ref int height)
		{
			EngineApplicationInterface.IConfig.GetDesktopResolution(ref width, ref height);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00012AAA File Offset: 0x00010CAA
		public static Vec2 GetResolutionAtIndex(int index)
		{
			return EngineApplicationInterface.IConfig.GetResolutionAtIndex(index);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00012AB7 File Offset: 0x00010CB7
		public static int GetDLSSTechnique()
		{
			return EngineApplicationInterface.IConfig.GetDlssTechnique();
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00012AC3 File Offset: 0x00010CC3
		public static bool Is120HzAvailable()
		{
			return EngineApplicationInterface.IConfig.Is120HzAvailable();
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00012ACF File Offset: 0x00010CCF
		public static int GetDLSSOptionCount()
		{
			return EngineApplicationInterface.IConfig.GetDlssOptionCount();
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00012ADB File Offset: 0x00010CDB
		public static bool GetIsDLSSAvailable()
		{
			return EngineApplicationInterface.IConfig.IsDlssAvailable();
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00012AE7 File Offset: 0x00010CE7
		public static bool CheckGFXSupportStatus(int enumType)
		{
			return EngineApplicationInterface.IConfig.CheckGFXSupportStatus(enumType);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00012AF4 File Offset: 0x00010CF4
		public static void SetConfig(NativeOptions.NativeOptionsType type, float value)
		{
			EngineApplicationInterface.IConfig.SetRGLConfig((int)type, value);
			NativeOptions.OnNativeOptionChangedDelegate onNativeOptionChanged = NativeOptions.OnNativeOptionChanged;
			if (onNativeOptionChanged == null)
			{
				return;
			}
			onNativeOptionChanged(type);
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00012B12 File Offset: 0x00010D12
		public static void ApplyConfigChanges(bool resizeWindow)
		{
			EngineApplicationInterface.IConfig.ApplyConfigChanges(resizeWindow);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00012B1F File Offset: 0x00010D1F
		public static void SetGameKeys(int keyType, int index, int key)
		{
			Debug.FailedAssert("This is not implemented. Changed from Exception to not cause crash.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\Options\\NativeOptions\\NativeOptions.cs", "SetGameKeys", 443);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00012B3C File Offset: 0x00010D3C
		public static void Apply(int texture_budget, int sharpen_amount, int hdr, int dof_mode, int motion_blur, int ssr, int size, int texture_filtering, int trail_amount, int dynamic_resolution_target)
		{
			EngineApplicationInterface.IConfig.Apply(texture_budget, sharpen_amount, hdr, dof_mode, motion_blur, ssr, size, texture_filtering, trail_amount, dynamic_resolution_target);
			Action onNativeOptionsApplied = NativeOptions.OnNativeOptionsApplied;
			if (onNativeOptionsApplied == null)
			{
				return;
			}
			onNativeOptionsApplied();
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00012B72 File Offset: 0x00010D72
		public static SaveResult SaveConfig()
		{
			return (SaveResult)EngineApplicationInterface.IConfig.SaveRGLConfig();
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00012B7E File Offset: 0x00010D7E
		public static void SetBrightness(float gamma)
		{
			EngineApplicationInterface.IConfig.SetBrightness(gamma);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00012B8B File Offset: 0x00010D8B
		public static void SetDefaultGameKeys()
		{
			Debug.FailedAssert("This is not implemented. Changed from Exception to not cause crash.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\Options\\NativeOptions\\NativeOptions.cs", "SetDefaultGameKeys", 468);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00012BA6 File Offset: 0x00010DA6
		public static void SetDefaultGameConfig()
		{
			EngineApplicationInterface.IConfig.SetDefaultGameConfig();
		}

		// Token: 0x04000221 RID: 545
		public static NativeOptions.OnNativeOptionChangedDelegate OnNativeOptionChanged;

		// Token: 0x04000223 RID: 547
		private static List<NativeOptionData> _videoOptions;

		// Token: 0x04000224 RID: 548
		private static List<NativeOptionData> _graphicsOptions;

		// Token: 0x020000E2 RID: 226
		public enum ConfigQuality
		{
			// Token: 0x040004E2 RID: 1250
			GFXVeryLow,
			// Token: 0x040004E3 RID: 1251
			GFXLow,
			// Token: 0x040004E4 RID: 1252
			GFXMedium,
			// Token: 0x040004E5 RID: 1253
			GFXHigh,
			// Token: 0x040004E6 RID: 1254
			GFXVeryHigh,
			// Token: 0x040004E7 RID: 1255
			GFXCustom
		}

		// Token: 0x020000E3 RID: 227
		public enum NativeOptionsType
		{
			// Token: 0x040004E9 RID: 1257
			None = -1,
			// Token: 0x040004EA RID: 1258
			MasterVolume,
			// Token: 0x040004EB RID: 1259
			SoundVolume,
			// Token: 0x040004EC RID: 1260
			MusicVolume,
			// Token: 0x040004ED RID: 1261
			VoiceChatVolume,
			// Token: 0x040004EE RID: 1262
			VoiceOverVolume,
			// Token: 0x040004EF RID: 1263
			SoundDevice,
			// Token: 0x040004F0 RID: 1264
			MaxSimultaneousSoundEventCount,
			// Token: 0x040004F1 RID: 1265
			SoundPreset,
			// Token: 0x040004F2 RID: 1266
			KeepSoundInBackground,
			// Token: 0x040004F3 RID: 1267
			SoundOcclusion,
			// Token: 0x040004F4 RID: 1268
			MouseSensitivity,
			// Token: 0x040004F5 RID: 1269
			InvertMouseYAxis,
			// Token: 0x040004F6 RID: 1270
			MouseYMovementScale,
			// Token: 0x040004F7 RID: 1271
			TrailAmount,
			// Token: 0x040004F8 RID: 1272
			EnableVibration,
			// Token: 0x040004F9 RID: 1273
			EnableGyroAssistedAim,
			// Token: 0x040004FA RID: 1274
			GyroAimSensitivity,
			// Token: 0x040004FB RID: 1275
			EnableTouchpadMouse,
			// Token: 0x040004FC RID: 1276
			EnableAlternateAiming,
			// Token: 0x040004FD RID: 1277
			DisplayMode,
			// Token: 0x040004FE RID: 1278
			SelectedMonitor,
			// Token: 0x040004FF RID: 1279
			SelectedAdapter,
			// Token: 0x04000500 RID: 1280
			ScreenResolution,
			// Token: 0x04000501 RID: 1281
			RefreshRate,
			// Token: 0x04000502 RID: 1282
			ResolutionScale,
			// Token: 0x04000503 RID: 1283
			FrameLimiter,
			// Token: 0x04000504 RID: 1284
			VSync,
			// Token: 0x04000505 RID: 1285
			Brightness,
			// Token: 0x04000506 RID: 1286
			OverAll,
			// Token: 0x04000507 RID: 1287
			ShaderQuality,
			// Token: 0x04000508 RID: 1288
			TextureBudget,
			// Token: 0x04000509 RID: 1289
			TextureQuality,
			// Token: 0x0400050A RID: 1290
			ShadowmapResolution,
			// Token: 0x0400050B RID: 1291
			ShadowmapType,
			// Token: 0x0400050C RID: 1292
			ShadowmapFiltering,
			// Token: 0x0400050D RID: 1293
			ParticleDetail,
			// Token: 0x0400050E RID: 1294
			ParticleQuality,
			// Token: 0x0400050F RID: 1295
			FoliageQuality,
			// Token: 0x04000510 RID: 1296
			CharacterDetail,
			// Token: 0x04000511 RID: 1297
			EnvironmentDetail,
			// Token: 0x04000512 RID: 1298
			TerrainQuality,
			// Token: 0x04000513 RID: 1299
			NumberOfRagDolls,
			// Token: 0x04000514 RID: 1300
			AnimationSamplingQuality,
			// Token: 0x04000515 RID: 1301
			Occlusion,
			// Token: 0x04000516 RID: 1302
			TextureFiltering,
			// Token: 0x04000517 RID: 1303
			WaterQuality,
			// Token: 0x04000518 RID: 1304
			SSRQuality,
			// Token: 0x04000519 RID: 1305
			Antialiasing,
			// Token: 0x0400051A RID: 1306
			DLSS,
			// Token: 0x0400051B RID: 1307
			LightingQuality,
			// Token: 0x0400051C RID: 1308
			DecalQuality,
			// Token: 0x0400051D RID: 1309
			DepthOfField,
			// Token: 0x0400051E RID: 1310
			SSR,
			// Token: 0x0400051F RID: 1311
			ClothSimulation,
			// Token: 0x04000520 RID: 1312
			InteractiveGrass,
			// Token: 0x04000521 RID: 1313
			SunShafts,
			// Token: 0x04000522 RID: 1314
			SSSSS,
			// Token: 0x04000523 RID: 1315
			Tesselation,
			// Token: 0x04000524 RID: 1316
			Bloom,
			// Token: 0x04000525 RID: 1317
			FilmGrain,
			// Token: 0x04000526 RID: 1318
			MotionBlur,
			// Token: 0x04000527 RID: 1319
			SharpenAmount,
			// Token: 0x04000528 RID: 1320
			PostFXLensFlare,
			// Token: 0x04000529 RID: 1321
			PostFXStreaks,
			// Token: 0x0400052A RID: 1322
			PostFXChromaticAberration,
			// Token: 0x0400052B RID: 1323
			PostFXVignette,
			// Token: 0x0400052C RID: 1324
			PostFXHexagonVignette,
			// Token: 0x0400052D RID: 1325
			BrightnessMin,
			// Token: 0x0400052E RID: 1326
			BrightnessMax,
			// Token: 0x0400052F RID: 1327
			BrightnessCalibrated,
			// Token: 0x04000530 RID: 1328
			ExposureCompensation,
			// Token: 0x04000531 RID: 1329
			DynamicResolution,
			// Token: 0x04000532 RID: 1330
			DynamicResolutionTarget,
			// Token: 0x04000533 RID: 1331
			FSR,
			// Token: 0x04000534 RID: 1332
			PhysicsTickRate,
			// Token: 0x04000535 RID: 1333
			NumOfOptionTypes,
			// Token: 0x04000536 RID: 1334
			TotalOptions
		}

		// Token: 0x020000E4 RID: 228
		// (Invoke) Token: 0x06001074 RID: 4212
		public delegate void OnNativeOptionChangedDelegate(NativeOptions.NativeOptionsType changedNativeOptionsType);
	}
}
