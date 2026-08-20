using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004E3 RID: 1251
	public static class MakeHeroFugitiveAction
	{
		// Token: 0x06004DBB RID: 19899 RVA: 0x00188D98 File Offset: 0x00186F98
		private static void ApplyInternal(Hero fugitive, bool showNotification)
		{
			if (fugitive.IsAlive)
			{
				if (fugitive.PartyBelongedTo != null)
				{
					if (fugitive.PartyBelongedTo.LeaderHero == fugitive)
					{
						DestroyPartyAction.Apply(null, fugitive.PartyBelongedTo);
					}
					else
					{
						fugitive.PartyBelongedTo.MemberRoster.RemoveTroop(fugitive.CharacterObject, 1, default(UniqueTroopDescriptor), 0);
					}
				}
				if (fugitive.CurrentSettlement != null)
				{
					LeaveSettlementAction.ApplyForCharacterOnly(fugitive);
				}
				fugitive.ChangeState(Hero.CharacterStates.Fugitive);
				CampaignEventDispatcher.Instance.OnCharacterBecameFugitive(fugitive, showNotification);
			}
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x00188E13 File Offset: 0x00187013
		public static void Apply(Hero fugitive, bool showNotification = false)
		{
			MakeHeroFugitiveAction.ApplyInternal(fugitive, showNotification);
		}
	}
}
