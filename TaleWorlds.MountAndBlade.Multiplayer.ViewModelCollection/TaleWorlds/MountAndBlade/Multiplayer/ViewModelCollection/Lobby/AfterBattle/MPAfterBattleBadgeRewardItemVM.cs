using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.AfterBattle
{
	// Token: 0x02000084 RID: 132
	public class MPAfterBattleBadgeRewardItemVM : MPAfterBattleRewardItemVM
	{
		// Token: 0x06000D0C RID: 3340 RVA: 0x0002843E File Offset: 0x0002663E
		public MPAfterBattleBadgeRewardItemVM(Badge badge)
		{
			base.Type = 1;
			base.Name = badge.Name.ToString();
			this.BadgeID = badge.StringId;
			this.RefreshValues();
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00028470 File Offset: 0x00026670
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x00028478 File Offset: 0x00026678
		[DataSourceProperty]
		public string BadgeID
		{
			get
			{
				return this._badgeID;
			}
			set
			{
				if (value != this._badgeID)
				{
					this._badgeID = value;
					base.OnPropertyChangedWithValue<string>(value, "BadgeID");
				}
			}
		}

		// Token: 0x040005E7 RID: 1511
		private string _badgeID;
	}
}
