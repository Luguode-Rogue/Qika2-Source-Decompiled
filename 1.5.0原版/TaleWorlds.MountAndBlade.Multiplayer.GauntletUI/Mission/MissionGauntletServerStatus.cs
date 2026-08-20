using System;
using NetworkMessages.FromServer;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.Multiplayer.View.MissionViews;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TaleWorlds.MountAndBlade.Multiplayer.GauntletUI.Mission
{
	// Token: 0x0200001A RID: 26
	[OverrideView(typeof(MissionMultiplayerServerStatusUIHandler))]
	public class MissionGauntletServerStatus : MissionView
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000123 RID: 291 RVA: 0x000075B7 File Offset: 0x000057B7
		private bool IsOptionEnabled
		{
			get
			{
				return BannerlordConfig.EnableNetworkAlertIcons;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000075C0 File Offset: 0x000057C0
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._dataSource = new MultiplayerMissionServerStatusVM();
			this._gauntletLayer = new GauntletLayer("MultiplayerServerStatus", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("MultiplayerServerStatus", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
			NetworkCommunicator.OnPeerAveragePingUpdated += this.OnPeerPingUpdated;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000762E File Offset: 0x0000582E
		private void OnPeerPingUpdated(NetworkCommunicator obj)
		{
			if (this.IsOptionEnabled && obj.IsMine)
			{
				this._dataSource.UpdatePeerPing(obj.AveragePingInMilliseconds);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007654 File Offset: 0x00005854
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (this.IsOptionEnabled && GameNetwork.IsClient && GameNetwork.IsMyPeerReady)
			{
				this._dataSource.UpdatePacketLossRatio((GameNetwork.MyPeer != null) ? ((float)GameNetwork.MyPeer.AverageLossPercent) : 0f);
				MultiplayerMissionServerStatusVM dataSource = this._dataSource;
				NetworkCommunicator myPeer = GameNetwork.MyPeer;
				dataSource.UpdateServerPerformanceState((myPeer != null) ? myPeer.ServerPerformanceProblemState : ServerPerformanceState.High);
				return;
			}
			this._dataSource.ResetStates();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000076CA File Offset: 0x000058CA
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			NetworkCommunicator.OnPeerAveragePingUpdated -= this.OnPeerPingUpdated;
		}

		// Token: 0x0400007D RID: 125
		private MultiplayerMissionServerStatusVM _dataSource;

		// Token: 0x0400007E RID: 126
		private GauntletLayer _gauntletLayer;
	}
}
