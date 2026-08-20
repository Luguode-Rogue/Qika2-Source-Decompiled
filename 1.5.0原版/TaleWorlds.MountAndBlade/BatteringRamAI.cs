using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200015D RID: 349
	public sealed class BatteringRamAI : UsableMachineAIBase
	{
		// Token: 0x06001251 RID: 4689 RVA: 0x000399B7 File Offset: 0x00037BB7
		public BatteringRamAI(BatteringRam batteringRam) : base(batteringRam)
		{
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x000399C0 File Offset: 0x00037BC0
		private BatteringRam BatteringRam
		{
			get
			{
				return this.UsableMachine as BatteringRam;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x000399CD File Offset: 0x00037BCD
		public override bool HasActionCompleted
		{
			get
			{
				return this.BatteringRam.IsDeactivated;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x000399DC File Offset: 0x00037BDC
		protected override MovementOrder NextOrder
		{
			get
			{
				TeamAISiegeComponent teamAISiegeComponent;
				if ((teamAISiegeComponent = (Mission.Current.Teams[0].TeamAI as TeamAISiegeComponent)) != null && teamAISiegeComponent.InnerGate != null && !teamAISiegeComponent.InnerGate.IsDestroyed)
				{
					return MovementOrder.MovementOrderAttackEntity(GameEntity.CreateFromWeakEntity(teamAISiegeComponent.InnerGate.GameEntity), false);
				}
				return MovementOrder.MovementOrderCharge;
			}
		}
	}
}
