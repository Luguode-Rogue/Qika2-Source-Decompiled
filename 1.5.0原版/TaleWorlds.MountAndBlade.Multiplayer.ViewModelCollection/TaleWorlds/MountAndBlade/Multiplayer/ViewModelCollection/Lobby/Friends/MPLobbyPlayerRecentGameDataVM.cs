using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x02000059 RID: 89
	public class MPLobbyPlayerRecentGameDataVM : ViewModel
	{
		// Token: 0x06000881 RID: 2177 RVA: 0x0001B6FF File Offset: 0x000198FF
		public MPLobbyPlayerRecentGameDataVM(int result, string gameType, string map, string date)
		{
			this.Result = result;
			this.GameType = gameType;
			this.Map = map;
			this.Date = date;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0001B724 File Offset: 0x00019924
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x0001B72C File Offset: 0x0001992C
		[DataSourceProperty]
		public int Result
		{
			get
			{
				return this._result;
			}
			set
			{
				if (value != this._result)
				{
					this._result = value;
					base.OnPropertyChangedWithValue(value, "Result");
				}
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0001B74A File Offset: 0x0001994A
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x0001B752 File Offset: 0x00019952
		[DataSourceProperty]
		public string GameType
		{
			get
			{
				return this._gameType;
			}
			set
			{
				if (value != this._gameType)
				{
					this._gameType = value;
					base.OnPropertyChangedWithValue<string>(value, "GameType");
				}
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0001B775 File Offset: 0x00019975
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x0001B77D File Offset: 0x0001997D
		[DataSourceProperty]
		public string Map
		{
			get
			{
				return this._map;
			}
			set
			{
				if (value != this._map)
				{
					this._map = value;
					base.OnPropertyChangedWithValue<string>(value, "Map");
				}
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0001B7A0 File Offset: 0x000199A0
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x0001B7A8 File Offset: 0x000199A8
		[DataSourceProperty]
		public string Date
		{
			get
			{
				return this._date;
			}
			set
			{
				if (value != this._date)
				{
					this._date = value;
					base.OnPropertyChangedWithValue<string>(value, "Date");
				}
			}
		}

		// Token: 0x040003F4 RID: 1012
		private int _result;

		// Token: 0x040003F5 RID: 1013
		private string _gameType;

		// Token: 0x040003F6 RID: 1014
		private string _map;

		// Token: 0x040003F7 RID: 1015
		private string _date;
	}
}
