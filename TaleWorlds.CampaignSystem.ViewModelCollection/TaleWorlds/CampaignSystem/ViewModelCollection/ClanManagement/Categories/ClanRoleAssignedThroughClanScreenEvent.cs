using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories
{
	// Token: 0x02000145 RID: 325
	public class ClanRoleAssignedThroughClanScreenEvent : EventBase
	{
		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06001F57 RID: 8023 RVA: 0x000719D5 File Offset: 0x0006FBD5
		// (set) Token: 0x06001F58 RID: 8024 RVA: 0x000719DD File Offset: 0x0006FBDD
		public PartyRole Role { get; private set; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x000719E6 File Offset: 0x0006FBE6
		// (set) Token: 0x06001F5A RID: 8026 RVA: 0x000719EE File Offset: 0x0006FBEE
		public Hero HeroObject { get; private set; }

		// Token: 0x06001F5B RID: 8027 RVA: 0x000719F7 File Offset: 0x0006FBF7
		public ClanRoleAssignedThroughClanScreenEvent(PartyRole role, Hero heroObject)
		{
			this.Role = role;
			this.HeroObject = heroObject;
		}
	}
}
