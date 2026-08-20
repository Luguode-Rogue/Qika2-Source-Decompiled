using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000088 RID: 136
	internal class DialogFlowContext
	{
		// Token: 0x0600115B RID: 4443 RVA: 0x00053E1B File Offset: 0x0005201B
		public DialogFlowContext(string token, bool byPlayer, DialogFlowContext parent, bool optionsUsedOnlyOnce)
		{
			this.Token = token;
			this.ByPlayer = byPlayer;
			this.Parent = parent;
			this.OptionsUsedOnlyOnce = optionsUsedOnlyOnce;
		}

		// Token: 0x04000563 RID: 1379
		internal readonly string Token;

		// Token: 0x04000564 RID: 1380
		internal readonly bool ByPlayer;

		// Token: 0x04000565 RID: 1381
		internal readonly DialogFlowContext Parent;

		// Token: 0x04000566 RID: 1382
		internal readonly bool OptionsUsedOnlyOnce;
	}
}
