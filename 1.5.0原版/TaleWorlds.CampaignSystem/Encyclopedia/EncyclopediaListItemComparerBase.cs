using System;
using System.Collections.Generic;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x02000182 RID: 386
	public abstract class EncyclopediaListItemComparerBase : IComparer<EncyclopediaListItem>
	{
		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x00090D42 File Offset: 0x0008EF42
		// (set) Token: 0x06001C1A RID: 7194 RVA: 0x00090D4A File Offset: 0x0008EF4A
		public bool IsAscending { get; private set; }

		// Token: 0x06001C1B RID: 7195 RVA: 0x00090D53 File Offset: 0x0008EF53
		public void SetSortOrder(bool isAscending)
		{
			this.IsAscending = isAscending;
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x00090D5C File Offset: 0x0008EF5C
		public void SwitchSortOrder()
		{
			this.IsAscending = !this.IsAscending;
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x00090D6D File Offset: 0x0008EF6D
		public void SetDefaultSortOrder()
		{
			this.IsAscending = false;
		}

		// Token: 0x06001C1E RID: 7198
		public abstract int Compare(EncyclopediaListItem x, EncyclopediaListItem y);

		// Token: 0x06001C1F RID: 7199
		public abstract string GetComparedValueText(EncyclopediaListItem item);

		// Token: 0x06001C20 RID: 7200 RVA: 0x00090D76 File Offset: 0x0008EF76
		protected int ResolveEquality(EncyclopediaListItem x, EncyclopediaListItem y)
		{
			return x.Name.CompareTo(y.Name);
		}

		// Token: 0x04000963 RID: 2403
		protected readonly TextObject _emptyValue = new TextObject("{=4NaOKslb}-", null);

		// Token: 0x04000964 RID: 2404
		protected readonly TextObject _missingValue = new TextObject("{=keqS2dGa}???", null);
	}
}
