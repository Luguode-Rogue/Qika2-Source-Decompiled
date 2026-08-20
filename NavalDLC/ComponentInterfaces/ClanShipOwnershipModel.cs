using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x02000158 RID: 344
	public abstract class ClanShipOwnershipModel : MBGameModel<ClanShipOwnershipModel>
	{
		// Token: 0x060016B0 RID: 5808
		public abstract int GetIdealShipNumberForClan(Clan clan);
	}
}
