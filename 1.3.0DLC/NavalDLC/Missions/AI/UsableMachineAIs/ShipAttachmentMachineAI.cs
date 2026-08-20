using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000E9 RID: 233
	public sealed class ShipAttachmentMachineAI : UsableMachineAIBase
	{
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x00085256 File Offset: 0x00083456
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x00085259 File Offset: 0x00083459
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x00085260 File Offset: 0x00083460
		private ShipAttachmentMachine ShipAttachmentMachine
		{
			get
			{
				return this.UsableMachine as ShipAttachmentMachine;
			}
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0008526D File Offset: 0x0008346D
		public ShipAttachmentMachineAI(ShipAttachmentMachine shipAttachmentMachine) : base(shipAttachmentMachine)
		{
		}
	}
}
