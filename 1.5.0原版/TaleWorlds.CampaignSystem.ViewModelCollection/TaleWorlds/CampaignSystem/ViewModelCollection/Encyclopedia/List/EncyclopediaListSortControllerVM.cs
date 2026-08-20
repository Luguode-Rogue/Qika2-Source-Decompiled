using System;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.List
{
	// Token: 0x020000E4 RID: 228
	public class EncyclopediaListSortControllerVM : ViewModel
	{
		// Token: 0x06001574 RID: 5492 RVA: 0x00055090 File Offset: 0x00053290
		public EncyclopediaListSortControllerVM(EncyclopediaPage page, MBBindingList<EncyclopediaListItemVM> items)
		{
			this._page = page;
			this._items = items;
			this.UpdateSortItemsFromPage(page);
			Game.Current.EventManager.RegisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChange));
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000550DE File Offset: 0x000532DE
		private void OnTutorialNotificationElementIDChange(TutorialNotificationElementChangeEvent evnt)
		{
			this.IsHighlightEnabled = (evnt.NewNotificationElementID == "EncyclopediaSortButton");
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x000550F8 File Offset: 0x000532F8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.NameLabel = GameTexts.FindText("str_sort_by_name_label", null).ToString();
			this.SortByLabel = GameTexts.FindText("str_sort_by_label", null).ToString();
			this.SortedValueLabelText = this._sortedValueLabel.ToString();
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00055148 File Offset: 0x00053348
		public override void OnFinalize()
		{
			base.OnFinalize();
			Game.Current.EventManager.UnregisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChange));
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0005516B File Offset: 0x0005336B
		public void SetSortSelection(int index)
		{
			this.SortSelection.SelectedIndex = index;
			this.OnSortSelectionChanged(this.SortSelection);
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00055188 File Offset: 0x00053388
		private void UpdateSortItemsFromPage(EncyclopediaPage page)
		{
			this.SortSelection = new EncyclopediaListSelectorVM(0, new Action<SelectorVM<EncyclopediaListSelectorItemVM>>(this.OnSortSelectionChanged), new Action(this.OnSortSelectionActivated));
			foreach (EncyclopediaSortController sortController in page.GetSortControllers())
			{
				EncyclopediaListItemComparer comparer = new EncyclopediaListItemComparer(sortController);
				this.SortSelection.AddItem(new EncyclopediaListSelectorItemVM(comparer));
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x00055208 File Offset: 0x00053408
		private void UpdateAlternativeSortState(EncyclopediaListItemComparerBase comparer)
		{
			CampaignUIHelper.SortState alternativeSortState = comparer.IsAscending ? CampaignUIHelper.SortState.Ascending : CampaignUIHelper.SortState.Descending;
			this.AlternativeSortState = (int)alternativeSortState;
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x0005522C File Offset: 0x0005342C
		private void OnSortSelectionChanged(SelectorVM<EncyclopediaListSelectorItemVM> s)
		{
			EncyclopediaListItemComparer comparer = s.SelectedItem.Comparer;
			comparer.SortController.Comparer.SetDefaultSortOrder();
			this._items.Sort(comparer);
			this._items.ApplyActionOnAllItems(delegate(EncyclopediaListItemVM x)
			{
				x.SetComparedValue(comparer.SortController.Comparer);
			});
			this._sortedValueLabel = comparer.SortController.Name;
			this.SortedValueLabelText = this._sortedValueLabel.ToString();
			this.IsAlternativeSortVisible = (this.SortSelection.SelectedIndex != 0);
			this.UpdateAlternativeSortState(comparer.SortController.Comparer);
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x000552E0 File Offset: 0x000534E0
		public void ExecuteSwitchSortOrder()
		{
			EncyclopediaListItemComparer comparer = this.SortSelection.SelectedItem.Comparer;
			comparer.SortController.Comparer.SwitchSortOrder();
			this._items.Sort(comparer);
			this.UpdateAlternativeSortState(comparer.SortController.Comparer);
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0005532C File Offset: 0x0005352C
		public void SetSortOrder(bool isAscending)
		{
			EncyclopediaListItemComparer comparer = this.SortSelection.SelectedItem.Comparer;
			if (comparer.SortController.Comparer.IsAscending != isAscending)
			{
				comparer.SortController.Comparer.SetSortOrder(isAscending);
				this._items.Sort(comparer);
				this.UpdateAlternativeSortState(comparer.SortController.Comparer);
			}
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x0005538B File Offset: 0x0005358B
		public bool GetSortOrder()
		{
			return this.SortSelection.SelectedItem.Comparer.SortController.Comparer.IsAscending;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x000553AC File Offset: 0x000535AC
		private void OnSortSelectionActivated()
		{
			Game.Current.EventManager.TriggerEvent<OnEncyclopediaListSortedEvent>(new OnEncyclopediaListSortedEvent());
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x000553C2 File Offset: 0x000535C2
		// (set) Token: 0x06001581 RID: 5505 RVA: 0x000553CA File Offset: 0x000535CA
		[DataSourceProperty]
		public EncyclopediaListSelectorVM SortSelection
		{
			get
			{
				return this._sortSelection;
			}
			set
			{
				if (value != this._sortSelection)
				{
					this._sortSelection = value;
					base.OnPropertyChangedWithValue<EncyclopediaListSelectorVM>(value, "SortSelection");
				}
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000553E8 File Offset: 0x000535E8
		// (set) Token: 0x06001583 RID: 5507 RVA: 0x000553F0 File Offset: 0x000535F0
		[DataSourceProperty]
		public string NameLabel
		{
			get
			{
				return this._nameLabel;
			}
			set
			{
				if (value != this._nameLabel)
				{
					this._nameLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "NameLabel");
				}
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x00055413 File Offset: 0x00053613
		// (set) Token: 0x06001585 RID: 5509 RVA: 0x0005541B File Offset: 0x0005361B
		[DataSourceProperty]
		public string SortedValueLabelText
		{
			get
			{
				return this._sortedValueLabelText;
			}
			set
			{
				if (value != this._sortedValueLabelText)
				{
					this._sortedValueLabelText = value;
					base.OnPropertyChangedWithValue<string>(value, "SortedValueLabelText");
				}
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0005543E File Offset: 0x0005363E
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x00055446 File Offset: 0x00053646
		[DataSourceProperty]
		public string SortByLabel
		{
			get
			{
				return this._sortByLabel;
			}
			set
			{
				if (value != this._sortByLabel)
				{
					this._sortByLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "SortByLabel");
				}
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x00055469 File Offset: 0x00053669
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x00055471 File Offset: 0x00053671
		[DataSourceProperty]
		public int AlternativeSortState
		{
			get
			{
				return this._alternativeSortState;
			}
			set
			{
				if (value != this._alternativeSortState)
				{
					this._alternativeSortState = value;
					base.OnPropertyChangedWithValue(value, "AlternativeSortState");
				}
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x0005548F File Offset: 0x0005368F
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x00055497 File Offset: 0x00053697
		[DataSourceProperty]
		public bool IsAlternativeSortVisible
		{
			get
			{
				return this._isAlternativeSortVisible;
			}
			set
			{
				if (value != this._isAlternativeSortVisible)
				{
					this._isAlternativeSortVisible = value;
					base.OnPropertyChangedWithValue(value, "IsAlternativeSortVisible");
				}
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x000554B5 File Offset: 0x000536B5
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x000554BD File Offset: 0x000536BD
		[DataSourceProperty]
		public bool IsHighlightEnabled
		{
			get
			{
				return this._isHighlightEnabled;
			}
			set
			{
				if (value != this._isHighlightEnabled)
				{
					this._isHighlightEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsHighlightEnabled");
				}
			}
		}

		// Token: 0x040009BC RID: 2492
		private TextObject _sortedValueLabel = TextObject.GetEmpty();

		// Token: 0x040009BD RID: 2493
		private MBBindingList<EncyclopediaListItemVM> _items;

		// Token: 0x040009BE RID: 2494
		private EncyclopediaPage _page;

		// Token: 0x040009BF RID: 2495
		private EncyclopediaListSelectorVM _sortSelection;

		// Token: 0x040009C0 RID: 2496
		private string _nameLabel;

		// Token: 0x040009C1 RID: 2497
		private string _sortedValueLabelText;

		// Token: 0x040009C2 RID: 2498
		private string _sortByLabel;

		// Token: 0x040009C3 RID: 2499
		private int _alternativeSortState;

		// Token: 0x040009C4 RID: 2500
		private bool _isAlternativeSortVisible;

		// Token: 0x040009C5 RID: 2501
		private bool _isHighlightEnabled;
	}
}
