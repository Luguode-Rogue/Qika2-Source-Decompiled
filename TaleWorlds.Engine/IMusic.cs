using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200003E RID: 62
	[ApplicationInterfaceBase]
	internal interface IMusic
	{
		// Token: 0x0600064E RID: 1614
		[EngineMethod("get_free_music_channel_index", false, null, false)]
		int GetFreeMusicChannelIndex();

		// Token: 0x0600064F RID: 1615
		[EngineMethod("load_clip", false, null, false)]
		void LoadClip(int index, string pathToClip);

		// Token: 0x06000650 RID: 1616
		[EngineMethod("unload_clip", false, null, false)]
		void UnloadClip(int index);

		// Token: 0x06000651 RID: 1617
		[EngineMethod("is_clip_loaded", false, null, false)]
		bool IsClipLoaded(int index);

		// Token: 0x06000652 RID: 1618
		[EngineMethod("play_music", false, null, false)]
		void PlayMusic(int index);

		// Token: 0x06000653 RID: 1619
		[EngineMethod("play_delayed", false, null, false)]
		void PlayDelayed(int index, int delayMilliseconds);

		// Token: 0x06000654 RID: 1620
		[EngineMethod("is_music_playing", false, null, false)]
		bool IsMusicPlaying(int index);

		// Token: 0x06000655 RID: 1621
		[EngineMethod("pause_music", false, null, false)]
		void PauseMusic(int index);

		// Token: 0x06000656 RID: 1622
		[EngineMethod("stop_music", false, null, false)]
		void StopMusic(int index);

		// Token: 0x06000657 RID: 1623
		[EngineMethod("set_volume", false, null, false)]
		void SetVolume(int index, float volume);
	}
}
