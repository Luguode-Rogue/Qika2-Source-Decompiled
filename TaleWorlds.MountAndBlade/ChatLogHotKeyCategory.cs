using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000227 RID: 551
	public sealed class ChatLogHotKeyCategory : GameKeyContext
	{
		// Token: 0x06002103 RID: 8451 RVA: 0x00074842 File Offset: 0x00072A42
		public ChatLogHotKeyCategory() : base("ChatLogHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x00074864 File Offset: 0x00072A64
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.Tab),
				new Key(InputKey.ControllerRUp)
			};
			List<Key> list = new List<Key>
			{
				new Key(InputKey.NumpadEnter)
			};
			list.Add(new Key(InputKey.ControllerLOption));
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.ControllerRLeft)
			};
			base.RegisterHotKey(new HotKey("CycleChatTypes", "ChatLogHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("FinalizeChatAlternative", "ChatLogHotKeyCategory", list, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("SendMessage", "ChatLogHotKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x0007491C File Offset: 0x00072B1C
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(6, "InitiateAllChat", "ChatLogHotKeyCategory", InputKey.T, GameKeyMainCategories.ChatCategory), true);
			base.RegisterGameKey(new GameKey(7, "InitiateTeamChat", "ChatLogHotKeyCategory", InputKey.Y, GameKeyMainCategories.ChatCategory), true);
			base.RegisterGameKey(new GameKey(8, "FinalizeChat", "ChatLogHotKeyCategory", InputKey.Enter, InputKey.ControllerLOption, GameKeyMainCategories.ChatCategory), true);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x00074988 File Offset: 0x00072B88
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000B64 RID: 2916
		public const string CategoryId = "ChatLogHotKeyCategory";

		// Token: 0x04000B65 RID: 2917
		public const int InitiateAllChat = 6;

		// Token: 0x04000B66 RID: 2918
		public const int InitiateTeamChat = 7;

		// Token: 0x04000B67 RID: 2919
		public const int FinalizeChat = 8;

		// Token: 0x04000B68 RID: 2920
		public const string CycleChatTypes = "CycleChatTypes";

		// Token: 0x04000B69 RID: 2921
		public const string FinalizeChatAlternative = "FinalizeChatAlternative";

		// Token: 0x04000B6A RID: 2922
		public const string SendMessage = "SendMessage";
	}
}
