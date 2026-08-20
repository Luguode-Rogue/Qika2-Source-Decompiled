using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Clans
{
	// Token: 0x0200008B RID: 139
	public class KingdomClanFiefItemVM : ViewModel
	{
		// Token: 0x06000B5A RID: 2906 RVA: 0x00030430 File Offset: 0x0002E630
		public KingdomClanFiefItemVM(Settlement settlement)
		{
			this.Settlement = settlement;
			SettlementComponent settlementComponent = settlement.SettlementComponent;
			this.VisualPath = ((settlementComponent == null) ? "placeholder" : (settlementComponent.BackgroundMeshName + "_t"));
			this.RefreshValues();
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00030477 File Offset: 0x0002E677
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.FiefName = this.Settlement.Name.ToString();
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00030495 File Offset: 0x0002E695
		private void ExecuteBeginHint()
		{
			InformationManager.ShowTooltip(typeof(Settlement), new object[]
			{
				this.Settlement,
				true
			});
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000304BE File Offset: 0x0002E6BE
		private void ExecuteEndHint()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000304C5 File Offset: 0x0002E6C5
		public void ExecuteLink()
		{
			if (this.Settlement != null)
			{
				Campaign.Current.EncyclopediaManager.GoToLink(this.Settlement.EncyclopediaLink);
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x000304E9 File Offset: 0x0002E6E9
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x000304F1 File Offset: 0x0002E6F1
		[DataSourceProperty]
		public string VisualPath
		{
			get
			{
				return this._visualPath;
			}
			set
			{
				if (value != this._visualPath)
				{
					this._visualPath = value;
					base.OnPropertyChanged("FileName");
				}
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00030513 File Offset: 0x0002E713
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x0003051B File Offset: 0x0002E71B
		[DataSourceProperty]
		public string FiefName
		{
			get
			{
				return this._fiefName;
			}
			set
			{
				if (value != this._fiefName)
				{
					this._fiefName = value;
					base.OnPropertyChangedWithValue<string>(value, "FiefName");
				}
			}
		}

		// Token: 0x04000503 RID: 1283
		private readonly Settlement Settlement;

		// Token: 0x04000504 RID: 1284
		private string _visualPath;

		// Token: 0x04000505 RID: 1285
		private string _fiefName;
	}
}
