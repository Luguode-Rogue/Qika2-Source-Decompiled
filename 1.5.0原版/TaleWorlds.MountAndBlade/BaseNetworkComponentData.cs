using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F6 RID: 758
	public class BaseNetworkComponentData : UdpNetworkComponent
	{
		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x000A92DA File Offset: 0x000A74DA
		// (set) Token: 0x06002BCA RID: 11210 RVA: 0x000A92E2 File Offset: 0x000A74E2
		public int CurrentBattleIndex { get; private set; }

		// Token: 0x06002BCB RID: 11211 RVA: 0x000A92EB File Offset: 0x000A74EB
		public void UpdateCurrentBattleIndex(int currentBattleIndex)
		{
			this.CurrentBattleIndex = currentBattleIndex;
		}

		// Token: 0x04001100 RID: 4352
		public const float MaxIntermissionStateTime = 240f;
	}
}
