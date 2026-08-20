using System;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x0200017E RID: 382
	public struct EncyclopediaListItem
	{
		// Token: 0x06001BF5 RID: 7157 RVA: 0x00090659 File Offset: 0x0008E859
		public EncyclopediaListItem(object obj, string name, string description, string id, string typeName, bool playerCanSeeValues, Action onShowTooltip = null)
		{
			this.Object = obj;
			this.Name = name;
			this.Description = description;
			this.Id = id;
			this.TypeName = typeName;
			this.PlayerCanSeeValues = playerCanSeeValues;
			this.OnShowTooltip = onShowTooltip;
		}

		// Token: 0x0400094E RID: 2382
		public readonly object Object;

		// Token: 0x0400094F RID: 2383
		public readonly string Name;

		// Token: 0x04000950 RID: 2384
		public readonly string Description;

		// Token: 0x04000951 RID: 2385
		public readonly string Id;

		// Token: 0x04000952 RID: 2386
		public readonly string TypeName;

		// Token: 0x04000953 RID: 2387
		public readonly bool PlayerCanSeeValues;

		// Token: 0x04000954 RID: 2388
		public readonly Action OnShowTooltip;
	}
}
