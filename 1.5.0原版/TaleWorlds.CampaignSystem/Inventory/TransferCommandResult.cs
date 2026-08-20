using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Inventory
{
	// Token: 0x020000DF RID: 223
	public class TransferCommandResult
	{
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x000640A4 File Offset: 0x000622A4
		public Equipment ResultSideEquipment
		{
			get
			{
				switch (this.ResultSide)
				{
				case InventoryLogic.InventorySide.CivilianEquipment:
				{
					CharacterObject transferCharacter = this.TransferCharacter;
					if (transferCharacter == null)
					{
						return null;
					}
					return transferCharacter.FirstCivilianEquipment;
				}
				case InventoryLogic.InventorySide.BattleEquipment:
				{
					CharacterObject transferCharacter2 = this.TransferCharacter;
					if (transferCharacter2 == null)
					{
						return null;
					}
					return transferCharacter2.FirstBattleEquipment;
				}
				case InventoryLogic.InventorySide.StealthEquipment:
				{
					CharacterObject transferCharacter3 = this.TransferCharacter;
					if (transferCharacter3 == null)
					{
						return null;
					}
					return transferCharacter3.FirstStealthEquipment;
				}
				default:
					return null;
				}
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x00064105 File Offset: 0x00062305
		// (set) Token: 0x06001575 RID: 5493 RVA: 0x0006410D File Offset: 0x0006230D
		public CharacterObject TransferCharacter { get; private set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x00064116 File Offset: 0x00062316
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x0006411E File Offset: 0x0006231E
		public InventoryLogic.InventorySide ResultSide { get; private set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x00064127 File Offset: 0x00062327
		// (set) Token: 0x06001579 RID: 5497 RVA: 0x0006412F File Offset: 0x0006232F
		public ItemRosterElement EffectedItemRosterElement { get; private set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x00064138 File Offset: 0x00062338
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x00064140 File Offset: 0x00062340
		public int EffectedNumber { get; private set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x00064149 File Offset: 0x00062349
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x00064151 File Offset: 0x00062351
		public int FinalNumber { get; private set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x0006415A File Offset: 0x0006235A
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x00064162 File Offset: 0x00062362
		public EquipmentIndex EffectedEquipmentIndex { get; private set; }

		// Token: 0x06001580 RID: 5504 RVA: 0x0006416B File Offset: 0x0006236B
		public TransferCommandResult()
		{
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x00064173 File Offset: 0x00062373
		public TransferCommandResult(InventoryLogic.InventorySide resultSide, ItemRosterElement effectedItemRosterElement, int effectedNumber, int finalNumber, EquipmentIndex effectedEquipmentIndex, CharacterObject transferCharacter)
		{
			this.ResultSide = resultSide;
			this.EffectedItemRosterElement = effectedItemRosterElement;
			this.EffectedNumber = effectedNumber;
			this.FinalNumber = finalNumber;
			this.EffectedEquipmentIndex = effectedEquipmentIndex;
			this.TransferCharacter = transferCharacter;
		}
	}
}
