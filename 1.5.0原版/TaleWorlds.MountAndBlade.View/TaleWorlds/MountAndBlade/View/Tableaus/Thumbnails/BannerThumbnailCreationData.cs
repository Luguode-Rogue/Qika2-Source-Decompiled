using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails
{
	// Token: 0x02000042 RID: 66
	public class BannerThumbnailCreationData : BannerThumbnailCreationBaseData
	{
		// Token: 0x06000243 RID: 579 RVA: 0x0000F343 File Offset: 0x0000D543
		public BannerThumbnailCreationData(Banner banner, Action<Texture> setAction, Action cancelAction, BannerDebugInfo debugInfo, bool isTableauOrNineGrid, bool isLarge) : base(banner, setAction, cancelAction, debugInfo, isTableauOrNineGrid, isLarge)
		{
		}
	}
}
