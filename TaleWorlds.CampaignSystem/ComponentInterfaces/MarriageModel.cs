using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001E5 RID: 485
	public abstract class MarriageModel : MBGameModel<MarriageModel>
	{
		// Token: 0x06001F3D RID: 7997
		public abstract bool IsCoupleSuitableForMarriage(Hero firstHero, Hero secondHero);

		// Token: 0x06001F3E RID: 7998
		public abstract int GetEffectiveRelationIncrease(Hero firstHero, Hero secondHero);

		// Token: 0x06001F3F RID: 7999
		public abstract Clan GetClanAfterMarriage(Hero firstHero, Hero secondHero);

		// Token: 0x06001F40 RID: 8000
		public abstract bool IsSuitableForMarriage(Hero hero);

		// Token: 0x06001F41 RID: 8001
		public abstract bool IsClanSuitableForMarriage(Clan clan);

		// Token: 0x06001F42 RID: 8002
		public abstract float NpcCoupleMarriageChance(Hero firstHero, Hero secondHero);

		// Token: 0x06001F43 RID: 8003
		public abstract bool ShouldNpcMarriageBetweenClansBeAllowed(Clan consideringClan, Clan targetClan);

		// Token: 0x06001F44 RID: 8004
		public abstract List<Hero> GetAdultChildrenSuitableForMarriage(Hero hero);

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001F45 RID: 8005
		public abstract int MinimumMarriageAgeMale { get; }

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001F46 RID: 8006
		public abstract int MinimumMarriageAgeFemale { get; }
	}
}
