using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000234 RID: 564
	public sealed class MapNotificationHotKeyCategory : GameKeyContext
	{
		// Token: 0x06002134 RID: 8500 RVA: 0x00075F4F File Offset: 0x0007414F
		public MapNotificationHotKeyCategory() : base("MapNotificationHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x00075F65 File Offset: 0x00074165
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("RemoveNotification", "MapNotificationHotKeyCategory", InputKey.ControllerRUp, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x04000C75 RID: 3189
		public const string CategoryId = "MapNotificationHotKeyCategory";

		// Token: 0x04000C76 RID: 3190
		public const string RemoveNotification = "RemoveNotification";
	}
}
