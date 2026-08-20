using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.GameOver
{
	// Token: 0x02000057 RID: 87
	public class GameOverStatCategoryVM : ViewModel
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x00014C3C File Offset: 0x00012E3C
		public GameOverStatCategoryVM(StatCategory category, Action<GameOverStatCategoryVM> onSelect)
		{
			this._category = category;
			this._onSelect = onSelect;
			this.Items = new MBBindingList<GameOverStatItemVM>();
			this.ID = category.ID;
			this.RefreshValues();
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00014C70 File Offset: 0x00012E70
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Items.Clear();
			this.Name = GameTexts.FindText("str_game_over_stat_category", this._category.ID).ToString();
			foreach (StatItem item in this._category.Items)
			{
				this.Items.Add(new GameOverStatItemVM(item));
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00014D00 File Offset: 0x00012F00
		public void ExecuteSelectCategory()
		{
			Action<GameOverStatCategoryVM> onSelect = this._onSelect;
			if (onSelect == null)
			{
				return;
			}
			onSelect.DynamicInvokeWithLog(new object[]
			{
				this
			});
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00014D1D File Offset: 0x00012F1D
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00014D25 File Offset: 0x00012F25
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00014D48 File Offset: 0x00012F48
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00014D50 File Offset: 0x00012F50
		[DataSourceProperty]
		public string ID
		{
			get
			{
				return this._id;
			}
			set
			{
				if (value != this._id)
				{
					this._id = value;
					base.OnPropertyChangedWithValue<string>(value, "ID");
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00014D73 File Offset: 0x00012F73
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00014D7B File Offset: 0x00012F7B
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

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00014D99 File Offset: 0x00012F99
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00014DA1 File Offset: 0x00012FA1
		[DataSourceProperty]
		public MBBindingList<GameOverStatItemVM> Items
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
					base.OnPropertyChangedWithValue<MBBindingList<GameOverStatItemVM>>(value, "Items");
				}
			}
		}

		// Token: 0x040002BD RID: 701
		private readonly StatCategory _category;

		// Token: 0x040002BE RID: 702
		private readonly Action<GameOverStatCategoryVM> _onSelect;

		// Token: 0x040002BF RID: 703
		private string _name;

		// Token: 0x040002C0 RID: 704
		private string _id;

		// Token: 0x040002C1 RID: 705
		private bool _isSelected;

		// Token: 0x040002C2 RID: 706
		private MBBindingList<GameOverStatItemVM> _items;
	}
}
