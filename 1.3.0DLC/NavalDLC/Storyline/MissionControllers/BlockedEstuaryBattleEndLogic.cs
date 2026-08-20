using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000069 RID: 105
	public class BlockedEstuaryBattleEndLogic : NavalBattleEndLogic
	{
		// Token: 0x06000619 RID: 1561 RVA: 0x000239D4 File Offset: 0x00021BD4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000239ED File Offset: 0x00021BED
		public override void OnMissionTick(float dt)
		{
			if (this._controller.CanEndBattleNatively)
			{
				base.OnMissionTick(dt);
			}
		}

		// Token: 0x040002F0 RID: 752
		private BlockedEstuaryMissionController _controller;
	}
}
