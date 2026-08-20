using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.BannerBuilder
{
	// Token: 0x02000085 RID: 133
	public class BannerBuilderColorItemVM : ViewModel
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00026D80 File Offset: 0x00024F80
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x00026D88 File Offset: 0x00024F88
		public int ColorID { get; private set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00026D91 File Offset: 0x00024F91
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00026D99 File Offset: 0x00024F99
		public BannerColor BannerColor { get; private set; }

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00026DA4 File Offset: 0x00024FA4
		public BannerBuilderColorItemVM(Action<BannerBuilderColorItemVM> onItemSelection, int key, BannerColor value)
		{
			this._onItemSelection = onItemSelection;
			this.ColorID = key;
			this.BannerColor = value;
			this.ColorAsStr = Color.FromUint(value.Color).ToString();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00026DEC File Offset: 0x00024FEC
		public void ExecuteSelection()
		{
			Action<BannerBuilderColorItemVM> onItemSelection = this._onItemSelection;
			if (onItemSelection == null)
			{
				return;
			}
			onItemSelection(this);
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00026DFF File Offset: 0x00024FFF
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x00026E07 File Offset: 0x00025007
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

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00026E25 File Offset: 0x00025025
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00026E2D File Offset: 0x0002502D
		[DataSourceProperty]
		public string ColorAsStr
		{
			get
			{
				return this._colorAsStr;
			}
			set
			{
				if (value != this._colorAsStr)
				{
					this._colorAsStr = value;
					base.OnPropertyChangedWithValue<string>(value, "ColorAsStr");
				}
			}
		}

		// Token: 0x04000503 RID: 1283
		private readonly Action<BannerBuilderColorItemVM> _onItemSelection;

		// Token: 0x04000506 RID: 1286
		private bool _isSelected;

		// Token: 0x04000507 RID: 1287
		private string _colorAsStr;
	}
}
