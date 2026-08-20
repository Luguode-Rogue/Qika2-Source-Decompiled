using System;
using System.Threading.Tasks;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000120 RID: 288
	public interface ICustomBattleServerSessionHandler
	{
		// Token: 0x0600066E RID: 1646
		void OnConnected();

		// Token: 0x0600066F RID: 1647
		void OnCantConnect();

		// Token: 0x06000670 RID: 1648
		void OnDisconnected();

		// Token: 0x06000671 RID: 1649
		void OnStateChanged(CustomBattleServer.State state);

		// Token: 0x06000672 RID: 1650
		void OnSuccessfulGameRegister();

		// Token: 0x06000673 RID: 1651
		Task<PlayerJoinGameResponseDataFromHost[]> OnClientWantsToConnectCustomGame(PlayerJoinGameData[] playerJoinData);

		// Token: 0x06000674 RID: 1652
		void OnClientQuitFromCustomGame(PlayerId playerId);

		// Token: 0x06000675 RID: 1653
		void OnGameFinished();

		// Token: 0x06000676 RID: 1654
		void OnChatFilterListsReceived(string[] profanityList, string[] allowList);

		// Token: 0x06000677 RID: 1655
		void OnPlayerKickRequested(PlayerId playerID, bool isBanning);
	}
}
