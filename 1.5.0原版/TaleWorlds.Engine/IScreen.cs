using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200003D RID: 61
	[ApplicationInterfaceBase]
	internal interface IScreen
	{
		// Token: 0x06000645 RID: 1605
		[EngineMethod("get_real_screen_resolution_width", false, null, false)]
		float GetRealScreenResolutionWidth();

		// Token: 0x06000646 RID: 1606
		[EngineMethod("get_real_screen_resolution_height", false, null, false)]
		float GetRealScreenResolutionHeight();

		// Token: 0x06000647 RID: 1607
		[EngineMethod("get_desktop_width", false, null, false)]
		float GetDesktopWidth();

		// Token: 0x06000648 RID: 1608
		[EngineMethod("get_desktop_height", false, null, false)]
		float GetDesktopHeight();

		// Token: 0x06000649 RID: 1609
		[EngineMethod("get_aspect_ratio", false, null, false)]
		float GetAspectRatio();

		// Token: 0x0600064A RID: 1610
		[EngineMethod("get_mouse_visible", false, null, false)]
		bool GetMouseVisible();

		// Token: 0x0600064B RID: 1611
		[EngineMethod("set_mouse_visible", false, null, false)]
		void SetMouseVisible(bool value);

		// Token: 0x0600064C RID: 1612
		[EngineMethod("get_usable_area_percentages", false, null, false)]
		Vec2 GetUsableAreaPercentages();

		// Token: 0x0600064D RID: 1613
		[EngineMethod("is_enter_button_cross", false, null, false)]
		bool IsEnterButtonCross();
	}
}
