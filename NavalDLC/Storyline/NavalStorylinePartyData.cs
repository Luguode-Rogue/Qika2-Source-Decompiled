using System;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.Storyline
{
	// Token: 0x02000033 RID: 51
	public class NavalStorylinePartyData
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x000166E1 File Offset: 0x000148E1
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x000166E9 File Offset: 0x000148E9
		public bool IsQuestParty { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x000166F2 File Offset: 0x000148F2
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x000166FA File Offset: 0x000148FA
		public int PartySize { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00016703 File Offset: 0x00014903
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0001670B File Offset: 0x0001490B
		public PartyTemplateObject Template { get; set; }
	}
}
