using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000EE RID: 238
	public sealed class ShipPullingMachineAI : UsableMachineAIBase
	{
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00085349 File Offset: 0x00083549
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x0008534C File Offset: 0x0008354C
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x00085353 File Offset: 0x00083553
		private ShipPullingMachine ShipPullingMachine
		{
			get
			{
				return this.UsableMachine as ShipPullingMachine;
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00085360 File Offset: 0x00083560
		public ShipPullingMachineAI(ShipPullingMachine shipPullingMachine) : base(shipPullingMachine)
		{
		}
	}
}
