using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000140 RID: 320
	public class InventoryItemTupleWidget : InventoryItemButtonWidget
	{
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0002DC94 File Offset: 0x0002BE94
		// (set) Token: 0x060010A1 RID: 4257 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		public InventoryImageIdentifierWidget ItemImageIdentifier { get; set; }

		// Token: 0x060010A2 RID: 4258 RVA: 0x0002DCA5 File Offset: 0x0002BEA5
		public InventoryItemTupleWidget(UIContext context) : base(context)
		{
			base.OverrideDefaultStateSwitchingEnabled = false;
			base.AddState("Selected");
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0002DCC0 File Offset: 0x0002BEC0
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			base.ScreenWidget.intPropertyChanged += this.InventoryScreenWidgetOnPropertyChanged;
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0002DCDF File Offset: 0x0002BEDF
		protected override void OnDisconnectedFromRoot()
		{
			base.OnDisconnectedFromRoot();
			base.ScreenWidget.intPropertyChanged -= this.InventoryScreenWidgetOnPropertyChanged;
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0002DD00 File Offset: 0x0002BF00
		private void SetWidgetsState(string state)
		{
			this.SetState(state);
			string currentState = this.ExtendedControlsContainer.CurrentState;
			this.ExtendedControlsContainer.SetState(base.IsSelected ? "Selected" : "Default");
			this.MainContainer.SetState(state);
			this.NameTextWidget.SetState((state == "Pressed") ? state : "Default");
			if (currentState == "Default" && base.IsSelected)
			{
				base.EventFired("Opened", Array.Empty<object>());
				this.Slider.IsExtended = true;
				return;
			}
			if (currentState == "Selected" && !base.IsSelected)
			{
				base.EventFired("Closed", Array.Empty<object>());
				this.Slider.IsExtended = false;
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0002DDD0 File Offset: 0x0002BFD0
		private void OnExtendedHiddenUpdate(float dt)
		{
			if (!base.IsSelected)
			{
				this._extendedUpdateTimer += dt;
				if (this._extendedUpdateTimer > 2f)
				{
					this.ExtendedControlsContainer.IsVisible = false;
					return;
				}
				base.EventManager.AddLateUpdateAction(this, new Action<float>(this.OnExtendedHiddenUpdate), 1);
			}
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0002DE28 File Offset: 0x0002C028
		protected override void RefreshState()
		{
			base.RefreshState();
			bool isVisible = this.ExtendedControlsContainer.IsVisible;
			this.ExtendedControlsContainer.IsExtended = base.IsSelected;
			if (base.IsSelected)
			{
				this.ExtendedControlsContainer.IsVisible = true;
			}
			else if (this.ExtendedControlsContainer.IsVisible)
			{
				this._extendedUpdateTimer = 0f;
				base.EventManager.AddLateUpdateAction(this, new Action<float>(this.OnExtendedHiddenUpdate), 1);
			}
			if (base.IsDisabled)
			{
				this.SetWidgetsState("Disabled");
				return;
			}
			if (base.IsPressed)
			{
				this.SetWidgetsState("Pressed");
				return;
			}
			if (base.IsHovered)
			{
				this.SetWidgetsState("Hovered");
				return;
			}
			if (base.IsSelected)
			{
				this.SetWidgetsState("Selected");
				return;
			}
			this.SetWidgetsState("Default");
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0002DEFC File Offset: 0x0002C0FC
		private void UpdateEquipmentTypeState()
		{
			if (base.ScreenWidget != null)
			{
				bool flag = base.ScreenWidget.EquipmentMode == 0 && !this.IsCivilian && this.IsEquipable;
				bool flag2 = base.ScreenWidget.EquipmentMode == 2 && !this.IsStealth && this.IsEquipable;
				if (this.IsEquipable && !this.CanCharacterUseItem)
				{
					if (!this.MainContainer.Brush.IsCloneRelated(this.CharacterCantUseBrush))
					{
						this.MainContainer.Brush = this.CharacterCantUseBrush;
						this.EquipButton.IsVisible = true;
						this.EquipButton.IsEnabled = false;
						return;
					}
				}
				else if (flag || flag2)
				{
					if (!this.MainContainer.Brush.IsCloneRelated(this.CantUseInSetBrush))
					{
						this.MainContainer.Brush = this.CantUseInSetBrush;
						this.EquipButton.IsVisible = true;
						this.EquipButton.IsEnabled = false;
						return;
					}
				}
				else if (!this.MainContainer.Brush.IsCloneRelated(this.DefaultBrush))
				{
					this.MainContainer.Brush = this.DefaultBrush;
					this.EquipButton.IsVisible = this.IsEquipable;
					this.EquipButton.IsEnabled = this.IsEquipable;
				}
			}
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0002E03A File Offset: 0x0002C23A
		private void SliderIntPropertyChanged(PropertyOwnerObject owner, string propertyName, int value)
		{
			if (propertyName == "ValueInt")
			{
				this.TransactionCount = this._slider.ValueInt;
			}
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x0002E05A File Offset: 0x0002C25A
		private void CountTextWidgetOnPropertyChanged(PropertyOwnerObject owner, string propertyName, int value)
		{
			if (propertyName == "IntText")
			{
				this.UpdateCountText();
			}
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0002E06F File Offset: 0x0002C26F
		private void InventoryScreenWidgetOnPropertyChanged(PropertyOwnerObject owner, string propertyName, int value)
		{
			if (propertyName == "EquipmentMode")
			{
				this.UpdateEquipmentTypeState();
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0002E084 File Offset: 0x0002C284
		private void UpdateCountText()
		{
			if (this.SliderTextWidget != null)
			{
				this.SliderTextWidget.IsHidden = this.CountTextWidget.IsHidden;
			}
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0002E0A4 File Offset: 0x0002C2A4
		private void UpdateCostText()
		{
			if (this.CostTextWidget == null)
			{
				return;
			}
			switch (this.ProfitState)
			{
			case -2:
				this.CostTextWidget.SetState("VeryBad");
				return;
			case -1:
				this.CostTextWidget.SetState("Bad");
				return;
			case 0:
				this.CostTextWidget.SetState("Default");
				return;
			case 1:
				this.CostTextWidget.SetState("Good");
				return;
			case 2:
				this.CostTextWidget.SetState("VeryGood");
				return;
			default:
				return;
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0002E133 File Offset: 0x0002C333
		private void UpdateDragAvailability()
		{
			base.AcceptDrag = (this.ItemCount > 0 && (this.IsTransferable || this.IsEquipable));
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0002E158 File Offset: 0x0002C358
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x0002E160 File Offset: 0x0002C360
		[Editor(false)]
		public string ItemID
		{
			get
			{
				return this._itemID;
			}
			set
			{
				if (this._itemID != value)
				{
					this._itemID = value;
					base.OnPropertyChanged<string>(value, "ItemID");
				}
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0002E183 File Offset: 0x0002C383
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0002E18B File Offset: 0x0002C38B
		[Editor(false)]
		public TextWidget NameTextWidget
		{
			get
			{
				return this._nameTextWidget;
			}
			set
			{
				if (this._nameTextWidget != value)
				{
					this._nameTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameTextWidget");
					this.NameTextWidget.AddState("Pressed");
				}
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0002E1B9 File Offset: 0x0002C3B9
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0002E1C4 File Offset: 0x0002C3C4
		[Editor(false)]
		public TextWidget CountTextWidget
		{
			get
			{
				return this._countTextWidget;
			}
			set
			{
				if (this._countTextWidget != value)
				{
					if (this._countTextWidget != null)
					{
						this._countTextWidget.intPropertyChanged -= this.CountTextWidgetOnPropertyChanged;
					}
					this._countTextWidget = value;
					if (this._countTextWidget != null)
					{
						this._countTextWidget.intPropertyChanged += this.CountTextWidgetOnPropertyChanged;
					}
					base.OnPropertyChanged<TextWidget>(value, "CountTextWidget");
					this.UpdateCountText();
				}
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0002E231 File Offset: 0x0002C431
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x0002E239 File Offset: 0x0002C439
		[Editor(false)]
		public TextWidget CostTextWidget
		{
			get
			{
				return this._costTextWidget;
			}
			set
			{
				if (this._costTextWidget != value)
				{
					this._costTextWidget = value;
					this.UpdateCostText();
					base.OnPropertyChanged<TextWidget>(value, "CostTextWidget");
				}
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0002E25D File Offset: 0x0002C45D
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x0002E265 File Offset: 0x0002C465
		public int ProfitState
		{
			get
			{
				return this._profitState;
			}
			set
			{
				if (value != this._profitState)
				{
					this._profitState = value;
					this.UpdateCostText();
					base.OnPropertyChanged(value, "ProfitState");
				}
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0002E289 File Offset: 0x0002C489
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0002E291 File Offset: 0x0002C491
		[Editor(false)]
		public BrushListPanel MainContainer
		{
			get
			{
				return this._mainContainer;
			}
			set
			{
				if (this._mainContainer != value)
				{
					this._mainContainer = value;
					base.OnPropertyChanged<BrushListPanel>(value, "MainContainer");
				}
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0002E2AF File Offset: 0x0002C4AF
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0002E2B7 File Offset: 0x0002C4B7
		[Editor(false)]
		public InventoryTupleExtensionControlsWidget ExtendedControlsContainer
		{
			get
			{
				return this._extendedControlsContainer;
			}
			set
			{
				if (this._extendedControlsContainer != value)
				{
					this._extendedControlsContainer = value;
					base.OnPropertyChanged<InventoryTupleExtensionControlsWidget>(value, "ExtendedControlsContainer");
				}
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0002E2D5 File Offset: 0x0002C4D5
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0002E2E0 File Offset: 0x0002C4E0
		[Editor(false)]
		public InventoryTwoWaySliderWidget Slider
		{
			get
			{
				return this._slider;
			}
			set
			{
				if (this._slider != value)
				{
					if (this._slider != null)
					{
						this._slider.intPropertyChanged -= this.SliderIntPropertyChanged;
					}
					this._slider = value;
					if (this._slider != null)
					{
						this._slider.intPropertyChanged += this.SliderIntPropertyChanged;
					}
					base.OnPropertyChanged<InventoryTwoWaySliderWidget>(value, "Slider");
					this.Slider.AddState("Selected");
					this.Slider.OverrideDefaultStateSwitchingEnabled = true;
				}
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0002E363 File Offset: 0x0002C563
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0002E36B File Offset: 0x0002C56B
		[Editor(false)]
		public Widget SliderParent
		{
			get
			{
				return this._sliderParent;
			}
			set
			{
				if (this._sliderParent != value)
				{
					this._sliderParent = value;
					base.OnPropertyChanged<Widget>(value, "SliderParent");
					this.SliderParent.AddState("Selected");
				}
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0002E399 File Offset: 0x0002C599
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0002E3A1 File Offset: 0x0002C5A1
		[Editor(false)]
		public TextWidget SliderTextWidget
		{
			get
			{
				return this._sliderTextWidget;
			}
			set
			{
				if (this._sliderTextWidget != value)
				{
					this._sliderTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "SliderTextWidget");
					this.SliderTextWidget.AddState("Selected");
				}
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0002E3CF File Offset: 0x0002C5CF
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0002E3D7 File Offset: 0x0002C5D7
		[Editor(false)]
		public bool IsTransferable
		{
			get
			{
				return this._isTransferable;
			}
			set
			{
				if (this._isTransferable != value)
				{
					this._isTransferable = value;
					base.OnPropertyChanged(value, "IsTransferable");
					this.UpdateDragAvailability();
				}
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0002E3FB File Offset: 0x0002C5FB
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x0002E403 File Offset: 0x0002C603
		[Editor(false)]
		public ButtonWidget EquipButton
		{
			get
			{
				return this._equipButton;
			}
			set
			{
				if (this._equipButton != value)
				{
					this._equipButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "EquipButton");
				}
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0002E421 File Offset: 0x0002C621
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x0002E429 File Offset: 0x0002C629
		[Editor(false)]
		public int TransactionCount
		{
			get
			{
				return this._transactionCount;
			}
			set
			{
				if (this._transactionCount != value)
				{
					this._transactionCount = value;
					base.OnPropertyChanged(value, "TransactionCount");
				}
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0002E447 File Offset: 0x0002C647
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x0002E44F File Offset: 0x0002C64F
		[Editor(false)]
		public int ItemCount
		{
			get
			{
				return this._itemCount;
			}
			set
			{
				if (this._itemCount != value)
				{
					this._itemCount = value;
					base.OnPropertyChanged(value, "ItemCount");
					this.UpdateDragAvailability();
				}
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x0002E473 File Offset: 0x0002C673
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x0002E47B File Offset: 0x0002C67B
		[Editor(false)]
		public bool IsCivilian
		{
			get
			{
				return this._isCivilian;
			}
			set
			{
				if (this._isCivilian != value || !this._isCivilianStateSet)
				{
					this._isCivilian = value;
					base.OnPropertyChanged(value, "IsCivilian");
					this._isCivilianStateSet = true;
					this.UpdateEquipmentTypeState();
				}
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0002E4AE File Offset: 0x0002C6AE
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x0002E4B6 File Offset: 0x0002C6B6
		[Editor(false)]
		public bool IsStealth
		{
			get
			{
				return this._isStealth;
			}
			set
			{
				if (this._isStealth != value || !this._isStealthStateSet)
				{
					this._isStealth = value;
					base.OnPropertyChanged(value, "IsStealth");
					this._isStealthStateSet = true;
					this.UpdateEquipmentTypeState();
				}
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0002E4E9 File Offset: 0x0002C6E9
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x0002E4F1 File Offset: 0x0002C6F1
		[Editor(false)]
		public bool IsGenderDifferent
		{
			get
			{
				return this._isGenderDifferent;
			}
			set
			{
				if (this._isGenderDifferent != value)
				{
					this._isGenderDifferent = value;
					base.OnPropertyChanged(value, "IsGenderDifferent");
					this.UpdateEquipmentTypeState();
				}
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0002E515 File Offset: 0x0002C715
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0002E51D File Offset: 0x0002C71D
		[Editor(false)]
		public bool IsEquipable
		{
			get
			{
				return this._isEquipable;
			}
			set
			{
				if (this._isEquipable != value)
				{
					this._isEquipable = value;
					base.OnPropertyChanged(value, "IsEquipable");
					this.UpdateDragAvailability();
				}
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0002E541 File Offset: 0x0002C741
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0002E549 File Offset: 0x0002C749
		[Editor(false)]
		public bool IsNewlyAdded
		{
			get
			{
				return this._isNewlyAdded;
			}
			set
			{
				if (this._isNewlyAdded != value)
				{
					this._isNewlyAdded = value;
					base.OnPropertyChanged(value, "IsNewlyAdded");
					this.ItemImageIdentifier.SetRenderRequestedPreviousFrame(value);
				}
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0002E573 File Offset: 0x0002C773
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x0002E57B File Offset: 0x0002C77B
		[Editor(false)]
		public bool CanCharacterUseItem
		{
			get
			{
				return this._canCharacterUseItem;
			}
			set
			{
				if (this._canCharacterUseItem != value)
				{
					this._canCharacterUseItem = value;
					base.OnPropertyChanged(value, "CanCharacterUseItem");
					this.UpdateEquipmentTypeState();
				}
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0002E59F File Offset: 0x0002C79F
		// (set) Token: 0x060010D8 RID: 4312 RVA: 0x0002E5A7 File Offset: 0x0002C7A7
		[Editor(false)]
		public Brush DefaultBrush
		{
			get
			{
				return this._defaultBrush;
			}
			set
			{
				if (this._defaultBrush != value)
				{
					this._defaultBrush = value;
					base.OnPropertyChanged<Brush>(value, "DefaultBrush");
				}
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0002E5C5 File Offset: 0x0002C7C5
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x0002E5CD File Offset: 0x0002C7CD
		[Editor(false)]
		public Brush CantUseInSetBrush
		{
			get
			{
				return this._cantUseInSetBrush;
			}
			set
			{
				if (this._cantUseInSetBrush != value)
				{
					this._cantUseInSetBrush = value;
					base.OnPropertyChanged<Brush>(value, "CantUseInSetBrush");
				}
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0002E5EB File Offset: 0x0002C7EB
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x0002E5F3 File Offset: 0x0002C7F3
		[Editor(false)]
		public Brush CharacterCantUseBrush
		{
			get
			{
				return this._characterCantUseBrush;
			}
			set
			{
				if (this._characterCantUseBrush != value)
				{
					this._characterCantUseBrush = value;
					base.OnPropertyChanged<Brush>(value, "CharacterCantUseBrush");
				}
			}
		}

		// Token: 0x0400077F RID: 1919
		private bool _isCivilianStateSet;

		// Token: 0x04000780 RID: 1920
		private bool _isStealthStateSet;

		// Token: 0x04000781 RID: 1921
		private float _extendedUpdateTimer;

		// Token: 0x04000782 RID: 1922
		private TextWidget _nameTextWidget;

		// Token: 0x04000783 RID: 1923
		private TextWidget _countTextWidget;

		// Token: 0x04000784 RID: 1924
		private TextWidget _costTextWidget;

		// Token: 0x04000785 RID: 1925
		private int _profitState;

		// Token: 0x04000786 RID: 1926
		private BrushListPanel _mainContainer;

		// Token: 0x04000787 RID: 1927
		private InventoryTupleExtensionControlsWidget _extendedControlsContainer;

		// Token: 0x04000788 RID: 1928
		private InventoryTwoWaySliderWidget _slider;

		// Token: 0x04000789 RID: 1929
		private Widget _sliderParent;

		// Token: 0x0400078A RID: 1930
		private TextWidget _sliderTextWidget;

		// Token: 0x0400078B RID: 1931
		private bool _isTransferable;

		// Token: 0x0400078C RID: 1932
		private ButtonWidget _equipButton;

		// Token: 0x0400078D RID: 1933
		private int _transactionCount;

		// Token: 0x0400078E RID: 1934
		private int _itemCount;

		// Token: 0x0400078F RID: 1935
		private bool _isCivilian;

		// Token: 0x04000790 RID: 1936
		private bool _isStealth;

		// Token: 0x04000791 RID: 1937
		private bool _isGenderDifferent;

		// Token: 0x04000792 RID: 1938
		private bool _isEquipable;

		// Token: 0x04000793 RID: 1939
		private bool _canCharacterUseItem;

		// Token: 0x04000794 RID: 1940
		private bool _isNewlyAdded;

		// Token: 0x04000795 RID: 1941
		private Brush _defaultBrush;

		// Token: 0x04000796 RID: 1942
		private Brush _cantUseInSetBrush;

		// Token: 0x04000797 RID: 1943
		private Brush _characterCantUseBrush;

		// Token: 0x04000798 RID: 1944
		private string _itemID;
	}
}
