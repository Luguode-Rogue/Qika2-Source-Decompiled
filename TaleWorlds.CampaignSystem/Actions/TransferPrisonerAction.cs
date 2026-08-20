using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004F4 RID: 1268
	public static class TransferPrisonerAction
	{
		// Token: 0x06004DFD RID: 19965 RVA: 0x0018AA9C File Offset: 0x00188C9C
		private static void ApplyInternal(CharacterObject prisonerTroop, PartyBase prisonerOwnerParty, PartyBase newParty)
		{
			if (prisonerTroop.HeroObject == Hero.MainHero)
			{
				PlayerCaptivity.CaptorParty = newParty;
			}
			else
			{
				prisonerOwnerParty.PrisonRoster.AddToCounts(prisonerTroop, -1, false, 0, 0, true, -1);
				newParty.AddPrisoner(prisonerTroop, 1);
			}
			if (prisonerTroop.HeroObject != null && newParty.IsSettlement)
			{
				CampaignEventDispatcher.Instance.OnPrisonersChangeInSettlement(newParty.Settlement, null, prisonerTroop.HeroObject, false);
			}
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x0018AB02 File Offset: 0x00188D02
		public static void Apply(CharacterObject prisonerTroop, PartyBase prisonerOwnerParty, PartyBase newParty)
		{
			TransferPrisonerAction.ApplyInternal(prisonerTroop, prisonerOwnerParty, newParty);
		}
	}
}
