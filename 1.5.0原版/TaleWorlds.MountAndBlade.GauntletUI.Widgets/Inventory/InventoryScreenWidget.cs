using System;
using System.Linq;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.GauntletUI.GamepadNavigation;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000143 RID: 323
	public class InventoryScreenWidget : Widget
	{
		// Token: 0x060010EE RID: 4334 RVA: 0x0002E90F File Offset: 0x0002CB0F
		public InventoryScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0002E934 File Offset: 0x0002CB34
		private T IsWidgetChildOfType<T>(Widget currentWidget) where T : Widget
		{
			while (currentWidget != null)
			{
				if (currentWidget is T)
				{
					return (T)((object)currentWidget);
				}
				currentWidget = currentWidget.ParentWidget;
			}
			return default(T);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0002E966 File Offset: 0x0002CB66
		private bool IsWidgetChildOf(Widget parentWidget, Widget currentWidget)
		{
			while (currentWidget != null)
			{
				if (currentWidget == parentWidget)
				{
					return true;
				}
				currentWidget = currentWidget.ParentWidget;
			}
			return false;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0002E97C File Offset: 0x0002CB7C
		private bool IsWidgetChildOfId(string parentId, Widget currentWidget)
		{
			while (currentWidget != null)
			{
				if (currentWidget.Id == parentId)
				{
					return true;
				}
				currentWidget = currentWidget.ParentWidget;
			}
			return false;
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0002E99C File Offset: 0x0002CB9C
		private InventoryListPanel GetCurrentHoveredListPanel()
		{
			for (int i = 0; i < base.EventManager.MouseOveredWidgets.Count; i++)
			{
				InventoryListPanel result;
				if ((result = (base.EventManager.MouseOveredWidgets[i] as InventoryListPanel)) != null)
				{
					return result;
				}
			}
			return null;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0002E9E1 File Offset: 0x0002CBE1
		private Widget GetFirstBannerItem()
		{
			ListPanel listPanel = this.OtherInventoryListWidget.InnerPanel as ListPanel;
			ListPanel listPanel2 = ((listPanel != null) ? listPanel.GetChild(0) : null) as ListPanel;
			if (listPanel2 == null)
			{
				return null;
			}
			return listPanel2.FindChild((Widget x) => (x as InventoryItemTupleWidget).ItemType == this.BannerTypeName);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0002EA1C File Offset: 0x0002CC1C
		private Widget GetItemWithId(ScrollablePanel listWidget, string id)
		{
			ListPanel listPanel = listWidget.InnerPanel as ListPanel;
			ListPanel listPanel2 = ((listPanel != null) ? listPanel.GetChild(0) : null) as ListPanel;
			if (listPanel2 == null)
			{
				return null;
			}
			return listPanel2.FindChild((Widget x) => (x as InventoryItemTupleWidget).ItemID == id);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0002EA6C File Offset: 0x0002CC6C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.EventManager.DraggedWidget == null)
			{
				this.TargetEquipmentIndex = -1;
				this._currentDraggedItemWidget = null;
			}
			if (this._latestMouseDownWidget != base.EventManager.LatestMouseDownWidget)
			{
				this._latestMouseDownWidget = base.EventManager.LatestMouseDownWidget;
				bool flag;
				if (this._latestMouseDownWidget != null)
				{
					if (!(this._latestMouseDownWidget is InventoryItemButtonWidget) && !(this._latestMouseDownWidget is InventoryEquippedItemControlsBrushWidget))
					{
						flag = this._latestMouseDownWidget.GetAllParents().Any((Widget x) => x is InventoryItemButtonWidget || x is InventoryEquippedItemControlsBrushWidget);
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = false;
				}
				bool flag2 = flag;
				bool flag3 = this.IsWidgetChildOf(this.InventoryTooltip, this._latestMouseDownWidget);
				if (this._latestMouseDownWidget == null || (!flag2 && !flag3 && !this.ItemPreviewWidget.IsVisible))
				{
					base.EventFired("OnEmptyClick", Array.Empty<object>());
				}
			}
			Widget hoveredWidget = base.EventManager.HoveredWidget;
			if (hoveredWidget != null)
			{
				InventoryItemButtonWidget inventoryItemButtonWidget = this.IsWidgetChildOfType<InventoryItemButtonWidget>(hoveredWidget);
				bool flag4 = this.IsWidgetChildOfId("InventoryTooltip", hoveredWidget);
				if (inventoryItemButtonWidget != null)
				{
					this.ItemWidgetHoverBegin(inventoryItemButtonWidget);
				}
				else if (flag4 && GauntletGamepadNavigationManager.Instance.IsCursorMovingForNavigation)
				{
					this.ItemWidgetHoverEnd(null);
				}
				else if (!flag4 && hoveredWidget.ParentWidget != null)
				{
					this.ItemWidgetHoverEnd(null);
				}
			}
			else
			{
				this.ItemWidgetHoverEnd(null);
			}
			this.UpdateControllerTransferKeyVisuals();
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0002EBC4 File Offset: 0x0002CDC4
		private void UpdateControllerTransferKeyVisuals()
		{
			InventoryListPanel currentHoveredListPanel = this.GetCurrentHoveredListPanel();
			this.IsFocusedOnItemList = (currentHoveredListPanel != null);
			if (!base.EventManager.IsControllerActive || !this.IsFocusedOnItemList)
			{
				this.PreviousCharacterInputVisualParent.IsVisible = true;
				this.NextCharacterInputVisualParent.IsVisible = true;
				this.TransferInputKeyVisualWidget.IsVisible = false;
				return;
			}
			this.PreviousCharacterInputVisualParent.IsVisible = false;
			this.NextCharacterInputVisualParent.IsVisible = false;
			InventoryItemTupleWidget inventoryItemTupleWidget;
			if ((inventoryItemTupleWidget = (this._currentHoveredItemWidget as InventoryItemTupleWidget)) != null && inventoryItemTupleWidget.IsHovered && inventoryItemTupleWidget.IsTransferable)
			{
				this.TransferInputKeyVisualWidget.IsVisible = true;
				Vector2 vector;
				if (inventoryItemTupleWidget.IsRightSide)
				{
					InputKeyVisualWidget transferInputKeyVisualWidget = this.TransferInputKeyVisualWidget;
					InputKeyVisualWidget nextCharacterInputKeyVisual = this._nextCharacterInputKeyVisual;
					transferInputKeyVisualWidget.KeyID = (((nextCharacterInputKeyVisual != null) ? nextCharacterInputKeyVisual.KeyID : null) ?? "");
					vector = this._currentHoveredItemWidget.GlobalPosition - new Vector2(0f, 20f * base._scaleToUse);
				}
				else
				{
					InputKeyVisualWidget transferInputKeyVisualWidget2 = this.TransferInputKeyVisualWidget;
					InputKeyVisualWidget previousCharacterInputKeyVisual = this._previousCharacterInputKeyVisual;
					transferInputKeyVisualWidget2.KeyID = (((previousCharacterInputKeyVisual != null) ? previousCharacterInputKeyVisual.KeyID : null) ?? "");
					vector = this._currentHoveredItemWidget.GlobalPosition - new Vector2(60f * base._scaleToUse - this._currentHoveredItemWidget.Size.X, 20f * base._scaleToUse);
				}
				this.TransferInputKeyVisualWidget.ScaledPositionXOffset = vector.X;
				this.TransferInputKeyVisualWidget.ScaledPositionYOffset = vector.Y;
				return;
			}
			this.TransferInputKeyVisualWidget.IsVisible = false;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0002ED5C File Offset: 0x0002CF5C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._scrollToBannersInFrames > -1)
			{
				if (this._scrollToBannersInFrames == 0)
				{
					ScrollablePanel.AutoScrollParameters scrollParameters = new ScrollablePanel.AutoScrollParameters(0f, 0f, 0f, 0f, -1f, 0.2f, 0.35f);
					this.OtherInventoryListWidget.ScrollToChild(this.GetFirstBannerItem(), scrollParameters);
				}
				this._scrollToBannersInFrames--;
			}
			if (this.ScrollToItem)
			{
				this._scrollToItemInSeconds = 0.2f;
				this.ScrollToItem = false;
			}
			if (this._scrollToItemInSeconds >= 0f)
			{
				this._scrollToItemInSeconds -= dt;
				if (this._scrollToItemInSeconds <= 0f)
				{
					ScrollablePanel.AutoScrollParameters scrollParameters2 = new ScrollablePanel.AutoScrollParameters(100f, 100f, 0f, 0f, -1f, -1f, 0.35f);
					this.OtherInventoryListWidget.ScrollToChild(this.GetItemWithId(this.OtherInventoryListWidget, this.ScrollItemId), scrollParameters2);
					this.PlayerInventoryListWidget.ScrollToChild(this.GetItemWithId(this.PlayerInventoryListWidget, this.ScrollItemId), scrollParameters2);
				}
			}
			if (this._focusLostThisFrame)
			{
				base.EventFired("OnFocusLose", Array.Empty<object>());
				this._focusLostThisFrame = false;
			}
			this.UpdateTooltipPosition();
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0002EE9C File Offset: 0x0002D09C
		private void UpdateTooltipPosition()
		{
			if (base.EventManager.DraggedWidget != null)
			{
				this.InventoryTooltip.IsHidden = true;
			}
			InventoryItemButtonWidget currentHoveredItemWidget = this._currentHoveredItemWidget;
			if (((currentHoveredItemWidget != null) ? currentHoveredItemWidget.ParentWidget : null) == null)
			{
				this._lastDisplayedTooltipItem = null;
				return;
			}
			if (this._tooltipHiddenFrameCount < this.TooltipHideFrameLength)
			{
				this._tooltipHiddenFrameCount++;
				this.InventoryTooltip.PositionXOffset = 5000f;
				this.InventoryTooltip.PositionYOffset = 5000f;
				return;
			}
			if (this._currentHoveredItemWidget.IsRightSide)
			{
				this.InventoryTooltip.ScaledPositionXOffset = this._currentHoveredItemWidget.ParentWidget.GlobalPosition.X - this.InventoryTooltip.Size.X + 10f * base._scaleToUse;
			}
			else
			{
				this.InventoryTooltip.ScaledPositionXOffset = this._currentHoveredItemWidget.ParentWidget.GlobalPosition.X + this._currentHoveredItemWidget.ParentWidget.Size.X - 10f * base._scaleToUse;
			}
			float max = base.EventManager.PageSize.Y - this.InventoryTooltip.MeasuredSize.Y;
			this.InventoryTooltip.ScaledPositionYOffset = Mathf.Clamp(this._currentHoveredItemWidget.GlobalPosition.Y, 0f, max);
			this._lastDisplayedTooltipItem = this._currentHoveredItemWidget;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0002F002 File Offset: 0x0002D202
		private void TradeLabelOnPropertyChanged(PropertyOwnerObject owner, string propertyName, object value)
		{
			if (propertyName == "Text")
			{
				this.TradeLabel.IsDisabled = string.IsNullOrEmpty(this.TradeLabel.Text);
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0002F02C File Offset: 0x0002D22C
		private void ItemWidgetHoverBegin(InventoryItemButtonWidget itemWidget)
		{
			if (this._currentHoveredItemWidget != itemWidget)
			{
				this._currentHoveredItemWidget = itemWidget;
				this._tooltipHiddenFrameCount = 0;
				Widget widget = this.InventoryTooltip.FindChild("TargetItemTooltip");
				if (this._currentHoveredItemWidget.IsRightSide)
				{
					widget.SetSiblingIndex(1, false);
				}
				else
				{
					widget.SetSiblingIndex(0, false);
				}
				this.InventoryTooltip.IsHidden = false;
				base.EventFired("ItemHoverBegin", new object[]
				{
					itemWidget
				});
			}
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0002F0A1 File Offset: 0x0002D2A1
		private void ItemWidgetHoverEnd(InventoryItemButtonWidget itemWidget)
		{
			if (this._currentHoveredItemWidget != null && itemWidget == null)
			{
				this._currentHoveredItemWidget = null;
				this.InventoryTooltip.IsHidden = true;
				base.EventFired("ItemHoverEnd", Array.Empty<object>());
			}
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0002F0D4 File Offset: 0x0002D2D4
		public void ItemWidgetDragBegin(InventoryItemButtonWidget itemWidget)
		{
			base.EventFired("OnEmptyClick", Array.Empty<object>());
			this._currentDraggedItemWidget = itemWidget;
			InventoryEquippedItemSlotWidget inventoryEquippedItemSlotWidget = itemWidget as InventoryEquippedItemSlotWidget;
			if (inventoryEquippedItemSlotWidget != null)
			{
				this.TargetEquipmentIndex = inventoryEquippedItemSlotWidget.TargetEquipmentIndex;
				return;
			}
			this.TargetEquipmentIndex = itemWidget.EquipmentIndex;
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0002F11B File Offset: 0x0002D31B
		public void ItemWidgetDrop(InventoryItemButtonWidget itemWidget)
		{
			if (this._currentDraggedItemWidget == itemWidget)
			{
				this._currentDraggedItemWidget = null;
				this.TargetEquipmentIndex = -1;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0002F134 File Offset: 0x0002D334
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0002F13C File Offset: 0x0002D33C
		[Editor(false)]
		public InputKeyVisualWidget TransferInputKeyVisualWidget
		{
			get
			{
				return this._transferInputKeyVisualWidget;
			}
			set
			{
				if (this._transferInputKeyVisualWidget != value)
				{
					this._transferInputKeyVisualWidget = value;
					base.OnPropertyChanged<InputKeyVisualWidget>(value, "TransferInputKeyVisualWidget");
				}
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0002F15A File Offset: 0x0002D35A
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0002F164 File Offset: 0x0002D364
		public Widget PreviousCharacterInputVisualParent
		{
			get
			{
				return this._previousCharacterInputVisualParent;
			}
			set
			{
				if (value != this._previousCharacterInputVisualParent)
				{
					this._previousCharacterInputVisualParent = value;
					if (this._previousCharacterInputVisualParent != null)
					{
						this._previousCharacterInputKeyVisual = (this._previousCharacterInputVisualParent.Children.FirstOrDefault((Widget x) => x is InputKeyVisualWidget) as InputKeyVisualWidget);
					}
				}
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0002F1C3 File Offset: 0x0002D3C3
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x0002F1CC File Offset: 0x0002D3CC
		public Widget NextCharacterInputVisualParent
		{
			get
			{
				return this._nextCharacterInputVisualParent;
			}
			set
			{
				if (value != this._nextCharacterInputVisualParent)
				{
					this._nextCharacterInputVisualParent = value;
					if (this._nextCharacterInputVisualParent != null)
					{
						this._nextCharacterInputKeyVisual = (this._nextCharacterInputVisualParent.Children.FirstOrDefault((Widget x) => x is InputKeyVisualWidget) as InputKeyVisualWidget);
					}
				}
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0002F22B File Offset: 0x0002D42B
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0002F234 File Offset: 0x0002D434
		[Editor(false)]
		public RichTextWidget TradeLabel
		{
			get
			{
				return this._tradeLabel;
			}
			set
			{
				if (this._tradeLabel != value)
				{
					if (this._tradeLabel != null)
					{
						this._tradeLabel.PropertyChanged -= this.TradeLabelOnPropertyChanged;
					}
					this._tradeLabel = value;
					if (this._tradeLabel != null)
					{
						this._tradeLabel.PropertyChanged += this.TradeLabelOnPropertyChanged;
					}
					base.OnPropertyChanged<RichTextWidget>(value, "TradeLabel");
				}
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0002F29B File Offset: 0x0002D49B
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x0002F2A3 File Offset: 0x0002D4A3
		[Editor(false)]
		public Widget InventoryTooltip
		{
			get
			{
				return this._inventoryTooltip;
			}
			set
			{
				if (this._inventoryTooltip != value)
				{
					this._inventoryTooltip = value;
					base.OnPropertyChanged<Widget>(value, "InventoryTooltip");
				}
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0002F2C1 File Offset: 0x0002D4C1
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x0002F2C9 File Offset: 0x0002D4C9
		[Editor(false)]
		public InventoryItemPreviewWidget ItemPreviewWidget
		{
			get
			{
				return this._itemPreviewWidget;
			}
			set
			{
				if (this._itemPreviewWidget != value)
				{
					this._itemPreviewWidget = value;
					base.OnPropertyChanged<InventoryItemPreviewWidget>(value, "ItemPreviewWidget");
				}
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0002F2E7 File Offset: 0x0002D4E7
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x0002F2EF File Offset: 0x0002D4EF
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

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0002F30D File Offset: 0x0002D50D
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x0002F315 File Offset: 0x0002D515
		[Editor(false)]
		public int EquipmentMode
		{
			get
			{
				return this._equipmentMode;
			}
			set
			{
				if (this._equipmentMode != value)
				{
					this._equipmentMode = value;
					base.OnPropertyChanged(value, "EquipmentMode");
				}
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0002F333 File Offset: 0x0002D533
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0002F33B File Offset: 0x0002D53B
		[Editor(false)]
		public int TargetEquipmentIndex
		{
			get
			{
				return this._targetEquipmentIndex;
			}
			set
			{
				if (this._targetEquipmentIndex != value)
				{
					this._targetEquipmentIndex = value;
					base.OnPropertyChanged(value, "TargetEquipmentIndex");
				}
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0002F359 File Offset: 0x0002D559
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x0002F361 File Offset: 0x0002D561
		[Editor(false)]
		public ScrollablePanel OtherInventoryListWidget
		{
			get
			{
				return this._otherInventoryListWidget;
			}
			set
			{
				if (value != this._otherInventoryListWidget)
				{
					this._otherInventoryListWidget = value;
					base.OnPropertyChanged<ScrollablePanel>(value, "OtherInventoryListWidget");
				}
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0002F37F File Offset: 0x0002D57F
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x0002F387 File Offset: 0x0002D587
		[Editor(false)]
		public ScrollablePanel PlayerInventoryListWidget
		{
			get
			{
				return this._playerInventoryListWidget;
			}
			set
			{
				if (value != this._playerInventoryListWidget)
				{
					this._playerInventoryListWidget = value;
					base.OnPropertyChanged<ScrollablePanel>(value, "PlayerInventoryListWidget");
				}
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0002F3A5 File Offset: 0x0002D5A5
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x0002F3AD File Offset: 0x0002D5AD
		[Editor(false)]
		public bool IsFocusedOnItemList
		{
			get
			{
				return this._isFocusedOnItemList;
			}
			set
			{
				if (value != this._isFocusedOnItemList)
				{
					this._isFocusedOnItemList = value;
					base.OnPropertyChanged(value, "IsFocusedOnItemList");
				}
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0002F3CB File Offset: 0x0002D5CB
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x0002F3D3 File Offset: 0x0002D5D3
		[Editor(false)]
		public bool IsBannerTutorialActive
		{
			get
			{
				return this._isBannerTutorialActive;
			}
			set
			{
				if (value != this._isBannerTutorialActive)
				{
					this._isBannerTutorialActive = value;
					base.OnPropertyChanged(value, "IsBannerTutorialActive");
					if (value)
					{
						this._scrollToBannersInFrames = 1;
					}
				}
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0002F3FB File Offset: 0x0002D5FB
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x0002F403 File Offset: 0x0002D603
		[Editor(false)]
		public string BannerTypeName
		{
			get
			{
				return this._bannerTypeName;
			}
			set
			{
				if (value != this._bannerTypeName)
				{
					this._bannerTypeName = value;
					base.OnPropertyChanged<string>(value, "BannerTypeName");
				}
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x0002F426 File Offset: 0x0002D626
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x0002F42E File Offset: 0x0002D62E
		[Editor(false)]
		public bool ScrollToItem
		{
			get
			{
				return this._scrollToItem;
			}
			set
			{
				if (value != this._scrollToItem)
				{
					this._scrollToItem = value;
					base.OnPropertyChanged(value, "ScrollToItem");
				}
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0002F44C File Offset: 0x0002D64C
		// (set) Token: 0x0600111D RID: 4381 RVA: 0x0002F454 File Offset: 0x0002D654
		[Editor(false)]
		public string ScrollItemId
		{
			get
			{
				return this._scrollItemId;
			}
			set
			{
				if (value != this._scrollItemId)
				{
					this._scrollItemId = value;
					base.OnPropertyChanged<string>(value, "ScrollItemId");
				}
			}
		}

		// Token: 0x040007A3 RID: 1955
		private readonly int TooltipHideFrameLength = 2;

		// Token: 0x040007A4 RID: 1956
		private Widget _latestMouseDownWidget;

		// Token: 0x040007A5 RID: 1957
		private InventoryItemButtonWidget _currentHoveredItemWidget;

		// Token: 0x040007A6 RID: 1958
		private InventoryItemButtonWidget _currentDraggedItemWidget;

		// Token: 0x040007A7 RID: 1959
		private InventoryItemButtonWidget _lastDisplayedTooltipItem;

		// Token: 0x040007A8 RID: 1960
		private int _tooltipHiddenFrameCount;

		// Token: 0x040007A9 RID: 1961
		private int _scrollToBannersInFrames = -1;

		// Token: 0x040007AA RID: 1962
		private float _scrollToItemInSeconds = -1f;

		// Token: 0x040007AB RID: 1963
		private InputKeyVisualWidget _previousCharacterInputKeyVisual;

		// Token: 0x040007AC RID: 1964
		private InputKeyVisualWidget _nextCharacterInputKeyVisual;

		// Token: 0x040007AD RID: 1965
		private Widget _previousCharacterInputVisualParent;

		// Token: 0x040007AE RID: 1966
		private Widget _nextCharacterInputVisualParent;

		// Token: 0x040007AF RID: 1967
		private InputKeyVisualWidget _transferInputKeyVisualWidget;

		// Token: 0x040007B0 RID: 1968
		private RichTextWidget _tradeLabel;

		// Token: 0x040007B1 RID: 1969
		private Widget _inventoryTooltip;

		// Token: 0x040007B2 RID: 1970
		private InventoryItemPreviewWidget _itemPreviewWidget;

		// Token: 0x040007B3 RID: 1971
		private int _transactionCount;

		// Token: 0x040007B4 RID: 1972
		private int _equipmentMode;

		// Token: 0x040007B5 RID: 1973
		private int _targetEquipmentIndex;

		// Token: 0x040007B6 RID: 1974
		private ScrollablePanel _otherInventoryListWidget;

		// Token: 0x040007B7 RID: 1975
		private ScrollablePanel _playerInventoryListWidget;

		// Token: 0x040007B8 RID: 1976
		private bool _focusLostThisFrame;

		// Token: 0x040007B9 RID: 1977
		private bool _isFocusedOnItemList;

		// Token: 0x040007BA RID: 1978
		private bool _isBannerTutorialActive;

		// Token: 0x040007BB RID: 1979
		private bool _scrollToItem;

		// Token: 0x040007BC RID: 1980
		private string _bannerTypeName;

		// Token: 0x040007BD RID: 1981
		private string _scrollItemId;
	}
}
