using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002DB RID: 731
	public interface IEditorMissionTester
	{
		// Token: 0x06002AEC RID: 10988
		void StartMissionForEditor(string missionName, string sceneName, string levels);

		// Token: 0x06002AED RID: 10989
		void StartMissionForReplayEditor(string missionName, string sceneName, string levels, string fileName, bool record, float startTime, float endTime);
	}
}
