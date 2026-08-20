using System;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.CampaignStartingOptions
{
	// Token: 0x02000061 RID: 97
	public class StartingOptionTitleDescriptionTupleVM : ViewModel
	{
		// Token: 0x060005DF RID: 1503 RVA: 0x00015BC0 File Offset: 0x00013DC0
		public StartingOptionTitleDescriptionTupleVM(string name, string description)
		{
			this.Name = name;
			this.Description = description;
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00015BD6 File Offset: 0x00013DD6
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00015BDE File Offset: 0x00013DDE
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00015C01 File Offset: 0x00013E01
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00015C09 File Offset: 0x00013E09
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

		// Token: 0x040002EA RID: 746
		private string _name;

		// Token: 0x040002EB RID: 747
		private string _description;
	}
}
