using System;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x02000183 RID: 387
	public class EncyclopediaSortController
	{
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00090DB3 File Offset: 0x0008EFB3
		public TextObject Name { get; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x00090DBB File Offset: 0x0008EFBB
		public EncyclopediaListItemComparerBase Comparer { get; }

		// Token: 0x06001C24 RID: 7204 RVA: 0x00090DC3 File Offset: 0x0008EFC3
		public EncyclopediaSortController(TextObject name, EncyclopediaListItemComparerBase comparer)
		{
			this.Name = name;
			this.Comparer = comparer;
		}
	}
}
