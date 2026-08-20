using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x0200008F RID: 143
	public class PlayerShipController : ShipController
	{
		// Token: 0x06000A2A RID: 2602 RVA: 0x00047265 File Offset: 0x00045465
		public PlayerShipController(MissionShip ownerShip) : base(ownerShip)
		{
			this._controllerType = ShipControllerType.Player;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00047275 File Offset: 0x00045475
		public void SetInput(in ShipInputRecord inputRecord)
		{
			this._inputRecord = inputRecord;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00047283 File Offset: 0x00045483
		public override ShipInputRecord Update(float dt)
		{
			return this._inputRecord;
		}

		// Token: 0x040005CF RID: 1487
		private ShipInputRecord _inputRecord;
	}
}
