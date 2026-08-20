using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000ED RID: 237
	public sealed class ShipOarMachineAI : UsableMachineAIBase
	{
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x000852FD File Offset: 0x000834FD
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00085300 File Offset: 0x00083500
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x00085307 File Offset: 0x00083507
		private ShipOarMachine ShipOarMachine
		{
			get
			{
				return this.UsableMachine as ShipOarMachine;
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00085314 File Offset: 0x00083514
		public ShipOarMachineAI(ShipOarMachine shipOarMachine) : base(shipOarMachine)
		{
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0008531D File Offset: 0x0008351D
		protected override void HandleAgentStopUsingStandingPoint(Agent agent, StandingPoint standingPoint)
		{
			if (agent == this.ShipOarMachine.PilotAgent)
			{
				this.ShipOarMachine.StartDelayedPilotRemoval(base.GetStopUsingStandingPointFlags(agent, standingPoint));
				return;
			}
			base.HandleAgentStopUsingStandingPoint(agent, standingPoint);
		}
	}
}
