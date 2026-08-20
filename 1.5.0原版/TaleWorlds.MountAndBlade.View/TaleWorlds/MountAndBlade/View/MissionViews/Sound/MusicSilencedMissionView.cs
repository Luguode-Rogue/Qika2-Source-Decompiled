using System;

namespace TaleWorlds.MountAndBlade.View.MissionViews.Sound
{
	// Token: 0x02000086 RID: 134
	public class MusicSilencedMissionView : MissionView, IMusicHandler
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00026100 File Offset: 0x00024300
		bool IMusicHandler.IsPausable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00026103 File Offset: 0x00024303
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			MBMusicManager.Current.DeactivateCurrentMode();
			MBMusicManager.Current.OnSilencedMusicHandlerInit(this);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00026120 File Offset: 0x00024320
		public override void OnMissionScreenFinalize()
		{
			MBMusicManager.Current.OnSilencedMusicHandlerFinalize();
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0002612C File Offset: 0x0002432C
		void IMusicHandler.OnUpdated(float dt)
		{
		}
	}
}
