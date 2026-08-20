using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.Overlay
{
	// Token: 0x02000110 RID: 272
	public class GameMenuPartyItemButtonWidget : ButtonWidget
	{
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x000281F7 File Offset: 0x000263F7
		// (set) Token: 0x06000E7D RID: 3709 RVA: 0x000281FF File Offset: 0x000263FF
		public Brush PartyBackgroundBrush { get; set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x00028208 File Offset: 0x00026408
		// (set) Token: 0x06000E7F RID: 3711 RVA: 0x00028210 File Offset: 0x00026410
		public Brush CharacterBackgroundBrush { get; set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00028219 File Offset: 0x00026419
		// (set) Token: 0x06000E81 RID: 3713 RVA: 0x00028221 File Offset: 0x00026421
		public ImageWidget BackgroundImageWidget { get; set; }

		// Token: 0x06000E82 RID: 3714 RVA: 0x0002822C File Offset: 0x0002642C
		public GameMenuPartyItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00028285 File Offset: 0x00026485
		private string GetRelationBackgroundName(int relation)
		{
			return "";
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0002828C File Offset: 0x0002648C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._popupWidget == null)
			{
				Widget widget = this;
				while (widget != base.EventManager.Root && this._popupWidget == null && this._parentKnowsPopup)
				{
					if (widget is OverlayBaseWidget)
					{
						OverlayBaseWidget overlayBaseWidget = (OverlayBaseWidget)widget;
						if (overlayBaseWidget.PopupWidget == null)
						{
							this._parentKnowsPopup = false;
							break;
						}
						this._popupWidget = overlayBaseWidget.PopupWidget;
					}
					else
					{
						widget = widget.ParentWidget;
					}
				}
			}
			if (this.CurrentCharacterImageWidget != null)
			{
				this.CurrentCharacterImageWidget.Brush.SaturationFactor = (float)(this.IsMergedWithArmy ? 0 : -100);
				this.CurrentCharacterImageWidget.Brush.ValueFactor = (float)(this.IsMergedWithArmy ? 0 : -20);
			}
			if (!this._initialized)
			{
				this.BackgroundImageWidget.Brush = (this.IsPartyItem ? this.PartyBackgroundBrush : this.CharacterBackgroundBrush);
				this._initialized = true;
			}
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00028373 File Offset: 0x00026573
		protected override void HandleClick()
		{
			base.HandleClick();
			if (this._popupWidget != null)
			{
				this._popupWidget.SetCurrentCharacter(this);
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0002838F File Offset: 0x0002658F
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00028397 File Offset: 0x00026597
		[Editor(false)]
		public int Relation
		{
			get
			{
				return this._relation;
			}
			set
			{
				if (this._relation != value)
				{
					this._relation = value;
					base.OnPropertyChanged(value, "Relation");
				}
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x000283B5 File Offset: 0x000265B5
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x000283BD File Offset: 0x000265BD
		[Editor(false)]
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				if (this._location != value)
				{
					this._location = value;
					base.OnPropertyChanged<string>(value, "Location");
				}
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x000283E0 File Offset: 0x000265E0
		// (set) Token: 0x06000E8B RID: 3723 RVA: 0x000283E8 File Offset: 0x000265E8
		[Editor(false)]
		public string Power
		{
			get
			{
				return this._power;
			}
			set
			{
				if (this._power != value)
				{
					this._power = value;
					base.OnPropertyChanged<string>(value, "Power");
				}
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0002840B File Offset: 0x0002660B
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x00028413 File Offset: 0x00026613
		[Editor(false)]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (this._description != value)
				{
					this._description = value;
					base.OnPropertyChanged<string>(value, "Description");
				}
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x00028436 File Offset: 0x00026636
		// (set) Token: 0x06000E8F RID: 3727 RVA: 0x0002843E File Offset: 0x0002663E
		[Editor(false)]
		public string Profession
		{
			get
			{
				return this._profession;
			}
			set
			{
				if (this._profession != value)
				{
					this._profession = value;
					base.OnPropertyChanged<string>(value, "Profession");
				}
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x00028461 File Offset: 0x00026661
		// (set) Token: 0x06000E91 RID: 3729 RVA: 0x00028469 File Offset: 0x00026669
		[Editor(false)]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (this._name != value)
				{
					this._name = value;
					base.OnPropertyChanged<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0002848C File Offset: 0x0002668C
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x00028494 File Offset: 0x00026694
		[Editor(false)]
		public bool IsMergedWithArmy
		{
			get
			{
				return this._isMergedWithArmy;
			}
			set
			{
				if (this._isMergedWithArmy != value)
				{
					this._isMergedWithArmy = value;
				}
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x000284A6 File Offset: 0x000266A6
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x000284AE File Offset: 0x000266AE
		[Editor(false)]
		public bool IsPartyItem
		{
			get
			{
				return this._isPartyItem;
			}
			set
			{
				if (this._isPartyItem != value)
				{
					this._isPartyItem = value;
				}
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x000284C0 File Offset: 0x000266C0
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x000284C8 File Offset: 0x000266C8
		[Editor(false)]
		public Widget ContextMenu
		{
			get
			{
				return this._contextMenu;
			}
			set
			{
				if (this._contextMenu != value)
				{
					this._contextMenu = value;
					base.OnPropertyChanged<Widget>(value, "ContextMenu");
				}
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x000284E6 File Offset: 0x000266E6
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x000284EE File Offset: 0x000266EE
		[Editor(false)]
		public ImageIdentifierWidget CurrentCharacterImageWidget
		{
			get
			{
				return this._currentCharacterImageWidget;
			}
			set
			{
				if (this._currentCharacterImageWidget != value)
				{
					this._currentCharacterImageWidget = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "CurrentCharacterImageWidget");
				}
			}
		}

		// Token: 0x04000693 RID: 1683
		private bool _initialized;

		// Token: 0x04000694 RID: 1684
		private int _relation;

		// Token: 0x04000695 RID: 1685
		private string _location = "";

		// Token: 0x04000696 RID: 1686
		private string _description = "";

		// Token: 0x04000697 RID: 1687
		private string _profession = "";

		// Token: 0x04000698 RID: 1688
		private string _power = "";

		// Token: 0x04000699 RID: 1689
		private string _name = "";

		// Token: 0x0400069A RID: 1690
		private Widget _contextMenu;

		// Token: 0x0400069B RID: 1691
		private ImageIdentifierWidget _currentCharacterImageWidget;

		// Token: 0x0400069C RID: 1692
		private OverlayPopupWidget _popupWidget;

		// Token: 0x0400069D RID: 1693
		private bool _parentKnowsPopup = true;

		// Token: 0x0400069E RID: 1694
		private bool _isMergedWithArmy = true;

		// Token: 0x0400069F RID: 1695
		private bool _isPartyItem;
	}
}
