using System;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001EE RID: 494
	public abstract class SiegeStrategyActionModel : MBGameModel<SiegeStrategyActionModel>
	{
		// Token: 0x06001F82 RID: 8066
		public abstract void GetLogicalActionForStrategy(ISiegeEventSide side, out SiegeStrategyActionModel.SiegeAction siegeAction, out SiegeEngineType siegeEngineType, out int deploymentIndex, out int reserveIndex);

		// Token: 0x02000631 RID: 1585
		public enum SiegeAction
		{
			// Token: 0x04001A41 RID: 6721
			ConstructNewSiegeEngine,
			// Token: 0x04001A42 RID: 6722
			DeploySiegeEngineFromReserve,
			// Token: 0x04001A43 RID: 6723
			MoveSiegeEngineToReserve,
			// Token: 0x04001A44 RID: 6724
			RemoveDeployedSiegeEngine,
			// Token: 0x04001A45 RID: 6725
			Hold
		}
	}
}
