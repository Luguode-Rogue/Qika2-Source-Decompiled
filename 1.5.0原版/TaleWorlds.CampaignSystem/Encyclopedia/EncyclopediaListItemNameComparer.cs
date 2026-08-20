using System;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x02000181 RID: 385
	internal class EncyclopediaListItemNameComparer : EncyclopediaListItemComparerBase
	{
		// Token: 0x06001C16 RID: 7190 RVA: 0x00090D29 File Offset: 0x0008EF29
		public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
		{
			return base.ResolveEquality(x, y);
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x00090D33 File Offset: 0x0008EF33
		public override string GetComparedValueText(EncyclopediaListItem item)
		{
			return "";
		}
	}
}
