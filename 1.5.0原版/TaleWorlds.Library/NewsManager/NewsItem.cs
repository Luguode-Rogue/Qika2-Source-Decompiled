using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace TaleWorlds.Library.NewsManager
{
	// Token: 0x020000AB RID: 171
	public struct NewsItem
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00016C41 File Offset: 0x00014E41
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00016C49 File Offset: 0x00014E49
		public string Title { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00016C52 File Offset: 0x00014E52
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x00016C5A File Offset: 0x00014E5A
		public string Description { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00016C63 File Offset: 0x00014E63
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00016C6B File Offset: 0x00014E6B
		public string ImageSourcePath { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00016C74 File Offset: 0x00014E74
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00016C7C File Offset: 0x00014E7C
		public List<NewsType> Feeds { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00016C85 File Offset: 0x00014E85
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x00016C8D File Offset: 0x00014E8D
		public string NewsLink { get; set; }

		// Token: 0x020000F6 RID: 246
		[JsonConverter(typeof(StringEnumConverter))]
		public enum NewsTypes
		{
			// Token: 0x0400031C RID: 796
			LauncherSingleplayer,
			// Token: 0x0400031D RID: 797
			LauncherMultiplayer,
			// Token: 0x0400031E RID: 798
			MultiplayerLobby
		}
	}
}
