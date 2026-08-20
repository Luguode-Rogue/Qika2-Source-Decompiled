using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000007 RID: 7
	// (Invoke) Token: 0x0600002E RID: 46
	public delegate void ClientMessageHandler<TMessage>(TMessage message) where TMessage : Message;
}
