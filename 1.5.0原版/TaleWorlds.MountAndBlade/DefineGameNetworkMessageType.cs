using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F1 RID: 753
	[AttributeUsage(AttributeTargets.Class)]
	internal sealed class DefineGameNetworkMessageType : Attribute
	{
		// Token: 0x06002B4A RID: 11082 RVA: 0x000A729C File Offset: 0x000A549C
		public DefineGameNetworkMessageType(GameNetworkMessageSendType sendType)
		{
			this.SendType = sendType;
		}

		// Token: 0x040010E7 RID: 4327
		public readonly GameNetworkMessageSendType SendType;
	}
}
