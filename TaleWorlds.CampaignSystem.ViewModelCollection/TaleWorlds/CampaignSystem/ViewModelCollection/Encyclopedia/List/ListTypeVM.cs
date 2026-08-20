using System;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.List
{
	// Token: 0x020000E9 RID: 233
	public class ListTypeVM : ViewModel
	{
		// Token: 0x060015AD RID: 5549 RVA: 0x00055DC0 File Offset: 0x00053FC0
		public ListTypeVM(EncyclopediaPage encyclopediaPage)
		{
			this.EncyclopediaPage = encyclopediaPage;
			this.ID = encyclopediaPage.GetIdentifierNames()[0];
			this.ImageID = encyclopediaPage.GetStringID();
			this.Order = encyclopediaPage.HomePageOrderIndex;
			this.RefreshValues();
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00055DFB File Offset: 0x00053FFB
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.EncyclopediaPage.GetName().ToString();
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00055E19 File Offset: 0x00054019
		public void Execute()
		{
			Campaign.Current.EncyclopediaManager.GoToLink("ListPage", this.ID);
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x00055E35 File Offset: 0x00054035
		// (set) Token: 0x060015B1 RID: 5553 RVA: 0x00055E3D File Offset: 0x0005403D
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

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00055E60 File Offset: 0x00054060
		// (set) Token: 0x060015B3 RID: 5555 RVA: 0x00055E68 File Offset: 0x00054068
		[DataSourceProperty]
		public int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				if (value != this._order)
				{
					this._order = value;
					base.OnPropertyChangedWithValue(value, "Order");
				}
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00055E86 File Offset: 0x00054086
		// (set) Token: 0x060015B5 RID: 5557 RVA: 0x00055E8E File Offset: 0x0005408E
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

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x00055EB1 File Offset: 0x000540B1
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x00055EB9 File Offset: 0x000540B9
		[DataSourceProperty]
		public string ImageID
		{
			get
			{
				return this._imageId;
			}
			set
			{
				if (value != this._imageId)
				{
					this._imageId = value;
					base.OnPropertyChangedWithValue<string>(value, "ImageID");
				}
			}
		}

		// Token: 0x040009D1 RID: 2513
		public readonly EncyclopediaPage EncyclopediaPage;

		// Token: 0x040009D2 RID: 2514
		private string _name;

		// Token: 0x040009D3 RID: 2515
		private string _id;

		// Token: 0x040009D4 RID: 2516
		private string _imageId;

		// Token: 0x040009D5 RID: 2517
		private int _order;
	}
}
