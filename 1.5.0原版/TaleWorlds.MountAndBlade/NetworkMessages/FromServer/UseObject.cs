using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D0 RID: 208
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class UseObject : GameNetworkMessage
	{
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x0000E833 File Offset: 0x0000CA33
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x0000E83B File Offset: 0x0000CA3B
		public int AgentIndex { get; private set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0000E844 File Offset: 0x0000CA44
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x0000E84C File Offset: 0x0000CA4C
		public MissionObjectId UsableGameObjectId { get; private set; }

		// Token: 0x0600088F RID: 2191 RVA: 0x0000E855 File Offset: 0x0000CA55
		public UseObject(int agentIndex, MissionObjectId usableGameObjectId)
		{
			this.AgentIndex = agentIndex;
			this.UsableGameObjectId = usableGameObjectId;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0000E86B File Offset: 0x0000CA6B
		public UseObject()
		{
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0000E874 File Offset: 0x0000CA74
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.UsableGameObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			return result;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0000E89E File Offset: 0x0000CA9E
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteMissionObjectIdToPacket((this.UsableGameObjectId.Id >= 0) ? this.UsableGameObjectId : MissionObjectId.Invalid);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0000E8CB File Offset: 0x0000CACB
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Agents | MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0000E8D4 File Offset: 0x0000CAD4
		protected override string OnGetLogFormat()
		{
			string text = "Use UsableMissionObject with ID: ";
			if (this.UsableGameObjectId != MissionObjectId.Invalid)
			{
				text += this.UsableGameObjectId;
			}
			else
			{
				text += "null";
			}
			text += " by Agent with name: ";
			if (this.AgentIndex >= 0)
			{
				text = text + "agent-index: " + this.AgentIndex;
			}
			else
			{
				text += "null";
			}
			return text;
		}
	}
}
