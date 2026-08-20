using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000033 RID: 51
	[ApplicationInterfaceBase]
	internal interface IVideoPlayerView
	{
		// Token: 0x06000543 RID: 1347
		[EngineMethod("create_video_player_view", false, null, false)]
		VideoPlayerView CreateVideoPlayerView();

		// Token: 0x06000544 RID: 1348
		[EngineMethod("play_video", false, null, false)]
		void PlayVideo(UIntPtr pointer, string videoFileName, string soundFileName, float framerate, bool looping);

		// Token: 0x06000545 RID: 1349
		[EngineMethod("stop_video", false, null, false)]
		void StopVideo(UIntPtr pointer);

		// Token: 0x06000546 RID: 1350
		[EngineMethod("is_video_finished", false, null, false)]
		bool IsVideoFinished(UIntPtr pointer);

		// Token: 0x06000547 RID: 1351
		[EngineMethod("finalize", false, null, false)]
		void Finalize(UIntPtr pointer);
	}
}
