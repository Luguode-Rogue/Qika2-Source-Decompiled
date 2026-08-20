using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.Library;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D5 RID: 213
	[MessageDescription("BattleServer", "BattleServerManager", true)]
	[Serializable]
	public class BattleServerReadyMessage : LoginMessage
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00004A69 File Offset: 0x00002C69
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00004A71 File Offset: 0x00002C71
		[JsonProperty]
		public ApplicationVersion ApplicationVersion { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00004A7A File Offset: 0x00002C7A
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00004A82 File Offset: 0x00002C82
		[JsonProperty]
		public string AssignedAddress { get; private set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00004A8B File Offset: 0x00002C8B
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00004A93 File Offset: 0x00002C93
		[JsonProperty]
		public ushort AssignedPort { get; private set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00004A9C File Offset: 0x00002C9C
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00004AA4 File Offset: 0x00002CA4
		[JsonProperty]
		public string Region { get; private set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00004AAD File Offset: 0x00002CAD
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00004AB5 File Offset: 0x00002CB5
		[JsonProperty]
		public sbyte Priority { get; private set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00004ABE File Offset: 0x00002CBE
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x00004AC6 File Offset: 0x00002CC6
		[JsonProperty]
		public string Password { get; private set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00004ACF File Offset: 0x00002CCF
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00004AD7 File Offset: 0x00002CD7
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x060003E8 RID: 1000 RVA: 0x00004AE0 File Offset: 0x00002CE0
		public BattleServerReadyMessage()
		{
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public BattleServerReadyMessage(PeerId peerId, ApplicationVersion applicationVersion, string assignedAddress, ushort assignedPort, string region, sbyte priority, string password, string gameType) : base(peerId, null)
		{
			this.ApplicationVersion = applicationVersion;
			this.AssignedAddress = assignedAddress;
			this.AssignedPort = assignedPort;
			this.Region = region;
			this.Priority = priority;
			this.Password = password;
			this.GameType = gameType;
		}
	}
}
