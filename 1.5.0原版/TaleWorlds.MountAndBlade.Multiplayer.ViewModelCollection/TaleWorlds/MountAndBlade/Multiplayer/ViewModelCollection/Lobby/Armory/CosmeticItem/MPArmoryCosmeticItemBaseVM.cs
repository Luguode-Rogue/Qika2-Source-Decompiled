using System;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticItem
{
	// Token: 0x0200007E RID: 126
	public abstract class MPArmoryCosmeticItemBaseVM : ViewModel
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000C87 RID: 3207 RVA: 0x00026FE0 File Offset: 0x000251E0
		// (remove) Token: 0x06000C88 RID: 3208 RVA: 0x00027014 File Offset: 0x00025214
		public static event Action<MPArmoryCosmeticItemBaseVM> OnEquipped;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000C89 RID: 3209 RVA: 0x00027048 File Offset: 0x00025248
		// (remove) Token: 0x06000C8A RID: 3210 RVA: 0x0002707C File Offset: 0x0002527C
		public static event Action<MPArmoryCosmeticItemBaseVM> OnPurchaseRequested;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000C8B RID: 3211 RVA: 0x000270B0 File Offset: 0x000252B0
		// (remove) Token: 0x06000C8C RID: 3212 RVA: 0x000270E4 File Offset: 0x000252E4
		public static event Action<MPArmoryCosmeticItemBaseVM> OnPreviewed;

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00027117 File Offset: 0x00025317
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x0002711F File Offset: 0x0002531F
		public string UnequipText { get; private set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00027128 File Offset: 0x00025328
		public CosmeticsManager.CosmeticType CosmeticType { get; }

		// Token: 0x06000C90 RID: 3216 RVA: 0x00027130 File Offset: 0x00025330
		public MPArmoryCosmeticItemBaseVM(CosmeticElement cosmetic, string cosmeticID, CosmeticsManager.CosmeticType cosmeticType)
		{
			this.Cosmetic = cosmetic;
			this.CosmeticID = cosmeticID;
			this.Cost = cosmetic.Cost;
			this.Rarity = (int)cosmetic.Rarity;
			this.CosmeticType = cosmeticType;
			this.IsUnequippable = true;
			this.RefreshValues();
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0002717D File Offset: 0x0002537D
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.OwnedText = new TextObject("{=B5bcj3pC}Owned", null).ToString();
			this.UnequipText = new TextObject("{=QndVFTbx}Unequip", null).ToString();
			this.UpdatePreviewAndActionTexts();
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000271B7 File Offset: 0x000253B7
		public override void OnFinalize()
		{
			InputKeyItemVM actionKey = this.ActionKey;
			if (actionKey != null)
			{
				actionKey.OnFinalize();
			}
			InputKeyItemVM previewKey = this.PreviewKey;
			if (previewKey == null)
			{
				return;
			}
			previewKey.OnFinalize();
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000271DA File Offset: 0x000253DA
		public void ExecuteAction()
		{
			if (!this.IsUnlocked)
			{
				MPArmoryCosmeticItemBaseVM.OnPurchaseRequested(this);
				return;
			}
			Action<MPArmoryCosmeticItemBaseVM> onEquipped = MPArmoryCosmeticItemBaseVM.OnEquipped;
			if (onEquipped == null)
			{
				return;
			}
			onEquipped(this);
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00027200 File Offset: 0x00025400
		public void ExecutePreview()
		{
			MPArmoryCosmeticItemBaseVM.OnPreviewed(this);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0002720D File Offset: 0x0002540D
		public void ExecuteEnableActions()
		{
			this.AreActionsEnabled = true;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00027216 File Offset: 0x00025416
		public void ExecuteDisableActions()
		{
			this.AreActionsEnabled = false;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00027220 File Offset: 0x00025420
		protected void UpdatePreviewAndActionTexts()
		{
			if (this.IsUnlocked)
			{
				if (this.IsUsed)
				{
					this.ActionText = (this.IsUnequippable ? this.UnequipText : string.Empty);
				}
				else
				{
					this.ActionText = new TextObject("{=DKqLY1aJ}Equip", null).ToString();
				}
			}
			else
			{
				this.ActionText = new TextObject("{=i2mNBaxE}Obtain", null).ToString();
			}
			this.PreviewText = new TextObject("{=un7poy9x}Preview", null).ToString();
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x000272A0 File Offset: 0x000254A0
		public void RefreshKeyBindings(HotKey actionKey, HotKey previewKey)
		{
			if (this.IsUnlocked && this.IsUsed && !this.IsUnequippable)
			{
				this.ActionKey = InputKeyItemVM.CreateFromHotKey(null, false);
			}
			else
			{
				string groupId = actionKey.GroupId;
				InputKeyItemVM actionKey2 = this.ActionKey;
				string b;
				if (actionKey2 == null)
				{
					b = null;
				}
				else
				{
					HotKey hotKey = actionKey2.HotKey;
					b = ((hotKey != null) ? hotKey.GroupId : null);
				}
				if (!(groupId != b))
				{
					string id = actionKey.Id;
					InputKeyItemVM actionKey3 = this.ActionKey;
					string b2;
					if (actionKey3 == null)
					{
						b2 = null;
					}
					else
					{
						HotKey hotKey2 = actionKey3.HotKey;
						b2 = ((hotKey2 != null) ? hotKey2.Id : null);
					}
					if (!(id != b2))
					{
						goto IL_8A;
					}
				}
				this.ActionKey = InputKeyItemVM.CreateFromHotKey(actionKey, false);
			}
			IL_8A:
			string groupId2 = previewKey.GroupId;
			InputKeyItemVM previewKey2 = this.PreviewKey;
			string b3;
			if (previewKey2 == null)
			{
				b3 = null;
			}
			else
			{
				HotKey hotKey3 = previewKey2.HotKey;
				b3 = ((hotKey3 != null) ? hotKey3.GroupId : null);
			}
			if (!(groupId2 != b3))
			{
				string id2 = previewKey.Id;
				InputKeyItemVM previewKey3 = this.PreviewKey;
				string b4;
				if (previewKey3 == null)
				{
					b4 = null;
				}
				else
				{
					HotKey hotKey4 = previewKey3.HotKey;
					b4 = ((hotKey4 != null) ? hotKey4.Id : null);
				}
				if (!(id2 != b4))
				{
					goto IL_ED;
				}
			}
			this.PreviewKey = InputKeyItemVM.CreateFromHotKey(previewKey, false);
			IL_ED:
			this.UpdatePreviewAndActionTexts();
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x000273A0 File Offset: 0x000255A0
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x000273A8 File Offset: 0x000255A8
		[DataSourceProperty]
		public bool IsUnlocked
		{
			get
			{
				return this._isUnlocked;
			}
			set
			{
				if (value != this._isUnlocked)
				{
					this._isUnlocked = value;
					base.OnPropertyChangedWithValue(value, "IsUnlocked");
					this.UpdatePreviewAndActionTexts();
				}
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x000273CC File Offset: 0x000255CC
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x000273D4 File Offset: 0x000255D4
		[DataSourceProperty]
		public bool IsUsed
		{
			get
			{
				return this._isUsed;
			}
			set
			{
				if (value != this._isUsed)
				{
					this._isUsed = value;
					base.OnPropertyChangedWithValue(value, "IsUsed");
					this.UpdatePreviewAndActionTexts();
				}
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x000273F8 File Offset: 0x000255F8
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x00027400 File Offset: 0x00025600
		[DataSourceProperty]
		public bool AreActionsEnabled
		{
			get
			{
				return this._areActionsEnabled;
			}
			set
			{
				if (value != this._areActionsEnabled)
				{
					this._areActionsEnabled = value;
					base.OnPropertyChangedWithValue(value, "AreActionsEnabled");
				}
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0002741E File Offset: 0x0002561E
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x00027426 File Offset: 0x00025626
		[DataSourceProperty]
		public bool IsSelectable
		{
			get
			{
				return this._isSelectable;
			}
			set
			{
				if (value != this._isSelectable)
				{
					this._isSelectable = value;
					base.OnPropertyChangedWithValue(value, "IsSelectable");
				}
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x00027444 File Offset: 0x00025644
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x0002744C File Offset: 0x0002564C
		[DataSourceProperty]
		public bool IsUnequippable
		{
			get
			{
				return this._isUnequippable;
			}
			set
			{
				if (value != this._isUnequippable)
				{
					this._isUnequippable = value;
					base.OnPropertyChangedWithValue(value, "IsUnequippable");
				}
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x0002746A File Offset: 0x0002566A
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x00027472 File Offset: 0x00025672
		[DataSourceProperty]
		public int Cost
		{
			get
			{
				return this._cost;
			}
			set
			{
				if (value != this._cost)
				{
					this._cost = value;
					base.OnPropertyChangedWithValue(value, "Cost");
				}
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00027490 File Offset: 0x00025690
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00027498 File Offset: 0x00025698
		[DataSourceProperty]
		public int Rarity
		{
			get
			{
				return this._rarity;
			}
			set
			{
				if (value != this._rarity)
				{
					this._rarity = value;
					base.OnPropertyChangedWithValue(value, "Rarity");
				}
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x000274B6 File Offset: 0x000256B6
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x000274BE File Offset: 0x000256BE
		[DataSourceProperty]
		public int ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (value != this._itemType)
				{
					this._itemType = value;
					base.OnPropertyChangedWithValue(value, "ItemType");
				}
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x000274DC File Offset: 0x000256DC
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x000274E4 File Offset: 0x000256E4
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

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00027507 File Offset: 0x00025707
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x0002750F File Offset: 0x0002570F
		[DataSourceProperty]
		public string OwnedText
		{
			get
			{
				return this._ownedText;
			}
			set
			{
				if (value != this._ownedText)
				{
					this._ownedText = value;
					base.OnPropertyChangedWithValue<string>(value, "OwnedText");
				}
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00027532 File Offset: 0x00025732
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0002753A File Offset: 0x0002573A
		[DataSourceProperty]
		public string ActionText
		{
			get
			{
				return this._actionText;
			}
			set
			{
				if (value != this._actionText)
				{
					this._actionText = value;
					base.OnPropertyChangedWithValue<string>(value, "ActionText");
				}
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0002755D File Offset: 0x0002575D
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x00027565 File Offset: 0x00025765
		[DataSourceProperty]
		public string PreviewText
		{
			get
			{
				return this._previewText;
			}
			set
			{
				if (value != this._previewText)
				{
					this._previewText = value;
					base.OnPropertyChangedWithValue<string>(value, "PreviewText");
				}
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00027588 File Offset: 0x00025788
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x00027590 File Offset: 0x00025790
		[DataSourceProperty]
		public ItemImageIdentifierVM Icon
		{
			get
			{
				return this._icon;
			}
			set
			{
				if (value != this._icon)
				{
					this._icon = value;
					base.OnPropertyChangedWithValue<ItemImageIdentifierVM>(value, "Icon");
				}
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x000275AE File Offset: 0x000257AE
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x000275B6 File Offset: 0x000257B6
		[DataSourceProperty]
		public InputKeyItemVM ActionKey
		{
			get
			{
				return this._actionKey;
			}
			set
			{
				if (value != this._actionKey)
				{
					this._actionKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ActionKey");
				}
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x000275D4 File Offset: 0x000257D4
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x000275DC File Offset: 0x000257DC
		[DataSourceProperty]
		public InputKeyItemVM PreviewKey
		{
			get
			{
				return this._previewKey;
			}
			set
			{
				if (value != this._previewKey)
				{
					this._previewKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "PreviewKey");
				}
			}
		}

		// Token: 0x040005B0 RID: 1456
		public readonly CosmeticElement Cosmetic;

		// Token: 0x040005B1 RID: 1457
		public readonly string CosmeticID;

		// Token: 0x040005B7 RID: 1463
		private bool _isUnlocked;

		// Token: 0x040005B8 RID: 1464
		private bool _isUsed;

		// Token: 0x040005B9 RID: 1465
		private bool _areActionsEnabled;

		// Token: 0x040005BA RID: 1466
		private bool _isSelectable;

		// Token: 0x040005BB RID: 1467
		private bool _isUnequippable;

		// Token: 0x040005BC RID: 1468
		private int _cost;

		// Token: 0x040005BD RID: 1469
		private int _rarity;

		// Token: 0x040005BE RID: 1470
		private int _itemType;

		// Token: 0x040005BF RID: 1471
		private string _name;

		// Token: 0x040005C0 RID: 1472
		private string _ownedText;

		// Token: 0x040005C1 RID: 1473
		private string _actionText;

		// Token: 0x040005C2 RID: 1474
		private string _previewText;

		// Token: 0x040005C3 RID: 1475
		private ItemImageIdentifierVM _icon;

		// Token: 0x040005C4 RID: 1476
		private InputKeyItemVM _actionKey;

		// Token: 0x040005C5 RID: 1477
		private InputKeyItemVM _previewKey;
	}
}
