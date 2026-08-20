using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E2 RID: 482
	public class MBTestRun
	{
		// Token: 0x06001C95 RID: 7317 RVA: 0x00061E4C File Offset: 0x0006004C
		public static bool EnterEditMode()
		{
			return MBAPI.IMBTestRun.EnterEditMode();
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x00061E58 File Offset: 0x00060058
		public static bool NewScene()
		{
			return MBAPI.IMBTestRun.NewScene();
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00061E64 File Offset: 0x00060064
		public static bool LeaveEditMode()
		{
			return MBAPI.IMBTestRun.LeaveEditMode();
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x00061E70 File Offset: 0x00060070
		public static bool OpenScene(string sceneName)
		{
			return MBAPI.IMBTestRun.OpenScene(sceneName);
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00061E7D File Offset: 0x0006007D
		public static bool CloseScene()
		{
			return MBAPI.IMBTestRun.CloseScene();
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00061E89 File Offset: 0x00060089
		public static bool SaveScene()
		{
			return false;
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00061E8C File Offset: 0x0006008C
		public static bool OpenDefaultScene()
		{
			return false;
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00061E8F File Offset: 0x0006008F
		public static int GetFPS()
		{
			return MBAPI.IMBTestRun.GetFPS();
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x00061E9B File Offset: 0x0006009B
		public static void StartMission()
		{
			MBAPI.IMBTestRun.StartMission();
		}
	}
}
