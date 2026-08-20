using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A9 RID: 681
	public class MissionCommunityClientComponent : MissionLobbyComponent
	{
		// Token: 0x060025C8 RID: 9672 RVA: 0x000893F4 File Offset: 0x000875F4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._communityClient = NetworkMain.CommunityClient;
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x00089407 File Offset: 0x00087607
		public void SetServerEndingBeforeClientLoaded(bool isServerEndingBeforeClientLoaded)
		{
			this._isServerEndedBeforeClientLoaded = isServerEndingBeforeClientLoaded;
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00089410 File Offset: 0x00087610
		public override void QuitMission()
		{
			base.QuitMission();
			if (!this._isServerEndedBeforeClientLoaded && base.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Ending && this._communityClient.IsInGame)
			{
				this._communityClient.QuitFromGame();
			}
		}

		// Token: 0x04000E8D RID: 3725
		private CommunityClient _communityClient;

		// Token: 0x04000E8E RID: 3726
		private bool _isServerEndedBeforeClientLoaded;
	}
}
