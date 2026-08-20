using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D8 RID: 216
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class NotificationMessage : GameNetworkMessage
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0000ED67 File Offset: 0x0000CF67
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0000ED6F File Offset: 0x0000CF6F
		public int Message { get; private set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0000ED78 File Offset: 0x0000CF78
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0000ED80 File Offset: 0x0000CF80
		public int ParameterOne { get; private set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0000ED89 File Offset: 0x0000CF89
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x0000ED91 File Offset: 0x0000CF91
		public int ParameterTwo { get; private set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0000ED9A File Offset: 0x0000CF9A
		private bool HasParameterOne
		{
			get
			{
				return this.ParameterOne != -1;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x0000EDA8 File Offset: 0x0000CFA8
		private bool HasParameterTwo
		{
			get
			{
				return this.ParameterOne != -1;
			}
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0000EDB6 File Offset: 0x0000CFB6
		public NotificationMessage(int message, int param1, int param2)
		{
			this.Message = message;
			this.ParameterOne = param1;
			this.ParameterTwo = param2;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0000EDD3 File Offset: 0x0000CFD3
		public NotificationMessage()
		{
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0000EDDC File Offset: 0x0000CFDC
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.Message, CompressionMission.MultiplayerNotificationCompressionInfo);
			GameNetworkMessage.WriteBoolToPacket(this.HasParameterOne);
			if (this.HasParameterOne)
			{
				GameNetworkMessage.WriteIntToPacket(this.ParameterOne, CompressionMission.MultiplayerNotificationParameterCompressionInfo);
				GameNetworkMessage.WriteBoolToPacket(this.HasParameterTwo);
				if (this.HasParameterTwo)
				{
					GameNetworkMessage.WriteIntToPacket(this.ParameterTwo, CompressionMission.MultiplayerNotificationParameterCompressionInfo);
				}
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0000EE40 File Offset: 0x0000D040
		protected override bool OnRead()
		{
			bool result = true;
			this.ParameterOne = (this.ParameterTwo = -1);
			this.Message = GameNetworkMessage.ReadIntFromPacket(CompressionMission.MultiplayerNotificationCompressionInfo, ref result);
			if (GameNetworkMessage.ReadBoolFromPacket(ref result))
			{
				this.ParameterOne = GameNetworkMessage.ReadIntFromPacket(CompressionMission.MultiplayerNotificationParameterCompressionInfo, ref result);
				if (GameNetworkMessage.ReadBoolFromPacket(ref result))
				{
					this.ParameterTwo = GameNetworkMessage.ReadIntFromPacket(CompressionMission.MultiplayerNotificationParameterCompressionInfo, ref result);
				}
			}
			return result;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0000EEA8 File Offset: 0x0000D0A8
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Messaging;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0000EEAC File Offset: 0x0000D0AC
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Receiving message: ",
				this.Message,
				this.HasParameterOne ? (" With first parameter: " + this.ParameterOne) : "",
				this.HasParameterTwo ? (" and second parameter: " + this.ParameterTwo) : ""
			});
		}
	}
}
