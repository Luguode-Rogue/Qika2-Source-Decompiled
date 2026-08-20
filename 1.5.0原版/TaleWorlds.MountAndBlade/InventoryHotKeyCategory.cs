using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000232 RID: 562
	public sealed class InventoryHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600212C RID: 8492 RVA: 0x00075AD1 File Offset: 0x00073CD1
		public InventoryHotKeyCategory() : base("InventoryHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x00075AF3 File Offset: 0x00073CF3
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("SwitchAlternative", "InventoryHotKeyCategory", InputKey.LeftAlt, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x00075B0F File Offset: 0x00073D0F
		private void RegisterGameKeys()
		{
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x00075B11 File Offset: 0x00073D11
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000C56 RID: 3158
		public const string CategoryId = "InventoryHotKeyCategory";

		// Token: 0x04000C57 RID: 3159
		public const string SwitchAlternative = "SwitchAlternative";
	}
}
