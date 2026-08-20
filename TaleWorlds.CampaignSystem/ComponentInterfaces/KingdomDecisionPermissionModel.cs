using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B4 RID: 436
	public abstract class KingdomDecisionPermissionModel : MBGameModel<KingdomDecisionPermissionModel>
	{
		// Token: 0x06001DC5 RID: 7621
		public abstract bool IsPolicyDecisionAllowed(PolicyObject policy);

		// Token: 0x06001DC6 RID: 7622
		public abstract bool IsWarDecisionAllowedBetweenKingdoms(Kingdom kingdom1, Kingdom kingdom2, out TextObject reason);

		// Token: 0x06001DC7 RID: 7623
		public abstract bool IsPeaceDecisionAllowedBetweenKingdoms(Kingdom kingdom1, Kingdom kingdom2, out TextObject reason);

		// Token: 0x06001DC8 RID: 7624
		public abstract bool IsStartAllianceDecisionAllowedBetweenKingdoms(Kingdom kingdom1, Kingdom kingdom2, out TextObject reason);

		// Token: 0x06001DC9 RID: 7625
		public abstract bool IsAnnexationDecisionAllowed(Settlement annexedSettlement);

		// Token: 0x06001DCA RID: 7626
		public abstract bool IsExpulsionDecisionAllowed(Clan expelledClan);

		// Token: 0x06001DCB RID: 7627
		public abstract bool IsKingSelectionDecisionAllowed(Kingdom kingdom);
	}
}
