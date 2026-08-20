using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FactionBanVote
{
	// Token: 0x0200009E RID: 158
	public class MultiplayerFactionBanVoteVM : ViewModel
	{
		// Token: 0x06000F3D RID: 3901 RVA: 0x0002EFDF File Offset: 0x0002D1DF
		public MultiplayerFactionBanVoteVM(BasicCultureObject culture, Action<MultiplayerFactionBanVoteVM> onSelect)
		{
			this.Culture = culture;
			this._onSelect = onSelect;
			this._isEnabled = true;
			this._name = culture.Name.ToString();
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x0002F00D File Offset: 0x0002D20D
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x0002F015 File Offset: 0x0002D215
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
					if (value)
					{
						this._onSelect(this);
					}
				}
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x0002F042 File Offset: 0x0002D242
		// (set) Token: 0x06000F41 RID: 3905 RVA: 0x0002F04A File Offset: 0x0002D24A
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x0002F068 File Offset: 0x0002D268
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x0002F070 File Offset: 0x0002D270
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x04000705 RID: 1797
		private readonly Action<MultiplayerFactionBanVoteVM> _onSelect;

		// Token: 0x04000706 RID: 1798
		public readonly BasicCultureObject Culture;

		// Token: 0x04000707 RID: 1799
		private string _name;

		// Token: 0x04000708 RID: 1800
		private bool _isEnabled;

		// Token: 0x04000709 RID: 1801
		private bool _isSelected;
	}
}
