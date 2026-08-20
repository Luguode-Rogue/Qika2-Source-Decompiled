using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Multiplayer.GauntletUI
{
	// Token: 0x02000009 RID: 9
	public class MultiplayerSceneNotificationContextProvider : ISceneNotificationContextProvider
	{
		// Token: 0x06000083 RID: 131 RVA: 0x000044F2 File Offset: 0x000026F2
		public bool IsContextAllowed(SceneNotificationData.RelevantContextType relevantType)
		{
			return relevantType != SceneNotificationData.RelevantContextType.MPLobby || GameStateManager.Current.ActiveState is LobbyState;
		}
	}
}
