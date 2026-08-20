using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001AE RID: 430
	public abstract class KingdomCreationModel : MBGameModel<KingdomCreationModel>
	{
		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001D63 RID: 7523
		public abstract int MinimumClanTierToCreateKingdom { get; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001D64 RID: 7524
		public abstract int MinimumNumberOfSettlementsOwnedToCreateKingdom { get; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001D65 RID: 7525
		public abstract int MinimumTroopCountToCreateKingdom { get; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001D66 RID: 7526
		public abstract int MaximumNumberOfInitialPolicies { get; }

		// Token: 0x06001D67 RID: 7527
		public abstract bool IsPlayerKingdomCreationPossible(out List<TextObject> explanations);

		// Token: 0x06001D68 RID: 7528
		public abstract bool IsPlayerKingdomAbdicationPossible(out List<TextObject> explanations);

		// Token: 0x06001D69 RID: 7529
		public abstract IEnumerable<CultureObject> GetAvailablePlayerKingdomCultures();
	}
}
