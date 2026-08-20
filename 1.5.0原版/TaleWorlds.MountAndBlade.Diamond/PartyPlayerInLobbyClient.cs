using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000128 RID: 296
	public class PartyPlayerInLobbyClient
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0000BA48 File Offset: 0x00009C48
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x0000BA50 File Offset: 0x00009C50
		public PlayerId PlayerId { get; private set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0000BA59 File Offset: 0x00009C59
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x0000BA61 File Offset: 0x00009C61
		public string Name { get; private set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0000BA6A File Offset: 0x00009C6A
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x0000BA72 File Offset: 0x00009C72
		public bool WaitingInvitation { get; private set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0000BA7B File Offset: 0x00009C7B
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x0000BA83 File Offset: 0x00009C83
		public bool IsPartyLeader { get; private set; }

		// Token: 0x0600079F RID: 1951 RVA: 0x0000BA8C File Offset: 0x00009C8C
		public PartyPlayerInLobbyClient(PlayerId playerId, string name, bool isPartyLeader = false)
		{
			this.PlayerId = playerId;
			this.Name = name;
			this.IsPartyLeader = isPartyLeader;
			this.WaitingInvitation = true;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0000BAB0 File Offset: 0x00009CB0
		public void SetAtParty()
		{
			this.WaitingInvitation = false;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0000BAB9 File Offset: 0x00009CB9
		public void SetLeader()
		{
			this.IsPartyLeader = true;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0000BAC2 File Offset: 0x00009CC2
		public void SetMember()
		{
			this.IsPartyLeader = false;
		}
	}
}
