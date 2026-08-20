using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200011E RID: 286
	public interface IBadgeComponent
	{
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000663 RID: 1635
		Dictionary<ValueTuple<PlayerId, string, string>, int> DataDictionary { get; }

		// Token: 0x06000664 RID: 1636
		void OnPlayerJoin(PlayerData playerData);

		// Token: 0x06000665 RID: 1637
		void OnStartingNextBattle();
	}
}
