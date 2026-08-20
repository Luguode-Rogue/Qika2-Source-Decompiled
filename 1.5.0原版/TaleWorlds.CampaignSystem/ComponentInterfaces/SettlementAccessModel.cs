using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200018F RID: 399
	public abstract class SettlementAccessModel : MBGameModel<SettlementAccessModel>
	{
		// Token: 0x06001C7D RID: 7293
		public abstract void CanMainHeroEnterSettlement(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails);

		// Token: 0x06001C7E RID: 7294
		public abstract void CanMainHeroEnterLordsHall(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails);

		// Token: 0x06001C7F RID: 7295
		public abstract void CanMainHeroEnterDungeon(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails);

		// Token: 0x06001C80 RID: 7296
		public abstract bool CanMainHeroAccessLocation(Settlement settlement, string locationId, out bool disableOption, out TextObject disabledText);

		// Token: 0x06001C81 RID: 7297
		public abstract bool CanMainHeroDoSettlementAction(Settlement settlement, SettlementAccessModel.SettlementAction settlementAction, out bool disableOption, out TextObject disabledText);

		// Token: 0x06001C82 RID: 7298
		public abstract bool IsRequestMeetingOptionAvailable(Settlement settlement, out bool disableOption, out TextObject disabledText);

		// Token: 0x02000622 RID: 1570
		public enum AccessLevel
		{
			// Token: 0x040019F3 RID: 6643
			NoAccess,
			// Token: 0x040019F4 RID: 6644
			LimitedAccess,
			// Token: 0x040019F5 RID: 6645
			FullAccess
		}

		// Token: 0x02000623 RID: 1571
		public enum AccessMethod
		{
			// Token: 0x040019F7 RID: 6647
			None,
			// Token: 0x040019F8 RID: 6648
			Direct,
			// Token: 0x040019F9 RID: 6649
			ByRequest
		}

		// Token: 0x02000624 RID: 1572
		public enum AccessLimitationReason
		{
			// Token: 0x040019FB RID: 6651
			None,
			// Token: 0x040019FC RID: 6652
			HostileFaction,
			// Token: 0x040019FD RID: 6653
			RelationshipWithOwner,
			// Token: 0x040019FE RID: 6654
			CrimeRating,
			// Token: 0x040019FF RID: 6655
			VillageIsLooted,
			// Token: 0x04001A00 RID: 6656
			Disguised,
			// Token: 0x04001A01 RID: 6657
			ClanTier,
			// Token: 0x04001A02 RID: 6658
			LocationEmpty
		}

		// Token: 0x02000625 RID: 1573
		public enum LimitedAccessSolution
		{
			// Token: 0x04001A04 RID: 6660
			None,
			// Token: 0x04001A05 RID: 6661
			Bribe,
			// Token: 0x04001A06 RID: 6662
			Disguise
		}

		// Token: 0x02000626 RID: 1574
		public enum PreliminaryActionObligation
		{
			// Token: 0x04001A08 RID: 6664
			None,
			// Token: 0x04001A09 RID: 6665
			Optional
		}

		// Token: 0x02000627 RID: 1575
		public enum PreliminaryActionType
		{
			// Token: 0x04001A0B RID: 6667
			None,
			// Token: 0x04001A0C RID: 6668
			FaceCharges
		}

		// Token: 0x02000628 RID: 1576
		public enum SettlementAction
		{
			// Token: 0x04001A0E RID: 6670
			RecruitTroops,
			// Token: 0x04001A0F RID: 6671
			Craft,
			// Token: 0x04001A10 RID: 6672
			WalkAroundTheArena,
			// Token: 0x04001A11 RID: 6673
			JoinTournament,
			// Token: 0x04001A12 RID: 6674
			WatchTournament,
			// Token: 0x04001A13 RID: 6675
			Trade,
			// Token: 0x04001A14 RID: 6676
			WaitInSettlement,
			// Token: 0x04001A15 RID: 6677
			ManageTown
		}

		// Token: 0x02000629 RID: 1577
		public struct AccessDetails
		{
			// Token: 0x04001A16 RID: 6678
			public SettlementAccessModel.AccessLevel AccessLevel;

			// Token: 0x04001A17 RID: 6679
			public SettlementAccessModel.AccessMethod AccessMethod;

			// Token: 0x04001A18 RID: 6680
			public SettlementAccessModel.AccessLimitationReason AccessLimitationReason;

			// Token: 0x04001A19 RID: 6681
			public SettlementAccessModel.LimitedAccessSolution LimitedAccessSolution;

			// Token: 0x04001A1A RID: 6682
			public SettlementAccessModel.PreliminaryActionObligation PreliminaryActionObligation;

			// Token: 0x04001A1B RID: 6683
			public SettlementAccessModel.PreliminaryActionType PreliminaryActionType;
		}
	}
}
