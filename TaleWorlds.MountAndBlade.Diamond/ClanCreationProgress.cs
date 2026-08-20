using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000102 RID: 258
	[Serializable]
	public class ClanCreationProgress
	{
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00006F4C File Offset: 0x0000514C
		public Progress Progress
		{
			get
			{
				int num = 0;
				int num2 = 0;
				foreach (ClanCreationPlayerData clanCreationPlayerData2 in this.ClanCreationPlayerData)
				{
					if (clanCreationPlayerData2.ClanCreationAnswer == ClanCreationAnswer.Accepted)
					{
						num++;
					}
					else if (clanCreationPlayerData2.ClanCreationAnswer == ClanCreationAnswer.Declined)
					{
						num2++;
					}
				}
				if (num == this.ClanCreationPlayerData.Length)
				{
					return Progress.Success;
				}
				if (num2 > 0)
				{
					return Progress.Fail;
				}
				return Progress.Undecided;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00006FA9 File Offset: 0x000051A9
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00006FB1 File Offset: 0x000051B1
		public ClanCreationPlayerData[] ClanCreationPlayerData { get; private set; }

		// Token: 0x0600057D RID: 1405 RVA: 0x00006FBA File Offset: 0x000051BA
		public ClanCreationProgress(ClanCreationPlayerData[] clanCreationPlayerData)
		{
			this.ClanCreationPlayerData = clanCreationPlayerData;
		}
	}
}
