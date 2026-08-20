using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B9 RID: 441
	[ScriptingInterfaceBase]
	internal interface IMBWindowManager
	{
		// Token: 0x0600190D RID: 6413
		[EngineMethod("erase_message_lines", false, null, false)]
		void EraseMessageLines();

		// Token: 0x0600190E RID: 6414
		[EngineMethod("world_to_screen", false, null, true)]
		float WorldToScreen(UIntPtr cameraPointer, Vec3 worldSpacePosition, ref float screenX, ref float screenY, ref float w);

		// Token: 0x0600190F RID: 6415
		[EngineMethod("world_to_screen_with_fixed_z", false, null, false)]
		float WorldToScreenWithFixedZ(UIntPtr cameraPointer, Vec3 cameraPosition, Vec3 worldSpacePosition, ref float screenX, ref float screenY, ref float w);

		// Token: 0x06001910 RID: 6416
		[EngineMethod("dont_change_cursor_pos", false, null, false)]
		void DontChangeCursorPos();

		// Token: 0x06001911 RID: 6417
		[EngineMethod("pre_display", false, null, false)]
		void PreDisplay();

		// Token: 0x06001912 RID: 6418
		[EngineMethod("screen_to_world", false, null, false)]
		void ScreenToWorld(UIntPtr pointer, float screenX, float screenY, float z, ref Vec3 worldSpacePosition);

		// Token: 0x06001913 RID: 6419
		[EngineMethod("get_screen_resolution", false, null, false)]
		Vec2 GetScreenResolution();
	}
}
