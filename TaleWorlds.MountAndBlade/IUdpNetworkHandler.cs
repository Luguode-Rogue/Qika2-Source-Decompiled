using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000328 RID: 808
	public interface IUdpNetworkHandler
	{
		// Token: 0x06002E10 RID: 11792
		void OnUdpNetworkHandlerClose();

		// Token: 0x06002E11 RID: 11793
		void OnUdpNetworkHandlerTick(float dt);

		// Token: 0x06002E12 RID: 11794
		void HandleNewClientConnect(PlayerConnectionInfo clientConnectionInfo);

		// Token: 0x06002E13 RID: 11795
		void HandleEarlyNewClientAfterLoadingFinished(NetworkCommunicator networkPeer);

		// Token: 0x06002E14 RID: 11796
		void HandleNewClientAfterLoadingFinished(NetworkCommunicator networkPeer);

		// Token: 0x06002E15 RID: 11797
		void HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer);

		// Token: 0x06002E16 RID: 11798
		void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer);

		// Token: 0x06002E17 RID: 11799
		void HandleLateNewClientAfterSynchronized(NetworkCommunicator networkPeer);

		// Token: 0x06002E18 RID: 11800
		void HandleEarlyPlayerDisconnect(NetworkCommunicator networkPeer);

		// Token: 0x06002E19 RID: 11801
		void HandlePlayerDisconnect(NetworkCommunicator networkPeer);

		// Token: 0x06002E1A RID: 11802
		void OnPlayerDisconnectedFromServer(NetworkCommunicator networkPeer);

		// Token: 0x06002E1B RID: 11803
		void OnDisconnectedFromServer();

		// Token: 0x06002E1C RID: 11804
		void OnEveryoneUnSynchronized();
	}
}
