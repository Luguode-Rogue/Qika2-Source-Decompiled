using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000100 RID: 256
	[Serializable]
	public class ChatRoomInformationForClient
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00006E71 File Offset: 0x00005071
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00006E79 File Offset: 0x00005079
		[JsonProperty]
		public Guid RoomId { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00006E82 File Offset: 0x00005082
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00006E8A File Offset: 0x0000508A
		[JsonProperty]
		public string Name { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00006E93 File Offset: 0x00005093
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00006E9B File Offset: 0x0000509B
		[JsonProperty]
		public string Endpoint { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00006EA4 File Offset: 0x000050A4
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x00006EAC File Offset: 0x000050AC
		[JsonProperty]
		public string RoomColor { get; private set; }

		// Token: 0x0600056F RID: 1391 RVA: 0x00006EB5 File Offset: 0x000050B5
		public ChatRoomInformationForClient()
		{
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00006EBD File Offset: 0x000050BD
		public ChatRoomInformationForClient(Guid roomId, string name, string endpoint, string color)
		{
			this.RoomId = roomId;
			this.Name = name;
			this.Endpoint = endpoint;
			this.RoomColor = color;
		}
	}
}
