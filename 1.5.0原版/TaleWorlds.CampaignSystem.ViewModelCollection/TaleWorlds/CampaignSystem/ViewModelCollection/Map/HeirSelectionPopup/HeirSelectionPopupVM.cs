using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.HeirSelectionPopup
{
	// Token: 0x02000067 RID: 103
	public class HeirSelectionPopupVM : ViewModel
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x0002379C File Offset: 0x0002199C
		public HeirSelectionPopupVM(Dictionary<Hero, int> heirApparents)
		{
			this.HeirApparents = new MBBindingList<HeirSelectionPopupHeroVM>();
			foreach (KeyValuePair<Hero, int> keyValuePair in from x in heirApparents
			orderby x.Value descending
			select x)
			{
				this.HeirApparents.Add(new HeirSelectionPopupHeroVM(keyValuePair.Key));
			}
			this.CurrentSelectedHero = this.HeirApparents[0];
			this.CurrentSelectedHero.IsSelected = true;
			this.ClanBanner = new BannerImageIdentifierVM(Clan.PlayerClan.Banner, true);
			this.RefreshValues();
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00023864 File Offset: 0x00021A64
		public void Update()
		{
			for (int i = 0; i < this.HeirApparents.Count; i++)
			{
				if (this.HeirApparents[i].IsSelected && this.HeirApparents[i] != this.CurrentSelectedHero)
				{
					this.CurrentSelectedHero.IsSelected = false;
					this.CurrentSelectedHero = this.HeirApparents[i];
				}
			}
			this.AreHotkeysVisible = !InformationManager.IsAnyInquiryActive();
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x000238DC File Offset: 0x00021ADC
		public void ExecuteSelectHeir()
		{
			TextObject textObject = GameTexts.FindText("str_STR1_space_STR2", null);
			TextObject textObject2 = new TextObject("{=GEvP9i5f}You will play on as {HEIR.NAME}.", null);
			textObject2.SetCharacterProperties("HEIR", this.CurrentSelectedHero.Hero.CharacterObject, false);
			textObject.SetTextVariable("STR1", textObject2);
			textObject.SetTextVariable("STR2", new TextObject("{=awjomtnJ}Are you sure?", null));
			InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_decision", null).ToString(), textObject.ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), delegate()
			{
				this.ExecuteFinalizeHeirSelection(this.CurrentSelectedHero.Hero);
			}, null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0002399F File Offset: 0x00021B9F
		private void ExecuteFinalizeHeirSelection(Hero selectedHeir)
		{
			CampaignEventDispatcher.Instance.OnHeirSelectionOver(selectedHeir);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000239AC File Offset: 0x00021BAC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=2maftPJP}Assign As Clan & Faction Leader", null).ToString();
			this.ButtonOkLabel = new TextObject("{=KXQ7Mvec}Select As Main Character", null).ToString();
			this.NameLabel = GameTexts.FindText("str_LEFT_colon_wSpace", null).SetTextVariable("LEFT", GameTexts.FindText("str_name", null)).ToString();
			this.AgeLabel = GameTexts.FindText("str_LEFT_colon_wSpace", null).SetTextVariable("LEFT", GameTexts.FindText("str_age", null)).ToString();
			this.CultureLabel = GameTexts.FindText("str_LEFT_colon_wSpace", null).SetTextVariable("LEFT", GameTexts.FindText("str_culture", null)).ToString();
			this.OccupationLabel = GameTexts.FindText("str_LEFT_colon_wSpace", null).SetTextVariable("LEFT", GameTexts.FindText("str_occupation", null)).ToString();
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00023A98 File Offset: 0x00021C98
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			for (int i = 0; i < this.HeirApparents.Count; i++)
			{
				this.HeirApparents[i].OnFinalize();
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00023AE3 File Offset: 0x00021CE3
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x00023AEB File Offset: 0x00021CEB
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

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00023B0E File Offset: 0x00021D0E
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x00023B16 File Offset: 0x00021D16
		[DataSourceProperty]
		public string ButtonOkLabel
		{
			get
			{
				return this._buttonOkLabel;
			}
			set
			{
				if (value != this._buttonOkLabel)
				{
					this._buttonOkLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "ButtonOkLabel");
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00023B39 File Offset: 0x00021D39
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00023B41 File Offset: 0x00021D41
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

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00023B64 File Offset: 0x00021D64
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00023B6C File Offset: 0x00021D6C
		[DataSourceProperty]
		public string AgeLabel
		{
			get
			{
				return this._ageLabel;
			}
			set
			{
				if (value != this._ageLabel)
				{
					this._ageLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "AgeLabel");
				}
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00023B8F File Offset: 0x00021D8F
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00023B97 File Offset: 0x00021D97
		[DataSourceProperty]
		public string CultureLabel
		{
			get
			{
				return this._cultureLabel;
			}
			set
			{
				if (value != this._cultureLabel)
				{
					this._cultureLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureLabel");
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00023BBA File Offset: 0x00021DBA
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00023BC2 File Offset: 0x00021DC2
		[DataSourceProperty]
		public string OccupationLabel
		{
			get
			{
				return this._occupationLabel;
			}
			set
			{
				if (value != this._occupationLabel)
				{
					this._occupationLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "OccupationLabel");
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00023BE5 File Offset: 0x00021DE5
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x00023BED File Offset: 0x00021DED
		[DataSourceProperty]
		public BannerImageIdentifierVM ClanBanner
		{
			get
			{
				return this._clanBanner;
			}
			set
			{
				if (value != this._clanBanner)
				{
					this._clanBanner = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "ClanBanner");
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00023C0B File Offset: 0x00021E0B
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00023C13 File Offset: 0x00021E13
		[DataSourceProperty]
		public MBBindingList<HeirSelectionPopupHeroVM> HeirApparents
		{
			get
			{
				return this._heirApparents;
			}
			set
			{
				if (value != this._heirApparents)
				{
					this._heirApparents = value;
					base.OnPropertyChangedWithValue<MBBindingList<HeirSelectionPopupHeroVM>>(value, "HeirApparents");
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00023C31 File Offset: 0x00021E31
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00023C39 File Offset: 0x00021E39
		[DataSourceProperty]
		public HeirSelectionPopupHeroVM CurrentSelectedHero
		{
			get
			{
				return this._currentSelectedHero;
			}
			set
			{
				if (value != this._currentSelectedHero)
				{
					this._currentSelectedHero = value;
					base.OnPropertyChangedWithValue<HeirSelectionPopupHeroVM>(value, "CurrentSelectedHero");
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00023C57 File Offset: 0x00021E57
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x00023C5F File Offset: 0x00021E5F
		[DataSourceProperty]
		public bool AreHotkeysVisible
		{
			get
			{
				return this._areHotkeysVisible;
			}
			set
			{
				if (value != this._areHotkeysVisible)
				{
					this._areHotkeysVisible = value;
					base.OnPropertyChangedWithValue(value, "AreHotkeysVisible");
				}
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00023C7D File Offset: 0x00021E7D
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00023C8C File Offset: 0x00021E8C
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x00023C94 File Offset: 0x00021E94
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

		// Token: 0x04000329 RID: 809
		private string _titleText;

		// Token: 0x0400032A RID: 810
		private string _buttonOkLabel;

		// Token: 0x0400032B RID: 811
		private string _nameLabel;

		// Token: 0x0400032C RID: 812
		private string _ageLabel;

		// Token: 0x0400032D RID: 813
		private string _cultureLabel;

		// Token: 0x0400032E RID: 814
		private string _occupationLabel;

		// Token: 0x0400032F RID: 815
		private BannerImageIdentifierVM _clanBanner;

		// Token: 0x04000330 RID: 816
		private MBBindingList<HeirSelectionPopupHeroVM> _heirApparents;

		// Token: 0x04000331 RID: 817
		private HeirSelectionPopupHeroVM _currentSelectedHero;

		// Token: 0x04000332 RID: 818
		private bool _areHotkeysVisible;

		// Token: 0x04000333 RID: 819
		private InputKeyItemVM _doneInputKey;
	}
}
