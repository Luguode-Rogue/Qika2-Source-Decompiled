using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D3 RID: 211
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.DebugFromServer)]
	internal sealed class DebugAgentScaleOnNetworkTest : GameNetworkMessage
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0000EB3E File Offset: 0x0000CD3E
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0000EB46 File Offset: 0x0000CD46
		internal int AgentToTestIndex { get; private set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0000EB4F File Offset: 0x0000CD4F
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x0000EB57 File Offset: 0x0000CD57
		internal float ScaleToTest { get; private set; }

		// Token: 0x060008AF RID: 2223 RVA: 0x0000EB60 File Offset: 0x0000CD60
		public DebugAgentScaleOnNetworkTest()
		{
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0000EB68 File Offset: 0x0000CD68
		internal DebugAgentScaleOnNetworkTest(int agentToTestIndex, float scale)
		{
			this.AgentToTestIndex = agentToTestIndex;
			this.ScaleToTest = scale;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0000EB80 File Offset: 0x0000CD80
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentToTestIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.ScaleToTest = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.DebugScaleValueCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0000EBAF File Offset: 0x0000CDAF
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentToTestIndex);
			GameNetworkMessage.WriteFloatToPacket(this.ScaleToTest, CompressionMission.DebugScaleValueCompressionInfo);
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.AgentsDetailed;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		protected override string OnGetLogFormat()
		{
			return "DebugAgentScaleOnNetworkTest";
		}
	}
}
