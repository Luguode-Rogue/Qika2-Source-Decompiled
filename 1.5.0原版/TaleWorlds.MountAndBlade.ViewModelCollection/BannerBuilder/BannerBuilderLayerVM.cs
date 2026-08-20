using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.BannerBuilder
{
	// Token: 0x02000088 RID: 136
	public class BannerBuilderLayerVM : ViewModel
	{
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00027079 File Offset: 0x00025279
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00027081 File Offset: 0x00025281
		public BannerData Data { get; private set; }

		// Token: 0x06000B01 RID: 2817 RVA: 0x0002708C File Offset: 0x0002528C
		public BannerBuilderLayerVM(BannerData data, int layerIndex)
		{
			this.Data = data;
			this.LayerIndex = layerIndex;
			this._rotationValue = this.Data.Rotation;
			this._positionValue = this.Data.Position;
			this._sizeValue = this.Data.Size;
			this._isDrawStrokeActive = this.Data.DrawStroke;
			this._isMirrorActive = this.Data.Mirror;
			this.Refresh();
			this.IsLayerPattern = (layerIndex == 0);
			this.CanDeleteLayer = !this.IsLayerPattern;
			this.TotalAreaSize = 1528;
			this.EditableAreaSize = 512;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00027138 File Offset: 0x00025338
		public void Refresh()
		{
			this.IconID = this.Data.MeshId;
			this.IconIDAsString = this.IconID.ToString();
			uint color = BannerManager.Instance.ReadOnlyColorPalette[this.Data.ColorId].Color;
			this.Color1 = Color.FromUint(color);
			uint color2 = BannerManager.Instance.ReadOnlyColorPalette[this.Data.ColorId2].Color;
			this.Color2 = Color.FromUint(color2);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000271C8 File Offset: 0x000253C8
		public void ExecuteDelete()
		{
			Action<BannerBuilderLayerVM> onDeletion = BannerBuilderLayerVM._onDeletion;
			if (onDeletion == null)
			{
				return;
			}
			onDeletion(this);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000271DA File Offset: 0x000253DA
		public void ExecuteSelection()
		{
			Action<BannerBuilderLayerVM> onSelection = BannerBuilderLayerVM._onSelection;
			if (onSelection == null)
			{
				return;
			}
			onSelection(this);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x000271EC File Offset: 0x000253EC
		public void SetLayerIndex(int newIndex)
		{
			this.LayerIndex = newIndex;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x000271F5 File Offset: 0x000253F5
		public void ExecuteSelectColor1()
		{
			Action<int, Action<BannerBuilderColorItemVM>> onColorSelection = BannerBuilderLayerVM._onColorSelection;
			if (onColorSelection == null)
			{
				return;
			}
			onColorSelection(this.Data.ColorId, new Action<BannerBuilderColorItemVM>(this.OnSelectColor1));
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00027220 File Offset: 0x00025420
		private void OnSelectColor1(BannerBuilderColorItemVM selectedColor)
		{
			this.Data.ColorId = selectedColor.ColorID;
			this.Color1 = Color.FromUint(selectedColor.BannerColor.Color);
			this.ExecuteUpdateBanner();
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0002725D File Offset: 0x0002545D
		public void ExecuteSelectColor2()
		{
			Action<int, Action<BannerBuilderColorItemVM>> onColorSelection = BannerBuilderLayerVM._onColorSelection;
			if (onColorSelection == null)
			{
				return;
			}
			onColorSelection(this.Data.ColorId2, new Action<BannerBuilderColorItemVM>(this.OnSelectColor2));
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00027288 File Offset: 0x00025488
		private void OnSelectColor2(BannerBuilderColorItemVM selectedColor)
		{
			this.Data.ColorId2 = selectedColor.ColorID;
			this.Color2 = Color.FromUint(selectedColor.BannerColor.Color);
			this.ExecuteUpdateBanner();
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x000272C8 File Offset: 0x000254C8
		public void ExecuteSwapColors()
		{
			int colorId = this.Data.ColorId2;
			this.Data.ColorId2 = this.Data.ColorId;
			this.Data.ColorId = colorId;
			Color color = this.Color2;
			Color color2 = this.Color1;
			this.Color1 = color;
			this.Color2 = color2;
			this.Refresh();
			this.ExecuteUpdateBanner();
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0002732F File Offset: 0x0002552F
		public void ExecuteCenterSigil()
		{
			this.PositionValue = new Vec2((float)this.TotalAreaSize / 2f, (float)this.TotalAreaSize / 2f);
			this.ExecuteUpdateBanner();
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0002735C File Offset: 0x0002555C
		public void ExecuteResetSize()
		{
			float num = (float)(this.IsLayerPattern ? this.TotalAreaSize : 483);
			this.SizeValue = new Vec2(num, num);
			this.ExecuteUpdateBanner();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00027393 File Offset: 0x00025593
		public void ExecuteUpdateBanner()
		{
			Action refresh = BannerBuilderLayerVM._refresh;
			if (refresh == null)
			{
				return;
			}
			refresh();
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x000273A4 File Offset: 0x000255A4
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x000273AC File Offset: 0x000255AC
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

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x000273CA File Offset: 0x000255CA
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x000273D2 File Offset: 0x000255D2
		[DataSourceProperty]
		public bool CanDeleteLayer
		{
			get
			{
				return this._canDeleteLayer;
			}
			set
			{
				if (value != this._canDeleteLayer)
				{
					this._canDeleteLayer = value;
					base.OnPropertyChangedWithValue(value, "CanDeleteLayer");
				}
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000273F0 File Offset: 0x000255F0
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000273F8 File Offset: 0x000255F8
		[DataSourceProperty]
		public bool IsLayerPattern
		{
			get
			{
				return this._isLayerPattern;
			}
			set
			{
				if (value != this._isLayerPattern)
				{
					this._isLayerPattern = value;
					base.OnPropertyChangedWithValue(value, "IsLayerPattern");
				}
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00027416 File Offset: 0x00025616
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x0002741E File Offset: 0x0002561E
		[DataSourceProperty]
		public bool IsDrawStrokeActive
		{
			get
			{
				return this._isDrawStrokeActive;
			}
			set
			{
				if (value != this._isDrawStrokeActive)
				{
					this._isDrawStrokeActive = value;
					base.OnPropertyChangedWithValue(value, "IsDrawStrokeActive");
					this.Data.DrawStroke = value;
					this.ExecuteUpdateBanner();
				}
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x0002744E File Offset: 0x0002564E
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00027456 File Offset: 0x00025656
		[DataSourceProperty]
		public bool IsMirrorActive
		{
			get
			{
				return this._isMirrorActive;
			}
			set
			{
				if (value != this._isMirrorActive)
				{
					this._isMirrorActive = value;
					base.OnPropertyChangedWithValue(value, "IsMirrorActive");
					this.Data.Mirror = value;
					this.ExecuteUpdateBanner();
				}
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00027486 File Offset: 0x00025686
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x0002748E File Offset: 0x0002568E
		[DataSourceProperty]
		public float RotationValue
		{
			get
			{
				return this._rotationValue;
			}
			set
			{
				if (value != this._rotationValue)
				{
					this._rotationValue = value;
					this.Data.RotationValue = value;
					base.OnPropertyChangedWithValue(value, "RotationValue");
					base.OnPropertyChanged("RotationValue360");
				}
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x000274C3 File Offset: 0x000256C3
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x000274D2 File Offset: 0x000256D2
		[DataSourceProperty]
		public int RotationValue360
		{
			get
			{
				return (int)(this._rotationValue * 360f);
			}
			set
			{
				if (value != (int)(this._rotationValue * 360f))
				{
					this.RotationValue = (float)value / 360f;
					base.OnPropertyChangedWithValue(value, "RotationValue360");
				}
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x000274FE File Offset: 0x000256FE
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00027506 File Offset: 0x00025706
		[DataSourceProperty]
		public int IconID
		{
			get
			{
				return this._iconID;
			}
			set
			{
				if (value != this._iconID)
				{
					this._iconID = value;
					base.OnPropertyChangedWithValue(value, "IconID");
				}
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00027524 File Offset: 0x00025724
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x0002752C File Offset: 0x0002572C
		[DataSourceProperty]
		public int LayerIndex
		{
			get
			{
				return this._layerIndex;
			}
			set
			{
				if (value != this._layerIndex)
				{
					this._layerIndex = value;
					base.OnPropertyChangedWithValue(value, "LayerIndex");
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x0002754A File Offset: 0x0002574A
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00027552 File Offset: 0x00025752
		[DataSourceProperty]
		public int EditableAreaSize
		{
			get
			{
				return this._editableAreaSize;
			}
			set
			{
				if (value != this._editableAreaSize)
				{
					this._editableAreaSize = value;
					base.OnPropertyChangedWithValue(value, "EditableAreaSize");
				}
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00027570 File Offset: 0x00025770
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00027578 File Offset: 0x00025778
		[DataSourceProperty]
		public int TotalAreaSize
		{
			get
			{
				return this._totalAreaSize;
			}
			set
			{
				if (value != this._totalAreaSize)
				{
					this._totalAreaSize = value;
					base.OnPropertyChangedWithValue(value, "TotalAreaSize");
				}
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00027596 File Offset: 0x00025796
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x0002759E File Offset: 0x0002579E
		[DataSourceProperty]
		public string IconIDAsString
		{
			get
			{
				return this._iconIDAsString;
			}
			set
			{
				if (value != this._iconIDAsString)
				{
					this._iconIDAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "IconIDAsString");
				}
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x000275C1 File Offset: 0x000257C1
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x000275C9 File Offset: 0x000257C9
		[DataSourceProperty]
		public Color Color1
		{
			get
			{
				return this._color1;
			}
			set
			{
				if (value != this._color1)
				{
					this._color1 = value;
					base.OnPropertyChangedWithValue(value, "Color1");
					this.Color1AsStr = value.ToString();
				}
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x000275FF File Offset: 0x000257FF
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x00027607 File Offset: 0x00025807
		[DataSourceProperty]
		public Color Color2
		{
			get
			{
				return this._color2;
			}
			set
			{
				if (value != this._color2)
				{
					this._color2 = value;
					base.OnPropertyChangedWithValue(value, "Color2");
					this.Color2AsStr = value.ToString();
				}
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0002763D File Offset: 0x0002583D
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x00027645 File Offset: 0x00025845
		[DataSourceProperty]
		public string Color1AsStr
		{
			get
			{
				return this._color1AsStr;
			}
			set
			{
				if (value != this._color1AsStr)
				{
					this._color1AsStr = value;
					base.OnPropertyChangedWithValue<string>(value, "Color1AsStr");
				}
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00027668 File Offset: 0x00025868
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x00027670 File Offset: 0x00025870
		[DataSourceProperty]
		public string Color2AsStr
		{
			get
			{
				return this._color2AsStr;
			}
			set
			{
				if (value != this._color2AsStr)
				{
					this._color2AsStr = value;
					base.OnPropertyChangedWithValue<string>(value, "Color2AsStr");
				}
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00027693 File Offset: 0x00025893
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x0002769C File Offset: 0x0002589C
		[DataSourceProperty]
		public Vec2 PositionValue
		{
			get
			{
				return this._positionValue;
			}
			set
			{
				if (this._positionValue != value)
				{
					this._positionValue = value;
					base.OnPropertyChangedWithValue(value, "PositionValue");
					base.OnPropertyChanged("PositionValueX");
					base.OnPropertyChanged("PositionValueY");
					this.Data.Position = value;
				}
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x000276EC File Offset: 0x000258EC
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00027700 File Offset: 0x00025900
		[DataSourceProperty]
		public float PositionValueX
		{
			get
			{
				return (float)Math.Round((double)this._positionValue.X);
			}
			set
			{
				value = (float)Math.Round((double)value);
				if (value != this._positionValue.X)
				{
					this.PositionValue = new Vec2(value, this._positionValue.Y);
					this.Data.Position = this._positionValue;
					base.OnPropertyChangedWithValue(value, "PositionValueX");
				}
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00027759 File Offset: 0x00025959
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00027770 File Offset: 0x00025970
		[DataSourceProperty]
		public float PositionValueY
		{
			get
			{
				return (float)Math.Round((double)this._positionValue.Y);
			}
			set
			{
				value = (float)Math.Round((double)value);
				if (value != this._positionValue.Y)
				{
					this.PositionValue = new Vec2(this._positionValue.X, value);
					this.Data.Position = this._positionValue;
					base.OnPropertyChangedWithValue(value, "PositionValueY");
				}
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x000277C9 File Offset: 0x000259C9
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x000277D4 File Offset: 0x000259D4
		[DataSourceProperty]
		public Vec2 SizeValue
		{
			get
			{
				return this._sizeValue;
			}
			set
			{
				if (this._sizeValue != value)
				{
					this._sizeValue = value;
					base.OnPropertyChangedWithValue(value, "SizeValue");
					base.OnPropertyChanged("SizeValueX");
					base.OnPropertyChanged("SizeValueY");
					this.Data.Size = value;
				}
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00027824 File Offset: 0x00025A24
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00027838 File Offset: 0x00025A38
		[DataSourceProperty]
		public float SizeValueX
		{
			get
			{
				return (float)Math.Round((double)this._sizeValue.X);
			}
			set
			{
				value = (float)Math.Round((double)value);
				if (value != this._sizeValue.X)
				{
					this.SizeValue = new Vec2(value, this._sizeValue.Y);
					this.Data.Size = this._sizeValue;
					base.OnPropertyChangedWithValue(value, "SizeValueX");
				}
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00027891 File Offset: 0x00025A91
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x000278A8 File Offset: 0x00025AA8
		[DataSourceProperty]
		public float SizeValueY
		{
			get
			{
				return (float)Math.Round((double)this._sizeValue.Y);
			}
			set
			{
				value = (float)Math.Round((double)value);
				if (value != this._sizeValue.Y)
				{
					this.SizeValue = new Vec2(this._sizeValue.X, value);
					this.Data.Size = this._sizeValue;
					base.OnPropertyChangedWithValue(value, "SizeValueY");
				}
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00027901 File Offset: 0x00025B01
		public static void SetLayerActions(Action refresh, Action<BannerBuilderLayerVM> onSelection, Action<BannerBuilderLayerVM> onDeletion, Action<int, Action<BannerBuilderColorItemVM>> onColorSelection)
		{
			BannerBuilderLayerVM._onSelection = onSelection;
			BannerBuilderLayerVM._onDeletion = onDeletion;
			BannerBuilderLayerVM._onColorSelection = onColorSelection;
			BannerBuilderLayerVM._refresh = refresh;
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0002791B File Offset: 0x00025B1B
		public static void ResetLayerActions()
		{
			BannerBuilderLayerVM._onSelection = null;
			BannerBuilderLayerVM._onDeletion = null;
			BannerBuilderLayerVM._onColorSelection = null;
			BannerBuilderLayerVM._refresh = null;
		}

		// Token: 0x04000512 RID: 1298
		private static Action<BannerBuilderLayerVM> _onSelection;

		// Token: 0x04000513 RID: 1299
		private static Action<BannerBuilderLayerVM> _onDeletion;

		// Token: 0x04000514 RID: 1300
		private static Action<int, Action<BannerBuilderColorItemVM>> _onColorSelection;

		// Token: 0x04000515 RID: 1301
		private static Action _refresh;

		// Token: 0x04000516 RID: 1302
		private int _iconID;

		// Token: 0x04000517 RID: 1303
		private string _iconIDAsString;

		// Token: 0x04000518 RID: 1304
		private Color _color1;

		// Token: 0x04000519 RID: 1305
		private Color _color2;

		// Token: 0x0400051A RID: 1306
		private string _color1AsStr;

		// Token: 0x0400051B RID: 1307
		private string _color2AsStr;

		// Token: 0x0400051C RID: 1308
		private bool _isSelected;

		// Token: 0x0400051D RID: 1309
		private bool _canDeleteLayer;

		// Token: 0x0400051E RID: 1310
		private bool _isLayerPattern;

		// Token: 0x0400051F RID: 1311
		private bool _isDrawStrokeActive;

		// Token: 0x04000520 RID: 1312
		private bool _isMirrorActive;

		// Token: 0x04000521 RID: 1313
		private int _editableAreaSize;

		// Token: 0x04000522 RID: 1314
		private int _totalAreaSize;

		// Token: 0x04000523 RID: 1315
		private int _layerIndex;

		// Token: 0x04000524 RID: 1316
		private float _rotationValue;

		// Token: 0x04000525 RID: 1317
		private Vec2 _positionValue;

		// Token: 0x04000526 RID: 1318
		private Vec2 _sizeValue;
	}
}
