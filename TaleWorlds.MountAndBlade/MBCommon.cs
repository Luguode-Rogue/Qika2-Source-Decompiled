using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001C4 RID: 452
	public class MBCommon
	{
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001B60 RID: 7008 RVA: 0x00060121 File Offset: 0x0005E321
		// (set) Token: 0x06001B61 RID: 7009 RVA: 0x00060128 File Offset: 0x0005E328
		public static MBCommon.GameType CurrentGameType
		{
			get
			{
				return MBCommon._currentGameType;
			}
			set
			{
				MBCommon._currentGameType = value;
				MBAPI.IMBWorld.SetGameType((int)value);
			}
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0006013B File Offset: 0x0005E33B
		public static void PauseGameEngine()
		{
			MBCommon.IsPaused = true;
			MBAPI.IMBWorld.PauseGame();
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0006014D File Offset: 0x0005E34D
		public static void UnPauseGameEngine()
		{
			MBCommon.IsPaused = false;
			MBAPI.IMBWorld.UnpauseGame();
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0006015F File Offset: 0x0005E35F
		public static float GetApplicationTime()
		{
			return MBAPI.IMBWorld.GetGlobalTime(MBCommon.TimeType.Application);
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0006016C File Offset: 0x0005E36C
		public static float GetTotalMissionTime()
		{
			return MBAPI.IMBWorld.GetGlobalTime(MBCommon.TimeType.Mission);
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00060179 File Offset: 0x0005E379
		public static bool IsDebugMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x0006017C File Offset: 0x0005E37C
		public static void FixSkeletons()
		{
			MBAPI.IMBWorld.FixSkeletons();
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x00060188 File Offset: 0x0005E388
		// (set) Token: 0x06001B69 RID: 7017 RVA: 0x0006018F File Offset: 0x0005E38F
		public static bool IsPaused { get; private set; }

		// Token: 0x06001B6A RID: 7018 RVA: 0x00060197 File Offset: 0x0005E397
		public static void CheckResourceModifications()
		{
			MBAPI.IMBWorld.CheckResourceModifications();
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x000601A4 File Offset: 0x0005E3A4
		public static int Hash(int i, object o)
		{
			return (i * 397 ^ o.GetHashCode()).ToString().GetHashCode();
		}

		// Token: 0x04000915 RID: 2325
		private static MBCommon.GameType _currentGameType;

		// Token: 0x0200050B RID: 1291
		public enum GameType
		{
			// Token: 0x04001CF7 RID: 7415
			Single,
			// Token: 0x04001CF8 RID: 7416
			MultiClient,
			// Token: 0x04001CF9 RID: 7417
			MultiServer,
			// Token: 0x04001CFA RID: 7418
			MultiClientServer,
			// Token: 0x04001CFB RID: 7419
			SingleReplay,
			// Token: 0x04001CFC RID: 7420
			SingleRecord
		}

		// Token: 0x0200050C RID: 1292
		[EngineStruct("rglTimer_type", false, null)]
		public enum TimeType
		{
			// Token: 0x04001CFE RID: 7422
			[CustomEngineStructMemberData("Real_timer")]
			Application,
			// Token: 0x04001CFF RID: 7423
			[CustomEngineStructMemberData("Tactical_timer")]
			Mission
		}
	}
}
