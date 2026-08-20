using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D5 RID: 469
	public static class MusicParameters
	{
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x0006139A File Offset: 0x0005F59A
		public static int SmallBattleTreshold
		{
			get
			{
				return (int)MusicParameters._parameters[0];
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001C15 RID: 7189 RVA: 0x000613A4 File Offset: 0x0005F5A4
		public static int MediumBattleTreshold
		{
			get
			{
				return (int)MusicParameters._parameters[1];
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000613AE File Offset: 0x0005F5AE
		public static int LargeBattleTreshold
		{
			get
			{
				return (int)MusicParameters._parameters[2];
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x000613B8 File Offset: 0x0005F5B8
		public static float SmallBattleDistanceTreshold
		{
			get
			{
				return MusicParameters._parameters[3];
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000613C1 File Offset: 0x0005F5C1
		public static float MediumBattleDistanceTreshold
		{
			get
			{
				return MusicParameters._parameters[4];
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x000613CA File Offset: 0x0005F5CA
		public static float LargeBattleDistanceTreshold
		{
			get
			{
				return MusicParameters._parameters[5];
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x000613D3 File Offset: 0x0005F5D3
		public static float MaxBattleDistanceTreshold
		{
			get
			{
				return MusicParameters._parameters[6];
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x000613DC File Offset: 0x0005F5DC
		public static float MinIntensity
		{
			get
			{
				return MusicParameters._parameters[7];
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x000613E5 File Offset: 0x0005F5E5
		public static float DefaultStartIntensity
		{
			get
			{
				return MusicParameters._parameters[8];
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x000613EE File Offset: 0x0005F5EE
		public static float PlayerChargeEffectMultiplierOnIntensity
		{
			get
			{
				return MusicParameters._parameters[9];
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x000613F8 File Offset: 0x0005F5F8
		public static float BattleSizeEffectOnStartIntensity
		{
			get
			{
				return MusicParameters._parameters[10];
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x00061402 File Offset: 0x0005F602
		public static float RandomEffectMultiplierOnStartIntensity
		{
			get
			{
				return MusicParameters._parameters[11];
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x0006140C File Offset: 0x0005F60C
		public static float FriendlyTroopDeadEffectOnIntensity
		{
			get
			{
				return MusicParameters._parameters[12];
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x00061416 File Offset: 0x0005F616
		public static float EnemyTroopDeadEffectOnIntensity
		{
			get
			{
				return MusicParameters._parameters[13];
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00061420 File Offset: 0x0005F620
		public static float PlayerTroopDeadEffectMultiplierOnIntensity
		{
			get
			{
				return MusicParameters._parameters[14];
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x0006142A File Offset: 0x0005F62A
		public static float BattleRatioTresholdOnIntensity
		{
			get
			{
				return MusicParameters._parameters[15];
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x00061434 File Offset: 0x0005F634
		public static float BattleTurnsOneSideCooldown
		{
			get
			{
				return MusicParameters._parameters[16];
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x0006143E File Offset: 0x0005F63E
		public static float CampaignDarkModeThreshold
		{
			get
			{
				return MusicParameters._parameters[17];
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x00061448 File Offset: 0x0005F648
		public static void LoadFromXml()
		{
			MusicParameters._parameters = new float[18];
			string path = ModuleHelper.GetModuleFullPath("Native") + "ModuleData/music_parameters.xml";
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(path);
			string xml = streamReader.ReadToEnd();
			xmlDocument.LoadXml(xml);
			streamReader.Close();
			foreach (object obj in xmlDocument.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name == "music_parameters")
				{
					using (IEnumerator enumerator2 = xmlNode.ChildNodes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							XmlNode xmlNode2 = (XmlNode)obj2;
							if (xmlNode2.NodeType == XmlNodeType.Element)
							{
								MusicParameters.MusicParametersEnum musicParametersEnum = (MusicParameters.MusicParametersEnum)Enum.Parse(typeof(MusicParameters.MusicParametersEnum), xmlNode2.Attributes["id"].Value);
								float num = float.Parse(xmlNode2.Attributes["value"].Value, CultureInfo.InvariantCulture);
								MusicParameters._parameters[(int)musicParametersEnum] = num;
							}
						}
						break;
					}
				}
			}
			Debug.Print("MusicParameters have been resetted.", 0, Debug.DebugColor.Green, 281474976710656UL);
		}

		// Token: 0x0400096F RID: 2415
		private static float[] _parameters;

		// Token: 0x04000970 RID: 2416
		public const float ZeroIntensity = 0f;

		// Token: 0x0200050F RID: 1295
		private enum MusicParametersEnum
		{
			// Token: 0x04001D04 RID: 7428
			SmallBattleTreshold,
			// Token: 0x04001D05 RID: 7429
			MediumBattleTreshold,
			// Token: 0x04001D06 RID: 7430
			LargeBattleTreshold,
			// Token: 0x04001D07 RID: 7431
			SmallBattleDistanceTreshold,
			// Token: 0x04001D08 RID: 7432
			MediumBattleDistanceTreshold,
			// Token: 0x04001D09 RID: 7433
			LargeBattleDistanceTreshold,
			// Token: 0x04001D0A RID: 7434
			MaxBattleDistanceTreshold,
			// Token: 0x04001D0B RID: 7435
			MinIntensity,
			// Token: 0x04001D0C RID: 7436
			DefaultStartIntensity,
			// Token: 0x04001D0D RID: 7437
			PlayerChargeEffectMultiplierOnIntensity,
			// Token: 0x04001D0E RID: 7438
			BattleSizeEffectOnStartIntensity,
			// Token: 0x04001D0F RID: 7439
			RandomEffectMultiplierOnStartIntensity,
			// Token: 0x04001D10 RID: 7440
			FriendlyTroopDeadEffectOnIntensity,
			// Token: 0x04001D11 RID: 7441
			EnemyTroopDeadEffectOnIntensity,
			// Token: 0x04001D12 RID: 7442
			PlayerTroopDeadEffectMultiplierOnIntensity,
			// Token: 0x04001D13 RID: 7443
			BattleRatioTresholdOnIntensity,
			// Token: 0x04001D14 RID: 7444
			BattleTurnsOneSideCooldown,
			// Token: 0x04001D15 RID: 7445
			CampaignDarkModeThreshold,
			// Token: 0x04001D16 RID: 7446
			Count
		}
	}
}
