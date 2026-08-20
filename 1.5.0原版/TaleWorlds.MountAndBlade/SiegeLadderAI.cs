using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000160 RID: 352
	public sealed class SiegeLadderAI : UsableMachineAIBase
	{
		// Token: 0x0600125E RID: 4702 RVA: 0x00039DD1 File Offset: 0x00037FD1
		public SiegeLadderAI(SiegeLadder ladder) : base(ladder)
		{
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x00039DDA File Offset: 0x00037FDA
		public SiegeLadder Ladder
		{
			get
			{
				return this.UsableMachine as SiegeLadder;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00039DE7 File Offset: 0x00037FE7
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x00039DEA File Offset: 0x00037FEA
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}
	}
}
