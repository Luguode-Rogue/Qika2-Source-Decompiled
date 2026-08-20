using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200009A RID: 154
	[EngineClass("rglVideo_player_view")]
	public sealed class VideoPlayerView : View
	{
		// Token: 0x06000DDC RID: 3548 RVA: 0x0000FB7E File Offset: 0x0000DD7E
		internal VideoPlayerView(UIntPtr meshPointer) : base(meshPointer)
		{
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0000FB87 File Offset: 0x0000DD87
		public static VideoPlayerView CreateVideoPlayerView()
		{
			return EngineApplicationInterface.IVideoPlayerView.CreateVideoPlayerView();
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0000FB93 File Offset: 0x0000DD93
		public void PlayVideo(string videoFileName, string soundFileName, float framerate, bool looping)
		{
			EngineApplicationInterface.IVideoPlayerView.PlayVideo(base.Pointer, videoFileName, soundFileName, framerate, looping);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0000FBAA File Offset: 0x0000DDAA
		public void StopVideo()
		{
			EngineApplicationInterface.IVideoPlayerView.StopVideo(base.Pointer);
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0000FBBC File Offset: 0x0000DDBC
		public bool IsVideoFinished()
		{
			return EngineApplicationInterface.IVideoPlayerView.IsVideoFinished(base.Pointer);
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0000FBCE File Offset: 0x0000DDCE
		public void FinalizePlayer()
		{
			EngineApplicationInterface.IVideoPlayerView.Finalize(base.Pointer);
		}
	}
}
