using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Intermission
{
	// Token: 0x0200008F RID: 143
	public class MPIntermissionMapItemVM : ViewModel
	{
		// Token: 0x06000DB6 RID: 3510 RVA: 0x0002A093 File Offset: 0x00028293
		public MPIntermissionMapItemVM(string mapID, Action<MPIntermissionMapItemVM> onPlayerVoted)
		{
			this.MapID = mapID;
			this._onPlayerVoted = onPlayerVoted;
			this.RefreshValues();
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0002A0B0 File Offset: 0x000282B0
		public override void RefreshValues()
		{
			TextObject textObject;
			if (GameTexts.TryGetText("str_multiplayer_scene_name", out textObject, this.MapID))
			{
				this.MapName = textObject.ToString();
				return;
			}
			this.MapName = this.MapID;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0002A0EA File Offset: 0x000282EA
		public void ExecuteVote()
		{
			this._onPlayerVoted(this);
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0002A0F8 File Offset: 0x000282F8
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x0002A100 File Offset: 0x00028300
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0002A11E File Offset: 0x0002831E
		// (set) Token: 0x06000DBC RID: 3516 RVA: 0x0002A126 File Offset: 0x00028326
		[DataSourceProperty]
		public string MapID
		{
			get
			{
				return this._mapID;
			}
			set
			{
				if (value != this._mapID)
				{
					this._mapID = value;
					base.OnPropertyChangedWithValue<string>(value, "MapID");
				}
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0002A149 File Offset: 0x00028349
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0002A151 File Offset: 0x00028351
		[DataSourceProperty]
		public string MapName
		{
			get
			{
				return this._mapName;
			}
			set
			{
				if (value != this._mapName)
				{
					this._mapName = value;
					base.OnPropertyChangedWithValue<string>(value, "MapName");
				}
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0002A174 File Offset: 0x00028374
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0002A17C File Offset: 0x0002837C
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

		// Token: 0x0400063F RID: 1599
		private readonly Action<MPIntermissionMapItemVM> _onPlayerVoted;

		// Token: 0x04000640 RID: 1600
		private bool _isSelected;

		// Token: 0x04000641 RID: 1601
		private string _mapID;

		// Token: 0x04000642 RID: 1602
		private string _mapName;

		// Token: 0x04000643 RID: 1603
		private int _votes;
	}
}
