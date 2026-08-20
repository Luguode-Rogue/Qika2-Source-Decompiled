using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Intermission
{
	// Token: 0x0200008E RID: 142
	public class MPIntermissionCultureItemVM : MPCultureItemVM
	{
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0002A04E File Offset: 0x0002824E
		public MPIntermissionCultureItemVM(string cultureCode, Action<MPIntermissionCultureItemVM> onPlayerVoted) : base(cultureCode, null)
		{
			this._onPlayerVoted = onPlayerVoted;
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0002A05F File Offset: 0x0002825F
		public void ExecuteVote()
		{
			this._onPlayerVoted(this);
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0002A06D File Offset: 0x0002826D
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0002A075 File Offset: 0x00028275
		[DataSourceProperty]
		public int Votes
		{
			get
			{
				return this._votes;
			}
			set
			{
				if (value != this._votes)
				{
					this._votes = value;
					base.OnPropertyChangedWithValue(value, "Votes");
				}
			}
		}

		// Token: 0x0400063D RID: 1597
		private readonly Action<MPIntermissionCultureItemVM> _onPlayerVoted;

		// Token: 0x0400063E RID: 1598
		private int _votes;
	}
}
