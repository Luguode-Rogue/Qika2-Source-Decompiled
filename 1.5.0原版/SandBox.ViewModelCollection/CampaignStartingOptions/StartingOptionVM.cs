using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SandBox.AdvancedStartOptions;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.CampaignStartingOptions
{
	// Token: 0x02000062 RID: 98
	public class StartingOptionVM : ViewModel
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060005E4 RID: 1508 RVA: 0x00015C2C File Offset: 0x00013E2C
		// (remove) Token: 0x060005E5 RID: 1509 RVA: 0x00015C60 File Offset: 0x00013E60
		public static event Action<StartingOptionVM> OnOptionFocusBegin;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060005E6 RID: 1510 RVA: 0x00015C94 File Offset: 0x00013E94
		// (remove) Token: 0x060005E7 RID: 1511 RVA: 0x00015CC8 File Offset: 0x00013EC8
		public static event Action<StartingOptionVM> OnOptionFocusEnd;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060005E8 RID: 1512 RVA: 0x00015CFC File Offset: 0x00013EFC
		// (remove) Token: 0x060005E9 RID: 1513 RVA: 0x00015D30 File Offset: 0x00013F30
		public static event Action OnOptionChanged;

		// Token: 0x060005EA RID: 1514 RVA: 0x00015D64 File Offset: 0x00013F64
		public StartingOptionVM(AdvancedStartOption data, AdvancedStartOptions stagedOptions, Func<bool> getAdditionalIsDisabled = null)
		{
			this._data = data;
			this._stagedOptions = stagedOptions;
			this._getAdditionalIsDisabled = getAdditionalIsDisabled;
			this._nameTextObj = (stagedOptions.GetOptionName(data.StringId) ?? Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_name", data.StringId));
			TextObject hintText = ((data is ListAdvancedStartOption) ? null : stagedOptions.GetOptionDescription(data.StringId)) ?? Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_description", data.StringId);
			this.DescriptionHint = new HintViewModel(hintText, null);
			BooleanAdvancedStartOption booleanAdvancedStartOption;
			FloatAdvancedStartOption floatAdvancedStartOption;
			IntAdvancedStartOption intAdvancedStartOption;
			ListAdvancedStartOption listAdvancedStartOption;
			UIntAdvancedStartOption uintAdvancedStartOption;
			if ((booleanAdvancedStartOption = (data as BooleanAdvancedStartOption)) != null)
			{
				this.OptionType = 0;
				this.ValueAsBoolean = booleanAdvancedStartOption.GetValue<bool>();
			}
			else if ((floatAdvancedStartOption = (data as FloatAdvancedStartOption)) != null)
			{
				this.OptionType = 1;
				this.MinRange = floatAdvancedStartOption.MinValue;
				this.MaxRange = floatAdvancedStartOption.MaxValue;
				this.IsDiscrete = false;
				this.ValueAsFloat = floatAdvancedStartOption.GetValue<float>();
				this.OnNumericValueUpdated();
			}
			else if ((intAdvancedStartOption = (data as IntAdvancedStartOption)) != null)
			{
				this.OptionType = 1;
				this.IsDiscrete = true;
				this.MinRange = (float)intAdvancedStartOption.MinValue;
				this.MaxRange = (float)intAdvancedStartOption.MaxValue;
				this.ValueAsFloat = (float)intAdvancedStartOption.GetValue<int>();
				this.OnNumericValueUpdated();
			}
			else if ((listAdvancedStartOption = (data as ListAdvancedStartOption)) != null)
			{
				this.OptionType = 2;
				this._listData = listAdvancedStartOption;
				this._selectionItems = listAdvancedStartOption.GetItems();
				this.Selector = new SelectorVM<SelectorItemVM>(this.GetSelectionItemNames(), this.GetSelectedIndex(), delegate(SelectorVM<SelectorItemVM> selector)
				{
					this.OnSelectionChanged(selector.SelectedIndex);
				});
			}
			else if ((uintAdvancedStartOption = (data as UIntAdvancedStartOption)) != null)
			{
				this.OptionType = 3;
				this.MinInt = (int)MathF.Max(uintAdvancedStartOption.MinValue, 0U);
				this.MaxInt = (int)MathF.Min(uintAdvancedStartOption.MaxValue, 2147483647U);
				this.ValueAsInt = (int)uintAdvancedStartOption.GetValue<uint>();
			}
			this.RefreshValues();
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00015F50 File Offset: 0x00014150
		public StartingOptionVM(string stringId, Func<bool> getValue, Action<bool> setValue)
		{
			this._nameTextObj = Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_name", stringId);
			TextObject hintText = Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_description", stringId);
			this.DescriptionHint = new HintViewModel(hintText, null);
			this.OptionType = 0;
			this._setBoolValueCustom = setValue;
			this.ValueAsBoolean = (getValue != null && getValue());
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00015FC1 File Offset: 0x000141C1
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameTextObj.ToString();
			this.RandomizeHint = new HintViewModel(new TextObject("{=NSSsxBHV}Randomize", null), null);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00015FF1 File Offset: 0x000141F1
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM randomizeInputKey = this.RandomizeInputKey;
			if (randomizeInputKey == null)
			{
				return;
			}
			randomizeInputKey.OnFinalize();
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00016009 File Offset: 0x00014209
		public void ExecuteFocusBegin()
		{
			this.IsFocused = true;
			Action<StartingOptionVM> onOptionFocusBegin = StartingOptionVM.OnOptionFocusBegin;
			if (onOptionFocusBegin == null)
			{
				return;
			}
			onOptionFocusBegin(this);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00016022 File Offset: 0x00014222
		public void ExecuteFocusEnd()
		{
			this.IsFocused = false;
			Action<StartingOptionVM> onOptionFocusEnd = StartingOptionVM.OnOptionFocusEnd;
			if (onOptionFocusEnd == null)
			{
				return;
			}
			onOptionFocusEnd(this);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001603C File Offset: 0x0001423C
		public void UpdateOptionState()
		{
			Func<bool> getAdditionalIsDisabled = this._getAdditionalIsDisabled;
			this.IsDisabled = (getAdditionalIsDisabled != null && getAdditionalIsDisabled());
			if (this._data != null)
			{
				bool isHidden = this._data.GetIsHidden(this._stagedOptions);
				this.IsHidden = isHidden;
				TextObject optionName = this._stagedOptions.GetOptionName(this._data.StringId);
				if (optionName != null)
				{
					this._nameTextObj = optionName;
					this.Name = optionName.ToString();
				}
			}
			else
			{
				this.IsHidden = false;
			}
			if (this._selectionItems != null)
			{
				for (int i = 0; i < this.Selector.ItemList.Count; i++)
				{
					TextObject textObject;
					bool itemCondition = this._listData.GetItemCondition(this._selectionItems[i].Item1, this._stagedOptions, out textObject);
					this.Selector.ItemList[i].CanBeSelected = !itemCondition;
					this.Selector.ItemList[i].Hint = ((itemCondition && textObject != null) ? new HintViewModel(textObject, null) : null);
				}
				if (!this.Selector.SelectedItem.CanBeSelected)
				{
					this.Selector.ExecuteSelectNextItem();
				}
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00016174 File Offset: 0x00014374
		private IEnumerable<TextObject> GetSelectionItemNames()
		{
			List<TextObject> list = new List<TextObject>(this._selectionItems.Count);
			for (int i = 0; i < this._selectionItems.Count; i++)
			{
				list.Add(this._stagedOptions.GetItemName(this._data.StringId, this._selectionItems[i].Item1));
			}
			return list;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000161D8 File Offset: 0x000143D8
		private int GetSelectedIndex()
		{
			string value = this._listData.GetValue<string>();
			for (int i = 0; i < this._selectionItems.Count; i++)
			{
				if (object.Equals(this._selectionItems[i].Item1, value))
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00016223 File Offset: 0x00014423
		private void OnSelectionChanged(int selectedIndex)
		{
			this._listData.SetValue<string>(this._selectionItems[selectedIndex].Item1);
			Action onOptionChanged = StartingOptionVM.OnOptionChanged;
			if (onOptionChanged == null)
			{
				return;
			}
			onOptionChanged();
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00016250 File Offset: 0x00014450
		public TextObject GetComposedDescription()
		{
			if (this._data == null)
			{
				return null;
			}
			return this._stagedOptions.GetItemDescription(this._data.StringId);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00016274 File Offset: 0x00014474
		public void ExecuteRandomize()
		{
			if (!this.AllowRandomization)
			{
				return;
			}
			int maxValue = (this.MaxInt == int.MaxValue) ? int.MaxValue : (this.MaxInt + 1);
			this.ValueAsInt = MBRandom.RandomInt(this.MinInt, maxValue);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000162B9 File Offset: 0x000144B9
		private void OnNumericValueUpdated()
		{
			this.ValueAsString = this._valueAsFloat.ToString(this.IsDiscrete ? "0" : "0.##");
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000162E0 File Offset: 0x000144E0
		public void SetRandomizeInputKey(HotKey hotkey)
		{
			this.RandomizeInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x000162EF File Offset: 0x000144EF
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x000162F7 File Offset: 0x000144F7
		public InputKeyItemVM RandomizeInputKey
		{
			get
			{
				return this._randomizeInputKey;
			}
			set
			{
				if (value != this._randomizeInputKey)
				{
					this._randomizeInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "RandomizeInputKey");
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00016315 File Offset: 0x00014515
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001631D File Offset: 0x0001451D
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00016340 File Offset: 0x00014540
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00016348 File Offset: 0x00014548
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00016366 File Offset: 0x00014566
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0001636E File Offset: 0x0001456E
		[DataSourceProperty]
		public bool IsHidden
		{
			get
			{
				return this._isHidden;
			}
			set
			{
				if (value != this._isHidden)
				{
					this._isHidden = value;
					base.OnPropertyChangedWithValue(value, "IsHidden");
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001638C File Offset: 0x0001458C
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00016394 File Offset: 0x00014594
		[DataSourceProperty]
		public bool IsFocused
		{
			get
			{
				return this._isFocused;
			}
			set
			{
				if (value != this._isFocused)
				{
					this._isFocused = value;
					base.OnPropertyChangedWithValue(value, "IsFocused");
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x000163B2 File Offset: 0x000145B2
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x000163BA File Offset: 0x000145BA
		[DataSourceProperty]
		public int OptionType
		{
			get
			{
				return this._optionType;
			}
			set
			{
				if (value != this._optionType)
				{
					this._optionType = value;
					base.OnPropertyChangedWithValue(value, "OptionType");
				}
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x000163D8 File Offset: 0x000145D8
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x000163E0 File Offset: 0x000145E0
		[DataSourceProperty]
		public bool ValueAsBoolean
		{
			get
			{
				return this._valueAsBoolean;
			}
			set
			{
				if (value != this._valueAsBoolean)
				{
					this._valueAsBoolean = value;
					base.OnPropertyChangedWithValue(value, "ValueAsBoolean");
					BooleanAdvancedStartOption booleanAdvancedStartOption;
					if ((booleanAdvancedStartOption = (this._data as BooleanAdvancedStartOption)) != null)
					{
						booleanAdvancedStartOption.SetValue<bool>(value);
					}
					Action<bool> setBoolValueCustom = this._setBoolValueCustom;
					if (setBoolValueCustom != null)
					{
						setBoolValueCustom(value);
					}
					Action onOptionChanged = StartingOptionVM.OnOptionChanged;
					if (onOptionChanged == null)
					{
						return;
					}
					onOptionChanged();
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00016440 File Offset: 0x00014640
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00016448 File Offset: 0x00014648
		[DataSourceProperty]
		public float ValueAsFloat
		{
			get
			{
				return this._valueAsFloat;
			}
			set
			{
				if (value != this._valueAsFloat)
				{
					this._valueAsFloat = value;
					base.OnPropertyChangedWithValue(value, "ValueAsFloat");
					this.OnNumericValueUpdated();
					FloatAdvancedStartOption floatAdvancedStartOption;
					IntAdvancedStartOption intAdvancedStartOption;
					if ((floatAdvancedStartOption = (this._data as FloatAdvancedStartOption)) != null)
					{
						floatAdvancedStartOption.SetValue<float>(value);
					}
					else if ((intAdvancedStartOption = (this._data as IntAdvancedStartOption)) != null)
					{
						intAdvancedStartOption.SetValue<int>(MathF.Round(value));
					}
					Action onOptionChanged = StartingOptionVM.OnOptionChanged;
					if (onOptionChanged == null)
					{
						return;
					}
					onOptionChanged();
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x000164B9 File Offset: 0x000146B9
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x000164C1 File Offset: 0x000146C1
		[DataSourceProperty]
		public string ValueAsString
		{
			get
			{
				return this._valueAsString;
			}
			set
			{
				if (value != this._valueAsString)
				{
					this._valueAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "ValueAsString");
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x000164E4 File Offset: 0x000146E4
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x000164EC File Offset: 0x000146EC
		[DataSourceProperty]
		public int ValueAsInt
		{
			get
			{
				return this._valueAsInt;
			}
			set
			{
				if (value != this._valueAsInt)
				{
					this._valueAsInt = value;
					base.OnPropertyChangedWithValue(value, "ValueAsInt");
					UIntAdvancedStartOption uintAdvancedStartOption;
					if ((uintAdvancedStartOption = (this._data as UIntAdvancedStartOption)) != null)
					{
						uintAdvancedStartOption.SetValue<uint>((uint)value);
					}
					Action onOptionChanged = StartingOptionVM.OnOptionChanged;
					if (onOptionChanged == null)
					{
						return;
					}
					onOptionChanged();
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001653A File Offset: 0x0001473A
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x00016542 File Offset: 0x00014742
		[DataSourceProperty]
		public int MinInt
		{
			get
			{
				return this._minInt;
			}
			set
			{
				if (value != this._minInt)
				{
					this._minInt = value;
					base.OnPropertyChangedWithValue(value, "MinInt");
				}
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00016560 File Offset: 0x00014760
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x00016568 File Offset: 0x00014768
		[DataSourceProperty]
		public int MaxInt
		{
			get
			{
				return this._maxInt;
			}
			set
			{
				if (value != this._maxInt)
				{
					this._maxInt = value;
					base.OnPropertyChangedWithValue(value, "MaxInt");
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00016586 File Offset: 0x00014786
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0001658E File Offset: 0x0001478E
		[DataSourceProperty]
		public bool AllowRandomization
		{
			get
			{
				return this._allowRandomization;
			}
			set
			{
				if (value != this._allowRandomization)
				{
					this._allowRandomization = value;
					base.OnPropertyChangedWithValue(value, "AllowRandomization");
				}
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x000165AC File Offset: 0x000147AC
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x000165B4 File Offset: 0x000147B4
		[DataSourceProperty]
		public float MinRange
		{
			get
			{
				return this._minRange;
			}
			set
			{
				if (value != this._minRange)
				{
					this._minRange = value;
					base.OnPropertyChangedWithValue(value, "MinRange");
				}
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x000165D2 File Offset: 0x000147D2
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x000165DA File Offset: 0x000147DA
		[DataSourceProperty]
		public float MaxRange
		{
			get
			{
				return this._maxRange;
			}
			set
			{
				if (value != this._maxRange)
				{
					this._maxRange = value;
					base.OnPropertyChangedWithValue(value, "MaxRange");
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x000165F8 File Offset: 0x000147F8
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00016600 File Offset: 0x00014800
		[DataSourceProperty]
		public bool IsDiscrete
		{
			get
			{
				return this._isDiscrete;
			}
			set
			{
				if (value != this._isDiscrete)
				{
					this._isDiscrete = value;
					base.OnPropertyChangedWithValue(value, "IsDiscrete");
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001661E File Offset: 0x0001481E
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x00016626 File Offset: 0x00014826
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> Selector
		{
			get
			{
				return this._selector;
			}
			set
			{
				if (value != this._selector)
				{
					this._selector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "Selector");
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00016644 File Offset: 0x00014844
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0001664C File Offset: 0x0001484C
		[DataSourceProperty]
		public HintViewModel DescriptionHint
		{
			get
			{
				return this._descriptionHint;
			}
			set
			{
				if (value != this._descriptionHint)
				{
					this._descriptionHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DescriptionHint");
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0001666A File Offset: 0x0001486A
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00016672 File Offset: 0x00014872
		[DataSourceProperty]
		public HintViewModel RandomizeHint
		{
			get
			{
				return this._randomizeHint;
			}
			set
			{
				if (value != this._randomizeHint)
				{
					this._randomizeHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RandomizeHint");
				}
			}
		}

		// Token: 0x040002EF RID: 751
		private readonly AdvancedStartOption _data;

		// Token: 0x040002F0 RID: 752
		private readonly ListAdvancedStartOption _listData;

		// Token: 0x040002F1 RID: 753
		private readonly AdvancedStartOptions _stagedOptions;

		// Token: 0x040002F2 RID: 754
		[TupleElementNames(new string[]
		{
			"Identifier",
			"Condition"
		})]
		private readonly IReadOnlyList<ValueTuple<string, ListAdvancedStartOption.ListItemCondition>> _selectionItems;

		// Token: 0x040002F3 RID: 755
		private readonly Action<bool> _setBoolValueCustom;

		// Token: 0x040002F4 RID: 756
		private readonly Func<bool> _getAdditionalIsDisabled;

		// Token: 0x040002F5 RID: 757
		private TextObject _nameTextObj;

		// Token: 0x040002F6 RID: 758
		private InputKeyItemVM _randomizeInputKey;

		// Token: 0x040002F7 RID: 759
		private string _name;

		// Token: 0x040002F8 RID: 760
		private bool _isDisabled;

		// Token: 0x040002F9 RID: 761
		private bool _isHidden;

		// Token: 0x040002FA RID: 762
		private bool _isFocused;

		// Token: 0x040002FB RID: 763
		private int _optionType;

		// Token: 0x040002FC RID: 764
		private bool _valueAsBoolean;

		// Token: 0x040002FD RID: 765
		private float _valueAsFloat;

		// Token: 0x040002FE RID: 766
		private string _valueAsString;

		// Token: 0x040002FF RID: 767
		private int _valueAsInt;

		// Token: 0x04000300 RID: 768
		private int _minInt;

		// Token: 0x04000301 RID: 769
		private int _maxInt;

		// Token: 0x04000302 RID: 770
		private bool _allowRandomization;

		// Token: 0x04000303 RID: 771
		private float _minRange;

		// Token: 0x04000304 RID: 772
		private float _maxRange;

		// Token: 0x04000305 RID: 773
		private bool _isDiscrete;

		// Token: 0x04000306 RID: 774
		private SelectorVM<SelectorItemVM> _selector;

		// Token: 0x04000307 RID: 775
		private HintViewModel _descriptionHint;

		// Token: 0x04000308 RID: 776
		private HintViewModel _randomizeHint;

		// Token: 0x020000BE RID: 190
		public enum CampaignStartingOptionTypes
		{
			// Token: 0x0400044C RID: 1100
			Bool,
			// Token: 0x0400044D RID: 1101
			Slider,
			// Token: 0x0400044E RID: 1102
			Selection,
			// Token: 0x0400044F RID: 1103
			Input
		}
	}
}
