using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Credits
{
	// Token: 0x02000082 RID: 130
	public class CreditsItemVM : ViewModel
	{
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00026684 File Offset: 0x00024884
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x0002668C File Offset: 0x0002488C
		[DataSourceProperty]
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (value != this._text)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "Text");
				}
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x000266AF File Offset: 0x000248AF
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x000266B7 File Offset: 0x000248B7
		[DataSourceProperty]
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (value != this._type)
				{
					this._type = value;
					base.OnPropertyChangedWithValue<string>(value, "Type");
				}
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x000266DA File Offset: 0x000248DA
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x000266E2 File Offset: 0x000248E2
		[DataSourceProperty]
		public MBBindingList<CreditsItemVM> Items
		{
			get
			{
				return this._items;
			}
			set
			{
				if (value != this._items)
				{
					this._items = value;
					base.OnPropertyChangedWithValue<MBBindingList<CreditsItemVM>>(value, "Items");
				}
			}
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00026700 File Offset: 0x00024900
		public CreditsItemVM()
		{
			this._items = new MBBindingList<CreditsItemVM>();
			this.Type = "Entry";
			this.Text = "";
		}

		// Token: 0x040004F7 RID: 1271
		private string _text;

		// Token: 0x040004F8 RID: 1272
		private string _type;

		// Token: 0x040004F9 RID: 1273
		private MBBindingList<CreditsItemVM> _items;
	}
}
