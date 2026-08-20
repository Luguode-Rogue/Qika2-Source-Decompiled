using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x0200005F RID: 95
	internal class ShipObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x000231E5 File Offset: 0x000213E5
		internal ShipObjectiveTarget(MissionShip ship, TextObject name, bool showController = false)
		{
			this._ship = ship;
			this._name = name;
			this._showController = showController;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00023204 File Offset: 0x00021404
		public override Vec3 GetGlobalPosition()
		{
			if (this._showController)
			{
				return this._ship.ShipControllerMachine.GameEntity.GlobalPosition + Vec3.Up;
			}
			return this._ship.GameEntity.GlobalPosition + Vec3.Up * 3f;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00023263 File Offset: 0x00021463
		public override TextObject GetName()
		{
			return this._name;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0002326B File Offset: 0x0002146B
		public override bool IsActive()
		{
			return this._ship != null && !this._ship.IsDisabled && (!this._showController || !this._ship.IsPlayerControlled);
		}

		// Token: 0x040002CA RID: 714
		private readonly MissionShip _ship;

		// Token: 0x040002CB RID: 715
		private readonly TextObject _name;

		// Token: 0x040002CC RID: 716
		private readonly bool _showController;
	}
}
