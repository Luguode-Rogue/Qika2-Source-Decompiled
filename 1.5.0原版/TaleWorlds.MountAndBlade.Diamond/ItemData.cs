using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000123 RID: 291
	public class ItemData
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00008378 File Offset: 0x00006578
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00008380 File Offset: 0x00006580
		public string TypeId { get; set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00008389 File Offset: 0x00006589
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x00008391 File Offset: 0x00006591
		public string ModifierId { get; set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0000839A File Offset: 0x0000659A
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x000083A2 File Offset: 0x000065A2
		public int? Index { get; set; }

		// Token: 0x0600067E RID: 1662 RVA: 0x000083AB File Offset: 0x000065AB
		public void CopyItemData(ItemData itemdata)
		{
			this.TypeId = itemdata.TypeId;
			this.ModifierId = itemdata.ModifierId;
			this.Index = itemdata.Index;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000083D1 File Offset: 0x000065D1
		private ItemType ItemType
		{
			get
			{
				return ItemList.GetItemTypeOf(this.TypeId);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000083E0 File Offset: 0x000065E0
		private static int GetInventoryItemTypeOfItem(ItemType itemType)
		{
			switch (itemType)
			{
			case ItemType.Horse:
				return 64;
			case ItemType.OneHandedWeapon:
				return 1;
			case ItemType.TwoHandedWeapon:
				return 1;
			case ItemType.Polearm:
				return 1;
			case ItemType.Arrows:
				return 1;
			case ItemType.Bolts:
				return 1;
			case ItemType.Shield:
				return 2;
			case ItemType.Bow:
				return 1;
			case ItemType.Crossbow:
				return 1;
			case ItemType.Thrown:
				return 1;
			case ItemType.Goods:
				return 256;
			case ItemType.HeadArmor:
				return 4;
			case ItemType.BodyArmor:
				return 8;
			case ItemType.LegArmor:
				return 16;
			case ItemType.HandArmor:
				return 32;
			case ItemType.Pistol:
				return 1;
			case ItemType.Musket:
				return 1;
			case ItemType.Bullets:
				return 1;
			case ItemType.Animal:
				return 1024;
			case ItemType.Book:
				return 512;
			case ItemType.Cape:
				return 2048;
			case ItemType.HorseHarness:
				return 128;
			}
			return 0;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00008497 File Offset: 0x00006697
		public bool CanItemToEquipmentDragPossible(int equipmentIndex)
		{
			return ItemData.CanItemToEquipmentDragPossible(this.TypeId, equipmentIndex);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000084A8 File Offset: 0x000066A8
		public static bool CanItemToEquipmentDragPossible(string itemTypeId, int equipmentIndex)
		{
			InventoryItemType inventoryItemTypeOfItem = (InventoryItemType)ItemData.GetInventoryItemTypeOfItem(ItemList.GetItemTypeOf(itemTypeId));
			bool result = false;
			if (equipmentIndex == 0 || equipmentIndex == 1 || equipmentIndex == 2 || equipmentIndex == 3)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.Weapon || inventoryItemTypeOfItem == InventoryItemType.Shield);
			}
			else if (equipmentIndex == 5)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.HeadArmor);
			}
			else if (equipmentIndex == 6)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.BodyArmor);
			}
			else if (equipmentIndex == 7)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.LegArmor);
			}
			else if (equipmentIndex == 8)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.HandArmor);
			}
			else if (equipmentIndex == 9)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.Cape);
			}
			else if (equipmentIndex == 10)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.Horse);
			}
			else if (equipmentIndex == 11)
			{
				result = (inventoryItemTypeOfItem == InventoryItemType.HorseHarness);
			}
			return result;
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0000853C File Offset: 0x0000673C
		public int Price
		{
			get
			{
				return ItemData.GetPriceOf(this.TypeId, this.ModifierId);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0000854F File Offset: 0x0000674F
		public bool IsValid
		{
			get
			{
				return ItemData.IsItemValid(this.TypeId, this.ModifierId);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00008562 File Offset: 0x00006762
		public string ItemKey
		{
			get
			{
				return this.TypeId + "|" + this.ModifierId;
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0000857A File Offset: 0x0000677A
		public static int GetPriceOf(string itemId, string modifierId)
		{
			return ItemList.GetPriceOf(itemId, modifierId);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00008583 File Offset: 0x00006783
		public static bool IsItemValid(string itemId, string modifierId)
		{
			return ItemList.IsItemValid(itemId, modifierId);
		}
	}
}
