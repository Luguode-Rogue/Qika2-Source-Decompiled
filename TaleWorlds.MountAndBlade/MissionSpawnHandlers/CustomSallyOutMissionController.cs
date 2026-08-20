using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.MissionSpawnHandlers
{
	// Token: 0x020003CD RID: 973
	public class CustomSallyOutMissionController : SallyOutMissionController
	{
		// Token: 0x060036A3 RID: 13987 RVA: 0x000E1F72 File Offset: 0x000E0172
		public CustomSallyOutMissionController(IBattleCombatant defenderBattleCombatant, IBattleCombatant attackerBattleCombatant) : base(true)
		{
			this._battleCombatants = new CustomBattleCombatant[]
			{
				(CustomBattleCombatant)defenderBattleCombatant,
				(CustomBattleCombatant)attackerBattleCombatant
			};
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x000E1F99 File Offset: 0x000E0199
		protected override void GetInitialTroopCounts(out int besiegedTotalTroopCount, out int besiegerTotalTroopCount)
		{
			besiegedTotalTroopCount = this._battleCombatants[0].NumberOfHealthyMembers;
			besiegerTotalTroopCount = this._battleCombatants[1].NumberOfHealthyMembers;
		}

		// Token: 0x04001769 RID: 5993
		private readonly CustomBattleCombatant[] _battleCombatants;
	}
}
