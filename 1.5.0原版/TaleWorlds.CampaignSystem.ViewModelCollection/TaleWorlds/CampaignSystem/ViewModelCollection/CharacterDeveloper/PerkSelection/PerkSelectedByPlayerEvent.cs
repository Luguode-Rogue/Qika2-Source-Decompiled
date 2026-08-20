using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.CharacterDeveloper.PerkSelection
{
	// Token: 0x0200014F RID: 335
	public class PerkSelectedByPlayerEvent : EventBase
	{
		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x00075788 File Offset: 0x00073988
		// (set) Token: 0x060020AA RID: 8362 RVA: 0x00075790 File Offset: 0x00073990
		public PerkObject SelectedPerk { get; private set; }

		// Token: 0x060020AB RID: 8363 RVA: 0x00075799 File Offset: 0x00073999
		public PerkSelectedByPlayerEvent(PerkObject selectedPerk)
		{
			this.SelectedPerk = selectedPerk;
		}
	}
}
