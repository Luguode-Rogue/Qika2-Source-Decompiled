using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticItem
{
	// Token: 0x0200007F RID: 127
	public class MPArmoryCosmeticTauntItemVM : MPArmoryCosmeticItemBaseVM
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x000275FA File Offset: 0x000257FA
		public MPArmoryCosmeticsVM.TauntCategoryFlag TauntCategory { get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00027602 File Offset: 0x00025802
		public TauntCosmeticElement TauntCosmeticElement { get; }

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002760C File Offset: 0x0002580C
		public MPArmoryCosmeticTauntItemVM(string tauntId, CosmeticElement cosmetic, string cosmeticID) : base(cosmetic, cosmeticID, CosmeticsManager.CosmeticType.Taunt)
		{
			this.TauntID = tauntId;
			this.TauntCosmeticElement = (cosmetic as TauntCosmeticElement);
			this.TauntCategory = this.GetCategoryOfTaunt();
			this.TauntUsages = new MBBindingList<StringItemWithEnabledAndHintVM>();
			this.RefreshTauntUsages();
			this.BlocksMovementOnUsageHint = new HintViewModel();
			this.RefreshValues();
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00027664 File Offset: 0x00025864
		public override void RefreshValues()
		{
			base.RefreshValues();
			if (this.BlocksMovementOnUsageHint != null)
			{
				this.BlocksMovementOnUsageHint.HintText = new TextObject("{=BUQsaZMg}Blocks Movement on Usage", null);
			}
			this.SelectSlotText = new TextObject("{=4gfAb1ar}Select a Slot", null).ToString();
			this.CancelEquipText = new TextObject("{=avYRbfHA}Cancel Equip", null).ToString();
			TauntCosmeticElement tauntCosmeticElement = this.TauntCosmeticElement;
			string name;
			if (tauntCosmeticElement == null)
			{
				name = null;
			}
			else
			{
				TextObject name2 = tauntCosmeticElement.Name;
				name = ((name2 != null) ? name2.ToString() : null);
			}
			base.Name = name;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000276E8 File Offset: 0x000258E8
		private void RefreshTauntUsages()
		{
			this.TauntUsages.Clear();
			TauntUsageManager.TauntUsageSet usageSet = TauntUsageManager.Instance.GetUsageSet(this.TauntCosmeticElement.Id);
			TauntUsageManager.TauntUsage.TauntUsageFlag? tauntUsageFlag;
			if (usageSet == null)
			{
				tauntUsageFlag = null;
			}
			else
			{
				MBReadOnlyList<TauntUsageManager.TauntUsage> usages = usageSet.GetUsages();
				tauntUsageFlag = ((usages != null) ? new TauntUsageManager.TauntUsage.TauntUsageFlag?(usages.FirstOrDefault<TauntUsageManager.TauntUsage>().UsageFlag) : null);
			}
			TauntUsageManager.TauntUsage.TauntUsageFlag tauntUsageFlag2 = tauntUsageFlag ?? TauntUsageManager.TauntUsage.TauntUsageFlag.None;
			TextObject textObject = new TextObject("{=aeDp7IEK}Usable with {USAGE}", null);
			if ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForOneHanded) == TauntUsageManager.TauntUsage.TauntUsageFlag.None)
			{
				TextObject variable = new TextObject("{=PiHpR4QL}One Handed", null);
				TextObject hintText = textObject.CopyTextObject().SetTextVariable("USAGE", variable);
				this.TauntUsages.Add(new StringItemWithEnabledAndHintVM(null, "UsableWithOneHanded", true, null, hintText));
			}
			if ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForTwoHanded) == TauntUsageManager.TauntUsage.TauntUsageFlag.None)
			{
				TextObject variable2 = new TextObject("{=t78atYqH}Two Handed", null);
				TextObject hintText2 = textObject.CopyTextObject().SetTextVariable("USAGE", variable2);
				this.TauntUsages.Add(new StringItemWithEnabledAndHintVM(null, "UsableWithTwoHanded", true, null, hintText2));
			}
			if ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForBow) == TauntUsageManager.TauntUsage.TauntUsageFlag.None)
			{
				TextObject variable3 = new TextObject("{=5rj7xQE4}Bow", null);
				TextObject hintText3 = textObject.CopyTextObject().SetTextVariable("USAGE", variable3);
				this.TauntUsages.Add(new StringItemWithEnabledAndHintVM(null, "UsableWithBow", true, null, hintText3));
			}
			if ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForCrossbow) == TauntUsageManager.TauntUsage.TauntUsageFlag.None)
			{
				TextObject variable4 = new TextObject("{=TTWL7RLe}Crossbow", null);
				TextObject hintText4 = textObject.CopyTextObject().SetTextVariable("USAGE", variable4);
				this.TauntUsages.Add(new StringItemWithEnabledAndHintVM(null, "UsableWithCrossbow", true, null, hintText4));
			}
			if ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForShield) == TauntUsageManager.TauntUsage.TauntUsageFlag.None)
			{
				TextObject variable5 = new TextObject("{=Jd0Kq9lD}Shield", null);
				TextObject hintText5 = textObject.CopyTextObject().SetTextVariable("USAGE", variable5);
				this.TauntUsages.Add(new StringItemWithEnabledAndHintVM(null, "UsableWithShield", true, null, hintText5));
			}
			if ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresOnFoot) == TauntUsageManager.TauntUsage.TauntUsageFlag.None)
			{
				TextObject variable6 = new TextObject("{=uGM8DWrm}Mount", null);
				TextObject hintText6 = textObject.CopyTextObject().SetTextVariable("USAGE", variable6);
				this.TauntUsages.Add(new StringItemWithEnabledAndHintVM(null, "UsableWithMount", true, null, hintText6));
			}
			this.RequiresOnFoot = ((tauntUsageFlag2 & TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresOnFoot) > TauntUsageManager.TauntUsage.TauntUsageFlag.None);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00027900 File Offset: 0x00025B00
		private MPArmoryCosmeticsVM.TauntCategoryFlag GetCategoryOfTaunt()
		{
			TauntUsageManager.TauntUsageSet usageSet = TauntUsageManager.Instance.GetUsageSet(this.TauntCosmeticElement.Id);
			MBReadOnlyList<TauntUsageManager.TauntUsage> mbreadOnlyList = (usageSet != null) ? usageSet.GetUsages() : null;
			MPArmoryCosmeticsVM.TauntCategoryFlag tauntCategoryFlag = MPArmoryCosmeticsVM.TauntCategoryFlag.None;
			if (mbreadOnlyList == null || mbreadOnlyList.Count <= 0)
			{
				return tauntCategoryFlag;
			}
			if (this.AnyUsageNotHaveFlag(mbreadOnlyList, TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresOnFoot))
			{
				tauntCategoryFlag |= MPArmoryCosmeticsVM.TauntCategoryFlag.UsableWithMount;
			}
			if (this.AnyUsageNotHaveFlag(mbreadOnlyList, TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForShield))
			{
				tauntCategoryFlag |= MPArmoryCosmeticsVM.TauntCategoryFlag.UsableWithShield;
			}
			if (this.AnyUsageNotHaveFlag(mbreadOnlyList, TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForOneHanded))
			{
				tauntCategoryFlag |= MPArmoryCosmeticsVM.TauntCategoryFlag.UsableWithOneHanded;
			}
			if (this.AnyUsageNotHaveFlag(mbreadOnlyList, TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForTwoHanded))
			{
				tauntCategoryFlag |= MPArmoryCosmeticsVM.TauntCategoryFlag.UsableWithTwoHanded;
			}
			if (this.AnyUsageNotHaveFlag(mbreadOnlyList, TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForBow))
			{
				tauntCategoryFlag |= MPArmoryCosmeticsVM.TauntCategoryFlag.UsableWithBow;
			}
			if (this.AnyUsageNotHaveFlag(mbreadOnlyList, TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForCrossbow))
			{
				tauntCategoryFlag |= MPArmoryCosmeticsVM.TauntCategoryFlag.UsableWithCrossbow;
			}
			return tauntCategoryFlag;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x000279A4 File Offset: 0x00025BA4
		private bool AllUsagesHaveFlag(MBReadOnlyList<TauntUsageManager.TauntUsage> list, TauntUsageManager.TauntUsage.TauntUsageFlag flag)
		{
			return list.All((TauntUsageManager.TauntUsage u) => (u.UsageFlag & flag) > TauntUsageManager.TauntUsage.TauntUsageFlag.None);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000279D0 File Offset: 0x00025BD0
		private bool AnyUsageHaveFlag(MBReadOnlyList<TauntUsageManager.TauntUsage> list, TauntUsageManager.TauntUsage.TauntUsageFlag flag)
		{
			return list.Any((TauntUsageManager.TauntUsage u) => (u.UsageFlag & flag) > TauntUsageManager.TauntUsage.TauntUsageFlag.None);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000279FC File Offset: 0x00025BFC
		private bool AnyUsageNotHaveFlag(MBReadOnlyList<TauntUsageManager.TauntUsage> list, TauntUsageManager.TauntUsage.TauntUsageFlag flag)
		{
			return list.Any((TauntUsageManager.TauntUsage u) => (u.UsageFlag & flag) == TauntUsageManager.TauntUsage.TauntUsageFlag.None);
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x00027A28 File Offset: 0x00025C28
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x00027A30 File Offset: 0x00025C30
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
					base.UpdatePreviewAndActionTexts();
				}
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x00027A54 File Offset: 0x00025C54
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x00027A5C File Offset: 0x00025C5C
		[DataSourceProperty]
		public bool RequiresOnFoot
		{
			get
			{
				return this._requiresOnFoot;
			}
			set
			{
				if (value != this._requiresOnFoot)
				{
					this._requiresOnFoot = value;
					base.OnPropertyChangedWithValue(value, "RequiresOnFoot");
				}
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00027A7A File Offset: 0x00025C7A
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x00027A82 File Offset: 0x00025C82
		[DataSourceProperty]
		public float PreviewAnimationRatio
		{
			get
			{
				return this._previewAnimationRatio;
			}
			set
			{
				if (value != this._previewAnimationRatio)
				{
					this._previewAnimationRatio = value;
					base.OnPropertyChangedWithValue(value, "PreviewAnimationRatio");
				}
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00027AA0 File Offset: 0x00025CA0
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x00027AA8 File Offset: 0x00025CA8
		[DataSourceProperty]
		public string SelectSlotText
		{
			get
			{
				return this._selectSlotText;
			}
			set
			{
				if (value != this._selectSlotText)
				{
					this._selectSlotText = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectSlotText");
					base.UpdatePreviewAndActionTexts();
				}
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00027AD1 File Offset: 0x00025CD1
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x00027AD9 File Offset: 0x00025CD9
		[DataSourceProperty]
		public string CancelEquipText
		{
			get
			{
				return this._cancelEquipText;
			}
			set
			{
				if (value != this._cancelEquipText)
				{
					this._cancelEquipText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelEquipText");
					base.UpdatePreviewAndActionTexts();
				}
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x00027B02 File Offset: 0x00025D02
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x00027B0A File Offset: 0x00025D0A
		[DataSourceProperty]
		public string TauntID
		{
			get
			{
				return this._tauntId;
			}
			set
			{
				if (value != this._tauntId)
				{
					this._tauntId = value;
					base.OnPropertyChangedWithValue<string>(value, "TauntID");
				}
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x00027B2D File Offset: 0x00025D2D
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x00027B35 File Offset: 0x00025D35
		[DataSourceProperty]
		public MBBindingList<StringItemWithEnabledAndHintVM> TauntUsages
		{
			get
			{
				return this._tauntUsages;
			}
			set
			{
				if (value != this._tauntUsages)
				{
					this._tauntUsages = value;
					base.OnPropertyChangedWithValue<MBBindingList<StringItemWithEnabledAndHintVM>>(value, "TauntUsages");
				}
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00027B53 File Offset: 0x00025D53
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x00027B5B File Offset: 0x00025D5B
		[DataSourceProperty]
		public HintViewModel BlocksMovementOnUsageHint
		{
			get
			{
				return this._blocksMovementOnUsageHint;
			}
			set
			{
				if (value != this._blocksMovementOnUsageHint)
				{
					this._blocksMovementOnUsageHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "BlocksMovementOnUsageHint");
				}
			}
		}

		// Token: 0x040005C8 RID: 1480
		private bool _isSelected;

		// Token: 0x040005C9 RID: 1481
		private bool _requiresOnFoot;

		// Token: 0x040005CA RID: 1482
		private float _previewAnimationRatio;

		// Token: 0x040005CB RID: 1483
		private string _selectSlotText;

		// Token: 0x040005CC RID: 1484
		private string _cancelEquipText;

		// Token: 0x040005CD RID: 1485
		private string _tauntId;

		// Token: 0x040005CE RID: 1486
		private HintViewModel _blocksMovementOnUsageHint;

		// Token: 0x040005CF RID: 1487
		private MBBindingList<StringItemWithEnabledAndHintVM> _tauntUsages;
	}
}
