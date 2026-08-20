using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000225 RID: 549
	public sealed class ArmyManagementHotkeyCategory : GameKeyContext
	{
		// Token: 0x060020FD RID: 8445 RVA: 0x000746DF File Offset: 0x000728DF
		public ArmyManagementHotkeyCategory() : base("ArmyManagementHotkeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x000746F5 File Offset: 0x000728F5
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("RemoveParty", "ArmyManagementHotkeyCategory", InputKey.ControllerRBumper, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x04000B5D RID: 2909
		public const string CategoryId = "ArmyManagementHotkeyCategory";

		// Token: 0x04000B5E RID: 2910
		public const string RemoveParty = "RemoveParty";
	}
}
