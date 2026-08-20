using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000289 RID: 649
	public interface ICustomReinforcementSpawnTimer
	{
		// Token: 0x06002468 RID: 9320
		bool Check(BattleSideEnum side);

		// Token: 0x06002469 RID: 9321
		void ResetTimer(BattleSideEnum side);
	}
}
