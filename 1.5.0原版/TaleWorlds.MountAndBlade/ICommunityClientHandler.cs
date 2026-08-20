using System;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E8 RID: 744
	public interface ICommunityClientHandler
	{
		// Token: 0x06002B34 RID: 11060
		void OnJoinCustomGameResponse(string address, int port, PlayerJoinGameResponseDataFromHost response);

		// Token: 0x06002B35 RID: 11061
		void OnQuitFromGame();
	}
}
