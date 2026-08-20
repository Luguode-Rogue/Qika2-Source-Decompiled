using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C2 RID: 194
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SpawnAttachedWeaponOnCorpse : GameNetworkMessage
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0000D71F File Offset: 0x0000B91F
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x0000D727 File Offset: 0x0000B927
		public int AgentIndex { get; private set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0000D730 File Offset: 0x0000B930
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x0000D738 File Offset: 0x0000B938
		public int AttachedIndex { get; private set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0000D741 File Offset: 0x0000B941
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0000D749 File Offset: 0x0000B949
		public int ForcedIndex { get; private set; }

		// Token: 0x060007DD RID: 2013 RVA: 0x0000D752 File Offset: 0x0000B952
		public SpawnAttachedWeaponOnCorpse(int agentIndex, int attachedIndex, int forcedIndex)
		{
			this.AgentIndex = agentIndex;
			this.AttachedIndex = attachedIndex;
			this.ForcedIndex = forcedIndex;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0000D76F File Offset: 0x0000B96F
		public SpawnAttachedWeaponOnCorpse()
		{
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0000D778 File Offset: 0x0000B978
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.AttachedIndex = GameNetworkMessage.ReadIntFromPacket(CompressionMission.WeaponAttachmentIndexCompressionInfo, ref result);
			this.ForcedIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.MissionObjectIDCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0000D7B9 File Offset: 0x0000B9B9
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket(this.AttachedIndex, CompressionMission.WeaponAttachmentIndexCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.ForcedIndex, CompressionBasic.MissionObjectIDCompressionInfo);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0000D7E6 File Offset: 0x0000B9E6
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Items;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0000D7EA File Offset: 0x0000B9EA
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"SpawnAttachedWeaponOnCorpse with agent-index: ",
				this.AgentIndex,
				", and with ID: ",
				this.ForcedIndex
			});
		}
	}
}
