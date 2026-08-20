using System;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.OfficialGame
{
	// Token: 0x02000043 RID: 67
	public class MPMatchmakingRegionSelectorItemVM : SelectorItemVM
	{
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x000149AA File Offset: 0x00012BAA
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x000149B2 File Offset: 0x00012BB2
		public string RegionCode { get; private set; }

		// Token: 0x0600065B RID: 1627 RVA: 0x000149BB File Offset: 0x00012BBB
		public MPMatchmakingRegionSelectorItemVM(string regionCode, TextObject regionName) : base(regionName)
		{
			this.RegionCode = regionCode;
			this.IsRegionNone = (regionCode == "None");
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x000149DC File Offset: 0x00012BDC
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x000149E4 File Offset: 0x00012BE4
		[DataSourceProperty]
		public bool IsRegionNone
		{
			get
			{
				return this._isRegionNone;
			}
			set
			{
				if (value != this._isRegionNone)
				{
					this._isRegionNone = value;
					base.OnPropertyChangedWithValue(value, "IsRegionNone");
				}
			}
		}

		// Token: 0x040002FE RID: 766
		private bool _isRegionNone;
	}
}
