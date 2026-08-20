using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004E9 RID: 1257
	public static class RemoveCompanionAction
	{
		// Token: 0x06004DCC RID: 19916 RVA: 0x0018944C File Offset: 0x0018764C
		private static void ApplyInternal(Clan clan, Hero companion, RemoveCompanionAction.RemoveCompanionDetail detail)
		{
			MobileParty partyBelongedTo = companion.PartyBelongedTo;
			PartyBase partyBase = (partyBelongedTo != null) ? partyBelongedTo.Party : null;
			companion.CompanionOf = null;
			if (partyBase != null && partyBase.IsMobile && detail != RemoveCompanionAction.RemoveCompanionDetail.ByTurningToLord)
			{
				bool flag = partyBase.LeaderHero == companion;
				partyBase.MemberRoster.AddToCounts(companion.CharacterObject, -1, false, 0, 0, true, -1);
				if (flag)
				{
					partyBase.MobileParty.SetMoveModeHold();
					partyBase.MobileParty.Ai.RethinkAtNextHourlyTick = true;
					if (partyBase.MemberRoster.Count == 0)
					{
						DestroyPartyAction.Apply(null, partyBase.MobileParty);
					}
					else
					{
						DisbandPartyAction.StartDisband(partyBase.MobileParty);
					}
				}
			}
			if (detail == RemoveCompanionAction.RemoveCompanionDetail.Fire)
			{
				if (companion.PartyBelongedToAsPrisoner != null)
				{
					EndCaptivityAction.ApplyByEscape(companion, null, true);
				}
				else
				{
					MakeHeroFugitiveAction.Apply(companion, false);
				}
				if (companion.IsWanderer)
				{
					companion.ResetEquipments();
				}
			}
			if (companion.GovernorOf != null)
			{
				ChangeGovernorAction.RemoveGovernorOf(companion);
			}
			CampaignEventDispatcher.Instance.OnCompanionRemoved(companion, detail);
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x0018952B File Offset: 0x0018772B
		public static void ApplyByFire(Clan clan, Hero companion)
		{
			RemoveCompanionAction.ApplyInternal(clan, companion, RemoveCompanionAction.RemoveCompanionDetail.Fire);
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x00189535 File Offset: 0x00187735
		public static void ApplyAfterQuest(Clan clan, Hero companion)
		{
			RemoveCompanionAction.ApplyInternal(clan, companion, RemoveCompanionAction.RemoveCompanionDetail.AfterQuest);
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x0018953F File Offset: 0x0018773F
		public static void ApplyByDeath(Clan clan, Hero companion)
		{
			RemoveCompanionAction.ApplyInternal(clan, companion, RemoveCompanionAction.RemoveCompanionDetail.Death);
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x00189549 File Offset: 0x00187749
		public static void ApplyByByTurningToLord(Clan clan, Hero companion)
		{
			RemoveCompanionAction.ApplyInternal(clan, companion, RemoveCompanionAction.RemoveCompanionDetail.ByTurningToLord);
		}

		// Token: 0x020008ED RID: 2285
		public enum RemoveCompanionDetail
		{
			// Token: 0x040026A5 RID: 9893
			Fire,
			// Token: 0x040026A6 RID: 9894
			Death,
			// Token: 0x040026A7 RID: 9895
			AfterQuest,
			// Token: 0x040026A8 RID: 9896
			ByTurningToLord
		}
	}
}
