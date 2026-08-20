using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000101 RID: 257
	[Serializable]
	public class ClanAnnouncement
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00006EE2 File Offset: 0x000050E2
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00006EEA File Offset: 0x000050EA
		[JsonProperty]
		public int Id { get; private set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00006EF3 File Offset: 0x000050F3
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00006EFB File Offset: 0x000050FB
		[JsonProperty]
		public string Announcement { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00006F04 File Offset: 0x00005104
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00006F0C File Offset: 0x0000510C
		[JsonProperty]
		public PlayerId AuthorId { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00006F15 File Offset: 0x00005115
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00006F1D File Offset: 0x0000511D
		[JsonProperty]
		public DateTime CreationTime { get; private set; }

		// Token: 0x06000579 RID: 1401 RVA: 0x00006F26 File Offset: 0x00005126
		public ClanAnnouncement(int id, string announcement, PlayerId authorId, DateTime creationTime)
		{
			this.Id = id;
			this.Announcement = announcement;
			this.AuthorId = authorId;
			this.CreationTime = creationTime;
		}
	}
}
