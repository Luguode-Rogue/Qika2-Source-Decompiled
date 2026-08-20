using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C1 RID: 193
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetWieldedItemIndex : GameNetworkMessage
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0000D57A File Offset: 0x0000B77A
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x0000D582 File Offset: 0x0000B782
		public int AgentIndex { get; private set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0000D58B File Offset: 0x0000B78B
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0000D593 File Offset: 0x0000B793
		public bool IsLeftHand { get; private set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0000D59C File Offset: 0x0000B79C
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
		public bool IsWieldedInstantly { get; private set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0000D5AD File Offset: 0x0000B7AD
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x0000D5B5 File Offset: 0x0000B7B5
		public bool IsWieldedOnSpawn { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0000D5BE File Offset: 0x0000B7BE
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x0000D5C6 File Offset: 0x0000B7C6
		public EquipmentIndex WieldedItemIndex { get; private set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x0000D5CF File Offset: 0x0000B7CF
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x0000D5D7 File Offset: 0x0000B7D7
		public int MainHandCurrentUsageIndex { get; private set; }

		// Token: 0x060007D1 RID: 2001 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		public SetWieldedItemIndex(int agentIndex, bool isLeftHand, bool isWieldedInstantly, bool isWieldedOnSpawn, EquipmentIndex wieldedItemIndex, int mainHandCurUsageIndex)
		{
			this.AgentIndex = agentIndex;
			this.IsLeftHand = isLeftHand;
			this.IsWieldedInstantly = isWieldedInstantly;
			this.IsWieldedOnSpawn = isWieldedOnSpawn;
			this.WieldedItemIndex = wieldedItemIndex;
			this.MainHandCurrentUsageIndex = mainHandCurUsageIndex;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0000D615 File Offset: 0x0000B815
		public SetWieldedItemIndex()
		{
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0000D620 File Offset: 0x0000B820
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.IsLeftHand = GameNetworkMessage.ReadBoolFromPacket(ref result);
			this.IsWieldedInstantly = GameNetworkMessage.ReadBoolFromPacket(ref result);
			this.IsWieldedOnSpawn = GameNetworkMessage.ReadBoolFromPacket(ref result);
			this.WieldedItemIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.WieldSlotCompressionInfo, ref result);
			this.MainHandCurrentUsageIndex = GameNetworkMessage.ReadIntFromPacket(CompressionMission.WeaponUsageIndexCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0000D688 File Offset: 0x0000B888
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteBoolToPacket(this.IsLeftHand);
			GameNetworkMessage.WriteBoolToPacket(this.IsWieldedInstantly);
			GameNetworkMessage.WriteBoolToPacket(this.IsWieldedOnSpawn);
			GameNetworkMessage.WriteIntToPacket((int)this.WieldedItemIndex, CompressionMission.WieldSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.MainHandCurrentUsageIndex, CompressionMission.WeaponUsageIndexCompressionInfo);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0000D6E1 File Offset: 0x0000B8E1
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.EquipmentDetailed;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0000D6E6 File Offset: 0x0000B8E6
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Wielded Item Index to: ",
				this.WieldedItemIndex,
				" on Agent with agent-index: ",
				this.AgentIndex
			});
		}
	}
}
