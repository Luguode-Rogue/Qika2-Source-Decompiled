using System;

namespace SandBox.ViewModelCollection.GameOver
{
	// Token: 0x0200005B RID: 91
	public class StatItem
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x00014F4C File Offset: 0x0001314C
		public StatItem(string id, string value, StatItem.StatType type = StatItem.StatType.None)
		{
			this.ID = id;
			this.Value = value;
			this.Type = type;
		}

		// Token: 0x040002CA RID: 714
		public readonly string ID;

		// Token: 0x040002CB RID: 715
		public readonly string Value;

		// Token: 0x040002CC RID: 716
		public readonly StatItem.StatType Type;

		// Token: 0x020000BB RID: 187
		public enum StatType
		{
			// Token: 0x0400043C RID: 1084
			None,
			// Token: 0x0400043D RID: 1085
			Influence,
			// Token: 0x0400043E RID: 1086
			Issue,
			// Token: 0x0400043F RID: 1087
			Tournament,
			// Token: 0x04000440 RID: 1088
			Gold,
			// Token: 0x04000441 RID: 1089
			Crime,
			// Token: 0x04000442 RID: 1090
			Kill
		}
	}
}
