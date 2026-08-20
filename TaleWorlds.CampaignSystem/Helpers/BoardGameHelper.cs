using System;

namespace Helpers
{
	// Token: 0x0200001B RID: 27
	public static class BoardGameHelper
	{
		// Token: 0x0200050C RID: 1292
		public enum AIDifficulty
		{
			// Token: 0x04001618 RID: 5656
			Easy,
			// Token: 0x04001619 RID: 5657
			Normal,
			// Token: 0x0400161A RID: 5658
			Hard,
			// Token: 0x0400161B RID: 5659
			NumTypes
		}

		// Token: 0x0200050D RID: 1293
		public enum BoardGameState
		{
			// Token: 0x0400161D RID: 5661
			None,
			// Token: 0x0400161E RID: 5662
			Win,
			// Token: 0x0400161F RID: 5663
			Loss,
			// Token: 0x04001620 RID: 5664
			Draw
		}
	}
}
