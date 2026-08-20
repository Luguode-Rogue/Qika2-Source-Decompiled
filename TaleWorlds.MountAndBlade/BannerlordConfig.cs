using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000199 RID: 409
	public static class BannerlordConfig
	{
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x000512E8 File Offset: 0x0004F4E8
		public static int MinBattleSize
		{
			get
			{
				return BannerlordConfig._battleSizes[0];
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x000512F1 File Offset: 0x0004F4F1
		public static int MaxBattleSize
		{
			get
			{
				return BannerlordConfig._battleSizes[BannerlordConfig._battleSizes.Length - 1];
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00051302 File Offset: 0x0004F502
		public static int MinReinforcementWaveCount
		{
			get
			{
				return BannerlordConfig._reinforcementWaveCounts[0];
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600158B RID: 5515 RVA: 0x0005130B File Offset: 0x0004F50B
		public static int MaxReinforcementWaveCount
		{
			get
			{
				return BannerlordConfig._reinforcementWaveCounts[BannerlordConfig._reinforcementWaveCounts.Length - 1];
			}
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0005131C File Offset: 0x0004F51C
		public static void Initialize()
		{
			string text = Utilities.LoadBannerlordConfigFile();
			if (string.IsNullOrEmpty(text))
			{
				BannerlordConfig.Save();
			}
			else
			{
				bool flag = false;
				string[] array = text.Split(new char[]
				{
					'\n'
				});
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[]
					{
						'='
					});
					PropertyInfo property = typeof(BannerlordConfig).GetProperty(array2[0]);
					if (property == null)
					{
						flag = true;
					}
					else
					{
						string text2 = array2[1];
						try
						{
							if (property.PropertyType == typeof(string))
							{
								string value = Regex.Replace(text2, "\\r", "");
								property.SetValue(null, value);
							}
							else if (property.PropertyType == typeof(float))
							{
								float num;
								if (float.TryParse(text2, out num))
								{
									property.SetValue(null, num);
								}
								else
								{
									flag = true;
								}
							}
							else if (property.PropertyType == typeof(int))
							{
								int num2;
								if (int.TryParse(text2, out num2))
								{
									BannerlordConfig.ConfigPropertyInt customAttribute = property.GetCustomAttribute<BannerlordConfig.ConfigPropertyInt>();
									if (customAttribute == null || customAttribute.IsValidValue(num2))
									{
										property.SetValue(null, num2);
									}
									else
									{
										flag = true;
									}
								}
								else
								{
									flag = true;
								}
							}
							else if (property.PropertyType == typeof(bool))
							{
								bool flag2;
								if (bool.TryParse(text2, out flag2))
								{
									property.SetValue(null, flag2);
								}
								else
								{
									flag = true;
								}
							}
							else
							{
								flag = true;
								Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\BannerlordConfig.cs", "Initialize", 114);
							}
						}
						catch
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					BannerlordConfig.Save();
				}
				MBAPI.IMBBannerlordConfig.ValidateOptions();
			}
			MBTextManager.TryChangeVoiceLanguage(BannerlordConfig.VoiceLanguage);
			MBTextManager.ChangeLanguage(BannerlordConfig.Language);
			MBTextManager.LocalizationDebugMode = NativeConfig.LocalizationDebugMode;
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00051520 File Offset: 0x0004F720
		public static SaveResult Save()
		{
			Dictionary<PropertyInfo, object> dictionary = new Dictionary<PropertyInfo, object>();
			foreach (PropertyInfo propertyInfo in typeof(BannerlordConfig).GetProperties())
			{
				if (propertyInfo.GetCustomAttribute<BannerlordConfig.ConfigProperty>() != null)
				{
					dictionary.Add(propertyInfo, propertyInfo.GetValue(null, null));
				}
			}
			string text = "";
			foreach (KeyValuePair<PropertyInfo, object> keyValuePair in dictionary)
			{
				text = string.Concat(new string[]
				{
					text,
					keyValuePair.Key.Name,
					"=",
					keyValuePair.Value.ToString(),
					"\n"
				});
			}
			SaveResult result = Utilities.SaveConfigFile(text);
			MBAPI.IMBBannerlordConfig.ValidateOptions();
			return result;
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00051600 File Offset: 0x0004F800
		public static float GetDamageToPlayerMultiplier()
		{
			switch (BannerlordConfig.PlayerReceivedDamageDifficulty)
			{
			case 0:
				return 0.25f;
			case 1:
				return 0.5f;
			case 2:
				return 1f;
			default:
				return 1f;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600158F RID: 5519 RVA: 0x0005163E File Offset: 0x0004F83E
		public static string DefaultLanguage
		{
			get
			{
				return BannerlordConfig.GetDefaultLanguage();
			}
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x00051645 File Offset: 0x0004F845
		public static int GetRealBattleSize()
		{
			return BannerlordConfig._battleSizes[BannerlordConfig.BattleSize];
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x00051652 File Offset: 0x0004F852
		public static int GetRealBattleSizeForSiege()
		{
			return BannerlordConfig._siegeBattleSizes[BannerlordConfig.BattleSize];
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0005165F File Offset: 0x0004F85F
		public static int GetRealBattleSizeForNaval()
		{
			return BannerlordConfig._battleSizes[BannerlordConfig.BattleSize];
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0005166C File Offset: 0x0004F86C
		public static int GetReinforcementWaveCount()
		{
			return BannerlordConfig._reinforcementWaveCounts[BannerlordConfig.ReinforcementWaveCount];
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00051679 File Offset: 0x0004F879
		public static int GetRealBattleSizeForSallyOut()
		{
			return BannerlordConfig._sallyOutBattleSizes[BannerlordConfig.BattleSize];
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00051686 File Offset: 0x0004F886
		private static string GetDefaultLanguage()
		{
			return LocalizedTextManager.GetLocalizationCodeOfISOLanguageCode(Utilities.GetSystemLanguage());
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x00051692 File Offset: 0x0004F892
		// (set) Token: 0x06001597 RID: 5527 RVA: 0x0005169C File Offset: 0x0004F89C
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static string Language
		{
			get
			{
				return BannerlordConfig._language;
			}
			set
			{
				if (BannerlordConfig._language != value)
				{
					if (MBTextManager.LanguageExistsInCurrentConfiguration(value, NativeConfig.IsDevelopmentMode) && MBTextManager.ChangeLanguage(value))
					{
						BannerlordConfig._language = value;
					}
					else if (MBTextManager.ChangeLanguage("English"))
					{
						BannerlordConfig._language = "English";
					}
					else
					{
						Debug.FailedAssert("Language cannot be set!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\BannerlordConfig.cs", "Language", 391);
					}
					MBTextManager.LocalizationDebugMode = NativeConfig.LocalizationDebugMode;
				}
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x0005170E File Offset: 0x0004F90E
		// (set) Token: 0x06001599 RID: 5529 RVA: 0x00051718 File Offset: 0x0004F918
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static string VoiceLanguage
		{
			get
			{
				return BannerlordConfig._voiceLanguage;
			}
			set
			{
				if (BannerlordConfig._voiceLanguage != value)
				{
					if (MBTextManager.LanguageExistsInCurrentConfiguration(value, NativeConfig.IsDevelopmentMode) && MBTextManager.TryChangeVoiceLanguage(value))
					{
						BannerlordConfig._voiceLanguage = value;
						return;
					}
					if (MBTextManager.TryChangeVoiceLanguage("English"))
					{
						BannerlordConfig._voiceLanguage = "English";
						return;
					}
					Debug.FailedAssert("Voice Language cannot be set!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\BannerlordConfig.cs", "VoiceLanguage", 418);
				}
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x0005177E File Offset: 0x0004F97E
		// (set) Token: 0x0600159B RID: 5531 RVA: 0x00051785 File Offset: 0x0004F985
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int MapDoubleClickBehavior { get; set; } = BannerlordConfig.MapDoubleClickBehavior;

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x0005178D File Offset: 0x0004F98D
		// (set) Token: 0x0600159D RID: 5533 RVA: 0x00051794 File Offset: 0x0004F994
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int PlayerReceivedDamageDifficulty { get; set; } = 0;

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x0005179C File Offset: 0x0004F99C
		// (set) Token: 0x0600159F RID: 5535 RVA: 0x000517A3 File Offset: 0x0004F9A3
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool GyroOverrideForAttackDefend { get; set; } = false;

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x000517AB File Offset: 0x0004F9AB
		// (set) Token: 0x060015A1 RID: 5537 RVA: 0x000517B2 File Offset: 0x0004F9B2
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int AttackDirectionControl { get; set; } = 1;

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x000517BA File Offset: 0x0004F9BA
		// (set) Token: 0x060015A3 RID: 5539 RVA: 0x000517C1 File Offset: 0x0004F9C1
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int DefendDirectionControl { get; set; } = 0;

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x000517C9 File Offset: 0x0004F9C9
		// (set) Token: 0x060015A5 RID: 5541 RVA: 0x000517D0 File Offset: 0x0004F9D0
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5
		}, false)]
		public static int NumberOfCorpses
		{
			get
			{
				return BannerlordConfig._numberOfCorpses;
			}
			set
			{
				BannerlordConfig._numberOfCorpses = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x000517D8 File Offset: 0x0004F9D8
		// (set) Token: 0x060015A7 RID: 5543 RVA: 0x000517DF File Offset: 0x0004F9DF
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ShowBlood { get; set; } = true;

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x000517E7 File Offset: 0x0004F9E7
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x000517EE File Offset: 0x0004F9EE
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool DisplayAttackDirection { get; set; } = true;

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x000517F6 File Offset: 0x0004F9F6
		// (set) Token: 0x060015AB RID: 5547 RVA: 0x000517FD File Offset: 0x0004F9FD
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool DisplayTargetingReticule { get; set; } = true;

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x00051805 File Offset: 0x0004FA05
		// (set) Token: 0x060015AD RID: 5549 RVA: 0x0005180C File Offset: 0x0004FA0C
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ForceVSyncInMenus { get; set; } = true;

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x00051814 File Offset: 0x0004FA14
		// (set) Token: 0x060015AF RID: 5551 RVA: 0x0005181B File Offset: 0x0004FA1B
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6
		}, false)]
		public static int BattleSize
		{
			get
			{
				return BannerlordConfig._battleSize;
			}
			set
			{
				BannerlordConfig._battleSize = value;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x00051823 File Offset: 0x0004FA23
		// (set) Token: 0x060015B1 RID: 5553 RVA: 0x0005182A File Offset: 0x0004FA2A
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2,
			3
		}, false)]
		public static int ReinforcementWaveCount { get; set; } = 3;

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00051832 File Offset: 0x0004FA32
		public static float CivilianAgentCount
		{
			get
			{
				return (float)BannerlordConfig.GetRealBattleSize() * 0.5f;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x00051840 File Offset: 0x0004FA40
		// (set) Token: 0x060015B4 RID: 5556 RVA: 0x00051847 File Offset: 0x0004FA47
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float FirstPersonFov { get; set; } = 65f;

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0005184F File Offset: 0x0004FA4F
		// (set) Token: 0x060015B6 RID: 5558 RVA: 0x00051856 File Offset: 0x0004FA56
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float UIScale { get; set; } = 1f;

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0005185E File Offset: 0x0004FA5E
		// (set) Token: 0x060015B8 RID: 5560 RVA: 0x00051865 File Offset: 0x0004FA65
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float CombatCameraDistance { get; set; } = 1f;

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x0005186D File Offset: 0x0004FA6D
		// (set) Token: 0x060015BA RID: 5562 RVA: 0x00051874 File Offset: 0x0004FA74
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2,
			3
		}, false)]
		public static int TurnCameraWithHorseInFirstPerson { get; set; } = 2;

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x0005187C File Offset: 0x0004FA7C
		// (set) Token: 0x060015BC RID: 5564 RVA: 0x00051883 File Offset: 0x0004FA83
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ReportDamage { get; set; } = true;

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x0005188B File Offset: 0x0004FA8B
		// (set) Token: 0x060015BE RID: 5566 RVA: 0x00051892 File Offset: 0x0004FA92
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ReportBark { get; set; } = true;

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060015BF RID: 5567 RVA: 0x0005189A File Offset: 0x0004FA9A
		// (set) Token: 0x060015C0 RID: 5568 RVA: 0x000518A1 File Offset: 0x0004FAA1
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool LockTarget { get; set; } = false;

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x000518A9 File Offset: 0x0004FAA9
		// (set) Token: 0x060015C2 RID: 5570 RVA: 0x000518B0 File Offset: 0x0004FAB0
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableTutorialHints { get; set; } = true;

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x000518B8 File Offset: 0x0004FAB8
		// (set) Token: 0x060015C4 RID: 5572 RVA: 0x000518BF File Offset: 0x0004FABF
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static int AutoSaveInterval
		{
			get
			{
				return BannerlordConfig._autoSaveInterval;
			}
			set
			{
				if (value == 4)
				{
					BannerlordConfig._autoSaveInterval = -1;
					return;
				}
				BannerlordConfig._autoSaveInterval = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060015C5 RID: 5573 RVA: 0x000518D2 File Offset: 0x0004FAD2
		// (set) Token: 0x060015C6 RID: 5574 RVA: 0x000518D9 File Offset: 0x0004FAD9
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float FriendlyTroopsBannerOpacity { get; set; } = 1f;

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060015C7 RID: 5575 RVA: 0x000518E1 File Offset: 0x0004FAE1
		// (set) Token: 0x060015C8 RID: 5576 RVA: 0x000518E8 File Offset: 0x0004FAE8
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int AlwaysShowFriendlyTroopBannersType { get; set; } = 1;

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x000518F0 File Offset: 0x0004FAF0
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x000518F7 File Offset: 0x0004FAF7
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int KillFeedVisualType { get; set; } = 1;

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x000518FF File Offset: 0x0004FAFF
		// (set) Token: 0x060015CC RID: 5580 RVA: 0x00051906 File Offset: 0x0004FB06
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ShowFormationDistances { get; set; } = false;

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x0005190E File Offset: 0x0004FB0E
		// (set) Token: 0x060015CE RID: 5582 RVA: 0x00051915 File Offset: 0x0004FB15
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2
		}, false)]
		public static int AutoTrackAttackedSettlements { get; set; } = 0;

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x0005191D File Offset: 0x0004FB1D
		// (set) Token: 0x060015D0 RID: 5584 RVA: 0x00051924 File Offset: 0x0004FB24
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ReportPersonalDamage { get; set; } = true;

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x0005192C File Offset: 0x0004FB2C
		// (set) Token: 0x060015D2 RID: 5586 RVA: 0x00051933 File Offset: 0x0004FB33
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool SlowDownOnOrder { get; set; } = true;

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x0005193B File Offset: 0x0004FB3B
		// (set) Token: 0x060015D4 RID: 5588 RVA: 0x00051942 File Offset: 0x0004FB42
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool StopGameOnFocusLost
		{
			get
			{
				return BannerlordConfig._stopGameOnFocusLost;
			}
			set
			{
				BannerlordConfig._stopGameOnFocusLost = value;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x0005194A File Offset: 0x0004FB4A
		// (set) Token: 0x060015D6 RID: 5590 RVA: 0x00051951 File Offset: 0x0004FB51
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ReportExperience { get; set; } = true;

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x00051959 File Offset: 0x0004FB59
		// (set) Token: 0x060015D8 RID: 5592 RVA: 0x00051960 File Offset: 0x0004FB60
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableDamageTakenVisuals { get; set; } = true;

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x00051968 File Offset: 0x0004FB68
		// (set) Token: 0x060015DA RID: 5594 RVA: 0x0005196F File Offset: 0x0004FB6F
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableVerticalAimCorrection { get; set; } = true;

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x00051977 File Offset: 0x0004FB77
		// (set) Token: 0x060015DC RID: 5596 RVA: 0x0005197E File Offset: 0x0004FB7E
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float ZoomSensitivityModifier { get; set; } = 0.66666f;

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x00051986 File Offset: 0x0004FB86
		// (set) Token: 0x060015DE RID: 5598 RVA: 0x0005198D File Offset: 0x0004FB8D
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1
		}, false)]
		public static int CrosshairType { get; set; } = 0;

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x00051995 File Offset: 0x0004FB95
		// (set) Token: 0x060015E0 RID: 5600 RVA: 0x0005199C File Offset: 0x0004FB9C
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableGenericAvatars { get; set; } = false;

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x000519A4 File Offset: 0x0004FBA4
		// (set) Token: 0x060015E2 RID: 5602 RVA: 0x000519AB File Offset: 0x0004FBAB
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableGenericNames { get; set; } = false;

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x000519B3 File Offset: 0x0004FBB3
		// (set) Token: 0x060015E4 RID: 5604 RVA: 0x000519BA File Offset: 0x0004FBBA
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool HideFullServers { get; set; } = false;

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x000519C2 File Offset: 0x0004FBC2
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x000519C9 File Offset: 0x0004FBC9
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool HideEmptyServers { get; set; } = false;

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x000519D1 File Offset: 0x0004FBD1
		// (set) Token: 0x060015E8 RID: 5608 RVA: 0x000519D8 File Offset: 0x0004FBD8
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool HidePasswordProtectedServers { get; set; } = false;

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x000519E0 File Offset: 0x0004FBE0
		// (set) Token: 0x060015EA RID: 5610 RVA: 0x000519E7 File Offset: 0x0004FBE7
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool HideUnofficialServers { get; set; } = false;

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x000519EF File Offset: 0x0004FBEF
		// (set) Token: 0x060015EC RID: 5612 RVA: 0x000519F6 File Offset: 0x0004FBF6
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool HideModuleIncompatibleServers { get; set; } = false;

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x000519FE File Offset: 0x0004FBFE
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x00051A05 File Offset: 0x0004FC05
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool ShowOnlyFavoriteServers { get; set; } = false;

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x00051A0D File Offset: 0x0004FC0D
		// (set) Token: 0x060015F0 RID: 5616 RVA: 0x00051A14 File Offset: 0x0004FC14
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1
		}, false)]
		public static int OrderType
		{
			get
			{
				return BannerlordConfig._orderType;
			}
			set
			{
				BannerlordConfig._orderType = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x00051A1C File Offset: 0x0004FC1C
		// (set) Token: 0x060015F2 RID: 5618 RVA: 0x00051A23 File Offset: 0x0004FC23
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1
		}, false)]
		public static int OrderLayoutType
		{
			get
			{
				return BannerlordConfig._orderLayoutType;
			}
			set
			{
				BannerlordConfig._orderLayoutType = value;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x00051A2B File Offset: 0x0004FC2B
		// (set) Token: 0x060015F4 RID: 5620 RVA: 0x00051A32 File Offset: 0x0004FC32
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableVoiceChat { get; set; } = true;

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x00051A3A File Offset: 0x0004FC3A
		// (set) Token: 0x060015F6 RID: 5622 RVA: 0x00051A41 File Offset: 0x0004FC41
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableDeathIcon { get; set; } = true;

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x00051A49 File Offset: 0x0004FC49
		// (set) Token: 0x060015F8 RID: 5624 RVA: 0x00051A50 File Offset: 0x0004FC50
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableNetworkAlertIcons { get; set; } = true;

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x00051A58 File Offset: 0x0004FC58
		// (set) Token: 0x060015FA RID: 5626 RVA: 0x00051A5F File Offset: 0x0004FC5F
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableSingleplayerChatBox { get; set; } = true;

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x00051A67 File Offset: 0x0004FC67
		// (set) Token: 0x060015FC RID: 5628 RVA: 0x00051A6E File Offset: 0x0004FC6E
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool EnableMultiplayerChatBox { get; set; } = true;

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x00051A76 File Offset: 0x0004FC76
		// (set) Token: 0x060015FE RID: 5630 RVA: 0x00051A7D File Offset: 0x0004FC7D
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float ChatBoxSizeX { get; set; } = 495f;

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00051A85 File Offset: 0x0004FC85
		// (set) Token: 0x06001600 RID: 5632 RVA: 0x00051A8C File Offset: 0x0004FC8C
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static float ChatBoxSizeY { get; set; } = 340f;

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x00051A94 File Offset: 0x0004FC94
		// (set) Token: 0x06001602 RID: 5634 RVA: 0x00051A9B File Offset: 0x0004FC9B
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static string LatestSaveGameName { get; set; } = string.Empty;

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x00051AA3 File Offset: 0x0004FCA3
		// (set) Token: 0x06001604 RID: 5636 RVA: 0x00051AAA File Offset: 0x0004FCAA
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool HideBattleUI { get; set; } = false;

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x00051AB2 File Offset: 0x0004FCB2
		// (set) Token: 0x06001606 RID: 5638 RVA: 0x00051AB9 File Offset: 0x0004FCB9
		[BannerlordConfig.ConfigPropertyInt(new int[]
		{
			0,
			1,
			2,
			3
		}, false)]
		public static int UnitSpawnPrioritization { get; set; } = 0;

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x00051AC1 File Offset: 0x0004FCC1
		// (set) Token: 0x06001608 RID: 5640 RVA: 0x00051AC8 File Offset: 0x0004FCC8
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool IAPNoticeConfirmed { get; set; } = false;

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00051AD0 File Offset: 0x0004FCD0
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x00051AD7 File Offset: 0x0004FCD7
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool CompletedKingPlaythrough { get; set; } = false;

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x00051ADF File Offset: 0x0004FCDF
		// (set) Token: 0x0600160C RID: 5644 RVA: 0x00051AE6 File Offset: 0x0004FCE6
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool CompletedTraderPlaythrough { get; set; } = false;

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00051AEE File Offset: 0x0004FCEE
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x00051AF5 File Offset: 0x0004FCF5
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool CompletedVassalPlaythrough { get; set; } = false;

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00051AFD File Offset: 0x0004FCFD
		// (set) Token: 0x06001610 RID: 5648 RVA: 0x00051B04 File Offset: 0x0004FD04
		[BannerlordConfig.ConfigPropertyUnbounded]
		public static bool CompletedMercenaryPlaythrough { get; set; } = false;

		// Token: 0x040006AA RID: 1706
		private static int[] _battleSizes = new int[]
		{
			200,
			300,
			400,
			500,
			600,
			800,
			1000
		};

		// Token: 0x040006AB RID: 1707
		private static int[] _siegeBattleSizes = new int[]
		{
			150,
			230,
			320,
			425,
			540,
			625,
			1000
		};

		// Token: 0x040006AC RID: 1708
		private static int[] _sallyOutBattleSizes = new int[]
		{
			150,
			200,
			240,
			280,
			320,
			360,
			400
		};

		// Token: 0x040006AD RID: 1709
		private static int[] _reinforcementWaveCounts = new int[]
		{
			3,
			4,
			5,
			0
		};

		// Token: 0x040006AE RID: 1710
		public const int MaxCorpseCount = 1021;

		// Token: 0x040006AF RID: 1711
		public static double SiegeBattleSizeMultiplier = 0.8;

		// Token: 0x040006B0 RID: 1712
		public const int DefaultMapDoubleClickBehavior = 0;

		// Token: 0x040006B1 RID: 1713
		public const int DefaultPlayerReceviedDamageDifficulty = 0;

		// Token: 0x040006B2 RID: 1714
		public const bool DefaultGyroOverrideForAttackDefend = false;

		// Token: 0x040006B3 RID: 1715
		public const int DefaultAttackDirectionControl = 1;

		// Token: 0x040006B4 RID: 1716
		public const int DefaultDefendDirectionControl = 0;

		// Token: 0x040006B5 RID: 1717
		public const int DefaultNumberOfCorpses = 3;

		// Token: 0x040006B6 RID: 1718
		public const bool DefaultShowBlood = true;

		// Token: 0x040006B7 RID: 1719
		public const bool DefaultDisplayAttackDirection = true;

		// Token: 0x040006B8 RID: 1720
		public const bool DefaultDisplayTargetingReticule = true;

		// Token: 0x040006B9 RID: 1721
		public const bool DefaultForceVSyncInMenus = true;

		// Token: 0x040006BA RID: 1722
		public const int DefaultBattleSize = 2;

		// Token: 0x040006BB RID: 1723
		public const int DefaultReinforcementWaveCount = 3;

		// Token: 0x040006BC RID: 1724
		public const float DefaultBattleSizeMultiplier = 0.5f;

		// Token: 0x040006BD RID: 1725
		public const float DefaultFirstPersonFov = 65f;

		// Token: 0x040006BE RID: 1726
		public const float DefaultUIScale = 1f;

		// Token: 0x040006BF RID: 1727
		public const float DefaultCombatCameraDistance = 1f;

		// Token: 0x040006C0 RID: 1728
		public const int DefaultCombatAI = 0;

		// Token: 0x040006C1 RID: 1729
		public const int DefaultTurnCameraWithHorseInFirstPerson = 2;

		// Token: 0x040006C2 RID: 1730
		public const int DefaultAutoSaveInterval = 30;

		// Token: 0x040006C3 RID: 1731
		public const float DefaultFriendlyTroopsBannerOpacity = 1f;

		// Token: 0x040006C4 RID: 1732
		public const int DefaultAlwaysShowFriendlyTroopBannersType = 1;

		// Token: 0x040006C5 RID: 1733
		public const bool DefaultShowFormationDistances = false;

		// Token: 0x040006C6 RID: 1734
		public const bool DefaultReportDamage = true;

		// Token: 0x040006C7 RID: 1735
		public const bool DefaultReportBark = true;

		// Token: 0x040006C8 RID: 1736
		public const bool DefaultEnableTutorialHints = true;

		// Token: 0x040006C9 RID: 1737
		public const int DefaultKillFeedVisualType = 1;

		// Token: 0x040006CA RID: 1738
		public const int DefaultAutoTrackAttackedSettlements = 0;

		// Token: 0x040006CB RID: 1739
		public const bool DefaultReportPersonalDamage = true;

		// Token: 0x040006CC RID: 1740
		public const bool DefaultStopGameOnFocusLost = true;

		// Token: 0x040006CD RID: 1741
		public const bool DefaultSlowDownOnOrder = true;

		// Token: 0x040006CE RID: 1742
		public const bool DefaultReportExperience = true;

		// Token: 0x040006CF RID: 1743
		public const bool DefaultEnableDamageTakenVisuals = true;

		// Token: 0x040006D0 RID: 1744
		public const bool DefaultEnableVoiceChat = true;

		// Token: 0x040006D1 RID: 1745
		public const bool DefaultEnableDeathIcon = true;

		// Token: 0x040006D2 RID: 1746
		public const bool DefaultEnableNetworkAlertIcons = true;

		// Token: 0x040006D3 RID: 1747
		public const bool DefaultEnableVerticalAimCorrection = true;

		// Token: 0x040006D4 RID: 1748
		public const float DefaultZoomSensitivityModifier = 0.66666f;

		// Token: 0x040006D5 RID: 1749
		public const bool DefaultSingleplayerEnableChatBox = true;

		// Token: 0x040006D6 RID: 1750
		public const bool DefaultMultiplayerEnableChatBox = true;

		// Token: 0x040006D7 RID: 1751
		public const float DefaultChatBoxSizeX = 495f;

		// Token: 0x040006D8 RID: 1752
		public const float DefaultChatBoxSizeY = 340f;

		// Token: 0x040006D9 RID: 1753
		public const int DefaultCrosshairType = 0;

		// Token: 0x040006DA RID: 1754
		public const bool DefaultEnableGenericAvatars = false;

		// Token: 0x040006DB RID: 1755
		public const bool DefaultEnableGenericNames = false;

		// Token: 0x040006DC RID: 1756
		public const bool DefaultHideFullServers = false;

		// Token: 0x040006DD RID: 1757
		public const bool DefaultHideEmptyServers = false;

		// Token: 0x040006DE RID: 1758
		public const bool DefaultHidePasswordProtectedServers = false;

		// Token: 0x040006DF RID: 1759
		public const bool DefaultHideUnofficialServers = false;

		// Token: 0x040006E0 RID: 1760
		public const bool DefaultHideModuleIncompatibleServers = false;

		// Token: 0x040006E1 RID: 1761
		public const bool DefaultShowOnlyFavoriteServers = false;

		// Token: 0x040006E2 RID: 1762
		public const int DefaultOrderLayoutType = 0;

		// Token: 0x040006E3 RID: 1763
		public const bool DefaultHideBattleUI = false;

		// Token: 0x040006E4 RID: 1764
		public const int DefaultUnitSpawnPrioritization = 0;

		// Token: 0x040006E5 RID: 1765
		public const int DefaultOrderType = 0;

		// Token: 0x040006E6 RID: 1766
		public const bool DefaultLockTarget = false;

		// Token: 0x040006E7 RID: 1767
		private static string _language = BannerlordConfig.DefaultLanguage;

		// Token: 0x040006E8 RID: 1768
		private static string _voiceLanguage = BannerlordConfig.DefaultLanguage;

		// Token: 0x040006EE RID: 1774
		private static int _numberOfCorpses = 3;

		// Token: 0x040006F3 RID: 1779
		private static int _battleSize = 2;

		// Token: 0x040006FD RID: 1789
		private static int _autoSaveInterval = 30;

		// Token: 0x04000705 RID: 1797
		private static bool _stopGameOnFocusLost = true;

		// Token: 0x04000713 RID: 1811
		private static int _orderType = 0;

		// Token: 0x04000714 RID: 1812
		private static int _orderLayoutType = 0;

		// Token: 0x020004E8 RID: 1256
		private interface IConfigPropertyBoundChecker<T>
		{
		}

		// Token: 0x020004E9 RID: 1257
		private abstract class ConfigProperty : Attribute
		{
		}

		// Token: 0x020004EA RID: 1258
		private sealed class ConfigPropertyInt : BannerlordConfig.ConfigProperty
		{
			// Token: 0x06003BB2 RID: 15282 RVA: 0x000F0094 File Offset: 0x000EE294
			public ConfigPropertyInt(int[] possibleValues, bool isRange = false)
			{
				this._possibleValues = possibleValues;
				this._isRange = isRange;
				bool isRange2 = this._isRange;
			}

			// Token: 0x06003BB3 RID: 15283 RVA: 0x000F00B4 File Offset: 0x000EE2B4
			public bool IsValidValue(int value)
			{
				if (this._isRange)
				{
					return value >= this._possibleValues[0] && value <= this._possibleValues[1];
				}
				int[] possibleValues = this._possibleValues;
				for (int i = 0; i < possibleValues.Length; i++)
				{
					if (possibleValues[i] == value)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x04001C83 RID: 7299
			private int[] _possibleValues;

			// Token: 0x04001C84 RID: 7300
			private bool _isRange;
		}

		// Token: 0x020004EB RID: 1259
		private sealed class ConfigPropertyUnbounded : BannerlordConfig.ConfigProperty
		{
		}
	}
}
