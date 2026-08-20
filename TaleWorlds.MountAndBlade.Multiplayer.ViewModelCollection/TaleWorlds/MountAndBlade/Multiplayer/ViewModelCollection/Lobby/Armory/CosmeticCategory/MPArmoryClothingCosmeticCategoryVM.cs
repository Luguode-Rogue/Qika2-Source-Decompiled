using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticItem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticCategory
{
	// Token: 0x02000081 RID: 129
	public class MPArmoryClothingCosmeticCategoryVM : MPArmoryCosmeticCategoryBaseVM
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000CF1 RID: 3313 RVA: 0x00027F54 File Offset: 0x00026154
		// (remove) Token: 0x06000CF2 RID: 3314 RVA: 0x00027F88 File Offset: 0x00026188
		public static event Action<MPArmoryClothingCosmeticCategoryVM> OnSelected;

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00027FBB File Offset: 0x000261BB
		public MPArmoryClothingCosmeticCategoryVM(MPArmoryCosmeticsVM.ClothingCategory clothingCategory) : base(CosmeticsManager.CosmeticType.Clothing)
		{
			this._defaultCosmeticIDs = new List<string>();
			this.ClothingCategory = clothingCategory;
			base.CosmeticCategoryName = clothingCategory.ToString();
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00027FE9 File Offset: 0x000261E9
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.AvailableCosmetics.ApplyActionOnAllItems(delegate(MPArmoryCosmeticItemBaseVM c)
			{
				c.RefreshValues();
			});
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0002801B File Offset: 0x0002621B
		protected override void ExecuteSelectCategory()
		{
			Action<MPArmoryClothingCosmeticCategoryVM> onSelected = MPArmoryClothingCosmeticCategoryVM.OnSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00028030 File Offset: 0x00026230
		private void AddDefaultItem(ItemObject item)
		{
			MPArmoryCosmeticClothingItemVM item2 = new MPArmoryCosmeticClothingItemVM(new ClothingCosmeticElement(item.StringId, CosmeticsManager.CosmeticRarity.Default, 0, new List<string>(), new List<Tuple<string, string>>()), string.Empty)
			{
				IsUnlocked = true,
				IsUnequippable = false
			};
			ItemObject.ItemTypeEnum itemTypeEnum = this.ClothingCategory.ToItemTypeEnum();
			if (itemTypeEnum == ItemObject.ItemTypeEnum.Invalid || itemTypeEnum == item.ItemType)
			{
				base.AvailableCosmetics.Add(item2);
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00028094 File Offset: 0x00026294
		public void SetDefaultEquipments(Equipment equipment)
		{
			base.AvailableCosmetics.Clear();
			this._defaultCosmeticIDs.Clear();
			if (equipment != null)
			{
				for (EquipmentIndex equipmentIndex = EquipmentIndex.NumAllWeaponSlots; equipmentIndex < EquipmentIndex.ArmorItemEndSlot; equipmentIndex++)
				{
					ItemObject item = equipment[equipmentIndex].Item;
					if (item != null)
					{
						this._defaultCosmeticIDs.Add(equipment[equipmentIndex].Item.StringId);
						this.AddDefaultItem(item);
					}
				}
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00028100 File Offset: 0x00026300
		public void ReplaceCosmeticWithDefaultItem(MPArmoryCosmeticClothingItemVM cosmetic, MPArmoryCosmeticsVM.ClothingCategory clothingCategory, MultiplayerClassDivisions.MPHeroClass selectedClass, List<string> ownedCosmetics)
		{
			bool flag = cosmetic.ClothingCategory == clothingCategory || clothingCategory == MPArmoryCosmeticsVM.ClothingCategory.ClothingCategoriesBegin;
			ClothingCosmeticElement clothingCosmeticElement;
			bool flag2 = (clothingCosmeticElement = (cosmetic.Cosmetic as ClothingCosmeticElement)) != null && (clothingCosmeticElement.ReplaceItemsId.Any((string c) => this._defaultCosmeticIDs.Contains(c)) || clothingCosmeticElement.ReplaceItemless.Any((Tuple<string, string> r) => r.Item1 == selectedClass.StringId)) && !base.AvailableCosmetics.Contains(cosmetic);
			if (flag && flag2)
			{
				base.AvailableCosmetics.Add(cosmetic);
				cosmetic.IsUnlocked = ((ownedCosmetics != null && ownedCosmetics.Contains(cosmetic.CosmeticID)) || cosmetic.Cosmetic.IsFree);
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x000281BC File Offset: 0x000263BC
		public void OnEquipmentRefreshed(EquipmentIndex equipmentIndex)
		{
			foreach (MPArmoryCosmeticItemBaseVM mparmoryCosmeticItemBaseVM in base.AvailableCosmetics)
			{
				MPArmoryCosmeticClothingItemVM mparmoryCosmeticClothingItemVM;
				if ((mparmoryCosmeticClothingItemVM = (mparmoryCosmeticItemBaseVM as MPArmoryCosmeticClothingItemVM)) != null && mparmoryCosmeticClothingItemVM.EquipmentElement.Item.GetCosmeticEquipmentIndex() == equipmentIndex)
				{
					mparmoryCosmeticItemBaseVM.IsUsed = false;
				}
			}
		}

		// Token: 0x040005DE RID: 1502
		public readonly MPArmoryCosmeticsVM.ClothingCategory ClothingCategory;

		// Token: 0x040005DF RID: 1503
		private List<string> _defaultCosmeticIDs;
	}
}
