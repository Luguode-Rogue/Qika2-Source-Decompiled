using System;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TaleWorlds.MountAndBlade.Multiplayer.View.MissionViews
{
	// Token: 0x0200001C RID: 28
	public static class MultiplayerViewCreator
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002C58 File Offset: 0x00000E58
		public static MissionView CreateMissionMultiplayerPreloadView(Mission mission = null)
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerPreloadView>(mission != null, mission, Array.Empty<object>());
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002C69 File Offset: 0x00000E69
		public static MissionView CreateMissionScoreBoardUIHandler(Mission mission, bool isSingleTeam)
		{
			return ViewCreatorManager.CreateMissionView<MissionScoreboardUIHandler>(mission != null, mission, new object[]
			{
				isSingleTeam
			});
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002C84 File Offset: 0x00000E84
		public static MissionView CreateMultiplayerEndOfRoundUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerEndOfRoundUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002C92 File Offset: 0x00000E92
		public static MissionView CreateMultiplayerTeamSelectUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerTeamSelectUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002CA0 File Offset: 0x00000EA0
		public static MissionView CreateMultiplayerCultureSelectUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerCultureSelectUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002CAE File Offset: 0x00000EAE
		public static MissionView CreateLobbyEquipmentUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MissionLobbyEquipmentUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002CBC File Offset: 0x00000EBC
		public static MissionView CreatePollProgressUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerPollProgressUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002CCA File Offset: 0x00000ECA
		public static MissionView CreateMissionMultiplayerEscapeMenu(string gameType)
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerEscapeMenu>(false, null, new object[]
			{
				gameType
			});
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002CDD File Offset: 0x00000EDD
		public static MissionView CreateMissionMultiplayerPracticeEscapeMenu()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerPracticeEscapeMenu>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002CEB File Offset: 0x00000EEB
		public static MissionView CreateMissionKillNotificationUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerKillNotificationUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002CF9 File Offset: 0x00000EF9
		public static MissionView CreateMissionServerStatusUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerServerStatusUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002D07 File Offset: 0x00000F07
		public static MissionView CreateMultiplayerAdminPanelUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerAdminPanelUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002D15 File Offset: 0x00000F15
		public static MissionView CreateMultiplayerFactionBanVoteUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerFactionBanVoteUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002D23 File Offset: 0x00000F23
		public static MissionView CreateMultiplayerMissionHUDExtensionUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerHUDExtensionUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002D31 File Offset: 0x00000F31
		public static MissionView CreateMultiplayerMissionVoiceChatUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerVoiceChatUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002D3F File Offset: 0x00000F3F
		public static MissionView CreateMultiplayerMissionOrderUIHandler(Mission mission = null)
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerMissionOrderUIHandler>(mission != null, mission, Array.Empty<object>());
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002D50 File Offset: 0x00000F50
		public static MissionView CreateMultiplayerMissionDeathCardUIHandler(Mission mission = null)
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerDeathCardUIHandler>(mission != null, mission, Array.Empty<object>());
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002D61 File Offset: 0x00000F61
		public static MissionView CreateMissionMultiplayerDuelUI()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerDuelUI>(false, null, Array.Empty<object>());
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002D6F File Offset: 0x00000F6F
		public static MissionView CreateMultiplayerEndOfBattleUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MultiplayerEndOfBattleUIHandler>(false, null, Array.Empty<object>());
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002D7D File Offset: 0x00000F7D
		public static MissionView CreateMissionFlagMarkerUIHandler()
		{
			return ViewCreatorManager.CreateMissionView<MissionMultiplayerMarkerUIHandler>(false, null, Array.Empty<object>());
		}
	}
}
