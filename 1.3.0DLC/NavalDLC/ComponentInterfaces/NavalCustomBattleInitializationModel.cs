using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200015D RID: 349
	public class NavalCustomBattleInitializationModel : BattleInitializationModel
	{
		// Token: 0x060016E7 RID: 5863 RVA: 0x0009CAAB File Offset: 0x0009ACAB
		public override List<FormationClass> GetAllAvailableTroopTypes()
		{
			return base.BaseModel.GetAllAvailableTroopTypes();
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0009CAB8 File Offset: 0x0009ACB8
		protected override bool CanPlayerSideDeployWithOrderOfBattleAux()
		{
			IMissionAgentSpawnLogic missionBehavior = Mission.Current.GetMissionBehavior<IMissionAgentSpawnLogic>();
			DefaultNavalMissionAgentSpawnLogic defaultNavalMissionAgentSpawnLogic;
			if ((defaultNavalMissionAgentSpawnLogic = (missionBehavior as DefaultNavalMissionAgentSpawnLogic)) != null)
			{
				return defaultNavalMissionAgentSpawnLogic.DeployablePlayerShipCount > 1;
			}
			NavalRaidMissionAgentSpawnLogic navalRaidMissionAgentSpawnLogic;
			if ((navalRaidMissionAgentSpawnLogic = (missionBehavior as NavalRaidMissionAgentSpawnLogic)) == null)
			{
				Debug.FailedAssert("Unable to retrieve mission agent spawn logic behavior for custom mission", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\ComponentInterfaces\\NavalCustomBattleInitializationModel.cs", "CanPlayerSideDeployWithOrderOfBattleAux", 42);
				return false;
			}
			if (navalRaidMissionAgentSpawnLogic.PlayerSide == BattleSideEnum.Attacker)
			{
				return navalRaidMissionAgentSpawnLogic.DeployablePlayerShipCount > 1;
			}
			return navalRaidMissionAgentSpawnLogic.GetNumberOfPlayerControllableTroops() >= 20;
		}
	}
}
