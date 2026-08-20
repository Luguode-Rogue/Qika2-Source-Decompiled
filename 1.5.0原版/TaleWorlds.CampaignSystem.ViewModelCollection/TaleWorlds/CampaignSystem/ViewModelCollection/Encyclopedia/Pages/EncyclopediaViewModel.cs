using System;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages
{
	// Token: 0x020000DD RID: 221
	public class EncyclopediaViewModel : Attribute
	{
		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00052D9A File Offset: 0x00050F9A
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00052DA2 File Offset: 0x00050FA2
		public Type PageTargetType { get; private set; }

		// Token: 0x060014CB RID: 5323 RVA: 0x00052DAB File Offset: 0x00050FAB
		public EncyclopediaViewModel(Type pageTargetType)
		{
			this.PageTargetType = pageTargetType;
		}
	}
}
