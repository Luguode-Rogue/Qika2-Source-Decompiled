using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC
{
	// Token: 0x02000024 RID: 36
	public class NavalMissionState : MissionState
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00009F90 File Offset: 0x00008190
		public new static Mission OpenNew(string missionName, MissionInitializerRecord rec, InitializeMissionBehaviorsDelegate handler, bool addDefaultMissionBehaviors = true, bool needsMemoryCleanup = true)
		{
			Debug.Print(string.Concat(new string[]
			{
				"Opening new mission ",
				missionName,
				" ",
				rec.SceneLevels,
				".\n"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			if (!GameNetwork.IsClientOrReplay && !GameNetwork.IsServer)
			{
				MBCommon.CurrentGameType = (MissionState.IsRecordingActive() ? MBCommon.GameType.SingleRecord : MBCommon.GameType.Single);
			}
			Game.Current.OnMissionIsStarting(missionName, rec);
			NavalMissionState navalMissionState = Game.Current.GameStateManager.CreateState<NavalMissionState>();
			Mission mission = navalMissionState.HandleOpenNew(missionName, rec, handler, addDefaultMissionBehaviors, needsMemoryCleanup);
			mission.SetCloseProximityWaveSoundsEnabled(true);
			mission.ForceDisableOcclusion(true);
			Game.Current.GameStateManager.PushState(navalMissionState, 0);
			return mission;
		}
	}
}
