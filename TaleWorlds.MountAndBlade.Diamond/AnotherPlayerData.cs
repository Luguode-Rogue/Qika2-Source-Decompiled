using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000129 RID: 297
	[Serializable]
	public class AnotherPlayerData
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0000BACB File Offset: 0x00009CCB
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0000BAD3 File Offset: 0x00009CD3
		public AnotherPlayerState PlayerState { get; set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0000BADC File Offset: 0x00009CDC
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		public int Experience { get; set; }

		// Token: 0x060007A7 RID: 1959 RVA: 0x0000BAED File Offset: 0x00009CED
		public AnotherPlayerData()
		{
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0000BAF5 File Offset: 0x00009CF5
		public AnotherPlayerData(AnotherPlayerState anotherPlayerState, int anotherPlayerExperience)
		{
			this.PlayerState = anotherPlayerState;
			this.Experience = anotherPlayerExperience;
		}
	}
}
