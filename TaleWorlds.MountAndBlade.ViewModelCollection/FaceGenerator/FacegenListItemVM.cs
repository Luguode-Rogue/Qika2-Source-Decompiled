using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator
{
	// Token: 0x0200007C RID: 124
	public class FacegenListItemVM : ViewModel
	{
		// Token: 0x060009B6 RID: 2486 RVA: 0x00021932 File Offset: 0x0001FB32
		public void ExecuteAction()
		{
			this._setSelected(this, true);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00021941 File Offset: 0x0001FB41
		public FacegenListItemVM(string imagePath, int index, Action<FacegenListItemVM, bool> setSelected)
		{
			this.ImagePath = imagePath;
			this.Index = index;
			this.IsSelected = false;
			this._setSelected = setSelected;
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00021973 File Offset: 0x0001FB73
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x0002197B File Offset: 0x0001FB7B
		[DataSourceProperty]
		public string ImagePath
		{
			get
			{
				return this._imagePath;
			}
			set
			{
				if (value != this._imagePath)
				{
					this._imagePath = value;
					base.OnPropertyChangedWithValue<string>(value, "ImagePath");
				}
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0002199E File Offset: 0x0001FB9E
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000219A6 File Offset: 0x0001FBA6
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x000219C4 File Offset: 0x0001FBC4
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x000219CC File Offset: 0x0001FBCC
		[DataSourceProperty]
		public int Index
		{
			get
			{
				return this._index;
			}
			set
			{
				if (value != this._index)
				{
					this._index = value;
					base.OnPropertyChangedWithValue(value, "Index");
				}
			}
		}

		// Token: 0x04000456 RID: 1110
		private readonly Action<FacegenListItemVM, bool> _setSelected;

		// Token: 0x04000457 RID: 1111
		private string _imagePath;

		// Token: 0x04000458 RID: 1112
		private bool _isSelected = true;

		// Token: 0x04000459 RID: 1113
		private int _index = -1;
	}
}
