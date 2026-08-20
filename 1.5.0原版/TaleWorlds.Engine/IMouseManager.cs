using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000037 RID: 55
	[ApplicationInterfaceBase]
	internal interface IMouseManager
	{
		// Token: 0x0600057B RID: 1403
		[EngineMethod("activate_mouse_cursor", false, null, false)]
		void ActivateMouseCursor(int id);

		// Token: 0x0600057C RID: 1404
		[EngineMethod("set_mouse_cursor", false, null, false)]
		void SetMouseCursor(int id, string mousePath);

		// Token: 0x0600057D RID: 1405
		[EngineMethod("show_cursor", false, null, false)]
		void ShowCursor(bool show);

		// Token: 0x0600057E RID: 1406
		[EngineMethod("lock_cursor_at_current_pos", false, null, false)]
		void LockCursorAtCurrentPosition(bool lockCursor);

		// Token: 0x0600057F RID: 1407
		[EngineMethod("lock_cursor_at_position", false, null, false)]
		void LockCursorAtPosition(float x, float y);

		// Token: 0x06000580 RID: 1408
		[EngineMethod("unlock_cursor", false, null, false)]
		void UnlockCursor();
	}
}
