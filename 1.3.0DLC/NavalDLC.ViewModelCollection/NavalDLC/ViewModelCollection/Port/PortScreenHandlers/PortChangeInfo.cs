using System;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001C RID: 28
	public readonly struct PortChangeInfo
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0000BEC6 File Offset: 0x0000A0C6
		public PortChangeInfo(float goldCost, string description)
		{
			this.GoldCost = goldCost;
			this.Description = description;
		}

		// Token: 0x040000E0 RID: 224
		public readonly float GoldCost;

		// Token: 0x040000E1 RID: 225
		public readonly string Description;
	}
}
