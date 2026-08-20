using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000103 RID: 259
	[Serializable]
	public class ClanCreationPlayerData
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x00006FC9 File Offset: 0x000051C9
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00006FD1 File Offset: 0x000051D1
		public PlayerSessionId PlayerSessionId { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00006FDA File Offset: 0x000051DA
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00006FE2 File Offset: 0x000051E2
		public ClanCreationAnswer ClanCreationAnswer { get; private set; }

		// Token: 0x06000582 RID: 1410 RVA: 0x00006FEB File Offset: 0x000051EB
		public ClanCreationPlayerData(PlayerSessionId playerSessionId, ClanCreationAnswer answer)
		{
			this.PlayerSessionId = playerSessionId;
			this.ClanCreationAnswer = answer;
		}
	}
}
