using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Inquiries
{
	// Token: 0x02000046 RID: 70
	public class MultiSelectionQueryPopUpVM : PopUpBaseVM
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x00015CDC File Offset: 0x00013EDC
		public MultiSelectionQueryPopUpVM(Action closeQuery) : base(closeQuery)
		{
			this.InquiryElements = new MBBindingList<InquiryElementVM>();
			this.MaxSelectableOptionCount = 0;
			this.MinSelectableOptionCount = 0;
			this._selectedOptionCount = 0;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00015D08 File Offset: 0x00013F08
		public void SetData(MultiSelectionInquiryData data)
		{
			this._data = data;
			this.InquiryElements.Clear();
			foreach (InquiryElement inquiryElement in this._data.InquiryElements)
			{
				TextObject hint = string.IsNullOrEmpty(inquiryElement.Hint) ? TextObject.GetEmpty() : new TextObject("{=!}" + inquiryElement.Hint, null);
				InquiryElementVM item = new InquiryElementVM(inquiryElement, hint, new Action<InquiryElementVM, bool>(this.OnInquiryElementSelected));
				this.InquiryElements.Add(item);
			}
			base.TitleText = this._data.TitleText;
			base.PopUpLabel = this._data.DescriptionText;
			this.MaxSelectableOptionCount = this._data.MaxSelectableOptionCount;
			this.MinSelectableOptionCount = this._data.MinSelectableOptionCount;
			base.ButtonOkLabel = this._data.AffirmativeText;
			base.ButtonCancelLabel = this._data.NegativeText;
			base.IsButtonOkShown = true;
			base.IsButtonCancelShown = this._data.IsExitShown;
			this.IsSearchAvailable = this._data.IsSeachAvailable;
			this.SearchPlaceholderText = new TextObject("{=tQOPRBFg}Search...", null).ToString();
			this.RefreshIsButtonOkEnabled();
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00015E64 File Offset: 0x00014064
		private void OnInquiryElementSelected(InquiryElementVM elementVM, bool isSelected)
		{
			if (isSelected)
			{
				this._selectedOptionCount++;
				if (this.MaxSelectableOptionCount != 1)
				{
					goto IL_5C;
				}
				using (IEnumerator<InquiryElementVM> enumerator = this.InquiryElements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						InquiryElementVM inquiryElementVM = enumerator.Current;
						if (inquiryElementVM != elementVM)
						{
							inquiryElementVM.IsSelected = false;
						}
					}
					goto IL_5C;
				}
			}
			this._selectedOptionCount--;
			IL_5C:
			this.RefreshIsButtonOkEnabled();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00015EE4 File Offset: 0x000140E4
		public override void ExecuteAffirmativeAction()
		{
			if (this._data.AffirmativeAction != null)
			{
				List<InquiryElement> list = new List<InquiryElement>();
				foreach (InquiryElementVM inquiryElementVM in this.InquiryElements)
				{
					if (inquiryElementVM.IsSelected)
					{
						list.Add(inquiryElementVM.InquiryElement);
					}
				}
				this._data.AffirmativeAction(list);
			}
			base.CloseQuery();
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00015F68 File Offset: 0x00014168
		public override void ExecuteNegativeAction()
		{
			Action<List<InquiryElement>> negativeAction = this._data.NegativeAction;
			if (negativeAction != null)
			{
				negativeAction(new List<InquiryElement>());
			}
			base.CloseQuery();
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00015F8B File Offset: 0x0001418B
		public override void OnClearData()
		{
			base.OnClearData();
			this._data = null;
			this.MaxSelectableOptionCount = 0;
			this.MinSelectableOptionCount = 0;
			this._selectedOptionCount = 0;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00015FAF File Offset: 0x000141AF
		private void RefreshIsButtonOkEnabled()
		{
			base.IsButtonOkEnabled = ((this.MaxSelectableOptionCount <= 0 || this._selectedOptionCount <= this.MaxSelectableOptionCount) && this._selectedOptionCount >= this.MinSelectableOptionCount);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00015FE4 File Offset: 0x000141E4
		private void UpdateInquiryFilter(string searchText, bool isAppending)
		{
			string value = searchText.ToLower();
			for (int i = 0; i < this.InquiryElements.Count; i++)
			{
				InquiryElementVM inquiryElementVM = this.InquiryElements[i];
				if (!isAppending || !inquiryElementVM.IsFilteredOut)
				{
					inquiryElementVM.IsFilteredOut = !inquiryElementVM.Text.ToLower().Contains(value);
				}
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00016040 File Offset: 0x00014240
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00016048 File Offset: 0x00014248
		[DataSourceProperty]
		public MBBindingList<InquiryElementVM> InquiryElements
		{
			get
			{
				return this._inquiryElements;
			}
			set
			{
				if (value != this._inquiryElements)
				{
					this._inquiryElements = value;
					base.OnPropertyChangedWithValue<MBBindingList<InquiryElementVM>>(value, "InquiryElements");
				}
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00016066 File Offset: 0x00014266
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0001606E File Offset: 0x0001426E
		[DataSourceProperty]
		public int MaxSelectableOptionCount
		{
			get
			{
				return this._maxSelectableOptionCount;
			}
			set
			{
				if (value != this._maxSelectableOptionCount)
				{
					this._maxSelectableOptionCount = value;
					base.OnPropertyChangedWithValue(value, "MaxSelectableOptionCount");
				}
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0001608C File Offset: 0x0001428C
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x00016094 File Offset: 0x00014294
		[DataSourceProperty]
		public int MinSelectableOptionCount
		{
			get
			{
				return this._minSelectableOptionCount;
			}
			set
			{
				if (value != this._minSelectableOptionCount)
				{
					this._minSelectableOptionCount = value;
					base.OnPropertyChangedWithValue(value, "MinSelectableOptionCount");
				}
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x000160B2 File Offset: 0x000142B2
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x000160BA File Offset: 0x000142BA
		[DataSourceProperty]
		public bool IsSearchAvailable
		{
			get
			{
				return this._isSearchAvailable;
			}
			set
			{
				if (value != this._isSearchAvailable)
				{
					this._isSearchAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsSearchAvailable");
				}
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x000160D8 File Offset: 0x000142D8
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x000160E0 File Offset: 0x000142E0
		[DataSourceProperty]
		public string SearchText
		{
			get
			{
				return this._searchText;
			}
			set
			{
				if (value != this._searchText)
				{
					bool isAppending = value.IndexOf(this._searchText ?? "") >= 0;
					this._searchText = value;
					base.OnPropertyChangedWithValue<string>(value, "SearchText");
					this.UpdateInquiryFilter(this._searchText, isAppending);
				}
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00016137 File Offset: 0x00014337
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0001613F File Offset: 0x0001433F
		[DataSourceProperty]
		public string SearchPlaceholderText
		{
			get
			{
				return this._searchPlaceholderText;
			}
			set
			{
				if (value != this._searchPlaceholderText)
				{
					this._searchPlaceholderText = value;
					base.OnPropertyChangedWithValue<string>(value, "SearchPlaceholderText");
				}
			}
		}

		// Token: 0x040002A7 RID: 679
		private MultiSelectionInquiryData _data;

		// Token: 0x040002A8 RID: 680
		private int _selectedOptionCount;

		// Token: 0x040002A9 RID: 681
		private MBBindingList<InquiryElementVM> _inquiryElements;

		// Token: 0x040002AA RID: 682
		private int _maxSelectableOptionCount;

		// Token: 0x040002AB RID: 683
		private int _minSelectableOptionCount;

		// Token: 0x040002AC RID: 684
		private bool _isSearchAvailable;

		// Token: 0x040002AD RID: 685
		private string _searchText;

		// Token: 0x040002AE RID: 686
		private string _searchPlaceholderText;
	}
}
