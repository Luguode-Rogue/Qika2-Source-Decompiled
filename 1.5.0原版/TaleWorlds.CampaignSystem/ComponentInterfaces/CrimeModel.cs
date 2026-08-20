using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D1 RID: 465
	public abstract class CrimeModel : MBGameModel<CrimeModel>
	{
		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001EA8 RID: 7848
		public abstract float DeclareWarCrimeRatingThreshold { get; }

		// Token: 0x06001EA9 RID: 7849
		public abstract float GetMaxCrimeRating();

		// Token: 0x06001EAA RID: 7850
		public abstract float GetMinAcceptableCrimeRating(IFaction faction);

		// Token: 0x06001EAB RID: 7851
		public abstract float GetCrimeRatingAfterPunishment();

		// Token: 0x06001EAC RID: 7852
		public abstract bool DoesPlayerHaveAnyCrimeRating(IFaction faction);

		// Token: 0x06001EAD RID: 7853
		public abstract bool IsPlayerCrimeRatingSevere(IFaction faction);

		// Token: 0x06001EAE RID: 7854
		public abstract bool IsPlayerCrimeRatingModerate(IFaction faction);

		// Token: 0x06001EAF RID: 7855
		public abstract bool IsPlayerCrimeRatingMild(IFaction faction);

		// Token: 0x06001EB0 RID: 7856
		public abstract float GetCost(IFaction faction, CrimeModel.PaymentMethod paymentMethod, float minimumCrimeRating);

		// Token: 0x06001EB1 RID: 7857
		public abstract ExplainedNumber GetEffectiveCrimeChange(IFaction faction, float deltaCrimeRating);

		// Token: 0x06001EB2 RID: 7858
		public abstract ExplainedNumber GetDailyCrimeRatingChange(IFaction faction, bool includeDescriptions = false);

		// Token: 0x0200062F RID: 1583
		[Flags]
		public enum PaymentMethod : uint
		{
			// Token: 0x04001A30 RID: 6704
			ExMachina = 4096U,
			// Token: 0x04001A31 RID: 6705
			Gold = 1U,
			// Token: 0x04001A32 RID: 6706
			Influence = 2U,
			// Token: 0x04001A33 RID: 6707
			Punishment = 4U,
			// Token: 0x04001A34 RID: 6708
			Execution = 8U
		}
	}
}
