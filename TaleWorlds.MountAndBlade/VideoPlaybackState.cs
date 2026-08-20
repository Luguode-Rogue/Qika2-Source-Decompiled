using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000249 RID: 585
	public class VideoPlaybackState : GameState
	{
		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x00077667 File Offset: 0x00075867
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x0007766F File Offset: 0x0007586F
		public string VideoPath { get; private set; }

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x00077678 File Offset: 0x00075878
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x00077680 File Offset: 0x00075880
		public string AudioPath { get; private set; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x00077689 File Offset: 0x00075889
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x00077691 File Offset: 0x00075891
		public float FrameRate { get; private set; }

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x0007769A File Offset: 0x0007589A
		// (set) Token: 0x060021DF RID: 8671 RVA: 0x000776A2 File Offset: 0x000758A2
		public string SubtitleFileBasePath { get; private set; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x000776AB File Offset: 0x000758AB
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x000776B3 File Offset: 0x000758B3
		public bool CanUserSkip { get; private set; }

		// Token: 0x060021E2 RID: 8674 RVA: 0x000776BC File Offset: 0x000758BC
		public void SetStartingParameters(string videoPath, string audioPath, string subtitleFileBasePath, float frameRate = 30f, bool canUserSkip = true)
		{
			this.VideoPath = videoPath;
			this.AudioPath = audioPath;
			this.FrameRate = frameRate;
			this.SubtitleFileBasePath = subtitleFileBasePath;
			this.CanUserSkip = canUserSkip;
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x000776E3 File Offset: 0x000758E3
		public void SetOnVideoFinisedDelegate(Action onVideoFinised)
		{
			this._onVideoFinised = onVideoFinised;
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x000776EC File Offset: 0x000758EC
		public void OnVideoStarted()
		{
			MBMusicManager.Current.DeactivateCurrentMode();
			MBMusicManager.Current.PauseMusicManagerSystem();
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x00077702 File Offset: 0x00075902
		public void OnVideoFinished()
		{
			MBMusicManager.Current.UnpauseMusicManagerSystem();
			Action onVideoFinised = this._onVideoFinised;
			if (onVideoFinised == null)
			{
				return;
			}
			onVideoFinised();
		}

		// Token: 0x04000CFF RID: 3327
		private Action _onVideoFinised;
	}
}
