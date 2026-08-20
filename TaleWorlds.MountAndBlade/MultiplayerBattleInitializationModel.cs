using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000206 RID: 518
	public class MultiplayerBattleInitializationModel : BattleInitializationModel
	{
		// Token: 0x06001E4F RID: 7759 RVA: 0x0006866F File Offset: 0x0006686F
		public override List<FormationClass> GetAllAvailableTroopTypes()
		{
			return new List<FormationClass>();
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x00068676 File Offset: 0x00066876
		protected override bool CanPlayerSideDeployWithOrderOfBattleAux()
		{
			return false;
		}
	}
}
