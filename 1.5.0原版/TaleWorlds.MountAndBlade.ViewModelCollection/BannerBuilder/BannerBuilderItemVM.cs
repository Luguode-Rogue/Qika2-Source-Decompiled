using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.BannerBuilder
{
	// Token: 0x02000087 RID: 135
	public class BannerBuilderItemVM : ViewModel
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00026F82 File Offset: 0x00025182
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00026F8A File Offset: 0x0002518A
		public BannerIconData IconData { get; private set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00026F93 File Offset: 0x00025193
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00026F9B File Offset: 0x0002519B
		public string BackgroundTextureID { get; private set; }

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00026FA4 File Offset: 0x000251A4
		public BannerBuilderItemVM(int key, BannerIconData iconData, Action<BannerBuilderItemVM> onItemSelection)
		{
			this.MeshID = key;
			this.IconData = iconData;
			this._onItemSelection = onItemSelection;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00026FC1 File Offset: 0x000251C1
		public BannerBuilderItemVM(int key, string backgroundTextureID, Action<BannerBuilderItemVM> onItemSelection)
		{
			this.MeshID = key;
			this.BackgroundTextureID = backgroundTextureID;
			this._onItemSelection = onItemSelection;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00026FDE File Offset: 0x000251DE
		public void ExecuteSelection()
		{
			Action<BannerBuilderItemVM> onItemSelection = this._onItemSelection;
			if (onItemSelection == null)
			{
				return;
			}
			onItemSelection(this);
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x00026FF1 File Offset: 0x000251F1
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x00026FF9 File Offset: 0x000251F9
		[DataSourceProperty]
		public int MeshID
		{
			get
			{
				return this._meshID;
			}
			set
			{
				if (value != this._meshID)
				{
					this._meshID = value;
					base.OnPropertyChangedWithValue(value, "MeshID");
					this.MeshIDAsString = this._meshID.ToString();
				}
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00027028 File Offset: 0x00025228
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x00027030 File Offset: 0x00025230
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

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0002704E File Offset: 0x0002524E
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00027056 File Offset: 0x00025256
		[DataSourceProperty]
		public string MeshIDAsString
		{
			get
			{
				return this._meshIDAsString;
			}
			set
			{
				if (value != this._meshIDAsString)
				{
					this._meshIDAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "MeshIDAsString");
				}
			}
		}

		// Token: 0x0400050D RID: 1293
		private readonly Action<BannerBuilderItemVM> _onItemSelection;

		// Token: 0x0400050E RID: 1294
		public int _meshID;

		// Token: 0x0400050F RID: 1295
		public string _meshIDAsString;

		// Token: 0x04000510 RID: 1296
		public bool _isSelected;
	}
}
