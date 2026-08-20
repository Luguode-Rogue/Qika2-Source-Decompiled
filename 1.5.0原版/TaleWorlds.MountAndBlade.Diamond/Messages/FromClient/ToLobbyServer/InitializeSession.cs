using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000AD RID: 173
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class InitializeSession : LoginMessage
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00004137 File Offset: 0x00002337
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000413F File Offset: 0x0000233F
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00004148 File Offset: 0x00002348
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00004150 File Offset: 0x00002350
		[JsonProperty]
		public string PlayerName { get; private set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00004159 File Offset: 0x00002359
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00004161 File Offset: 0x00002361
		[JsonProperty]
		public ApplicationVersion ApplicationVersion { get; private set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000416A File Offset: 0x0000236A
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00004172 File Offset: 0x00002372
		[JsonProperty]
		public string ConnectionPassword { get; private set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000417B File Offset: 0x0000237B
		// (set) Token: 0x06000311 RID: 785 RVA: 0x00004183 File Offset: 0x00002383
		[JsonProperty]
		public ModuleInfoModel[] LoadedModules { get; private set; }

		// Token: 0x06000312 RID: 786 RVA: 0x0000418C File Offset: 0x0000238C
		public InitializeSession()
		{
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00004194 File Offset: 0x00002394
		public InitializeSession(PlayerId playerId, string playerName, AccessObject accessObject, ApplicationVersion applicationVersion, string connectionPassword, ModuleInfoModel[] loadedModules) : base(playerId.ConvertToPeerId(), accessObject)
		{
			this.PlayerId = playerId;
			this.PlayerName = playerName;
			this.ApplicationVersion = applicationVersion;
			this.ConnectionPassword = connectionPassword;
			this.LoadedModules = loadedModules;
		}
	}
}
