using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200038C RID: 908
	public interface IScreenFadeHandler
	{
		// Token: 0x0600345A RID: 13402
		void BeginFadeOutAndIn(float fadeOutDuration = 0.5f, float blackOutDuration = 0.5f, float fadeInDuration = 0.5f);

		// Token: 0x0600345B RID: 13403
		void BeginFadeOut(float fadeOutDuration = 0.5f);

		// Token: 0x0600345C RID: 13404
		void BeginFadeIn(float fadeInDuration = 0.5f);

		// Token: 0x0600345D RID: 13405
		ScreenFadeController.ScreenFadeState GetScreenFadeState();
	}
}
