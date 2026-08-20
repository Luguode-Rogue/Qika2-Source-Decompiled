using System;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003AD RID: 941
	public interface IInventoryStateHandler
	{
		// Token: 0x060036E1 RID: 14049
		void ExecuteLootingScript();

		// Token: 0x060036E2 RID: 14050
		void ExecuteSellAllLoot();

		// Token: 0x060036E3 RID: 14051
		void ExecuteBuyConsumableItem();
	}
}
