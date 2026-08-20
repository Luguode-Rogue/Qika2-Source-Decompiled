using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200027D RID: 637
	public class BattleMissionStarterLogic : MissionLogic
	{
		// Token: 0x060023B8 RID: 9144 RVA: 0x0007FBC4 File Offset: 0x0007DDC4
		public BattleMissionStarterLogic()
		{
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x0007FBCC File Offset: 0x0007DDCC
		public BattleMissionStarterLogic(IMissionTroopSupplier defenderTroopSupplier = null, IMissionTroopSupplier attackerTroopSupplier = null)
		{
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x0007FBD4 File Offset: 0x0007DDD4
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.Battle, true);
		}
	}
}
