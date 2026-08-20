using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace TaleWorlds.MountAndBlade.View.Tableaus
{
	// Token: 0x02000031 RID: 49
	public abstract class BannerThumbnailCreationBaseData : ThumbnailCreationData
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00009C20 File Offset: 0x00007E20
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00009C28 File Offset: 0x00007E28
		public Banner Banner { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00009C31 File Offset: 0x00007E31
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00009C39 File Offset: 0x00007E39
		public BannerDebugInfo DebugInfo { get; private set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00009C42 File Offset: 0x00007E42
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00009C4A File Offset: 0x00007E4A
		public bool IsTableauOrNineGrid { get; private set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00009C53 File Offset: 0x00007E53
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00009C5B File Offset: 0x00007E5B
		public bool IsLarge { get; private set; }

		// Token: 0x0600016F RID: 367 RVA: 0x00009C64 File Offset: 0x00007E64
		public BannerThumbnailCreationBaseData(Banner banner, Action<Texture> setAction, Action cancelAction, BannerDebugInfo debugInfo, bool isTableauOrNineGrid, bool isLarge) : base("", setAction, cancelAction)
		{
			this.Banner = banner;
			this.DebugInfo = debugInfo;
			this.IsTableauOrNineGrid = isTableauOrNineGrid;
			this.IsLarge = isLarge;
			base.RenderId = this.CreateRenderId();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00009CA0 File Offset: 0x00007EA0
		private string CreateRenderId()
		{
			string str = "BannerThumbnail";
			if (this.IsTableauOrNineGrid)
			{
				if (this.IsLarge)
				{
					str = "BannerTableauLarge";
				}
				else
				{
					str = "BannerTableauSmall";
				}
			}
			return str + ":" + this.Banner.BannerCode;
		}
	}
}
