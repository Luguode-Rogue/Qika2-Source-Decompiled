using System;
using TaleWorlds.Core;

namespace NavalDLC
{
	// Token: 0x02000023 RID: 35
	public class NavalItemCategories
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009EDB File Offset: 0x000080DB
		private static NavalItemCategories Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalItemCategories;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00009EE7 File Offset: 0x000080E7
		public static ItemCategory WalrusTusk
		{
			get
			{
				return NavalItemCategories.Instance._itemCategoryWalrusTusk;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009EF3 File Offset: 0x000080F3
		public static ItemCategory WhaleOil
		{
			get
			{
				return NavalItemCategories.Instance._itemCategoryWhaleOil;
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00009EFF File Offset: 0x000080FF
		public NavalItemCategories()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009F13 File Offset: 0x00008113
		private static ItemCategory Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory(stringId));
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009F2A File Offset: 0x0000812A
		private void RegisterAll()
		{
			this._itemCategoryWalrusTusk = NavalItemCategories.Create("walrus_tusk");
			this._itemCategoryWhaleOil = NavalItemCategories.Create("whale_oil");
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00009F4C File Offset: 0x0000814C
		private void InitializeAll()
		{
			this._itemCategoryWalrusTusk.InitializeObject(true, 10, 38, ItemCategory.Property.BonusToProsperity, null, 0f, false, true);
			this._itemCategoryWhaleOil.InitializeObject(true, 10, 38, ItemCategory.Property.BonusToProsperity, null, 0f, false, true);
		}

		// Token: 0x040000A4 RID: 164
		private ItemCategory _itemCategoryWalrusTusk;

		// Token: 0x040000A5 RID: 165
		private ItemCategory _itemCategoryWhaleOil;
	}
}
