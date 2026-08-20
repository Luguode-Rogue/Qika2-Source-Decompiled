using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CraftingSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign
{
	// Token: 0x02000110 RID: 272
	public class WeaponDesignResultPopupVM : ViewModel
	{
		// Token: 0x060017F2 RID: 6130 RVA: 0x0005BC80 File Offset: 0x00059E80
		public WeaponDesignResultPopupVM(ItemObject craftedItem, TextObject itemName, Action onFinalize, Crafting crafting, CraftingOrder completedOrder, ItemCollectionElementViewModel itemVisualModel, MBBindingList<ItemFlagVM> weaponFlagIconsList, Func<CraftingSecondaryUsageItemVM, MBBindingList<WeaponDesignResultPropertyItemVM>> onGetPropertyList, Action<CraftingSecondaryUsageItemVM> onUsageSelected)
		{
			this._craftedItem = craftedItem;
			this._onFinalize = onFinalize;
			this._crafting = crafting;
			this._completedOrder = completedOrder;
			this._craftingBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
			this._onUsageSelected = onUsageSelected;
			this.SecondaryUsageSelector = new SelectorVM<CraftingSecondaryUsageItemVM>(new List<string>(), -1, new Action<SelectorVM<CraftingSecondaryUsageItemVM>>(this.OnUsageSelected));
			this.WeaponFlagIconsList = weaponFlagIconsList;
			this._onGetPropertyList = onGetPropertyList;
			ItemModifier currentItemModifier = this._craftingBehavior.GetCurrentItemModifier();
			if (currentItemModifier != null)
			{
				TextObject textObject = currentItemModifier.Name.CopyTextObject();
				textObject.SetTextVariable("ITEMNAME", itemName.ToString());
				this.ItemName = textObject.ToString();
			}
			else
			{
				this.ItemName = itemName.ToString();
			}
			this.ItemName = this.ItemName.Trim();
			this.ItemVisualModel = itemVisualModel;
			Game game = Game.Current;
			if (game != null)
			{
				game.EventManager.TriggerEvent<CraftingWeaponResultPopupToggledEvent>(new CraftingWeaponResultPopupToggledEvent(true));
			}
			this.RefreshValues();
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0005BD78 File Offset: 0x00059F78
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.IsInOrderMode = (this._completedOrder != null);
			this.WeaponCraftedText = new TextObject("{=0mqdFC2x}Weapon Crafted!", null).ToString();
			this.DoneLbl = GameTexts.FindText("str_done", null).ToString();
			this.RefreshUsages();
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0005BDCC File Offset: 0x00059FCC
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.DoneInputKey.OnFinalize();
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0005BDE0 File Offset: 0x00059FE0
		private void RefreshUsages()
		{
			this.SecondaryUsageSelector.ItemList.Clear();
			MBReadOnlyList<WeaponComponentData> weapons = this._crafting.GetCurrentCraftedItemObject(false, null).Weapons;
			int num = this.SecondaryUsageSelector.SelectedIndex;
			int num2 = 0;
			for (int i = 0; i < weapons.Count; i++)
			{
				if (CampaignUIHelper.IsItemUsageApplicable(weapons[i]))
				{
					TextObject name = GameTexts.FindText("str_weapon_usage", weapons[i].WeaponDescriptionId);
					this.SecondaryUsageSelector.AddItem(new CraftingSecondaryUsageItemVM(name, num2, i, this.SecondaryUsageSelector));
					if (this.IsInOrderMode)
					{
						WeaponComponentData orderWeapon = this._completedOrder.GetStatWeapon();
						num = this._crafting.GetCurrentCraftedItemObject(false, null).Weapons.FindIndex((WeaponComponentData x) => x.WeaponDescriptionId == orderWeapon.WeaponDescriptionId);
					}
					else
					{
						CraftingOrder completedOrder = this._completedOrder;
						if (((completedOrder != null) ? completedOrder.GetStatWeapon().WeaponDescriptionId : null) == weapons[i].WeaponDescriptionId)
						{
							num = num2;
						}
					}
					num2++;
				}
			}
			this.SecondaryUsageSelector.SelectedIndex = ((num >= 0) ? num : 0);
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0005BF04 File Offset: 0x0005A104
		private void OnUsageSelected(SelectorVM<CraftingSecondaryUsageItemVM> selector)
		{
			Func<CraftingSecondaryUsageItemVM, MBBindingList<WeaponDesignResultPropertyItemVM>> onGetPropertyList = this._onGetPropertyList;
			this.DesignResultPropertyList = ((onGetPropertyList != null) ? onGetPropertyList(selector.SelectedItem) : null);
			if (this._isInOrderMode)
			{
				bool isOrderSuccessful;
				TextObject textObject;
				TextObject textObject2;
				int craftedWeaponFinalWorth;
				this._craftingBehavior.GetOrderResult(this._completedOrder, this._craftedItem, out isOrderSuccessful, out textObject, out textObject2, out craftedWeaponFinalWorth);
				this.CraftedWeaponInitialWorth = this._completedOrder.BaseGoldReward;
				this.CraftedWeaponFinalWorth = craftedWeaponFinalWorth;
				this.IsOrderSuccessful = isOrderSuccessful;
				this.CraftedWeaponWorthText = new TextObject("{=ZIn8W5ZG}Worth", null).ToString();
				this.DesignResultPropertyList.Add(new WeaponDesignResultPropertyItemVM(new TextObject("{=QmfZjCo1}Worth: ", null), (float)this.CraftedWeaponInitialWorth, (float)this.CraftedWeaponInitialWorth, (float)(this.CraftedWeaponFinalWorth - this.CraftedWeaponInitialWorth), false, true, false));
				this.OrderOwnerRemarkText = textObject.ToString();
				this.OrderResultText = textObject2.ToString();
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0005BFE0 File Offset: 0x0005A1E0
		private void UpdateConfirmAvailability()
		{
			if (this.IsInOrderMode)
			{
				this.CanConfirm = true;
				this.ConfirmDisabledReasonHint = new HintViewModel();
				return;
			}
			Tuple<bool, TextObject> tuple = CampaignUIHelper.IsStringApplicableForItemName(this.ItemName);
			this.CanConfirm = tuple.Item1;
			this.ConfirmDisabledReasonHint = new HintViewModel(tuple.Item2, null);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0005C034 File Offset: 0x0005A234
		public void ExecuteFinalizeCrafting()
		{
			TextObject textObject = new TextObject("{=!}" + this.ItemName, null);
			this._crafting.SetCraftedWeaponName(textObject);
			this._craftingBehavior.SetCraftedWeaponName(this._craftedItem, textObject);
			Action onFinalize = this._onFinalize;
			if (onFinalize != null)
			{
				onFinalize();
			}
			Game game = Game.Current;
			if (game != null)
			{
				game.EventManager.TriggerEvent<CraftingWeaponResultPopupToggledEvent>(new CraftingWeaponResultPopupToggledEvent(false));
			}
			if (!this._isInOrderMode)
			{
				TextObject textObject2 = GameTexts.FindText("crafting_added_to_inventory", null);
				textObject2.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, false);
				textObject2.SetTextVariable("ITEM_NAME", this.ItemName);
				MBInformationManager.AddQuickInformation(textObject2, 0, null, null, "");
			}
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0005C0EA File Offset: 0x0005A2EA
		public void ExecuteRandomCraftName()
		{
			this.ItemName = this._crafting.GetRandomCraftName().ToString();
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0005C102 File Offset: 0x0005A302
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x0005C10A File Offset: 0x0005A30A
		[DataSourceProperty]
		public MBBindingList<ItemFlagVM> WeaponFlagIconsList
		{
			get
			{
				return this._weaponFlagIconsList;
			}
			set
			{
				if (value != this._weaponFlagIconsList)
				{
					this._weaponFlagIconsList = value;
					base.OnPropertyChangedWithValue<MBBindingList<ItemFlagVM>>(value, "WeaponFlagIconsList");
				}
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0005C128 File Offset: 0x0005A328
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x0005C130 File Offset: 0x0005A330
		[DataSourceProperty]
		public bool IsInOrderMode
		{
			get
			{
				return this._isInOrderMode;
			}
			set
			{
				if (value != this._isInOrderMode)
				{
					this._isInOrderMode = value;
					base.OnPropertyChangedWithValue(value, "IsInOrderMode");
				}
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0005C14E File Offset: 0x0005A34E
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x0005C156 File Offset: 0x0005A356
		[DataSourceProperty]
		public int CraftedWeaponFinalWorth
		{
			get
			{
				return this._craftedWeaponFinalWorth;
			}
			set
			{
				if (value != this._craftedWeaponFinalWorth)
				{
					this._craftedWeaponFinalWorth = value;
					base.OnPropertyChangedWithValue(value, "CraftedWeaponFinalWorth");
				}
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0005C174 File Offset: 0x0005A374
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0005C17C File Offset: 0x0005A37C
		[DataSourceProperty]
		public int CraftedWeaponPriceDifference
		{
			get
			{
				return this._craftedWeaponPriceDifference;
			}
			set
			{
				if (value != this._craftedWeaponPriceDifference)
				{
					this._craftedWeaponPriceDifference = value;
					base.OnPropertyChangedWithValue(value, "CraftedWeaponPriceDifference");
				}
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0005C19A File Offset: 0x0005A39A
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x0005C1A2 File Offset: 0x0005A3A2
		[DataSourceProperty]
		public int CraftedWeaponInitialWorth
		{
			get
			{
				return this._craftedWeaponInitialWorth;
			}
			set
			{
				if (value != this._craftedWeaponInitialWorth)
				{
					this._craftedWeaponInitialWorth = value;
					base.OnPropertyChangedWithValue(value, "CraftedWeaponInitialWorth");
				}
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0005C1C0 File Offset: 0x0005A3C0
		// (set) Token: 0x06001805 RID: 6149 RVA: 0x0005C1C8 File Offset: 0x0005A3C8
		[DataSourceProperty]
		public string CraftedWeaponWorthText
		{
			get
			{
				return this._craftedWeaponWorthText;
			}
			set
			{
				if (value != this._craftedWeaponWorthText)
				{
					this._craftedWeaponWorthText = value;
					base.OnPropertyChangedWithValue<string>(value, "CraftedWeaponWorthText");
				}
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0005C1EB File Offset: 0x0005A3EB
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x0005C1F3 File Offset: 0x0005A3F3
		[DataSourceProperty]
		public bool IsOrderSuccessful
		{
			get
			{
				return this._isOrderSuccessful;
			}
			set
			{
				if (value != this._isOrderSuccessful)
				{
					this._isOrderSuccessful = value;
					base.OnPropertyChangedWithValue(value, "IsOrderSuccessful");
				}
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0005C211 File Offset: 0x0005A411
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0005C219 File Offset: 0x0005A419
		[DataSourceProperty]
		public bool CanConfirm
		{
			get
			{
				return this._canConfirm;
			}
			set
			{
				if (value != this._canConfirm)
				{
					this._canConfirm = value;
					base.OnPropertyChangedWithValue(value, "CanConfirm");
				}
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0005C237 File Offset: 0x0005A437
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x0005C23F File Offset: 0x0005A43F
		[DataSourceProperty]
		public string OrderResultText
		{
			get
			{
				return this._orderResultText;
			}
			set
			{
				if (value != this._orderResultText)
				{
					this._orderResultText = value;
					base.OnPropertyChangedWithValue<string>(value, "OrderResultText");
				}
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0005C262 File Offset: 0x0005A462
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x0005C26A File Offset: 0x0005A46A
		[DataSourceProperty]
		public string OrderOwnerRemarkText
		{
			get
			{
				return this._orderOwnerRemarkText;
			}
			set
			{
				if (value != this._orderOwnerRemarkText)
				{
					this._orderOwnerRemarkText = value;
					base.OnPropertyChangedWithValue<string>(value, "OrderOwnerRemarkText");
				}
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x0005C28D File Offset: 0x0005A48D
		// (set) Token: 0x0600180F RID: 6159 RVA: 0x0005C295 File Offset: 0x0005A495
		[DataSourceProperty]
		public string WeaponCraftedText
		{
			get
			{
				return this._weaponCraftedText;
			}
			set
			{
				if (value != this._weaponCraftedText)
				{
					this._weaponCraftedText = value;
					base.OnPropertyChangedWithValue<string>(value, "WeaponCraftedText");
				}
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x0005C2B8 File Offset: 0x0005A4B8
		// (set) Token: 0x06001811 RID: 6161 RVA: 0x0005C2C0 File Offset: 0x0005A4C0
		[DataSourceProperty]
		public string DoneLbl
		{
			get
			{
				return this._doneLbl;
			}
			set
			{
				if (value != this._doneLbl)
				{
					this._doneLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneLbl");
				}
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x0005C2E3 File Offset: 0x0005A4E3
		// (set) Token: 0x06001813 RID: 6163 RVA: 0x0005C2EB File Offset: 0x0005A4EB
		[DataSourceProperty]
		public MBBindingList<WeaponDesignResultPropertyItemVM> DesignResultPropertyList
		{
			get
			{
				return this._designResultPropertyList;
			}
			set
			{
				if (value != this._designResultPropertyList)
				{
					this._designResultPropertyList = value;
					base.OnPropertyChangedWithValue<MBBindingList<WeaponDesignResultPropertyItemVM>>(value, "DesignResultPropertyList");
				}
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x0005C309 File Offset: 0x0005A509
		// (set) Token: 0x06001815 RID: 6165 RVA: 0x0005C311 File Offset: 0x0005A511
		[DataSourceProperty]
		public string ItemName
		{
			get
			{
				return this._itemName;
			}
			set
			{
				if (value != this._itemName)
				{
					this._itemName = value;
					this.UpdateConfirmAvailability();
					base.OnPropertyChangedWithValue<string>(value, "ItemName");
				}
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x0005C33A File Offset: 0x0005A53A
		// (set) Token: 0x06001817 RID: 6167 RVA: 0x0005C342 File Offset: 0x0005A542
		[DataSourceProperty]
		public ItemCollectionElementViewModel ItemVisualModel
		{
			get
			{
				return this._itemVisualModel;
			}
			set
			{
				if (value != this._itemVisualModel)
				{
					this._itemVisualModel = value;
					base.OnPropertyChangedWithValue<ItemCollectionElementViewModel>(value, "ItemVisualModel");
				}
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x0005C360 File Offset: 0x0005A560
		// (set) Token: 0x06001819 RID: 6169 RVA: 0x0005C368 File Offset: 0x0005A568
		[DataSourceProperty]
		public HintViewModel ConfirmDisabledReasonHint
		{
			get
			{
				return this._confirmDisabledReasonHint;
			}
			set
			{
				if (value != this._confirmDisabledReasonHint)
				{
					this._confirmDisabledReasonHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ConfirmDisabledReasonHint");
				}
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x0005C386 File Offset: 0x0005A586
		// (set) Token: 0x0600181B RID: 6171 RVA: 0x0005C38E File Offset: 0x0005A58E
		[DataSourceProperty]
		public SelectorVM<CraftingSecondaryUsageItemVM> SecondaryUsageSelector
		{
			get
			{
				return this._secondaryUsageSelector;
			}
			set
			{
				if (value != this._secondaryUsageSelector)
				{
					this._secondaryUsageSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<CraftingSecondaryUsageItemVM>>(value, "SecondaryUsageSelector");
				}
			}
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x0005C3AC File Offset: 0x0005A5AC
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x0005C3BB File Offset: 0x0005A5BB
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x0005C3C3 File Offset: 0x0005A5C3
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

		// Token: 0x04000AEB RID: 2795
		private readonly Action<CraftingSecondaryUsageItemVM> _onUsageSelected;

		// Token: 0x04000AEC RID: 2796
		private readonly Func<CraftingSecondaryUsageItemVM, MBBindingList<WeaponDesignResultPropertyItemVM>> _onGetPropertyList;

		// Token: 0x04000AED RID: 2797
		private readonly Action _onFinalize;

		// Token: 0x04000AEE RID: 2798
		private readonly Crafting _crafting;

		// Token: 0x04000AEF RID: 2799
		private readonly CraftingOrder _completedOrder;

		// Token: 0x04000AF0 RID: 2800
		private readonly ItemObject _craftedItem;

		// Token: 0x04000AF1 RID: 2801
		private readonly ICraftingCampaignBehavior _craftingBehavior;

		// Token: 0x04000AF2 RID: 2802
		private MBBindingList<ItemFlagVM> _weaponFlagIconsList;

		// Token: 0x04000AF3 RID: 2803
		private bool _isInOrderMode;

		// Token: 0x04000AF4 RID: 2804
		private string _orderResultText;

		// Token: 0x04000AF5 RID: 2805
		private string _orderOwnerRemarkText;

		// Token: 0x04000AF6 RID: 2806
		private bool _isOrderSuccessful;

		// Token: 0x04000AF7 RID: 2807
		private bool _canConfirm;

		// Token: 0x04000AF8 RID: 2808
		private string _craftedWeaponWorthText;

		// Token: 0x04000AF9 RID: 2809
		private int _craftedWeaponInitialWorth;

		// Token: 0x04000AFA RID: 2810
		private int _craftedWeaponPriceDifference;

		// Token: 0x04000AFB RID: 2811
		private int _craftedWeaponFinalWorth;

		// Token: 0x04000AFC RID: 2812
		private string _weaponCraftedText;

		// Token: 0x04000AFD RID: 2813
		private string _doneLbl;

		// Token: 0x04000AFE RID: 2814
		private MBBindingList<WeaponDesignResultPropertyItemVM> _designResultPropertyList;

		// Token: 0x04000AFF RID: 2815
		private string _itemName;

		// Token: 0x04000B00 RID: 2816
		private ItemCollectionElementViewModel _itemVisualModel;

		// Token: 0x04000B01 RID: 2817
		private HintViewModel _confirmDisabledReasonHint;

		// Token: 0x04000B02 RID: 2818
		private SelectorVM<CraftingSecondaryUsageItemVM> _secondaryUsageSelector;

		// Token: 0x04000B03 RID: 2819
		private InputKeyItemVM _doneInputKey;
	}
}
