using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200038B RID: 907
	public static class ScreenFadeController
	{
		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06003452 RID: 13394 RVA: 0x000D8564 File Offset: 0x000D6764
		public static bool IsFadeActive
		{
			get
			{
				return ScreenFadeController._handler != null && ScreenFadeController._handler.GetScreenFadeState() > ScreenFadeController.ScreenFadeState.None;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x000D857C File Offset: 0x000D677C
		public static bool IsFadingOut
		{
			get
			{
				return ScreenFadeController._handler != null && ScreenFadeController._handler.GetScreenFadeState() == ScreenFadeController.ScreenFadeState.FadingOut;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06003454 RID: 13396 RVA: 0x000D8594 File Offset: 0x000D6794
		public static bool IsFadingIn
		{
			get
			{
				return ScreenFadeController._handler != null && ScreenFadeController._handler.GetScreenFadeState() == ScreenFadeController.ScreenFadeState.FadingIn;
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x000D85AC File Offset: 0x000D67AC
		public static bool IsFadedOut
		{
			get
			{
				return ScreenFadeController._handler != null && ScreenFadeController._handler.GetScreenFadeState() == ScreenFadeController.ScreenFadeState.FadedOut;
			}
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x000D85C4 File Offset: 0x000D67C4
		public static void RegisterHandler(IScreenFadeHandler handler)
		{
			if (ScreenFadeController._handler == null)
			{
				ScreenFadeController._handler = handler;
				return;
			}
			Debug.FailedAssert("ScreenFade handler already registered!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\ScreenFadeController.cs", "RegisterHandler", 30);
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x000D85EA File Offset: 0x000D67EA
		public static void BeginFadeOutAndIn(float fadeOutDuration = 0.5f, float blackOutDuration = 0.5f, float fadeInDuration = 0.5f)
		{
			IScreenFadeHandler handler = ScreenFadeController._handler;
			if (handler == null)
			{
				return;
			}
			handler.BeginFadeOutAndIn(fadeOutDuration, blackOutDuration, fadeInDuration);
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000D85FE File Offset: 0x000D67FE
		public static void BeginFadeOut(float fadeOutDuration = 0.5f)
		{
			IScreenFadeHandler handler = ScreenFadeController._handler;
			if (handler == null)
			{
				return;
			}
			handler.BeginFadeOut(fadeOutDuration);
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000D8610 File Offset: 0x000D6810
		public static void BeginFadeIn(float fadeInDuration = 0.5f)
		{
			IScreenFadeHandler handler = ScreenFadeController._handler;
			if (handler == null)
			{
				return;
			}
			handler.BeginFadeIn(fadeInDuration);
		}

		// Token: 0x0400161C RID: 5660
		private static IScreenFadeHandler _handler;

		// Token: 0x02000664 RID: 1636
		public enum ScreenFadeState
		{
			// Token: 0x040021E2 RID: 8674
			None,
			// Token: 0x040021E3 RID: 8675
			FadingOut,
			// Token: 0x040021E4 RID: 8676
			FadedOut,
			// Token: 0x040021E5 RID: 8677
			FadingIn
		}
	}
}
