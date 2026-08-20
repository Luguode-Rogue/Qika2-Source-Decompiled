using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000056 RID: 86
	public static class LoadingWindow
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00006FCC File Offset: 0x000051CC
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00006FD3 File Offset: 0x000051D3
		public static bool IsLoadingWindowActive { get; private set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00006FDB File Offset: 0x000051DB
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00006FE2 File Offset: 0x000051E2
		public static ILoadingWindowManager LoadingWindowManager { get; private set; }

		// Token: 0x060008C4 RID: 2244 RVA: 0x00006FEC File Offset: 0x000051EC
		public static void InitializeWith<T>() where T : class, ILoadingWindowManager, new()
		{
			LoadingWindow.Destroy();
			LoadingWindow.LoadingWindowManager = Activator.CreateInstance<T>();
			LoadingWindow.LoadingWindowManager.Initialize();
			if (LoadingWindow.IsLoadingWindowActive)
			{
				LoadingWindow.LoadingWindowManager.EnableLoadingWindow();
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0000701D File Offset: 0x0000521D
		public static void Destroy()
		{
			ILoadingWindowManager loadingWindowManager = LoadingWindow.LoadingWindowManager;
			if (loadingWindowManager != null)
			{
				loadingWindowManager.DisableLoadingWindow();
			}
			ILoadingWindowManager loadingWindowManager2 = LoadingWindow.LoadingWindowManager;
			if (loadingWindowManager2 != null)
			{
				loadingWindowManager2.Destroy();
			}
			LoadingWindow.LoadingWindowManager = null;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00007045 File Offset: 0x00005245
		public static void DisableGlobalLoadingWindow()
		{
			if (LoadingWindow.LoadingWindowManager == null)
			{
				return;
			}
			if (LoadingWindow.IsLoadingWindowActive)
			{
				LoadingWindow.LoadingWindowManager.DisableLoadingWindow();
				Utilities.DisableGlobalLoadingWindow();
				Utilities.OnLoadingWindowDisabled();
			}
			LoadingWindow.IsLoadingWindowActive = false;
			Utilities.DebugSetGlobalLoadingWindowState(false);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00007076 File Offset: 0x00005276
		public static void EnableGlobalLoadingWindow()
		{
			if (LoadingWindow.LoadingWindowManager == null)
			{
				return;
			}
			LoadingWindow.IsLoadingWindowActive = true;
			Utilities.DebugSetGlobalLoadingWindowState(true);
			if (LoadingWindow.IsLoadingWindowActive)
			{
				LoadingWindow.LoadingWindowManager.EnableLoadingWindow();
				Utilities.OnLoadingWindowEnabled();
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000070A2 File Offset: 0x000052A2
		public static void SetCurrentModeIsMultiplayer(bool isMultiplayer)
		{
			ILoadingWindowManager loadingWindowManager = LoadingWindow.LoadingWindowManager;
			if (loadingWindowManager == null)
			{
				return;
			}
			loadingWindowManager.SetCurrentModeIsMultiplayer(isMultiplayer);
		}
	}
}
