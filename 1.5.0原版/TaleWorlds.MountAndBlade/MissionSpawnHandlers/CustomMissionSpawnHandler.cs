using System;

namespace TaleWorlds.MountAndBlade.MissionSpawnHandlers
{
	// Token: 0x020003CC RID: 972
	public class CustomMissionSpawnHandler : MissionLogic
	{
		// Token: 0x060036A0 RID: 13984 RVA: 0x000E1F11 File Offset: 0x000E0111
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>();
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x000E1F2C File Offset: 0x000E012C
		protected static MissionSpawnSettings CreateCustomBattleWaveSpawnSettings()
		{
			return new MissionSpawnSettings(MissionSpawnSettings.InitialSpawnMethod.BattleSizeAllocating, MissionSpawnSettings.ReinforcementTimingMethod.GlobalTimer, MissionSpawnSettings.ReinforcementSpawnMethod.Wave, 3f, 0f, 0f, 0.5f, 0, 0f, 0f, 1f, 0.75f);
		}

		// Token: 0x04001768 RID: 5992
		protected DefaultBattleMissionAgentSpawnLogic _missionAgentSpawnLogic;
	}
}
