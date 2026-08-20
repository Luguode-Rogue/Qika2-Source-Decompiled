using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000C7 RID: 199
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class UpdateCustomGameData : Message
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00004746 File Offset: 0x00002946
		// (set) Token: 0x06000398 RID: 920 RVA: 0x0000474E File Offset: 0x0000294E
		[JsonProperty]
		public string NewGameType { get; private set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00004757 File Offset: 0x00002957
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0000475F File Offset: 0x0000295F
		[JsonProperty]
		public string NewMap { get; private set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00004768 File Offset: 0x00002968
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00004770 File Offset: 0x00002970
		[JsonProperty]
		public int NewMaxNumberOfPlayers { get; private set; }

		// Token: 0x0600039D RID: 925 RVA: 0x00004779 File Offset: 0x00002979
		public UpdateCustomGameData()
		{
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00004781 File Offset: 0x00002981
		public UpdateCustomGameData(string newGameType, string newMap, int newMaxNumberOfPlayers)
		{
			this.NewGameType = newGameType;
			this.NewMap = newMap;
			this.NewMaxNumberOfPlayers = newMaxNumberOfPlayers;
		}
	}
}
