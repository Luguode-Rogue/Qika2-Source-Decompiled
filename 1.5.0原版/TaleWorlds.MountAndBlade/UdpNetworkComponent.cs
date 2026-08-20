using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000327 RID: 807
	public abstract class UdpNetworkComponent : IUdpNetworkHandler
	{
		// Token: 0x06002E01 RID: 11777 RVA: 0x000B22B0 File Offset: 0x000B04B0
		protected UdpNetworkComponent()
		{
			this._missionNetworkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegistererContainer();
			this.AddRemoveMessageHandlers(this._missionNetworkMessageHandlerRegisterer);
			this._missionNetworkMessageHandlerRegisterer.RegisterMessages();
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000B22DA File Offset: 0x000B04DA
		protected virtual void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x000B22DC File Offset: 0x000B04DC
		public virtual void OnUdpNetworkHandlerClose()
		{
			GameNetwork.NetworkMessageHandlerRegistererContainer missionNetworkMessageHandlerRegisterer = this._missionNetworkMessageHandlerRegisterer;
			if (missionNetworkMessageHandlerRegisterer != null)
			{
				missionNetworkMessageHandlerRegisterer.UnregisterMessages();
			}
			GameNetwork.NetworkComponents.Remove(this);
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000B22FB File Offset: 0x000B04FB
		public virtual void OnUdpNetworkHandlerTick(float dt)
		{
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000B22FD File Offset: 0x000B04FD
		public virtual void HandleNewClientConnect(PlayerConnectionInfo clientConnectionInfo)
		{
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000B22FF File Offset: 0x000B04FF
		public virtual void HandleEarlyNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000B2301 File Offset: 0x000B0501
		public virtual void HandleNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000B2303 File Offset: 0x000B0503
		public virtual void HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x000B2305 File Offset: 0x000B0505
		public virtual void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x000B2307 File Offset: 0x000B0507
		public virtual void HandleLateNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000B2309 File Offset: 0x000B0509
		public virtual void OnEveryoneUnSynchronized()
		{
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000B230B File Offset: 0x000B050B
		public void HandleEarlyPlayerDisconnect(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000B230D File Offset: 0x000B050D
		public virtual void HandlePlayerDisconnect(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000B230F File Offset: 0x000B050F
		public virtual void OnPlayerDisconnectedFromServer(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x000B2311 File Offset: 0x000B0511
		public virtual void OnDisconnectedFromServer()
		{
		}

		// Token: 0x04001226 RID: 4646
		private GameNetwork.NetworkMessageHandlerRegistererContainer _missionNetworkMessageHandlerRegisterer;
	}
}
