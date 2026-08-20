using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D1 RID: 209
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class WarmupStateChange : GameNetworkMessage
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0000E954 File Offset: 0x0000CB54
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x0000E95C File Offset: 0x0000CB5C
		public MultiplayerWarmupComponent.WarmupStates WarmupState { get; private set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0000E965 File Offset: 0x0000CB65
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x0000E96D File Offset: 0x0000CB6D
		public float StateStartTimeInSeconds { get; private set; }

		// Token: 0x06000899 RID: 2201 RVA: 0x0000E976 File Offset: 0x0000CB76
		public WarmupStateChange(MultiplayerWarmupComponent.WarmupStates warmupState, long stateStartTimeInTicks)
		{
			this.WarmupState = warmupState;
			this.StateStartTimeInSeconds = (float)stateStartTimeInTicks / 10000000f;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0000E993 File Offset: 0x0000CB93
		public WarmupStateChange()
		{
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0000E99B File Offset: 0x0000CB9B
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket((int)this.WarmupState, CompressionMission.MissionRoundStateCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.StateStartTimeInSeconds, CompressionMatchmaker.MissionTimeCompressionInfo);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0000E9C0 File Offset: 0x0000CBC0
		protected override bool OnRead()
		{
			bool result = true;
			this.WarmupState = (MultiplayerWarmupComponent.WarmupStates)GameNetworkMessage.ReadIntFromPacket(CompressionMission.MissionRoundStateCompressionInfo, ref result);
			this.StateStartTimeInSeconds = GameNetworkMessage.ReadFloatFromPacket(CompressionMatchmaker.MissionTimeCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0000E9F4 File Offset: 0x0000CBF4
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionDetailed;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0000E9FC File Offset: 0x0000CBFC
		protected override string OnGetLogFormat()
		{
			return "Warmup state set to " + this.WarmupState;
		}
	}
}
