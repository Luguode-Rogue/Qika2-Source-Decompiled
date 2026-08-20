using System;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticItem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticCategory
{
	// Token: 0x02000083 RID: 131
	public class MPArmoryTauntCosmeticCategoryVM : MPArmoryCosmeticCategoryBaseVM
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000D07 RID: 3335 RVA: 0x00028370 File Offset: 0x00026570
		// (remove) Token: 0x06000D08 RID: 3336 RVA: 0x000283A4 File Offset: 0x000265A4
		public static event Action<MPArmoryTauntCosmeticCategoryVM> OnSelected;

		// Token: 0x06000D09 RID: 3337 RVA: 0x000283D7 File Offset: 0x000265D7
		public MPArmoryTauntCosmeticCategoryVM(MPArmoryCosmeticsVM.TauntCategoryFlag tauntCategory) : base(CosmeticsManager.CosmeticType.Taunt)
		{
			this.TauntCategory = tauntCategory;
			base.CosmeticCategoryName = tauntCategory.ToString();
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x000283FA File Offset: 0x000265FA
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.AvailableCosmetics.ApplyActionOnAllItems(delegate(MPArmoryCosmeticItemBaseVM c)
			{
				c.RefreshValues();
			});
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0002842C File Offset: 0x0002662C
		protected override void ExecuteSelectCategory()
		{
			Action<MPArmoryTauntCosmeticCategoryVM> onSelected = MPArmoryTauntCosmeticCategoryVM.OnSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x040005E6 RID: 1510
		public readonly MPArmoryCosmeticsVM.TauntCategoryFlag TauntCategory;
	}
}
