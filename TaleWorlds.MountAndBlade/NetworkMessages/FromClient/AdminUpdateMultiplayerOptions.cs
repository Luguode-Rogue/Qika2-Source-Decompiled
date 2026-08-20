using System;
using System.Collections.Generic;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromClient
{
	// Token: 0x02000015 RID: 21
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromClient)]
	public sealed class AdminUpdateMultiplayerOptions : GameNetworkMessage
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002C9A File Offset: 0x00000E9A
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00002CA2 File Offset: 0x00000EA2
		public List<AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo> Options { get; private set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002CAB File Offset: 0x00000EAB
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002CB3 File Offset: 0x00000EB3
		public int OptionCount { get; private set; }

		// Token: 0x06000093 RID: 147 RVA: 0x00002CBC File Offset: 0x00000EBC
		public AdminUpdateMultiplayerOptions()
		{
			this.Options = new List<AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo>();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002CCF File Offset: 0x00000ECF
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Administration;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002CD7 File Offset: 0x00000ED7
		protected override string OnGetLogFormat()
		{
			return "Admin requesting update multiplayer options on server";
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002CE0 File Offset: 0x00000EE0
		protected override bool OnRead()
		{
			bool result = true;
			this.OptionCount = GameNetworkMessage.ReadIntFromPacket(new CompressionInfo.Integer(0, 43, true), ref result);
			for (int i = 0; i < this.OptionCount; i++)
			{
				AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo item = this.ReadOptionInfoFromPacket(ref result);
				this.Options.Add(item);
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002D2C File Offset: 0x00000F2C
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.Options.Count, new CompressionInfo.Integer(0, 43, true));
			for (int i = 0; i < this.Options.Count; i++)
			{
				this.WriteOptionInfoToPacket(this.Options[i]);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002D7C File Offset: 0x00000F7C
		public void AddMultiplayerOption(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOptionsAccessMode accessMode, bool value)
		{
			AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo adminMultiplayerOptionInfo = new AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo(optionType, accessMode);
			adminMultiplayerOptionInfo.SetValue(value);
			this.Options.Add(adminMultiplayerOptionInfo);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002DA4 File Offset: 0x00000FA4
		public void AddMultiplayerOption(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOptionsAccessMode accessMode, int value)
		{
			AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo adminMultiplayerOptionInfo = new AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo(optionType, accessMode);
			adminMultiplayerOptionInfo.SetValue(value);
			this.Options.Add(adminMultiplayerOptionInfo);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002DCC File Offset: 0x00000FCC
		public void AddMultiplayerOption(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOptionsAccessMode accessMode, string value)
		{
			AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo adminMultiplayerOptionInfo = new AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo(optionType, accessMode);
			adminMultiplayerOptionInfo.SetValue(value);
			this.Options.Add(adminMultiplayerOptionInfo);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002DF4 File Offset: 0x00000FF4
		private AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo ReadOptionInfoFromPacket(ref bool bufferReadValid)
		{
			int optionType = GameNetworkMessage.ReadIntFromPacket(new CompressionInfo.Integer(0, 43, true), ref bufferReadValid);
			MultiplayerOptions.MultiplayerOptionsAccessMode accessMode = (MultiplayerOptions.MultiplayerOptionsAccessMode)GameNetworkMessage.ReadIntFromPacket(new CompressionInfo.Integer(0, 3, true), ref bufferReadValid);
			AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo adminMultiplayerOptionInfo = new AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo((MultiplayerOptions.OptionType)optionType, accessMode);
			MultiplayerOptionsProperty optionProperty = ((MultiplayerOptions.OptionType)optionType).GetOptionProperty();
			switch (optionProperty.OptionValueType)
			{
			case MultiplayerOptions.OptionValueType.Bool:
			{
				bool value = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				adminMultiplayerOptionInfo.SetValue(value);
				break;
			}
			case MultiplayerOptions.OptionValueType.Integer:
			case MultiplayerOptions.OptionValueType.Enum:
			{
				int value2 = GameNetworkMessage.ReadIntFromPacket(new CompressionInfo.Integer(optionProperty.BoundsMin, optionProperty.BoundsMax, true), ref bufferReadValid);
				adminMultiplayerOptionInfo.SetValue(value2);
				break;
			}
			case MultiplayerOptions.OptionValueType.String:
			{
				string value3 = GameNetworkMessage.ReadStringFromPacket(ref bufferReadValid);
				adminMultiplayerOptionInfo.SetValue(value3);
				break;
			}
			}
			return adminMultiplayerOptionInfo;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002E94 File Offset: 0x00001094
		private void WriteOptionInfoToPacket(AdminUpdateMultiplayerOptions.AdminMultiplayerOptionInfo optionInfo)
		{
			GameNetworkMessage.WriteIntToPacket((int)optionInfo.OptionType, new CompressionInfo.Integer(0, 43, true));
			GameNetworkMessage.WriteIntToPacket((int)optionInfo.AccessMode, new CompressionInfo.Integer(0, 3, true));
			MultiplayerOptionsProperty optionProperty = optionInfo.OptionType.GetOptionProperty();
			switch (optionProperty.OptionValueType)
			{
			case MultiplayerOptions.OptionValueType.Bool:
				GameNetworkMessage.WriteBoolToPacket(optionInfo.BoolValue);
				return;
			case MultiplayerOptions.OptionValueType.Integer:
			case MultiplayerOptions.OptionValueType.Enum:
				GameNetworkMessage.WriteIntToPacket(optionInfo.IntValue, new CompressionInfo.Integer(optionProperty.BoundsMin, optionProperty.BoundsMax, true));
				return;
			case MultiplayerOptions.OptionValueType.String:
				GameNetworkMessage.WriteStringToPacket(optionInfo.StringValue);
				return;
			default:
				return;
			}
		}

		// Token: 0x0200040B RID: 1035
		public class AdminMultiplayerOptionInfo
		{
			// Token: 0x17000A25 RID: 2597
			// (get) Token: 0x06003858 RID: 14424 RVA: 0x000E8380 File Offset: 0x000E6580
			public MultiplayerOptions.OptionType OptionType { get; }

			// Token: 0x17000A26 RID: 2598
			// (get) Token: 0x06003859 RID: 14425 RVA: 0x000E8388 File Offset: 0x000E6588
			public MultiplayerOptions.MultiplayerOptionsAccessMode AccessMode { get; }

			// Token: 0x17000A27 RID: 2599
			// (get) Token: 0x0600385A RID: 14426 RVA: 0x000E8390 File Offset: 0x000E6590
			// (set) Token: 0x0600385B RID: 14427 RVA: 0x000E8398 File Offset: 0x000E6598
			public string StringValue { get; private set; }

			// Token: 0x17000A28 RID: 2600
			// (get) Token: 0x0600385C RID: 14428 RVA: 0x000E83A1 File Offset: 0x000E65A1
			// (set) Token: 0x0600385D RID: 14429 RVA: 0x000E83A9 File Offset: 0x000E65A9
			public bool BoolValue { get; private set; }

			// Token: 0x17000A29 RID: 2601
			// (get) Token: 0x0600385E RID: 14430 RVA: 0x000E83B2 File Offset: 0x000E65B2
			// (set) Token: 0x0600385F RID: 14431 RVA: 0x000E83BA File Offset: 0x000E65BA
			public int IntValue { get; private set; }

			// Token: 0x06003860 RID: 14432 RVA: 0x000E83C3 File Offset: 0x000E65C3
			public AdminMultiplayerOptionInfo(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOptionsAccessMode accessMode)
			{
				this.OptionType = optionType;
				this.AccessMode = accessMode;
			}

			// Token: 0x06003861 RID: 14433 RVA: 0x000E83D9 File Offset: 0x000E65D9
			internal void SetValue(string value)
			{
				this.StringValue = value;
			}

			// Token: 0x06003862 RID: 14434 RVA: 0x000E83E2 File Offset: 0x000E65E2
			internal void SetValue(bool value)
			{
				this.BoolValue = value;
			}

			// Token: 0x06003863 RID: 14435 RVA: 0x000E83EB File Offset: 0x000E65EB
			internal void SetValue(int value)
			{
				this.IntValue = value;
			}
		}
	}
}
