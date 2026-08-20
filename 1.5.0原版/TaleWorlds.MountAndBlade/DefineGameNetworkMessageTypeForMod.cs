using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F0 RID: 752
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefineGameNetworkMessageTypeForMod : Attribute
	{
		// Token: 0x06002B49 RID: 11081 RVA: 0x000A728D File Offset: 0x000A548D
		public DefineGameNetworkMessageTypeForMod(GameNetworkMessageSendType sendType)
		{
			this.SendType = sendType;
		}

		// Token: 0x040010E6 RID: 4326
		public readonly GameNetworkMessageSendType SendType;
	}
}
