using System;
using NavalDLC.ComponentInterfaces;
using TaleWorlds.CampaignSystem;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000117 RID: 279
	public class NavalDLCClanShipOwnershipModel : ClanShipOwnershipModel
	{
		// Token: 0x06001425 RID: 5157 RVA: 0x00091149 File Offset: 0x0008F349
		public override int GetIdealShipNumberForClan(Clan clan)
		{
			return Campaign.Current.Models.ClanTierModel.GetPartyLimitForTier(clan, clan.Tier) * 3;
		}
	}
}
