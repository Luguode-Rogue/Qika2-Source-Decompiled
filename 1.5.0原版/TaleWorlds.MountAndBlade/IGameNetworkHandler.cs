using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F5 RID: 757
	public interface IGameNetworkHandler
	{
		// Token: 0x06002BBF RID: 11199
		void OnNewPlayerConnect(PlayerConnectionInfo playerConnectionInfo, NetworkCommunicator networkPeer);

		// Token: 0x06002BC0 RID: 11200
		void OnInitialize();

		// Token: 0x06002BC1 RID: 11201
		void OnPlayerConnectedToServer(NetworkCommunicator peer);

		// Token: 0x06002BC2 RID: 11202
		void OnPlayerDisconnectedFromServer(NetworkCommunicator peer);

		// Token: 0x06002BC3 RID: 11203
		void OnDisconnectedFromServer();

		// Token: 0x06002BC4 RID: 11204
		void OnStartMultiplayer();

		// Token: 0x06002BC5 RID: 11205
		void OnStartReplay();

		// Token: 0x06002BC6 RID: 11206
		void OnEndMultiplayer();

		// Token: 0x06002BC7 RID: 11207
		void OnEndReplay();

		// Token: 0x06002BC8 RID: 11208
		void OnHandleConsoleCommand(string command);
	}
}
