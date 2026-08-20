using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x02000090 RID: 144
	public abstract class ShipController
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0004728B File Offset: 0x0004548B
		public bool IsPlayerControlled
		{
			get
			{
				return this._controllerType == ShipControllerType.Player;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00047296 File Offset: 0x00045496
		public bool IsAIControlled
		{
			get
			{
				return this._controllerType == ShipControllerType.AI;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x000472A1 File Offset: 0x000454A1
		public ShipControllerType ControllerType
		{
			get
			{
				return this._controllerType;
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x000472A9 File Offset: 0x000454A9
		public ShipController(MissionShip ownerShip)
		{
			this._ownerShip = ownerShip;
			this._controllerType = ShipControllerType.None;
		}

		// Token: 0x06000A31 RID: 2609
		public abstract ShipInputRecord Update(float dt);

		// Token: 0x06000A32 RID: 2610 RVA: 0x000472BF File Offset: 0x000454BF
		public virtual void Deallocate()
		{
			this._ownerShip = null;
			this._controllerType = ShipControllerType.None;
		}

		// Token: 0x040005D0 RID: 1488
		protected MissionShip _ownerShip;

		// Token: 0x040005D1 RID: 1489
		protected ShipControllerType _controllerType;
	}
}
