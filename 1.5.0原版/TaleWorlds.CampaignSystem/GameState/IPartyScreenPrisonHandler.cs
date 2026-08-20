using System;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B5 RID: 949
	public interface IPartyScreenPrisonHandler
	{
		// Token: 0x06003748 RID: 14152
		void ExecuteTakeAllPrisonersScript();

		// Token: 0x06003749 RID: 14153
		void ExecuteDoneScript();

		// Token: 0x0600374A RID: 14154
		void ExecuteResetScript();

		// Token: 0x0600374B RID: 14155
		void ExecuteSellAllPrisoners();
	}
}
