using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000161 RID: 353
	public sealed class SiegeTowerAI : UsableMachineAIBase
	{
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00039DF1 File Offset: 0x00037FF1
		private SiegeTower SiegeTower
		{
			get
			{
				return this.UsableMachine as SiegeTower;
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00039DFE File Offset: 0x00037FFE
		public SiegeTowerAI(SiegeTower siegeTower) : base(siegeTower)
		{
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x00039E07 File Offset: 0x00038007
		public override bool HasActionCompleted
		{
			get
			{
				return this.SiegeTower.MovementComponent.HasArrivedAtTarget && this.SiegeTower.State == SiegeTower.GateState.Open;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x00039E2B File Offset: 0x0003802B
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}
	}
}
