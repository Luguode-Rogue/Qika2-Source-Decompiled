using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x02000403 RID: 1027
	public abstract class FormationArrangementModel : MBGameModel<FormationArrangementModel>
	{
		// Token: 0x0600383A RID: 14394
		public abstract List<FormationArrangementModel.ArrangementPosition> GetBannerBearerPositions(Formation formation, int maxCount);

		// Token: 0x020006AB RID: 1707
		public struct ArrangementPosition
		{
			// Token: 0x17000B14 RID: 2836
			// (get) Token: 0x0600425B RID: 16987 RVA: 0x000FF0A6 File Offset: 0x000FD2A6
			public bool IsValid
			{
				get
				{
					return this.FileIndex > -1 && this.RankIndex > -1;
				}
			}

			// Token: 0x17000B15 RID: 2837
			// (get) Token: 0x0600425C RID: 16988 RVA: 0x000FF0BC File Offset: 0x000FD2BC
			public static FormationArrangementModel.ArrangementPosition Invalid
			{
				get
				{
					return default(FormationArrangementModel.ArrangementPosition);
				}
			}

			// Token: 0x0600425D RID: 16989 RVA: 0x000FF0D2 File Offset: 0x000FD2D2
			public ArrangementPosition(int fileIndex = -1, int rankIndex = -1)
			{
				this.FileIndex = fileIndex;
				this.RankIndex = rankIndex;
			}

			// Token: 0x0400232A RID: 9002
			public readonly int FileIndex;

			// Token: 0x0400232B RID: 9003
			public readonly int RankIndex;
		}
	}
}
