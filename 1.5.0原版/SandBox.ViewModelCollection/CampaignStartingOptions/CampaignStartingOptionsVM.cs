using System;
using System.Collections.Generic;
using SandBox.AdvancedStartOptions;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.CampaignStartingOptions
{
	// Token: 0x0200005D RID: 93
	public class CampaignStartingOptionsVM : ViewModel
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00015290 File Offset: 0x00013490
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x00015298 File Offset: 0x00013498
		public StartingOptionVM FocusedOption { get; private set; }

		// Token: 0x060005AE RID: 1454 RVA: 0x000152A4 File Offset: 0x000134A4
		public CampaignStartingOptionsVM(AdvancedStartOptions startOptions, Action<AdvancedStartOptions> onConfirm, Action onClose)
		{
			this._isASOEnabled = startOptions.HasAnyChange();
			this._onConfirm = onConfirm;
			this._onClose = onClose;
			this._stagedOptions = startOptions;
			this.Categories = new MBBindingList<StartingOptionCategoryVM>();
			this.BuildCategories();
			this.RelevantOptionTexts = new MBBindingList<StartingOptionTitleDescriptionTupleVM>();
			StartingOptionVM.OnOptionFocusBegin += this.OnOptionFocusBegin;
			StartingOptionVM.OnOptionFocusEnd += this.OnOptionFocusEnd;
			StartingOptionVM.OnOptionChanged += this.OnOptionChanged;
			this.OnOptionChanged();
			this.RefreshValues();
			this._isInitialized = true;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001533C File Offset: 0x0001353C
		private void BuildCategories()
		{
			Dictionary<string, StartingOptionCategoryVM> dictionary = new Dictionary<string, StartingOptionCategoryVM>();
			TextObject categoryName = Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_category_name", "general");
			StartingOptionCategoryVM startingOptionCategoryVM = CampaignStartingOptionsVM.CreateCategory("general", categoryName);
			startingOptionCategoryVM.Options.Add(new StartingOptionVM("EnableAdvancedStartingOptions", () => this._isASOEnabled, delegate(bool value)
			{
				this.OnASOOptionToggled(value);
			}));
			dictionary.Add("general", startingOptionCategoryVM);
			this.Categories.Add(startingOptionCategoryVM);
			IReadOnlyList<AdvancedStartOption> allOptions = this._stagedOptions.GetAllOptions();
			for (int i = 0; i < allOptions.Count; i++)
			{
				AdvancedStartOption advancedStartOption = allOptions[i];
				string categoryId = advancedStartOption.CategoryId;
				if (string.IsNullOrEmpty(categoryId))
				{
					Debug.FailedAssert("Empty category id", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\CampaignStartingOptions\\CampaignStartingOptionsVM.cs", "BuildCategories", 67);
				}
				else
				{
					StartingOptionCategoryVM startingOptionCategoryVM2;
					if (!dictionary.TryGetValue(categoryId, out startingOptionCategoryVM2))
					{
						TextObject categoryName2 = Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_category_name", categoryId);
						startingOptionCategoryVM2 = CampaignStartingOptionsVM.CreateCategory(categoryId, categoryName2);
						dictionary.Add(categoryId, startingOptionCategoryVM2);
						this.Categories.Add(startingOptionCategoryVM2);
					}
					StartingOptionVM startingOptionVM = new StartingOptionVM(advancedStartOption, this._stagedOptions, () => !this._isASOEnabled);
					if (advancedStartOption.StringId == "Seed")
					{
						startingOptionVM.AllowRandomization = true;
						if (!this._stagedOptions.HasAnyChange())
						{
							startingOptionVM.ExecuteRandomize();
						}
					}
					startingOptionCategoryVM2.Options.Add(startingOptionVM);
				}
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x000154B6 File Offset: 0x000136B6
		private static StartingOptionCategoryVM CreateCategory(string categoryId, TextObject categoryName)
		{
			if (categoryId == "general")
			{
				return new GeneralCategoryVM(categoryId, categoryName);
			}
			if (!(categoryId == "globalmodifiers"))
			{
				return new StartingOptionCategoryVM(categoryId, categoryName);
			}
			return new GlobalModifiersCategoryVM(categoryId, categoryName);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000154EC File Offset: 0x000136EC
		private void OnASOOptionToggled(bool newValue)
		{
			if (!this._isInitialized)
			{
				return;
			}
			this._isASOEnabled = newValue;
			if (newValue)
			{
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=LW8QCm22}Notice", null).ToString(), new TextObject("{=7AZYcnV4}Using the Advanced Starting Options can affect game balance, progression, AI behavior, difficulty etc. Recommended for experienced players only.", null).ToString(), true, false, new TextObject("{=DM6luo3c}Continue", null).ToString(), null, null, null, "", 0f, null, null, null), false, false);
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001555C File Offset: 0x0001375C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleLabel = new TextObject("{=LuaC2Lz2}Advanced Starting Options", null).ToString();
			this.StartGameLabel = new TextObject("{=lBQXP6Wj}Start Game", null).ToString();
			this.Categories.ApplyActionOnAllItems(delegate(StartingOptionCategoryVM x)
			{
				x.RefreshValues();
			});
			this.RefreshRelevantOptionTexts();
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000155CC File Offset: 0x000137CC
		public void SetRandomizeInputKey(HotKey hotkey)
		{
			for (int i = 0; i < this.Categories.Count; i++)
			{
				StartingOptionCategoryVM startingOptionCategoryVM = this.Categories[i];
				for (int j = 0; j < startingOptionCategoryVM.Options.Count; j++)
				{
					StartingOptionVM startingOptionVM = startingOptionCategoryVM.Options[j];
					if (startingOptionVM.AllowRandomization)
					{
						startingOptionVM.SetRandomizeInputKey(hotkey);
					}
				}
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001562E File Offset: 0x0001382E
		private void OnOptionFocusBegin(StartingOptionVM optionVM)
		{
			if (optionVM == null)
			{
				return;
			}
			this.FocusedOption = optionVM;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001563B File Offset: 0x0001383B
		private void OnOptionFocusEnd(StartingOptionVM optionVM)
		{
			if (optionVM == null || this.FocusedOption != optionVM)
			{
				return;
			}
			this.FocusedOption = null;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00015651 File Offset: 0x00013851
		public void ExecuteConfirm()
		{
			Action<AdvancedStartOptions> onConfirm = this._onConfirm;
			if (onConfirm == null)
			{
				return;
			}
			onConfirm(this._isASOEnabled ? this._stagedOptions : new AdvancedStartOptions());
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00015678 File Offset: 0x00013878
		public void ExecuteCancel()
		{
			Action onClose = this._onClose;
			if (onClose == null)
			{
				return;
			}
			onClose();
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001568A File Offset: 0x0001388A
		private void OnOptionChanged()
		{
			this.Categories.ApplyActionOnAllItems(delegate(StartingOptionCategoryVM x)
			{
				x.UpdateOptionStates();
			});
			this.RefreshRelevantOptionTexts();
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x000156BC File Offset: 0x000138BC
		private void RefreshRelevantOptionTexts()
		{
			this.RelevantOptionTexts.Clear();
			for (int i = 0; i < this.Categories.Count; i++)
			{
				StartingOptionCategoryVM startingOptionCategoryVM = this.Categories[i];
				if (!string.IsNullOrEmpty(startingOptionCategoryVM.DescriptionText))
				{
					this.RelevantOptionTexts.Add(new StartingOptionTitleDescriptionTupleVM(startingOptionCategoryVM.Name, startingOptionCategoryVM.DescriptionText));
				}
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00015720 File Offset: 0x00013920
		public override void OnFinalize()
		{
			base.OnFinalize();
			StartingOptionVM.OnOptionFocusBegin -= this.OnOptionFocusBegin;
			StartingOptionVM.OnOptionFocusEnd -= this.OnOptionFocusEnd;
			StartingOptionVM.OnOptionChanged -= this.OnOptionChanged;
			this.Categories.ApplyActionOnAllItems(delegate(StartingOptionCategoryVM x)
			{
				x.OnFinalize();
			});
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x000157B1 File Offset: 0x000139B1
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x000157B9 File Offset: 0x000139B9
		[DataSourceProperty]
		public MBBindingList<StartingOptionCategoryVM> Categories
		{
			get
			{
				return this._categories;
			}
			set
			{
				if (value != this._categories)
				{
					this._categories = value;
					base.OnPropertyChangedWithValue<MBBindingList<StartingOptionCategoryVM>>(value, "Categories");
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000157D7 File Offset: 0x000139D7
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x000157DF File Offset: 0x000139DF
		[DataSourceProperty]
		public string TitleLabel
		{
			get
			{
				return this._titleLabel;
			}
			set
			{
				if (value != this._titleLabel)
				{
					this._titleLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleLabel");
				}
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00015802 File Offset: 0x00013A02
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001580A File Offset: 0x00013A0A
		[DataSourceProperty]
		public string StartGameLabel
		{
			get
			{
				return this._startGameLabel;
			}
			set
			{
				if (value != this._startGameLabel)
				{
					this._startGameLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "StartGameLabel");
				}
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0001582D File Offset: 0x00013A2D
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x00015835 File Offset: 0x00013A35
		[DataSourceProperty]
		public MBBindingList<StartingOptionTitleDescriptionTupleVM> RelevantOptionTexts
		{
			get
			{
				return this._relevantOptionTexts;
			}
			set
			{
				if (value != this._relevantOptionTexts)
				{
					this._relevantOptionTexts = value;
					base.OnPropertyChangedWithValue<MBBindingList<StartingOptionTitleDescriptionTupleVM>>(value, "RelevantOptionTexts");
				}
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00015853 File Offset: 0x00013A53
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00015862 File Offset: 0x00013A62
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00015871 File Offset: 0x00013A71
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00015879 File Offset: 0x00013A79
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

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00015897 File Offset: 0x00013A97
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0001589F File Offset: 0x00013A9F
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

		// Token: 0x040002DA RID: 730
		private readonly Action<AdvancedStartOptions> _onConfirm;

		// Token: 0x040002DB RID: 731
		private readonly Action _onClose;

		// Token: 0x040002DC RID: 732
		private readonly AdvancedStartOptions _stagedOptions;

		// Token: 0x040002DD RID: 733
		private bool _isASOEnabled;

		// Token: 0x040002DE RID: 734
		private bool _isInitialized;

		// Token: 0x040002DF RID: 735
		private MBBindingList<StartingOptionCategoryVM> _categories;

		// Token: 0x040002E0 RID: 736
		private string _titleLabel;

		// Token: 0x040002E1 RID: 737
		private string _startGameLabel;

		// Token: 0x040002E2 RID: 738
		private MBBindingList<StartingOptionTitleDescriptionTupleVM> _relevantOptionTexts;

		// Token: 0x040002E3 RID: 739
		private InputKeyItemVM _doneInputKey;

		// Token: 0x040002E4 RID: 740
		private InputKeyItemVM _cancelInputKey;
	}
}
