using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001FD RID: 509
	public abstract class DelayedTeleportationModel : MBGameModel<DelayedTeleportationModel>
	{
		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001FF0 RID: 8176
		public abstract float MaximumDistanceForDelayAsDays { get; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001FF1 RID: 8177
		public abstract float DefaultTeleportationSpeed { get; }

		// Token: 0x06001FF2 RID: 8178
		public abstract ExplainedNumber GetTeleportationDelayAsHours(Hero teleportingHero, PartyBase target);

		// Token: 0x06001FF3 RID: 8179
		public abstract bool CanPerformImmediateTeleport(Hero hero, MobileParty targetMobileParty, Settlement targetSettlement);
	}
}
