using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.CraftingSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200041B RID: 1051
	public interface ICraftingCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x0600431D RID: 17181
		IReadOnlyDictionary<Town, CraftingCampaignBehavior.CraftingOrderSlots> CraftingOrders { get; }

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x0600431E RID: 17182
		IReadOnlyCollection<WeaponDesign> CraftingHistory { get; }

		// Token: 0x0600431F RID: 17183
		void CompleteOrder(Town town, CraftingOrder craftingOrder, ItemObject craftedItem, Hero completerHero);

		// Token: 0x06004320 RID: 17184
		ItemModifier GetCurrentItemModifier();

		// Token: 0x06004321 RID: 17185
		void SetCurrentItemModifier(ItemModifier modifier);

		// Token: 0x06004322 RID: 17186
		void SetCraftedWeaponName(ItemObject craftedWeaponItem, TextObject name);

		// Token: 0x06004323 RID: 17187
		void GetOrderResult(CraftingOrder craftingOrder, ItemObject craftedItem, out bool isSucceed, out TextObject orderRemark, out TextObject orderResult, out int finalPrice);

		// Token: 0x06004324 RID: 17188
		int GetCraftingDifficulty(WeaponDesign weaponDesign);

		// Token: 0x06004325 RID: 17189
		int GetHeroCraftingStamina(Hero hero);

		// Token: 0x06004326 RID: 17190
		void SetHeroCraftingStamina(Hero hero, int value);

		// Token: 0x06004327 RID: 17191
		int GetMaxHeroCraftingStamina(Hero hero);

		// Token: 0x06004328 RID: 17192
		void DoRefinement(Hero hero, Crafting.RefiningFormula refineFormula);

		// Token: 0x06004329 RID: 17193
		void DoSmelting(Hero currentCraftingHero, EquipmentElement equipmentElement);

		// Token: 0x0600432A RID: 17194
		ItemObject CreateCraftedWeaponInFreeBuildMode(Hero hero, WeaponDesign weaponDesign, ItemModifier weaponModifier = null);

		// Token: 0x0600432B RID: 17195
		ItemObject CreateCraftedWeaponInCraftingOrderMode(Hero crafterHero, CraftingOrder craftingOrder, WeaponDesign weaponDesign);

		// Token: 0x0600432C RID: 17196
		bool IsOpened(CraftingPiece craftingPiece, CraftingTemplate craftingTemplate);

		// Token: 0x0600432D RID: 17197
		CraftingOrder CreateCustomOrderForHero(Hero orderOwner, float orderDifficulty = -1f, WeaponDesign weaponDesign = null, CraftingTemplate craftingTemplate = null);

		// Token: 0x0600432E RID: 17198
		void CancelCustomOrder(Town town, CraftingOrder craftingOrder);

		// Token: 0x0600432F RID: 17199
		Hero GetActiveCraftingHero();

		// Token: 0x06004330 RID: 17200
		void SetActiveCraftingHero(Hero hero);
	}
}
