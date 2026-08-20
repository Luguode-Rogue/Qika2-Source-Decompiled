using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000375 RID: 885
	public interface IOrderable
	{
		// Token: 0x060032C8 RID: 13000
		OrderType GetOrder(BattleSideEnum side);
	}
}
