using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories
{
	// Token: 0x02000141 RID: 321
	public class ClanMembersSortControllerVM : ViewModel
	{
		// Token: 0x06001EBF RID: 7871 RVA: 0x0006EEF0 File Offset: 0x0006D0F0
		public ClanMembersSortControllerVM(MBBindingList<MBBindingList<ClanLordItemVM>> listsToControl)
		{
			this._listsToControl = listsToControl;
			this._nameComparer = new ClanMembersSortControllerVM.ItemNameComparer();
			this._locationComparer = new ClanMembersSortControllerVM.ItemLocationComparer();
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x0006EF15 File Offset: 0x0006D115
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.NameText = GameTexts.FindText("str_sort_by_name_label", null).ToString();
			this.LocationText = GameTexts.FindText("str_tooltip_label_location", null).ToString();
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x0006EF4C File Offset: 0x0006D14C
		public void ExecuteSortByName()
		{
			int nameState = this.NameState;
			this.SetAllStates(CampaignUIHelper.SortState.Default);
			this.NameState = (nameState + 1) % 3;
			if (this.NameState == 0)
			{
				int nameState2 = this.NameState;
				this.NameState = nameState2 + 1;
			}
			this._nameComparer.SetSortMode(this.NameState == 1);
			foreach (MBBindingList<ClanLordItemVM> mbbindingList in this._listsToControl)
			{
				mbbindingList.Sort(this._nameComparer);
			}
			this.IsNameSelected = true;
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x0006EFE8 File Offset: 0x0006D1E8
		public void ExecuteSortByLocation()
		{
			int locationState = this.LocationState;
			this.SetAllStates(CampaignUIHelper.SortState.Default);
			this.LocationState = (locationState + 1) % 3;
			if (this.LocationState == 0)
			{
				int locationState2 = this.LocationState;
				this.LocationState = locationState2 + 1;
			}
			this._locationComparer.SetSortMode(this.LocationState == 1);
			foreach (MBBindingList<ClanLordItemVM> mbbindingList in this._listsToControl)
			{
				mbbindingList.Sort(this._locationComparer);
			}
			this.IsLocationSelected = true;
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x0006F084 File Offset: 0x0006D284
		private void SetAllStates(CampaignUIHelper.SortState state)
		{
			this.NameState = (int)state;
			this.LocationState = (int)state;
			this.IsNameSelected = false;
			this.IsLocationSelected = false;
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x0006F0A2 File Offset: 0x0006D2A2
		public void ResetAllStates()
		{
			this.SetAllStates(CampaignUIHelper.SortState.Default);
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x0006F0AB File Offset: 0x0006D2AB
		// (set) Token: 0x06001EC6 RID: 7878 RVA: 0x0006F0B3 File Offset: 0x0006D2B3
		[DataSourceProperty]
		public int NameState
		{
			get
			{
				return this._nameState;
			}
			set
			{
				if (value != this._nameState)
				{
					this._nameState = value;
					base.OnPropertyChangedWithValue(value, "NameState");
				}
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x0006F0D1 File Offset: 0x0006D2D1
		// (set) Token: 0x06001EC8 RID: 7880 RVA: 0x0006F0D9 File Offset: 0x0006D2D9
		[DataSourceProperty]
		public int LocationState
		{
			get
			{
				return this._locationState;
			}
			set
			{
				if (value != this._locationState)
				{
					this._locationState = value;
					base.OnPropertyChangedWithValue(value, "LocationState");
				}
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x0006F0F7 File Offset: 0x0006D2F7
		// (set) Token: 0x06001ECA RID: 7882 RVA: 0x0006F0FF File Offset: 0x0006D2FF
		[DataSourceProperty]
		public bool IsNameSelected
		{
			get
			{
				return this._isNameSelected;
			}
			set
			{
				if (value != this._isNameSelected)
				{
					this._isNameSelected = value;
					base.OnPropertyChangedWithValue(value, "IsNameSelected");
				}
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x0006F11D File Offset: 0x0006D31D
		// (set) Token: 0x06001ECC RID: 7884 RVA: 0x0006F125 File Offset: 0x0006D325
		[DataSourceProperty]
		public bool IsLocationSelected
		{
			get
			{
				return this._isLocationSelected;
			}
			set
			{
				if (value != this._isLocationSelected)
				{
					this._isLocationSelected = value;
					base.OnPropertyChangedWithValue(value, "IsLocationSelected");
				}
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x0006F143 File Offset: 0x0006D343
		// (set) Token: 0x06001ECE RID: 7886 RVA: 0x0006F14B File Offset: 0x0006D34B
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				if (value != this._nameText)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001ECF RID: 7887 RVA: 0x0006F16E File Offset: 0x0006D36E
		// (set) Token: 0x06001ED0 RID: 7888 RVA: 0x0006F176 File Offset: 0x0006D376
		[DataSourceProperty]
		public string LocationText
		{
			get
			{
				return this._locationText;
			}
			set
			{
				if (value != this._locationText)
				{
					this._locationText = value;
					base.OnPropertyChangedWithValue<string>(value, "LocationText");
				}
			}
		}

		// Token: 0x04000E16 RID: 3606
		private readonly MBBindingList<MBBindingList<ClanLordItemVM>> _listsToControl;

		// Token: 0x04000E17 RID: 3607
		private readonly ClanMembersSortControllerVM.ItemNameComparer _nameComparer;

		// Token: 0x04000E18 RID: 3608
		private readonly ClanMembersSortControllerVM.ItemLocationComparer _locationComparer;

		// Token: 0x04000E19 RID: 3609
		private int _nameState;

		// Token: 0x04000E1A RID: 3610
		private int _locationState;

		// Token: 0x04000E1B RID: 3611
		private bool _isNameSelected;

		// Token: 0x04000E1C RID: 3612
		private bool _isLocationSelected;

		// Token: 0x04000E1D RID: 3613
		private string _nameText;

		// Token: 0x04000E1E RID: 3614
		private string _locationText;

		// Token: 0x020002BB RID: 699
		public abstract class ItemComparerBase : IComparer<ClanLordItemVM>
		{
			// Token: 0x060027A1 RID: 10145 RVA: 0x000855F8 File Offset: 0x000837F8
			public void SetSortMode(bool isAcending)
			{
				this._isAcending = isAcending;
			}

			// Token: 0x060027A2 RID: 10146
			public abstract int Compare(ClanLordItemVM x, ClanLordItemVM y);

			// Token: 0x0400139D RID: 5021
			protected bool _isAcending;
		}

		// Token: 0x020002BC RID: 700
		public class ItemNameComparer : ClanMembersSortControllerVM.ItemComparerBase
		{
			// Token: 0x060027A4 RID: 10148 RVA: 0x00085609 File Offset: 0x00083809
			public override int Compare(ClanLordItemVM x, ClanLordItemVM y)
			{
				if (this._isAcending)
				{
					return y.Name.CompareTo(x.Name) * -1;
				}
				return y.Name.CompareTo(x.Name);
			}
		}

		// Token: 0x020002BD RID: 701
		public class ItemLocationComparer : ClanMembersSortControllerVM.ItemComparerBase
		{
			// Token: 0x060027A6 RID: 10150 RVA: 0x00085640 File Offset: 0x00083840
			public override int Compare(ClanLordItemVM x, ClanLordItemVM y)
			{
				int num = this.GetDistanceToMainHero(y).CompareTo(this.GetDistanceToMainHero(x));
				if (this._isAcending)
				{
					return num * -1;
				}
				return num;
			}

			// Token: 0x060027A7 RID: 10151 RVA: 0x00085674 File Offset: 0x00083874
			private float GetDistanceToMainHero(ClanLordItemVM item)
			{
				return item.GetHero().GetCampaignPosition().Distance(Hero.MainHero.GetCampaignPosition());
			}
		}
	}
}
