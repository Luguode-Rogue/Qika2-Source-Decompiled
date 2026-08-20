using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade.GameKeyCategory
{
	// Token: 0x020003F5 RID: 1013
	public class OrderOfBattleHotKeyCategory : GameKeyContext
	{
		// Token: 0x060037C4 RID: 14276 RVA: 0x000E73E9 File Offset: 0x000E55E9
		public OrderOfBattleHotKeyCategory() : base("OrderOfBattleHotKeyCategory", 0, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x000E7400 File Offset: 0x000E5600
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.Escape),
				new Key(InputKey.ControllerRRight)
			};
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.Enter),
				new Key(InputKey.NumpadEnter),
				new Key(InputKey.ControllerRLeft)
			};
			List<Key> keys3 = new List<Key>
			{
				new Key(InputKey.ControllerRUp)
			};
			base.RegisterHotKey(new HotKey("Exit", "OrderOfBattleHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Confirm", "OrderOfBattleHotKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("AutoDeploy", "OrderOfBattleHotKeyCategory", keys3, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x040017F1 RID: 6129
		public const string CategoryId = "OrderOfBattleHotKeyCategory";

		// Token: 0x040017F2 RID: 6130
		public const string Confirm = "Confirm";

		// Token: 0x040017F3 RID: 6131
		public const string Exit = "Exit";

		// Token: 0x040017F4 RID: 6132
		public const string AutoDeploy = "AutoDeploy";
	}
}
