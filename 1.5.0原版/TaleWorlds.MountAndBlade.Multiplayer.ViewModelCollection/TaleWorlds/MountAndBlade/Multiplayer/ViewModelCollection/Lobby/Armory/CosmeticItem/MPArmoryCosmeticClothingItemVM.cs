using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticItem
{
	// Token: 0x0200007D RID: 125
	public class MPArmoryCosmeticClothingItemVM : MPArmoryCosmeticItemBaseVM
	{
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00026EC4 File Offset: 0x000250C4
		public EquipmentElement EquipmentElement { get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x00026ECC File Offset: 0x000250CC
		public MPArmoryCosmeticsVM.ClothingCategory ClothingCategory { get; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00026ED4 File Offset: 0x000250D4
		public ClothingCosmeticElement ClothingCosmeticElement { get; }

		// Token: 0x06000C84 RID: 3204 RVA: 0x00026EDC File Offset: 0x000250DC
		public MPArmoryCosmeticClothingItemVM(CosmeticElement cosmetic, string cosmeticID) : base(cosmetic, cosmeticID, CosmeticsManager.CosmeticType.Clothing)
		{
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(cosmetic.Id);
			this.EquipmentElement = new EquipmentElement(@object, null, null, false);
			base.Icon = new ItemImageIdentifierVM(@object, "");
			this.ClothingCategory = this.GetCosmeticCategory();
			this.ClothingCosmeticElement = (cosmetic as ClothingCosmeticElement);
			base.ItemType = (int)this.EquipmentElement.Item.ItemType;
			this.RefreshValues();
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00026F5C File Offset: 0x0002515C
		public override void RefreshValues()
		{
			base.RefreshValues();
			ItemObject item = this.EquipmentElement.Item;
			base.Name = ((item != null) ? item.Name.ToString() : null);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00026F94 File Offset: 0x00025194
		private MPArmoryCosmeticsVM.ClothingCategory GetCosmeticCategory()
		{
			ItemObject.ItemTypeEnum type = this.EquipmentElement.Item.Type;
			switch (type)
			{
			case ItemObject.ItemTypeEnum.HeadArmor:
				return MPArmoryCosmeticsVM.ClothingCategory.HeadArmor;
			case ItemObject.ItemTypeEnum.BodyArmor:
				return MPArmoryCosmeticsVM.ClothingCategory.BodyArmor;
			case ItemObject.ItemTypeEnum.LegArmor:
				return MPArmoryCosmeticsVM.ClothingCategory.LegArmor;
			case ItemObject.ItemTypeEnum.HandArmor:
				return MPArmoryCosmeticsVM.ClothingCategory.HandArmor;
			default:
				if (type != ItemObject.ItemTypeEnum.Cape)
				{
					return MPArmoryCosmeticsVM.ClothingCategory.Invalid;
				}
				return MPArmoryCosmeticsVM.ClothingCategory.Cape;
			}
		}
	}
}
