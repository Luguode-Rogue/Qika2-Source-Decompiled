using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C8 RID: 200
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class StopUsingObject : GameNetworkMessage
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x0000E036 File Offset: 0x0000C236
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x0000E03E File Offset: 0x0000C23E
		public int AgentIndex { get; private set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x0000E047 File Offset: 0x0000C247
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x0000E04F File Offset: 0x0000C24F
		public bool IsSuccessful { get; private set; }

		// Token: 0x06000835 RID: 2101 RVA: 0x0000E058 File Offset: 0x0000C258
		public StopUsingObject(int agentIndex, bool isSuccessful)
		{
			this.AgentIndex = agentIndex;
			this.IsSuccessful = isSuccessful;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0000E06E File Offset: 0x0000C26E
		public StopUsingObject()
		{
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0000E078 File Offset: 0x0000C278
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.IsSuccessful = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0000E0A2 File Offset: 0x0000C2A2
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteBoolToPacket(this.IsSuccessful);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0000E0BA File Offset: 0x0000C2BA
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.AgentsDetailed | MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0000E0C2 File Offset: 0x0000C2C2
		protected override string OnGetLogFormat()
		{
			return "Stop using Object on Agent with agent-index: " + this.AgentIndex;
		}
	}
}
