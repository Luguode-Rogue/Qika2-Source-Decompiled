using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000245 RID: 581
	public interface IMissionSystemHandler
	{
		// Token: 0x060021C5 RID: 8645
		void OnMissionAfterStarting(Mission mission);

		// Token: 0x060021C6 RID: 8646
		void OnMissionLoadingFinished(Mission mission);

		// Token: 0x060021C7 RID: 8647
		void BeforeMissionTick(Mission mission, float realDt);

		// Token: 0x060021C8 RID: 8648
		void AfterMissionTick(Mission mission, float realDt);

		// Token: 0x060021C9 RID: 8649
		void UpdateCamera(Mission mission, float realDt);

		// Token: 0x060021CA RID: 8650
		bool RenderIsReady();

		// Token: 0x060021CB RID: 8651
		IEnumerable<MissionBehavior> OnAddBehaviors(IEnumerable<MissionBehavior> behaviors, Mission mission, string missionName, bool addDefaultMissionBehaviors);
	}
}
