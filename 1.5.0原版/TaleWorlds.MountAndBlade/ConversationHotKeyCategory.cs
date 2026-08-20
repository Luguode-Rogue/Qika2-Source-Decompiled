using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000229 RID: 553
	public sealed class ConversationHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600210B RID: 8459 RVA: 0x00074F83 File Offset: 0x00073183
		public ConversationHotKeyCategory() : base("ConversationHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x00074FA8 File Offset: 0x000731A8
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.Space),
				new Key(InputKey.Enter),
				new Key(InputKey.NumpadEnter)
			};
			base.RegisterHotKey(new HotKey("ContinueKey", "ConversationHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.LeftMouseButton),
				new Key(InputKey.ControllerRDown)
			};
			base.RegisterHotKey(new HotKey("ContinueClick", "ConversationHotKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x0007503D File Offset: 0x0007323D
		private void RegisterGameKeys()
		{
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x0007503F File Offset: 0x0007323F
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000B97 RID: 2967
		public const string CategoryId = "ConversationHotKeyCategory";

		// Token: 0x04000B98 RID: 2968
		public const string ContinueKey = "ContinueKey";

		// Token: 0x04000B99 RID: 2969
		public const string ContinueClick = "ContinueClick";
	}
}
