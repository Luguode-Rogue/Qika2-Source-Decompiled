using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	public class JoinGameData
	{
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0000BEBF File Offset: 0x0000A0BF
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0000BEC7 File Offset: 0x0000A0C7
		public GameServerProperties GameServerProperties { get; set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0000BED0 File Offset: 0x0000A0D0
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0000BED8 File Offset: 0x0000A0D8
		public int PeerIndex { get; set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0000BEE1 File Offset: 0x0000A0E1
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0000BEE9 File Offset: 0x0000A0E9
		public int SessionKey { get; set; }

		// Token: 0x060007F5 RID: 2037 RVA: 0x0000BEF2 File Offset: 0x0000A0F2
		public JoinGameData()
		{
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0000BEFA File Offset: 0x0000A0FA
		public JoinGameData(GameServerProperties gameServerProperties, int peerIndex, int sessionKey)
		{
			this.GameServerProperties = gameServerProperties;
			this.PeerIndex = peerIndex;
			this.SessionKey = sessionKey;
		}
	}
}
