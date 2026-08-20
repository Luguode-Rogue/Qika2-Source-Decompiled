using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000261 RID: 609
	public interface IMissionListener
	{
		// Token: 0x060022B8 RID: 8888
		void OnEquipItemsFromSpawnEquipmentBegin(Agent agent, Agent.CreationType creationType);

		// Token: 0x060022B9 RID: 8889
		void OnEquipItemsFromSpawnEquipment(Agent agent, Agent.CreationType creationType);

		// Token: 0x060022BA RID: 8890
		void OnEndMission();

		// Token: 0x060022BB RID: 8891
		void OnMissionModeChange(MissionMode oldMissionMode, bool atStart);

		// Token: 0x060022BC RID: 8892
		void OnConversationCharacterChanged();

		// Token: 0x060022BD RID: 8893
		void OnResetMission();

		// Token: 0x060022BE RID: 8894
		void OnDeploymentPlanMade(Team team, bool isFirstPlan);
	}
}
