using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000EA RID: 234
	public sealed class ShipAttachmentPointAI : UsableMachineAIBase
	{
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x00085276 File Offset: 0x00083476
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00085279 File Offset: 0x00083479
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00085280 File Offset: 0x00083480
		public ShipAttachmentPointAI(ShipAttachmentPointMachine shipAttachmentPointMachine) : base(shipAttachmentPointMachine)
		{
		}
	}
}
