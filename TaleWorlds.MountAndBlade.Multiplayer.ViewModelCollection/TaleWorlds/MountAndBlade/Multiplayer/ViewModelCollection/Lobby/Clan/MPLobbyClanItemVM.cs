using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x0200006C RID: 108
	public class MPLobbyClanItemVM : ViewModel
	{
		// Token: 0x06000A85 RID: 2693 RVA: 0x000206A4 File Offset: 0x0001E8A4
		public MPLobbyClanItemVM(string name, string tag, string sigilCode, int gamesWon, int gamesLost, int ranking, bool isOwnClan)
		{
			this._name = name;
			this._tag = tag;
			this._sigilCode = sigilCode;
			this.GamesWon = gamesWon;
			this.GamesLost = gamesLost;
			this.Ranking = ranking;
			this.IsOwnClan = isOwnClan;
			this.RefreshValues();
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x000206F4 File Offset: 0x0001E8F4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.SigilImage = new BannerImageIdentifierVM(new Banner(this._sigilCode), false);
			GameTexts.SetVariable("STR", this._tag);
			string content = new TextObject("{=uTXYEAOg}[{STR}]", null).ToString();
			GameTexts.SetVariable("STR1", this._name);
			GameTexts.SetVariable("STR2", content);
			this.NameWithTag = GameTexts.FindText("str_STR1_space_STR2", null).ToString();
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00020770 File Offset: 0x0001E970
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x00020778 File Offset: 0x0001E978
		[DataSourceProperty]
		public string NameWithTag
		{
			get
			{
				return this._nameWithTag;
			}
			set
			{
				if (value != this._nameWithTag)
				{
					this._nameWithTag = value;
					base.OnPropertyChangedWithValue<string>(value, "NameWithTag");
				}
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0002079B File Offset: 0x0001E99B
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x000207A3 File Offset: 0x0001E9A3
		[DataSourceProperty]
		public int MemberCount
		{
			get
			{
				return this._memberCount;
			}
			set
			{
				if (value != this._memberCount)
				{
					this._memberCount = value;
					base.OnPropertyChangedWithValue(value, "MemberCount");
				}
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x000207C1 File Offset: 0x0001E9C1
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x000207C9 File Offset: 0x0001E9C9
		[DataSourceProperty]
		public int GamesWon
		{
			get
			{
				return this._gamesWon;
			}
			set
			{
				if (value != this._gamesWon)
				{
					this._gamesWon = value;
					base.OnPropertyChangedWithValue(value, "GamesWon");
				}
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x000207E7 File Offset: 0x0001E9E7
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x000207EF File Offset: 0x0001E9EF
		[DataSourceProperty]
		public int GamesLost
		{
			get
			{
				return this._gamesLost;
			}
			set
			{
				if (value != this._gamesLost)
				{
					this._gamesLost = value;
					base.OnPropertyChangedWithValue(value, "GamesLost");
				}
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x0002080D File Offset: 0x0001EA0D
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00020815 File Offset: 0x0001EA15
		[DataSourceProperty]
		public int Ranking
		{
			get
			{
				return this._ranking;
			}
			set
			{
				if (value != this._ranking)
				{
					this._ranking = value;
					base.OnPropertyChangedWithValue(value, "Ranking");
				}
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00020833 File Offset: 0x0001EA33
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0002083B File Offset: 0x0001EA3B
		[DataSourceProperty]
		public bool IsOwnClan
		{
			get
			{
				return this._isOwnClan;
			}
			set
			{
				if (value != this._isOwnClan)
				{
					this._isOwnClan = value;
					base.OnPropertyChangedWithValue(value, "IsOwnClan");
				}
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00020859 File Offset: 0x0001EA59
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x00020861 File Offset: 0x0001EA61
		[DataSourceProperty]
		public BannerImageIdentifierVM SigilImage
		{
			get
			{
				return this._sigilImage;
			}
			set
			{
				if (value != this._sigilImage)
				{
					this._sigilImage = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "SigilImage");
				}
			}
		}

		// Token: 0x040004C9 RID: 1225
		private string _name;

		// Token: 0x040004CA RID: 1226
		private string _tag;

		// Token: 0x040004CB RID: 1227
		private string _sigilCode;

		// Token: 0x040004CC RID: 1228
		private string _nameWithTag;

		// Token: 0x040004CD RID: 1229
		private int _memberCount;

		// Token: 0x040004CE RID: 1230
		private int _gamesWon;

		// Token: 0x040004CF RID: 1231
		private int _gamesLost;

		// Token: 0x040004D0 RID: 1232
		private int _ranking;

		// Token: 0x040004D1 RID: 1233
		private bool _isOwnClan;

		// Token: 0x040004D2 RID: 1234
		private BannerImageIdentifierVM _sigilImage;
	}
}
