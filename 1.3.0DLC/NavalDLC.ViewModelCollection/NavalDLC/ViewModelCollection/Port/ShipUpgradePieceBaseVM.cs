using System;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000017 RID: 23
	public class ShipUpgradePieceBaseVM : ViewModel
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060001C8 RID: 456 RVA: 0x0000AE84 File Offset: 0x00009084
		// (remove) Token: 0x060001C9 RID: 457 RVA: 0x0000AEB8 File Offset: 0x000090B8
		public static event Action<ShipUpgradePieceBaseVM> OnInspected;

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000AEEB File Offset: 0x000090EB
		// (set) Token: 0x060001CB RID: 459 RVA: 0x0000AEF4 File Offset: 0x000090F4
		public ShipUpgradePieceBaseVM.ShipUpgradePieceTier UpgradePieceTier
		{
			get
			{
				return this._upgradePieceTier;
			}
			set
			{
				if (this._upgradePieceTier != value)
				{
					this._upgradePieceTier = value;
					this.IsBronzeTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Bronze);
					this.IsSilverTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Silver);
					this.IsGoldTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Gold);
					this.IsDiamondTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Diamond);
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000AF4D File Offset: 0x0000914D
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000AF55 File Offset: 0x00009155
		public bool IsInspectedFromSlot { get; private set; }

		// Token: 0x060001CE RID: 462 RVA: 0x0000AF5E File Offset: 0x0000915E
		public ShipUpgradePieceBaseVM(Action<ShipUpgradePieceBaseVM> onSelected)
		{
			this._onSelected = onSelected;
			this.Properties = new MBBindingList<StringPairItemVM>();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000AF86 File Offset: 0x00009186
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.UpdateProperties();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000AF94 File Offset: 0x00009194
		protected virtual PropertyBasedTooltipVM GetProperties()
		{
			return null;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000AF98 File Offset: 0x00009198
		private void UpdateProperties()
		{
			this.Properties.Clear();
			PropertyBasedTooltipVM properties = this.GetProperties();
			if (properties != null)
			{
				for (int i = 0; i < properties.TooltipPropertyList.Count; i++)
				{
					TooltipProperty tooltipProperty = properties.TooltipPropertyList[i];
					if (tooltipProperty.PropertyModifier != 4096)
					{
						this.Properties.Add(new StringPairItemVM(tooltipProperty.DefinitionLabel, tooltipProperty.ValueLabel, null));
					}
				}
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000B007 File Offset: 0x00009207
		public void ExecuteSelect()
		{
			Action<ShipUpgradePieceBaseVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000B01A File Offset: 0x0000921A
		public void ExecuteInspectBegin()
		{
			this.InspectPiece(false, null);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000B024 File Offset: 0x00009224
		public virtual void InspectPiece(bool isInspectedFromSlot = false, TextObject slotHintText = null)
		{
			if (this.IsInspectedFromSlot != isInspectedFromSlot || this._slotHintText != slotHintText)
			{
				this.IsInspectedFromSlot = isInspectedFromSlot;
				this._slotHintText = slotHintText;
				this.UpdateProperties();
			}
			Action<ShipUpgradePieceBaseVM> onInspected = ShipUpgradePieceBaseVM.OnInspected;
			if (onInspected == null)
			{
				return;
			}
			onInspected(this);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000B061 File Offset: 0x00009261
		public void ExecuteInspectEnd()
		{
			Action<ShipUpgradePieceBaseVM> onInspected = ShipUpgradePieceBaseVM.OnInspected;
			if (onInspected == null)
			{
				return;
			}
			onInspected(null);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000B073 File Offset: 0x00009273
		public virtual void Update()
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000B075 File Offset: 0x00009275
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000B07D File Offset: 0x0000927D
		[DataSourceProperty]
		public string Identifier
		{
			get
			{
				return this._identifier;
			}
			set
			{
				if (value != this._identifier)
				{
					this._identifier = value;
					base.OnPropertyChangedWithValue<string>(value, "Identifier");
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000B0A0 File Offset: 0x000092A0
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000B0A8 File Offset: 0x000092A8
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000B0CB File Offset: 0x000092CB
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000B0D3 File Offset: 0x000092D3
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000B0F1 File Offset: 0x000092F1
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000B0F9 File Offset: 0x000092F9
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B117 File Offset: 0x00009317
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B11F File Offset: 0x0000931F
		[DataSourceProperty]
		public bool IsInspected
		{
			get
			{
				return this._isInspected;
			}
			set
			{
				if (value != this._isInspected)
				{
					this._isInspected = value;
					base.OnPropertyChangedWithValue(value, "IsInspected");
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B13D File Offset: 0x0000933D
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B145 File Offset: 0x00009345
		[DataSourceProperty]
		public bool IsDiamondTier
		{
			get
			{
				return this._isDiamondTier;
			}
			set
			{
				if (value != this._isDiamondTier)
				{
					this._isDiamondTier = value;
					base.OnPropertyChangedWithValue(value, "IsDiamondTier");
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B163 File Offset: 0x00009363
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B16B File Offset: 0x0000936B
		[DataSourceProperty]
		public bool IsBronzeTier
		{
			get
			{
				return this._isBronzeTier;
			}
			set
			{
				if (value != this._isBronzeTier)
				{
					this._isBronzeTier = value;
					base.OnPropertyChangedWithValue(value, "IsBronzeTier");
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B189 File Offset: 0x00009389
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B191 File Offset: 0x00009391
		[DataSourceProperty]
		public bool IsSilverTier
		{
			get
			{
				return this._isSilverTier;
			}
			set
			{
				if (value != this._isSilverTier)
				{
					this._isSilverTier = value;
					base.OnPropertyChangedWithValue(value, "IsSilverTier");
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B1AF File Offset: 0x000093AF
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000B1B7 File Offset: 0x000093B7
		[DataSourceProperty]
		public bool IsGoldTier
		{
			get
			{
				return this._isGoldTier;
			}
			set
			{
				if (value != this._isGoldTier)
				{
					this._isGoldTier = value;
					base.OnPropertyChangedWithValue(value, "IsGoldTier");
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000B1D5 File Offset: 0x000093D5
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000B1DD File Offset: 0x000093DD
		[DataSourceProperty]
		public bool IsUnexamined
		{
			get
			{
				return this._isUnexamined;
			}
			set
			{
				if (value != this._isUnexamined)
				{
					this._isUnexamined = value;
					base.OnPropertyChangedWithValue(value, "IsUnexamined");
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000B1FB File Offset: 0x000093FB
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000B203 File Offset: 0x00009403
		[DataSourceProperty]
		public bool IsHiddenFromPlayer
		{
			get
			{
				return this._isHiddenFromPlayer;
			}
			set
			{
				if (value != this._isHiddenFromPlayer)
				{
					this._isHiddenFromPlayer = value;
					base.OnPropertyChangedWithValue(value, "IsHiddenFromPlayer");
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000B221 File Offset: 0x00009421
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000B229 File Offset: 0x00009429
		[DataSourceProperty]
		public MBBindingList<StringPairItemVM> Properties
		{
			get
			{
				return this._properties;
			}
			set
			{
				if (value != this._properties)
				{
					this._properties = value;
					base.OnPropertyChangedWithValue<MBBindingList<StringPairItemVM>>(value, "Properties");
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000B247 File Offset: 0x00009447
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000B24F File Offset: 0x0000944F
		[DataSourceProperty]
		public int Price
		{
			get
			{
				return this._price;
			}
			set
			{
				if (value != this._price)
				{
					this._price = value;
					base.OnPropertyChangedWithValue(value, "Price");
				}
			}
		}

		// Token: 0x040000B3 RID: 179
		public Action<ShipUpgradePieceBaseVM> _onSelected;

		// Token: 0x040000B4 RID: 180
		private ShipUpgradePieceBaseVM.ShipUpgradePieceTier _upgradePieceTier = ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Bronze;

		// Token: 0x040000B6 RID: 182
		protected TextObject _slotHintText;

		// Token: 0x040000B7 RID: 183
		private string _identifier;

		// Token: 0x040000B8 RID: 184
		private string _name;

		// Token: 0x040000B9 RID: 185
		private bool _isSelected;

		// Token: 0x040000BA RID: 186
		private bool _isDisabled;

		// Token: 0x040000BB RID: 187
		private bool _isInspected;

		// Token: 0x040000BC RID: 188
		private bool _isBronzeTier = true;

		// Token: 0x040000BD RID: 189
		private bool _isSilverTier;

		// Token: 0x040000BE RID: 190
		private bool _isGoldTier;

		// Token: 0x040000BF RID: 191
		private bool _isDiamondTier;

		// Token: 0x040000C0 RID: 192
		private bool _isUnexamined;

		// Token: 0x040000C1 RID: 193
		private bool _isHiddenFromPlayer;

		// Token: 0x040000C2 RID: 194
		private int _price;

		// Token: 0x040000C3 RID: 195
		private MBBindingList<StringPairItemVM> _properties;

		// Token: 0x02000056 RID: 86
		public enum ShipUpgradePieceTier
		{
			// Token: 0x04000210 RID: 528
			Bronze = 1,
			// Token: 0x04000211 RID: 529
			Silver,
			// Token: 0x04000212 RID: 530
			Gold,
			// Token: 0x04000213 RID: 531
			Diamond
		}
	}
}
