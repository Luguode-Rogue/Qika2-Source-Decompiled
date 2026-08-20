using System;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.Engine
{
	// Token: 0x0200006D RID: 109
	public static class MouseManager
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x0000A662 File Offset: 0x00008862
		public static void ActivateMouseCursor(CursorType mouseId)
		{
			EngineApplicationInterface.IMouseManager.ActivateMouseCursor((int)mouseId);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0000A66F File Offset: 0x0000886F
		public static void SetMouseCursor(CursorType mouseId, string mousePath)
		{
			EngineApplicationInterface.IMouseManager.SetMouseCursor((int)mouseId, mousePath);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0000A67D File Offset: 0x0000887D
		public static void ShowCursor(bool show)
		{
			EngineApplicationInterface.IMouseManager.ShowCursor(show);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0000A68A File Offset: 0x0000888A
		public static void LockCursorAtCurrentPosition(bool lockCursor)
		{
			EngineApplicationInterface.IMouseManager.LockCursorAtCurrentPosition(lockCursor);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0000A697 File Offset: 0x00008897
		public static void LockCursorAtPosition(float x, float y)
		{
			EngineApplicationInterface.IMouseManager.LockCursorAtPosition(x, y);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0000A6A5 File Offset: 0x000088A5
		public static void UnlockCursor()
		{
			EngineApplicationInterface.IMouseManager.UnlockCursor();
		}
	}
}
