using System;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Incidents;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B1 RID: 945
	public interface IMapStateHandler
	{
		// Token: 0x0600371E RID: 14110
		void OnRefreshState();

		// Token: 0x0600371F RID: 14111
		void OnMainPartyEncounter();

		// Token: 0x06003720 RID: 14112
		void OnIncidentStarted(Incident incident);

		// Token: 0x06003721 RID: 14113
		void BeforeTick(float dt);

		// Token: 0x06003722 RID: 14114
		void Tick(float dt);

		// Token: 0x06003723 RID: 14115
		void AfterTick(float dt);

		// Token: 0x06003724 RID: 14116
		void AfterWaitTick(float dt);

		// Token: 0x06003725 RID: 14117
		void OnIdleTick(float dt);

		// Token: 0x06003726 RID: 14118
		void OnSignalPeriodicEvents();

		// Token: 0x06003727 RID: 14119
		void OnExit();

		// Token: 0x06003728 RID: 14120
		void ResetCamera(bool resetDistance, bool teleportToMainParty);

		// Token: 0x06003729 RID: 14121
		void TeleportCameraToMainParty();

		// Token: 0x0600372A RID: 14122
		void FastMoveCameraToMainParty();

		// Token: 0x0600372B RID: 14123
		bool IsCameraLockedToPlayerParty();

		// Token: 0x0600372C RID: 14124
		void StartCameraAnimation(CampaignVec2 targetPosition, float animationStopDuration);

		// Token: 0x0600372D RID: 14125
		void OnHourlyTick();

		// Token: 0x0600372E RID: 14126
		void OnMenuModeTick(float dt);

		// Token: 0x0600372F RID: 14127
		void OnEnteringMenuMode(MenuContext menuContext);

		// Token: 0x06003730 RID: 14128
		void OnExitingMenuMode();

		// Token: 0x06003731 RID: 14129
		void OnBattleSimulationStarted(BattleSimulation battleSimulation);

		// Token: 0x06003732 RID: 14130
		void OnBattleSimulationEnded();

		// Token: 0x06003733 RID: 14131
		void OnGameplayCheatsEnabled();

		// Token: 0x06003734 RID: 14132
		void OnMapConversationStarts(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData);

		// Token: 0x06003735 RID: 14133
		void OnMapConversationOver();

		// Token: 0x06003736 RID: 14134
		void OnPlayerSiegeActivated();

		// Token: 0x06003737 RID: 14135
		void OnPlayerSiegeDeactivated();

		// Token: 0x06003738 RID: 14136
		void OnSiegeEngineClick(MatrixFrame siegeEngineFrame);

		// Token: 0x06003739 RID: 14137
		void OnGameLoadFinished();
	}
}
