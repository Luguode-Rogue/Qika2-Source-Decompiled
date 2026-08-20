using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout
{
	// Token: 0x020000A6 RID: 166
	public class MPPerkVM : ViewModel
	{
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00030D32 File Offset: 0x0002EF32
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x00030D3A File Offset: 0x0002EF3A
		public int PerkIndex { get; private set; }

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00030D43 File Offset: 0x0002EF43
		public MPPerkVM(Action<MPPerkVM> onSelectPerk, IReadOnlyPerkObject perk, bool isSelectable, int perkIndex)
		{
			this.Perk = perk;
			this.PerkIndex = perkIndex;
			this._onSelectPerk = onSelectPerk;
			this.IconType = perk.IconId;
			this.IsSelectable = isSelectable;
			this.RefreshValues();
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00030D7C File Offset: 0x0002EF7C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.Perk.Name.ToString();
			this.Description = this.Perk.Description.ToString();
			GameTexts.SetVariable("newline", "\n");
			this.Hint = new HintViewModel(this.Perk.Description, null);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00030DE1 File Offset: 0x0002EFE1
		public void ExecuteSelectPerk()
		{
			this._onSelectPerk(this);
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00030DEF File Offset: 0x0002EFEF
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x00030DF7 File Offset: 0x0002EFF7
		[DataSourceProperty]
		public string IconType
		{
			get
			{
				return this._iconType;
			}
			set
			{
				if (value != this._iconType)
				{
					this._iconType = value;
					base.OnPropertyChangedWithValue<string>(value, "IconType");
				}
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x00030E1A File Offset: 0x0002F01A
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x00030E22 File Offset: 0x0002F022
		[DataSourceProperty]
		public HintViewModel Hint
		{
			get
			{
				return this._hint;
			}
			set
			{
				if (value != this._hint)
				{
					this._hint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Hint");
				}
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00030E40 File Offset: 0x0002F040
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x00030E48 File Offset: 0x0002F048
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00030E6B File Offset: 0x0002F06B
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00030E73 File Offset: 0x0002F073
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

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00030E96 File Offset: 0x0002F096
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x00030E9E File Offset: 0x0002F09E
		[DataSourceProperty]
		public bool IsSelectable
		{
			get
			{
				return this._isSelectable;
			}
			set
			{
				if (value != this._isSelectable)
				{
					this._isSelectable = value;
					base.OnPropertyChangedWithValue(value, "IsSelectable");
				}
			}
		}

		// Token: 0x04000762 RID: 1890
		public readonly IReadOnlyPerkObject Perk;

		// Token: 0x04000763 RID: 1891
		private readonly Action<MPPerkVM> _onSelectPerk;

		// Token: 0x04000765 RID: 1893
		private string _iconType;

		// Token: 0x04000766 RID: 1894
		private string _name;

		// Token: 0x04000767 RID: 1895
		private string _description;

		// Token: 0x04000768 RID: 1896
		private bool _isSelectable;

		// Token: 0x04000769 RID: 1897
		private HintViewModel _hint;
	}
}
