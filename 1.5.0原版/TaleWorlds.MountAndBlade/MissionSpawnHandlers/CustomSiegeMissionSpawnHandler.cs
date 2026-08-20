using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.MissionSpawnHandlers
{
	// Token: 0x020003CE RID: 974
	public class CustomSiegeMissionSpawnHandler : CustomMissionSpawnHandler
	{
		// Token: 0x060036A5 RID: 13989 RVA: 0x000E1FB9 File Offset: 0x000E01B9
		public CustomSiegeMissionSpawnHandler(IBattleCombatant defenderBattleCombatant, IBattleCombatant attackerBattleCombatant, bool spawnWithHorses)
		{
			this._battleCombatants = new CustomBattleCombatant[]
			{
				(CustomBattleCombatant)defenderBattleCombatant,
				(CustomBattleCombatant)attackerBattleCombatant
			};
			this._spawnWithHorses = spawnWithHorses;
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x000E1FE8 File Offset: 0x000E01E8
		public override void AfterStart()
		{
			int numberOfHealthyMembers = this._battleCombatants[0].NumberOfHealthyMembers;
			int numberOfHealthyMembers2 = this._battleCombatants[1].NumberOfHealthyMembers;
			int defenderInitialSpawn = numberOfHealthyMembers;
			int attackerInitialSpawn = numberOfHealthyMembers2;
			this._missionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Defender, this._spawnWithHorses);
			this._missionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Attacker, this._spawnWithHorses);
			MissionSpawnSettings missionSpawnSettings = CustomMissionSpawnHandler.CreateCustomBattleWaveSpawnSettings();
			this._missionAgentSpawnLogic.InitWithSinglePhase(numberOfHealthyMembers, numberOfHealthyMembers2, defenderInitialSpawn, attackerInitialSpawn, false, false, missionSpawnSettings);
		}

		// Token: 0x0400176A RID: 5994
		private CustomBattleCombatant[] _battleCombatants;

		// Token: 0x0400176B RID: 5995
		private bool _spawnWithHorses;
	}
}
