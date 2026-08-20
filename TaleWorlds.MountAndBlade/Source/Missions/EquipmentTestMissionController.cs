using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003D7 RID: 983
	public class EquipmentTestMissionController : MissionLogic
	{
		// Token: 0x060036DC RID: 14044 RVA: 0x000E39C8 File Offset: 0x000E1BC8
		public override void AfterStart()
		{
			base.AfterStart();
			WeakGameEntity entity = base.Mission.Scene.FindWeakEntityWithTag("spawnpoint_player");
			base.Mission.SpawnAgent(new AgentBuildData(Game.Current.PlayerTroop).Team(base.Mission.AttackerTeam).InitialFrameFromSpawnPointEntity(entity).CivilianEquipment(false).Controller(AgentControllerType.Player), false, null, null);
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000E3A31 File Offset: 0x000E1C31
		public override void OnAfterMissionLoadingFinished()
		{
			base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
		}
	}
}
