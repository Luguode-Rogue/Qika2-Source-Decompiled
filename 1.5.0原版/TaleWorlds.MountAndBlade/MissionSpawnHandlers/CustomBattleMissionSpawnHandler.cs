using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.MissionSpawnHandlers
{
	// Token: 0x020003CB RID: 971
	public class CustomBattleMissionSpawnHandler : CustomMissionSpawnHandler
	{
		// Token: 0x0600369E RID: 13982 RVA: 0x000E1E9E File Offset: 0x000E009E
		public CustomBattleMissionSpawnHandler(CustomBattleCombatant defenderParty, CustomBattleCombatant attackerParty)
		{
			this._defenderParty = defenderParty;
			this._attackerParty = attackerParty;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x000E1EB4 File Offset: 0x000E00B4
		public override void AfterStart()
		{
			int numberOfHealthyMembers = this._defenderParty.NumberOfHealthyMembers;
			int numberOfHealthyMembers2 = this._attackerParty.NumberOfHealthyMembers;
			int defenderInitialSpawn = numberOfHealthyMembers;
			int attackerInitialSpawn = numberOfHealthyMembers2;
			this._missionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Defender, true);
			this._missionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Attacker, true);
			MissionSpawnSettings missionSpawnSettings = CustomMissionSpawnHandler.CreateCustomBattleWaveSpawnSettings();
			this._missionAgentSpawnLogic.InitWithSinglePhase(numberOfHealthyMembers, numberOfHealthyMembers2, defenderInitialSpawn, attackerInitialSpawn, true, true, missionSpawnSettings);
		}

		// Token: 0x04001766 RID: 5990
		private CustomBattleCombatant _defenderParty;

		// Token: 0x04001767 RID: 5991
		private CustomBattleCombatant _attackerParty;
	}
}
