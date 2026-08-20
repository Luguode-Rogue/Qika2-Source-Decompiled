using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign
{
	// Token: 0x0200010F RID: 271
	public class WeaponClassVM : ViewModel
	{
		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x0005BA30 File Offset: 0x00059C30
		// (set) Token: 0x060017DD RID: 6109 RVA: 0x0005BA38 File Offset: 0x00059C38
		public int NewlyUnlockedPieceCount { get; set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x0005BA41 File Offset: 0x00059C41
		public CraftingTemplate Template { get; }

		// Token: 0x060017DF RID: 6111 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public WeaponClassVM(int selectionIndex, CraftingTemplate template, Action<int> onSelect)
		{
			this._onSelect = onSelect;
			this.SelectionIndex = selectionIndex;
			this.Template = template;
			this._selectedPieces = new Dictionary<CraftingPiece.PieceTypes, string>
			{
				{
					CraftingPiece.PieceTypes.Blade,
					null
				},
				{
					CraftingPiece.PieceTypes.Guard,
					null
				},
				{
					CraftingPiece.PieceTypes.Handle,
					null
				},
				{
					CraftingPiece.PieceTypes.Pommel,
					null
				}
			};
			this.RefreshValues();
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0005BAA8 File Offset: 0x00059CA8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TemplateName = this.Template.TemplateName.ToString();
			this.UnlockedPiecesLabelText = new TextObject("{=OGbskMfz}Unlocked Parts:", null).ToString();
			this.WeaponType = this.Template.StringId;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0005BAF8 File Offset: 0x00059CF8
		public void RegisterSelectedPiece(CraftingPiece.PieceTypes type, string pieceID)
		{
			string a;
			if (this._selectedPieces.TryGetValue(type, out a) && a != pieceID)
			{
				this._selectedPieces[type] = pieceID;
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0005BB2C File Offset: 0x00059D2C
		public string GetSelectedPieceData(CraftingPiece.PieceTypes type)
		{
			string result;
			if (this._selectedPieces.TryGetValue(type, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0005BB4C File Offset: 0x00059D4C
		public void ExecuteSelect()
		{
			Action<int> onSelect = this._onSelect;
			if (onSelect == null)
			{
				return;
			}
			onSelect(this.SelectionIndex);
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0005BB64 File Offset: 0x00059D64
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x0005BB6C File Offset: 0x00059D6C
		[DataSourceProperty]
		public bool HasNewlyUnlockedPieces
		{
			get
			{
				return this._hasNewlyUnlockedPieces;
			}
			set
			{
				if (value != this._hasNewlyUnlockedPieces)
				{
					this._hasNewlyUnlockedPieces = value;
					base.OnPropertyChangedWithValue(value, "HasNewlyUnlockedPieces");
				}
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x0005BB8A File Offset: 0x00059D8A
		// (set) Token: 0x060017E7 RID: 6119 RVA: 0x0005BB92 File Offset: 0x00059D92
		[DataSourceProperty]
		public string UnlockedPiecesLabelText
		{
			get
			{
				return this._unlockedPiecesLabelText;
			}
			set
			{
				if (value != this._unlockedPiecesLabelText)
				{
					this._unlockedPiecesLabelText = value;
					base.OnPropertyChangedWithValue<string>(value, "UnlockedPiecesLabelText");
				}
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x0005BBB5 File Offset: 0x00059DB5
		// (set) Token: 0x060017E9 RID: 6121 RVA: 0x0005BBBD File Offset: 0x00059DBD
		[DataSourceProperty]
		public int UnlockedPiecesCount
		{
			get
			{
				return this._unlockedPiecesCount;
			}
			set
			{
				if (value != this._unlockedPiecesCount)
				{
					this._unlockedPiecesCount = value;
					base.OnPropertyChangedWithValue(value, "UnlockedPiecesCount");
				}
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x0005BBDB File Offset: 0x00059DDB
		// (set) Token: 0x060017EB RID: 6123 RVA: 0x0005BBE3 File Offset: 0x00059DE3
		[DataSourceProperty]
		public string TemplateName
		{
			get
			{
				return this._templateName;
			}
			set
			{
				if (value != this._templateName)
				{
					this._templateName = value;
					base.OnPropertyChangedWithValue<string>(value, "TemplateName");
				}
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x0005BC06 File Offset: 0x00059E06
		// (set) Token: 0x060017ED RID: 6125 RVA: 0x0005BC0E File Offset: 0x00059E0E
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

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x0005BC2C File Offset: 0x00059E2C
		// (set) Token: 0x060017EF RID: 6127 RVA: 0x0005BC34 File Offset: 0x00059E34
		[DataSourceProperty]
		public int SelectionIndex
		{
			get
			{
				return this._selectionIndex;
			}
			set
			{
				if (value != this._selectionIndex)
				{
					this._selectionIndex = value;
					base.OnPropertyChangedWithValue(value, "SelectionIndex");
				}
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x0005BC52 File Offset: 0x00059E52
		// (set) Token: 0x060017F1 RID: 6129 RVA: 0x0005BC5A File Offset: 0x00059E5A
		[DataSourceProperty]
		public string WeaponType
		{
			get
			{
				return this._weaponType;
			}
			set
			{
				if (value != this._weaponType)
				{
					this._weaponType = value;
					base.OnPropertyChangedWithValue<string>(value, "WeaponType");
				}
			}
		}

		// Token: 0x04000AE2 RID: 2786
		private Action<int> _onSelect;

		// Token: 0x04000AE3 RID: 2787
		private Dictionary<CraftingPiece.PieceTypes, string> _selectedPieces;

		// Token: 0x04000AE4 RID: 2788
		private bool _hasNewlyUnlockedPieces;

		// Token: 0x04000AE5 RID: 2789
		private string _unlockedPiecesLabelText;

		// Token: 0x04000AE6 RID: 2790
		private int _unlockedPiecesCount;

		// Token: 0x04000AE7 RID: 2791
		private string _templateName;

		// Token: 0x04000AE8 RID: 2792
		private bool _isSelected;

		// Token: 0x04000AE9 RID: 2793
		private int _selectionIndex;

		// Token: 0x04000AEA RID: 2794
		private string _weaponType;
	}
}
