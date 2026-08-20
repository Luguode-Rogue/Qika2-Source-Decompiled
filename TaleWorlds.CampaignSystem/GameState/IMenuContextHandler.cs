using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Roster;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003AB RID: 939
	public interface IMenuContextHandler
	{
		// Token: 0x060036CB RID: 14027
		void OnBackgroundMeshNameSet(string name);

		// Token: 0x060036CC RID: 14028
		void OnOpenTownManagement();

		// Token: 0x060036CD RID: 14029
		void OnOpenRecruitVolunteers();

		// Token: 0x060036CE RID: 14030
		void OnOpenTournamentLeaderboard();

		// Token: 0x060036CF RID: 14031
		void OnOpenTroopSelection(TroopRoster fullRoster, TroopRoster initialSelections, Func<CharacterObject, bool> canChangeStatusOfTroop, Action<TroopRoster> onDone, int maxSelectableTroopCount, int minSelectableTroopCount);

		// Token: 0x060036D0 RID: 14032
		void OnOpenNavalTroopSelection(TroopRoster fullRoster, TroopRoster initialTroopSelections, List<Ship> eligibleShips, List<Ship> initialShipSelections, Func<CharacterObject, bool> canChangeStatusOfTroop, Action<TroopRoster, List<Ship>> onDone, int minSelectableTroopCount, int minSelectableShipCount, int maxSelectableShipCount, bool anyOtherPartiesOnPlayerSide);

		// Token: 0x060036D1 RID: 14033
		void OnMenuCreate();

		// Token: 0x060036D2 RID: 14034
		void OnMenuActivate();

		// Token: 0x060036D3 RID: 14035
		void OnMenuRefresh();

		// Token: 0x060036D4 RID: 14036
		void OnHourlyTick();

		// Token: 0x060036D5 RID: 14037
		void OnPanelSoundIDSet(string panelSoundID);

		// Token: 0x060036D6 RID: 14038
		void OnAmbientSoundIDSet(string ambientSoundID);
	}
}
