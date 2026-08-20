using System;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000020 RID: 32
	public class NavalCustomBattlePlayerSideItemVM : SelectorItemVM
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00009112 File Offset: 0x00007312
		// (set) Token: 0x060001ED RID: 493 RVA: 0x0000911A File Offset: 0x0000731A
		public NavalCustomBattlePlayerSide PlayerSide { get; private set; }

		// Token: 0x060001EE RID: 494 RVA: 0x00009123 File Offset: 0x00007323
		public NavalCustomBattlePlayerSideItemVM(string playerSideName, NavalCustomBattlePlayerSide playerSide) : base(playerSideName)
		{
			this.PlayerSide = playerSide;
		}
	}
}
