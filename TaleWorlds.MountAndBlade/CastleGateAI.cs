using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200015A RID: 346
	public class CastleGateAI : UsableMachineAIBase
	{
		// Token: 0x06001248 RID: 4680 RVA: 0x0003982A File Offset: 0x00037A2A
		public void ResetInitialGateState(CastleGate.GateState newInitialState)
		{
			this._initialState = newInitialState;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00039833 File Offset: 0x00037A33
		public CastleGateAI(CastleGate gate) : base(gate)
		{
			this._initialState = gate.State;
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00039848 File Offset: 0x00037A48
		public override bool HasActionCompleted
		{
			get
			{
				return ((CastleGate)this.UsableMachine).State != this._initialState;
			}
		}

		// Token: 0x0400047A RID: 1146
		private CastleGate.GateState _initialState;
	}
}
