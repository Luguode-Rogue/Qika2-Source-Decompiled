using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B1 RID: 689
	public class BotData
	{
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x00090981 File Offset: 0x0008EB81
		public int Score
		{
			get
			{
				return this.KillCount * 3 + this.AssistCount;
			}
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x00090992 File Offset: 0x0008EB92
		public BotData()
		{
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x0009099A File Offset: 0x0008EB9A
		public BotData(int kill, int assist, int death, int alive)
		{
			this.KillCount = kill;
			this.DeathCount = death;
			this.AssistCount = assist;
			this.AliveCount = alive;
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x000909BF File Offset: 0x0008EBBF
		public bool IsAnyValid
		{
			get
			{
				return this.KillCount != 0 || this.DeathCount != 0 || this.AssistCount != 0 || this.AliveCount != 0;
			}
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000909E4 File Offset: 0x0008EBE4
		public void ResetKillDeathAssist()
		{
			this.KillCount = 0;
			this.DeathCount = 0;
			this.AssistCount = 0;
		}

		// Token: 0x04000EC7 RID: 3783
		public int AliveCount;

		// Token: 0x04000EC8 RID: 3784
		public int KillCount;

		// Token: 0x04000EC9 RID: 3785
		public int DeathCount;

		// Token: 0x04000ECA RID: 3786
		public int AssistCount;
	}
}
