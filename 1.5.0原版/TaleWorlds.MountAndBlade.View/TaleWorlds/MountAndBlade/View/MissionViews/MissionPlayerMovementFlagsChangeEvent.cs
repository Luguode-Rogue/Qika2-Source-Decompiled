using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000079 RID: 121
	public class MissionPlayerMovementFlagsChangeEvent : EventBase
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00023C1D File Offset: 0x00021E1D
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x00023C25 File Offset: 0x00021E25
		public Agent.MovementControlFlag MovementFlag { get; private set; }

		// Token: 0x060004AC RID: 1196 RVA: 0x00023C2E File Offset: 0x00021E2E
		public MissionPlayerMovementFlagsChangeEvent(Agent.MovementControlFlag movementFlag)
		{
			this.MovementFlag = movementFlag;
		}
	}
}
