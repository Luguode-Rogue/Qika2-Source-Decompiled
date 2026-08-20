using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000111 RID: 273
	[Serializable]
	public class CosmeticItemInfo
	{
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00007432 File Offset: 0x00005632
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0000743A File Offset: 0x0000563A
		public string TroopId { get; set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00007443 File Offset: 0x00005643
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0000744B File Offset: 0x0000564B
		public string CosmeticIndex { get; set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00007454 File Offset: 0x00005654
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0000745C File Offset: 0x0000565C
		public bool IsEquipped { get; set; }

		// Token: 0x060005E0 RID: 1504 RVA: 0x00007465 File Offset: 0x00005665
		public CosmeticItemInfo()
		{
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0000746D File Offset: 0x0000566D
		public CosmeticItemInfo(string troopId, string cosmeticIndex, bool isEquipped)
		{
			this.TroopId = troopId;
			this.CosmeticIndex = cosmeticIndex;
			this.IsEquipped = isEquipped;
		}
	}
}
