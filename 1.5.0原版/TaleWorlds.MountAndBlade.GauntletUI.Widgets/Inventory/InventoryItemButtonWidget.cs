using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x0200013D RID: 317
	public abstract class InventoryItemButtonWidget : ButtonWidget
	{
		// Token: 0x06001072 RID: 4210 RVA: 0x0002D150 File Offset: 0x0002B350
		protected InventoryItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0002D159 File Offset: 0x0002B359
		protected override void OnDragBegin()
		{
			InventoryScreenWidget screenWidget = this.ScreenWidget;
			if (screenWidget != null)
			{
				screenWidget.ItemWidgetDragBegin(this);
			}
			base.OnDragBegin();
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0002D173 File Offset: 0x0002B373
		protected override bool OnDrop()
		{
			InventoryScreenWidget screenWidget = this.ScreenWidget;
			if (screenWidget != null)
			{
				screenWidget.ItemWidgetDrop(this);
			}
			return base.OnDrop();
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0002D190 File Offset: 0x0002B390
		private void AssignScreenWidget()
		{
			Widget widget = this;
			while (widget != base.EventManager.Root && this._screenWidget == null)
			{
				if (widget is InventoryScreenWidget)
				{
					this._screenWidget = (InventoryScreenWidget)widget;
				}
				else
				{
					widget = widget.ParentWidget;
				}
			}
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0002D1D4 File Offset: 0x0002B3D4
		private void ItemTypeUpdated()
		{
			AudioProperty audioProperty = base.Brush.SoundProperties.GetEventAudioProperty("DragEnd");
			if (audioProperty == null)
			{
				audioProperty = new AudioProperty();
				base.Brush.SoundProperties.AddEventSound("DragEnd", audioProperty);
			}
			audioProperty.AudioName = this.GetSound(this.ItemType);
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0002D228 File Offset: 0x0002B428
		private string GetSound(string typeID)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(typeID);
			if (num <= 1387635315U)
			{
				if (num <= 778761250U)
				{
					if (num <= 498656566U)
					{
						if (num != 302839205U)
						{
							if (num != 368918302U)
							{
								if (num != 498656566U)
								{
									goto IL_42D;
								}
								if (!(typeID == "Sling"))
								{
									goto IL_42D;
								}
								return "inventory/bow";
							}
							else
							{
								if (!(typeID == "LegArmor"))
								{
									goto IL_42D;
								}
								goto IL_409;
							}
						}
						else
						{
							if (!(typeID == "ChestArmor"))
							{
								goto IL_42D;
							}
							goto IL_403;
						}
					}
					else if (num != 678699352U)
					{
						if (num != 731742070U)
						{
							if (num != 778761250U)
							{
								goto IL_42D;
							}
							if (!(typeID == "HeadArmor"))
							{
								goto IL_42D;
							}
							return "inventory/helmet";
						}
						else
						{
							if (!(typeID == "Pistol"))
							{
								goto IL_42D;
							}
							goto IL_427;
						}
					}
					else
					{
						if (!(typeID == "Book"))
						{
							goto IL_42D;
						}
						return "inventory/book";
					}
				}
				else if (num <= 995063962U)
				{
					if (num != 784896431U)
					{
						if (num != 881552253U)
						{
							if (num != 995063962U)
							{
								goto IL_42D;
							}
							if (!(typeID == "Cape"))
							{
								goto IL_42D;
							}
							goto IL_403;
						}
						else
						{
							if (!(typeID == "Animal"))
							{
								goto IL_42D;
							}
							return "inventory/animal";
						}
					}
					else
					{
						if (!(typeID == "Banner"))
						{
							goto IL_42D;
						}
						return "inventory/perk";
					}
				}
				else if (num <= 1061154663U)
				{
					if (num != 1048100111U)
					{
						if (num != 1061154663U)
						{
							goto IL_42D;
						}
						if (!(typeID == "OneHandedWeapon"))
						{
							goto IL_42D;
						}
						return "inventory/onehanded";
					}
					else if (!(typeID == "Bolts"))
					{
						goto IL_42D;
					}
				}
				else if (num != 1095128646U)
				{
					if (num != 1387635315U)
					{
						goto IL_42D;
					}
					if (!(typeID == "Thrown"))
					{
						goto IL_42D;
					}
					return "inventory/throwing";
				}
				else
				{
					if (!(typeID == "Horse"))
					{
						goto IL_42D;
					}
					return "inventory/horse";
				}
			}
			else if (num <= 2996768862U)
			{
				if (num <= 1982439889U)
				{
					if (num != 1486204743U)
					{
						if (num != 1721772824U)
						{
							if (num != 1982439889U)
							{
								goto IL_42D;
							}
							if (!(typeID == "Goods"))
							{
								goto IL_42D;
							}
							return "inventory/sack";
						}
						else if (!(typeID == "SlingStones"))
						{
							goto IL_42D;
						}
					}
					else
					{
						if (!(typeID == "HandArmor"))
						{
							goto IL_42D;
						}
						goto IL_409;
					}
				}
				else if (num != 2039097040U)
				{
					if (num != 2161253412U)
					{
						if (num != 2996768862U)
						{
							goto IL_42D;
						}
						if (!(typeID == "Bullets"))
						{
							goto IL_42D;
						}
						goto IL_427;
					}
					else
					{
						if (!(typeID == "BodyArmor"))
						{
							goto IL_42D;
						}
						goto IL_403;
					}
				}
				else
				{
					if (!(typeID == "Shield"))
					{
						goto IL_42D;
					}
					return "inventory/shield";
				}
			}
			else if (num <= 3618788796U)
			{
				if (num != 3083591375U)
				{
					if (num != 3565557811U)
					{
						if (num != 3618788796U)
						{
							goto IL_42D;
						}
						if (!(typeID == "Musket"))
						{
							goto IL_42D;
						}
						goto IL_427;
					}
					else
					{
						if (!(typeID == "Polearm"))
						{
							goto IL_42D;
						}
						return "inventory/polearm";
					}
				}
				else if (!(typeID == "Arrows"))
				{
					goto IL_42D;
				}
			}
			else if (num <= 3656874833U)
			{
				if (num != 3637216139U)
				{
					if (num != 3656874833U)
					{
						goto IL_42D;
					}
					if (!(typeID == "TwoHandedWeapon"))
					{
						goto IL_42D;
					}
					return "inventory/twohanded";
				}
				else
				{
					if (!(typeID == "Bow"))
					{
						goto IL_42D;
					}
					return "inventory/bow";
				}
			}
			else if (num != 3918828990U)
			{
				if (num != 4282369777U)
				{
					goto IL_42D;
				}
				if (!(typeID == "Crossbow"))
				{
					goto IL_42D;
				}
				return "inventory/crossbow";
			}
			else
			{
				if (!(typeID == "HorseHarness"))
				{
					goto IL_42D;
				}
				return "inventory/horsearmor";
			}
			return "inventory/quiver";
			IL_403:
			return "inventory/leather";
			IL_409:
			return "inventory/leather_lite";
			IL_427:
			return "inventory/leather";
			IL_42D:
			return "inventory/leather";
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0002D667 File Offset: 0x0002B867
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x0002D66F File Offset: 0x0002B86F
		[Editor(false)]
		public bool IsRightSide
		{
			get
			{
				return this._isRightSide;
			}
			set
			{
				if (this._isRightSide != value)
				{
					this._isRightSide = value;
					base.OnPropertyChanged(value, "IsRightSide");
				}
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0002D68D File Offset: 0x0002B88D
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x0002D695 File Offset: 0x0002B895
		[Editor(false)]
		public string ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (this._itemType != value)
				{
					this._itemType = value;
					base.OnPropertyChanged<string>(value, "ItemType");
					this.ItemTypeUpdated();
				}
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x0002D6BE File Offset: 0x0002B8BE
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x0002D6C6 File Offset: 0x0002B8C6
		[Editor(false)]
		public int EquipmentIndex
		{
			get
			{
				return this._equipmentIndex;
			}
			set
			{
				if (this._equipmentIndex != value)
				{
					this._equipmentIndex = value;
					base.OnPropertyChanged(value, "EquipmentIndex");
				}
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0002D6E4 File Offset: 0x0002B8E4
		public InventoryScreenWidget ScreenWidget
		{
			get
			{
				if (this._screenWidget == null)
				{
					this.AssignScreenWidget();
				}
				return this._screenWidget;
			}
		}

		// Token: 0x0400076E RID: 1902
		private bool _isRightSide;

		// Token: 0x0400076F RID: 1903
		private string _itemType;

		// Token: 0x04000770 RID: 1904
		private int _equipmentIndex;

		// Token: 0x04000771 RID: 1905
		private InventoryScreenWidget _screenWidget;
	}
}
