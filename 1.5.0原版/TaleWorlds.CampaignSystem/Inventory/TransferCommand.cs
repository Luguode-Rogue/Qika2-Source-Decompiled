using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Inventory
{
	// Token: 0x020000E0 RID: 224
	public struct TransferCommand
	{
		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000641A8 File Offset: 0x000623A8
		public Equipment FromSideEquipment
		{
			get
			{
				switch (this.FromSide)
				{
				case InventoryLogic.InventorySide.CivilianEquipment:
				{
					CharacterObject character = this.Character;
					if (character == null)
					{
						return null;
					}
					return character.FirstCivilianEquipment;
				}
				case InventoryLogic.InventorySide.BattleEquipment:
				{
					CharacterObject character2 = this.Character;
					if (character2 == null)
					{
						return null;
					}
					return character2.FirstBattleEquipment;
				}
				case InventoryLogic.InventorySide.StealthEquipment:
				{
					CharacterObject character3 = this.Character;
					if (character3 == null)
					{
						return null;
					}
					return character3.FirstStealthEquipment;
				}
				default:
					return null;
				}
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x0006420C File Offset: 0x0006240C
		public Equipment ToSideEquipment
		{
			get
			{
				switch (this.ToSide)
				{
				case InventoryLogic.InventorySide.CivilianEquipment:
				{
					CharacterObject character = this.Character;
					if (character == null)
					{
						return null;
					}
					return character.FirstCivilianEquipment;
				}
				case InventoryLogic.InventorySide.BattleEquipment:
				{
					CharacterObject character2 = this.Character;
					if (character2 == null)
					{
						return null;
					}
					return character2.FirstBattleEquipment;
				}
				case InventoryLogic.InventorySide.StealthEquipment:
				{
					CharacterObject character3 = this.Character;
					if (character3 == null)
					{
						return null;
					}
					return character3.FirstStealthEquipment;
				}
				default:
					return null;
				}
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x0006426D File Offset: 0x0006246D
		// (set) Token: 0x06001585 RID: 5509 RVA: 0x00064275 File Offset: 0x00062475
		public InventoryLogic.InventorySide FromSide { get; private set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0006427E File Offset: 0x0006247E
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x00064286 File Offset: 0x00062486
		public InventoryLogic.InventorySide ToSide { get; private set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x0006428F File Offset: 0x0006248F
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x00064297 File Offset: 0x00062497
		public EquipmentIndex FromEquipmentIndex { get; private set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x000642A0 File Offset: 0x000624A0
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x000642A8 File Offset: 0x000624A8
		public EquipmentIndex ToEquipmentIndex { get; private set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x000642B1 File Offset: 0x000624B1
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x000642B9 File Offset: 0x000624B9
		public int Amount { get; private set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x000642C2 File Offset: 0x000624C2
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x000642CA File Offset: 0x000624CA
		public ItemRosterElement ElementToTransfer { get; private set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x000642D3 File Offset: 0x000624D3
		// (set) Token: 0x06001591 RID: 5521 RVA: 0x000642DB File Offset: 0x000624DB
		public CharacterObject Character { get; private set; }

		// Token: 0x06001592 RID: 5522 RVA: 0x000642E4 File Offset: 0x000624E4
		public static TransferCommand Transfer(int amount, InventoryLogic.InventorySide fromSide, InventoryLogic.InventorySide toSide, ItemRosterElement elementToTransfer, EquipmentIndex fromEquipmentIndex, EquipmentIndex toEquipmentIndex, CharacterObject character)
		{
			return new TransferCommand
			{
				FromSide = fromSide,
				ToSide = toSide,
				ElementToTransfer = elementToTransfer,
				FromEquipmentIndex = fromEquipmentIndex,
				ToEquipmentIndex = toEquipmentIndex,
				Character = character,
				Amount = amount
			};
		}
	}
}
