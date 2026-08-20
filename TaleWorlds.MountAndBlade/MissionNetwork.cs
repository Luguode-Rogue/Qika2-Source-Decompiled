using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A0 RID: 672
	public abstract class MissionNetwork : MissionLogic, IUdpNetworkHandler
	{
		// Token: 0x0600254B RID: 9547 RVA: 0x000889C8 File Offset: 0x00086BC8
		public override void OnAfterMissionCreated()
		{
			this._missionNetworkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegistererContainer();
			this.AddRemoveMessageHandlers(this._missionNetworkMessageHandlerRegisterer);
			this._missionNetworkMessageHandlerRegisterer.RegisterMessages();
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x000889EC File Offset: 0x00086BEC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			GameNetwork.AddNetworkHandler(this);
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x000889FA File Offset: 0x00086BFA
		public override void OnRemoveBehavior()
		{
			GameNetwork.RemoveNetworkHandler(this);
			base.OnRemoveBehavior();
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x00088A08 File Offset: 0x00086C08
		protected virtual void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x00088A0A File Offset: 0x00086C0A
		public virtual void OnPlayerConnectedToServer(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x00088A0C File Offset: 0x00086C0C
		public virtual void OnPlayerDisconnectedFromServer(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x00088A0E File Offset: 0x00086C0E
		void IUdpNetworkHandler.OnUdpNetworkHandlerTick(float dt)
		{
			this.OnUdpNetworkHandlerTick();
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x00088A16 File Offset: 0x00086C16
		void IUdpNetworkHandler.OnUdpNetworkHandlerClose()
		{
			this.OnUdpNetworkHandlerClose();
			GameNetwork.NetworkMessageHandlerRegistererContainer missionNetworkMessageHandlerRegisterer = this._missionNetworkMessageHandlerRegisterer;
			if (missionNetworkMessageHandlerRegisterer == null)
			{
				return;
			}
			missionNetworkMessageHandlerRegisterer.UnregisterMessages();
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00088A2E File Offset: 0x00086C2E
		void IUdpNetworkHandler.HandleNewClientConnect(PlayerConnectionInfo clientConnectionInfo)
		{
			this.HandleNewClientConnect(clientConnectionInfo);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x00088A37 File Offset: 0x00086C37
		void IUdpNetworkHandler.HandleEarlyNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
			this.HandleEarlyNewClientAfterLoadingFinished(networkPeer);
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x00088A40 File Offset: 0x00086C40
		void IUdpNetworkHandler.HandleNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
			this.HandleNewClientAfterLoadingFinished(networkPeer);
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x00088A49 File Offset: 0x00086C49
		void IUdpNetworkHandler.HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
			this.HandleLateNewClientAfterLoadingFinished(networkPeer);
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x00088A52 File Offset: 0x00086C52
		void IUdpNetworkHandler.HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			this.HandleNewClientAfterSynchronized(networkPeer);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x00088A5B File Offset: 0x00086C5B
		void IUdpNetworkHandler.HandleLateNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			this.HandleLateNewClientAfterSynchronized(networkPeer);
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x00088A64 File Offset: 0x00086C64
		void IUdpNetworkHandler.HandleEarlyPlayerDisconnect(NetworkCommunicator networkPeer)
		{
			this.HandleEarlyPlayerDisconnect(networkPeer);
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x00088A6D File Offset: 0x00086C6D
		void IUdpNetworkHandler.HandlePlayerDisconnect(NetworkCommunicator networkPeer)
		{
			this.HandlePlayerDisconnect(networkPeer);
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x00088A76 File Offset: 0x00086C76
		void IUdpNetworkHandler.OnEveryoneUnSynchronized()
		{
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x00088A78 File Offset: 0x00086C78
		void IUdpNetworkHandler.OnPlayerDisconnectedFromServer(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x00088A7A File Offset: 0x00086C7A
		void IUdpNetworkHandler.OnDisconnectedFromServer()
		{
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x00088A7C File Offset: 0x00086C7C
		protected virtual void OnUdpNetworkHandlerTick()
		{
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x00088A7E File Offset: 0x00086C7E
		protected virtual void OnUdpNetworkHandlerClose()
		{
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x00088A80 File Offset: 0x00086C80
		protected virtual void HandleNewClientConnect(PlayerConnectionInfo clientConnectionInfo)
		{
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x00088A82 File Offset: 0x00086C82
		protected virtual void HandleEarlyNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x00088A84 File Offset: 0x00086C84
		protected virtual void HandleNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x00088A86 File Offset: 0x00086C86
		protected virtual void HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x00088A88 File Offset: 0x00086C88
		protected virtual void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x00088A8A File Offset: 0x00086C8A
		protected virtual void HandleLateNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x00088A8C File Offset: 0x00086C8C
		protected virtual void HandleEarlyPlayerDisconnect(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x00088A8E File Offset: 0x00086C8E
		protected virtual void HandlePlayerDisconnect(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x04000E7C RID: 3708
		private GameNetwork.NetworkMessageHandlerRegistererContainer _missionNetworkMessageHandlerRegisterer;
	}
}
