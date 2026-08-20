using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200011F RID: 287
	public interface IBattleServerSessionHandler
	{
		// Token: 0x06000666 RID: 1638
		void OnConnected();

		// Token: 0x06000667 RID: 1639
		void OnCantConnect();

		// Token: 0x06000668 RID: 1640
		void OnDisconnected();

		// Token: 0x06000669 RID: 1641
		void OnNewPlayer(BattlePeer peer);

		// Token: 0x0600066A RID: 1642
		void OnStartGame(string sceneName, string gameType, string faction1, string faction2, int minRequiredPlayerCountToStartBattle, int battleSize, string[] profanityList, string[] allowList);

		// Token: 0x0600066B RID: 1643
		void OnPlayerFledBattle(BattlePeer peer, out BattleResult battleResult, bool isQuitFromBattle);

		// Token: 0x0600066C RID: 1644
		void OnEndMission();

		// Token: 0x0600066D RID: 1645
		void OnStopServer();
	}
}
