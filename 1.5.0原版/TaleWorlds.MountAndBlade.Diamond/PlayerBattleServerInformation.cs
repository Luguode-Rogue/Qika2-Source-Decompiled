using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public class PlayerBattleServerInformation
	{
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0000CE1A File Offset: 0x0000B01A
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0000CE22 File Offset: 0x0000B022
		public int PeerIndex { get; set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0000CE2B File Offset: 0x0000B02B
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x0000CE33 File Offset: 0x0000B033
		public int SessionKey { get; set; }

		// Token: 0x060008A9 RID: 2217 RVA: 0x0000CE3C File Offset: 0x0000B03C
		public PlayerBattleServerInformation()
		{
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0000CE44 File Offset: 0x0000B044
		public PlayerBattleServerInformation(int peerIndex, int sessionKey)
		{
			this.PeerIndex = peerIndex;
			this.SessionKey = sessionKey;
		}
	}
}
