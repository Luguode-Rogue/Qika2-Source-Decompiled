using System;

namespace TaleWorlds.Engine
{
	// Token: 0x0200006E RID: 110
	public class Music
	{
		// Token: 0x06000A46 RID: 2630 RVA: 0x0000A6B1 File Offset: 0x000088B1
		public static int GetFreeMusicChannelIndex()
		{
			return EngineApplicationInterface.IMusic.GetFreeMusicChannelIndex();
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0000A6BD File Offset: 0x000088BD
		public static void LoadClip(int index, string pathToClip)
		{
			EngineApplicationInterface.IMusic.LoadClip(index, pathToClip);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0000A6CB File Offset: 0x000088CB
		public static void UnloadClip(int index)
		{
			EngineApplicationInterface.IMusic.UnloadClip(index);
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0000A6D8 File Offset: 0x000088D8
		public static bool IsClipLoaded(int index)
		{
			return EngineApplicationInterface.IMusic.IsClipLoaded(index);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0000A6E5 File Offset: 0x000088E5
		public static void PlayMusic(int index)
		{
			EngineApplicationInterface.IMusic.PlayMusic(index);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0000A6F2 File Offset: 0x000088F2
		public static void PlayDelayed(int index, int deltaMilliseconds)
		{
			EngineApplicationInterface.IMusic.PlayDelayed(index, deltaMilliseconds);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0000A700 File Offset: 0x00008900
		public static bool IsMusicPlaying(int index)
		{
			return EngineApplicationInterface.IMusic.IsMusicPlaying(index);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0000A70D File Offset: 0x0000890D
		public static void PauseMusic(int index)
		{
			EngineApplicationInterface.IMusic.PauseMusic(index);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0000A71A File Offset: 0x0000891A
		public static void StopMusic(int index)
		{
			EngineApplicationInterface.IMusic.StopMusic(index);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0000A727 File Offset: 0x00008927
		public static void SetVolume(int index, float volume)
		{
			EngineApplicationInterface.IMusic.SetVolume(index, volume);
		}
	}
}
