using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000396 RID: 918
	public struct WeaponInfo
	{
		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x060034F8 RID: 13560 RVA: 0x000DB44B File Offset: 0x000D964B
		// (set) Token: 0x060034F9 RID: 13561 RVA: 0x000DB453 File Offset: 0x000D9653
		public bool IsValid { get; private set; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x000DB45C File Offset: 0x000D965C
		// (set) Token: 0x060034FB RID: 13563 RVA: 0x000DB464 File Offset: 0x000D9664
		public bool IsMeleeWeapon { get; private set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x060034FC RID: 13564 RVA: 0x000DB46D File Offset: 0x000D966D
		// (set) Token: 0x060034FD RID: 13565 RVA: 0x000DB475 File Offset: 0x000D9675
		public bool IsRangedWeapon { get; private set; }

		// Token: 0x060034FE RID: 13566 RVA: 0x000DB47E File Offset: 0x000D967E
		public WeaponInfo(bool isValid, bool isMeleeWeapon, bool isRangedWeapon)
		{
			this.IsValid = isValid;
			this.IsMeleeWeapon = isMeleeWeapon;
			this.IsRangedWeapon = isRangedWeapon;
		}
	}
}
