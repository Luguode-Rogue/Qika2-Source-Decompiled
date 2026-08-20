using System;
using TaleWorlds.Core;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.CharacterDeveloper
{
	// Token: 0x0200014C RID: 332
	public class FocusAddedByPlayerEvent : EventBase
	{
		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x000752A6 File Offset: 0x000734A6
		// (set) Token: 0x0600208D RID: 8333 RVA: 0x000752AE File Offset: 0x000734AE
		public Hero AddedPlayer { get; private set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x000752B7 File Offset: 0x000734B7
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x000752BF File Offset: 0x000734BF
		public SkillObject AddedSkill { get; private set; }

		// Token: 0x06002090 RID: 8336 RVA: 0x000752C8 File Offset: 0x000734C8
		public FocusAddedByPlayerEvent(Hero addedPlayer, SkillObject addedSkill)
		{
			this.AddedPlayer = addedPlayer;
			this.AddedSkill = addedSkill;
		}
	}
}
