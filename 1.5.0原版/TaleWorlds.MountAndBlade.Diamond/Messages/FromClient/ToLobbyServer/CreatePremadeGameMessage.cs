using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000089 RID: 137
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class CreatePremadeGameMessage : Message
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00003CC2 File Offset: 0x00001EC2
		// (set) Token: 0x06000299 RID: 665 RVA: 0x00003CCA File Offset: 0x00001ECA
		[JsonProperty]
		public string PremadeGameName { get; private set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00003CD3 File Offset: 0x00001ED3
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00003CDB File Offset: 0x00001EDB
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00003CE4 File Offset: 0x00001EE4
		// (set) Token: 0x0600029D RID: 669 RVA: 0x00003CEC File Offset: 0x00001EEC
		[JsonProperty]
		public string MapName { get; private set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00003CF5 File Offset: 0x00001EF5
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00003CFD File Offset: 0x00001EFD
		[JsonProperty]
		public string FactionA { get; private set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00003D06 File Offset: 0x00001F06
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00003D0E File Offset: 0x00001F0E
		[JsonProperty]
		public string FactionB { get; private set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00003D17 File Offset: 0x00001F17
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00003D1F File Offset: 0x00001F1F
		[JsonProperty]
		public string Password { get; private set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00003D28 File Offset: 0x00001F28
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x00003D30 File Offset: 0x00001F30
		[JsonProperty]
		public PremadeGameType PremadeGameType { get; private set; }

		// Token: 0x060002A6 RID: 678 RVA: 0x00003D39 File Offset: 0x00001F39
		public CreatePremadeGameMessage()
		{
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00003D41 File Offset: 0x00001F41
		public CreatePremadeGameMessage(string premadeGameName, string gameType, string mapName, string factionA, string factionB, string password, PremadeGameType premadeGameType)
		{
			this.PremadeGameName = premadeGameName;
			this.GameType = gameType;
			this.MapName = mapName;
			this.FactionA = factionA;
			this.FactionB = factionB;
			this.Password = password;
			this.PremadeGameType = premadeGameType;
		}
	}
}
