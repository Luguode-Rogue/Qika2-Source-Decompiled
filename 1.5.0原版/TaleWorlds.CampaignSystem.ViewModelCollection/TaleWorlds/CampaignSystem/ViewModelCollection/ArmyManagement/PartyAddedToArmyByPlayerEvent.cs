using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ArmyManagement
{
	// Token: 0x02000165 RID: 357
	public class PartyAddedToArmyByPlayerEvent : EventBase
	{
		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x0007CB48 File Offset: 0x0007AD48
		// (set) Token: 0x06002314 RID: 8980 RVA: 0x0007CB50 File Offset: 0x0007AD50
		public MobileParty AddedParty { get; private set; }

		// Token: 0x06002315 RID: 8981 RVA: 0x0007CB59 File Offset: 0x0007AD59
		public PartyAddedToArmyByPlayerEvent(MobileParty addedParty)
		{
			this.AddedParty = addedParty;
		}
	}
}
