using System;
using Helpers;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Clans;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement
{
	// Token: 0x02000069 RID: 105
	public class KingdomGiftFiefPopupVM : ViewModel
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x00023D92 File Offset: 0x00021F92
		public KingdomGiftFiefPopupVM(Action onSettlementGranted)
		{
			this._clans = new MBBindingList<KingdomClanItemVM>();
			this._onSettlementGranted = onSettlementGranted;
			this.ClanSortController = new KingdomClanSortControllerVM(ref this._clans);
			this.RefreshValues();
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00023DC4 File Offset: 0x00021FC4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=rOKAvjtT}Gift Settlement", null).ToString();
			this.GiftText = GameTexts.FindText("str_gift", null).ToString();
			this.CancelText = GameTexts.FindText("str_cancel", null).ToString();
			this.NameText = GameTexts.FindText("str_scoreboard_header", "name").ToString();
			this.InfluenceText = GameTexts.FindText("str_influence", null).ToString();
			this.FiefsText = GameTexts.FindText("str_fiefs", null).ToString();
			this.MembersText = GameTexts.FindText("str_members", null).ToString();
			this.BannerText = GameTexts.FindText("str_banner", null).ToString();
			this.TypeText = GameTexts.FindText("str_sort_by_type_label", null).ToString();
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00023EA1 File Offset: 0x000220A1
		private void SetCurrentSelectedClan(KingdomClanItemVM clan)
		{
			if (clan != this.CurrentSelectedClan)
			{
				if (this.CurrentSelectedClan != null)
				{
					this.CurrentSelectedClan.IsSelected = false;
				}
				this.CurrentSelectedClan = clan;
				this.CurrentSelectedClan.IsSelected = true;
				this.IsAnyClanSelected = true;
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00023EDC File Offset: 0x000220DC
		private void RefreshClanList()
		{
			this.Clans.Clear();
			foreach (Clan clan in Clan.PlayerClan.Kingdom.Clans)
			{
				if (FactionHelper.CanClanBeGrantedFief(clan))
				{
					this.Clans.Add(new KingdomClanItemVM(clan, new Action<KingdomClanItemVM>(this.SetCurrentSelectedClan)));
				}
			}
			if (this.Clans.Count > 0)
			{
				this.SetCurrentSelectedClan(this.Clans[0]);
			}
			if (this.ClanSortController != null)
			{
				this.ClanSortController.SortByCurrentState();
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00023F94 File Offset: 0x00022194
		public void OpenWith(Settlement settlement)
		{
			this._settlementToGive = settlement;
			this.RefreshClanList();
			this.IsOpen = true;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00023FAC File Offset: 0x000221AC
		public void ExecuteGiftSettlement()
		{
			if (this._settlementToGive != null && this.CurrentSelectedClan != null)
			{
				Campaign.Current.KingdomManager.GiftSettlementOwnership(this._settlementToGive, this.CurrentSelectedClan.Clan);
				this.ExecuteClose();
				this._onSettlementGranted();
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00023FFA File Offset: 0x000221FA
		public void ExecuteClose()
		{
			this._settlementToGive = null;
			this.IsOpen = false;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0002400A File Offset: 0x0002220A
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey == null)
			{
				return;
			}
			cancelInputKey.OnFinalize();
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00024033 File Offset: 0x00022233
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00024042 File Offset: 0x00022242
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00024051 File Offset: 0x00022251
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00024059 File Offset: 0x00022259
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00024077 File Offset: 0x00022277
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x0002407F File Offset: 0x0002227F
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002409D File Offset: 0x0002229D
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x000240A5 File Offset: 0x000222A5
		[DataSourceProperty]
		public bool IsAnyClanSelected
		{
			get
			{
				return this._isAnyClanSelected;
			}
			set
			{
				if (value != this._isAnyClanSelected)
				{
					this._isAnyClanSelected = value;
					base.OnPropertyChangedWithValue(value, "IsAnyClanSelected");
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x000240C3 File Offset: 0x000222C3
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x000240CB File Offset: 0x000222CB
		[DataSourceProperty]
		public MBBindingList<KingdomClanItemVM> Clans
		{
			get
			{
				return this._clans;
			}
			set
			{
				if (value != this._clans)
				{
					this._clans = value;
					base.OnPropertyChangedWithValue<MBBindingList<KingdomClanItemVM>>(value, "Clans");
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x000240E9 File Offset: 0x000222E9
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x000240F1 File Offset: 0x000222F1
		[DataSourceProperty]
		public KingdomClanItemVM CurrentSelectedClan
		{
			get
			{
				return this._currentSelectedClan;
			}
			set
			{
				if (value != this._currentSelectedClan)
				{
					this._currentSelectedClan = value;
					base.OnPropertyChangedWithValue<KingdomClanItemVM>(value, "CurrentSelectedClan");
				}
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0002410F File Offset: 0x0002230F
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00024117 File Offset: 0x00022317
		[DataSourceProperty]
		public KingdomClanSortControllerVM ClanSortController
		{
			get
			{
				return this._clanSortController;
			}
			set
			{
				if (value != this._clanSortController)
				{
					this._clanSortController = value;
					base.OnPropertyChangedWithValue<KingdomClanSortControllerVM>(value, "ClanSortController");
				}
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00024135 File Offset: 0x00022335
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x0002413D File Offset: 0x0002233D
		[DataSourceProperty]
		public bool IsOpen
		{
			get
			{
				return this._isOpen;
			}
			set
			{
				if (value != this._isOpen)
				{
					this._isOpen = value;
					base.OnPropertyChangedWithValue(value, "IsOpen");
				}
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0002415B File Offset: 0x0002235B
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00024163 File Offset: 0x00022363
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00024186 File Offset: 0x00022386
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x0002418E File Offset: 0x0002238E
		[DataSourceProperty]
		public string GiftText
		{
			get
			{
				return this._giftText;
			}
			set
			{
				if (value != this._giftText)
				{
					this._giftText = value;
					base.OnPropertyChangedWithValue<string>(value, "GiftText");
				}
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x000241B1 File Offset: 0x000223B1
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x000241B9 File Offset: 0x000223B9
		[DataSourceProperty]
		public string CancelText
		{
			get
			{
				return this._cancelText;
			}
			set
			{
				if (value != this._cancelText)
				{
					this._cancelText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelText");
				}
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x000241DC File Offset: 0x000223DC
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x000241E4 File Offset: 0x000223E4
		[DataSourceProperty]
		public string BannerText
		{
			get
			{
				return this._bannerText;
			}
			set
			{
				if (value != this._bannerText)
				{
					this._bannerText = value;
					base.OnPropertyChangedWithValue<string>(value, "BannerText");
				}
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00024207 File Offset: 0x00022407
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x0002420F File Offset: 0x0002240F
		[DataSourceProperty]
		public string TypeText
		{
			get
			{
				return this._typeText;
			}
			set
			{
				if (value != this._typeText)
				{
					this._typeText = value;
					base.OnPropertyChangedWithValue<string>(value, "TypeText");
				}
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00024232 File Offset: 0x00022432
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x0002423A File Offset: 0x0002243A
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

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0002425D File Offset: 0x0002245D
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x00024265 File Offset: 0x00022465
		[DataSourceProperty]
		public string InfluenceText
		{
			get
			{
				return this._influenceText;
			}
			set
			{
				if (value != this._influenceText)
				{
					this._influenceText = value;
					base.OnPropertyChangedWithValue<string>(value, "InfluenceText");
				}
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00024288 File Offset: 0x00022488
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x00024290 File Offset: 0x00022490
		[DataSourceProperty]
		public string FiefsText
		{
			get
			{
				return this._fiefsText;
			}
			set
			{
				if (value != this._fiefsText)
				{
					this._fiefsText = value;
					base.OnPropertyChangedWithValue<string>(value, "FiefsText");
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x000242B3 File Offset: 0x000224B3
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x000242BB File Offset: 0x000224BB
		[DataSourceProperty]
		public string MembersText
		{
			get
			{
				return this._membersText;
			}
			set
			{
				if (value != this._membersText)
				{
					this._membersText = value;
					base.OnPropertyChangedWithValue<string>(value, "MembersText");
				}
			}
		}

		// Token: 0x04000339 RID: 825
		private Settlement _settlementToGive;

		// Token: 0x0400033A RID: 826
		private Action _onSettlementGranted;

		// Token: 0x0400033B RID: 827
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400033C RID: 828
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x0400033D RID: 829
		private bool _isAnyClanSelected;

		// Token: 0x0400033E RID: 830
		private MBBindingList<KingdomClanItemVM> _clans;

		// Token: 0x0400033F RID: 831
		private KingdomClanItemVM _currentSelectedClan;

		// Token: 0x04000340 RID: 832
		private KingdomClanSortControllerVM _clanSortController;

		// Token: 0x04000341 RID: 833
		private bool _isOpen;

		// Token: 0x04000342 RID: 834
		private string _titleText;

		// Token: 0x04000343 RID: 835
		private string _giftText;

		// Token: 0x04000344 RID: 836
		private string _cancelText;

		// Token: 0x04000345 RID: 837
		private string _bannerText;

		// Token: 0x04000346 RID: 838
		private string _nameText;

		// Token: 0x04000347 RID: 839
		private string _influenceText;

		// Token: 0x04000348 RID: 840
		private string _membersText;

		// Token: 0x04000349 RID: 841
		private string _fiefsText;

		// Token: 0x0400034A RID: 842
		private string _typeText;
	}
}
