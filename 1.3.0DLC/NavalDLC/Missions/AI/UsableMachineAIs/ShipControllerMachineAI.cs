using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000EC RID: 236
	public sealed class ShipControllerMachineAI : UsableMachineAIBase
	{
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x000852DD File Offset: 0x000834DD
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x000852E0 File Offset: 0x000834E0
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x000852E7 File Offset: 0x000834E7
		private ShipControllerMachine ShipControllerMachine
		{
			get
			{
				return this.UsableMachine as ShipControllerMachine;
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x000852F4 File Offset: 0x000834F4
		public ShipControllerMachineAI(ShipControllerMachine shipControllerMachine) : base(shipControllerMachine)
		{
		}
	}
}
