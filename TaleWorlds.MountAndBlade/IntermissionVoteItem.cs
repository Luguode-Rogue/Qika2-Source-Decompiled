using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000304 RID: 772
	public class IntermissionVoteItem
	{
		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x000AA6A5 File Offset: 0x000A88A5
		// (set) Token: 0x06002C33 RID: 11315 RVA: 0x000AA6AD File Offset: 0x000A88AD
		public int VoteCount { get; private set; }

		// Token: 0x06002C34 RID: 11316 RVA: 0x000AA6B6 File Offset: 0x000A88B6
		public IntermissionVoteItem(string id, int index)
		{
			this.Id = id;
			this.Index = index;
			this.VoteCount = 0;
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x000AA6D3 File Offset: 0x000A88D3
		public void SetVoteCount(int voteCount)
		{
			this.VoteCount = voteCount;
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000AA6DC File Offset: 0x000A88DC
		public void IncreaseVoteCount(int incrementAmount)
		{
			this.VoteCount += incrementAmount;
		}

		// Token: 0x0400116F RID: 4463
		public readonly string Id;

		// Token: 0x04001170 RID: 4464
		public readonly int Index;
	}
}
