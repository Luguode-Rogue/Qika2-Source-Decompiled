using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000031 RID: 49
	[ApplicationInterfaceBase]
	internal interface ITableauView
	{
		// Token: 0x0600053C RID: 1340
		[EngineMethod("create_tableau_view", false, null, false)]
		TableauView CreateTableauView(string viewName);

		// Token: 0x0600053D RID: 1341
		[EngineMethod("set_sort_meshes", false, null, false)]
		void SetSortingEnabled(UIntPtr pointer, bool value);

		// Token: 0x0600053E RID: 1342
		[EngineMethod("set_continous_rendering", false, null, false)]
		void SetContinousRendering(UIntPtr pointer, bool value);

		// Token: 0x0600053F RID: 1343
		[EngineMethod("set_do_not_render_this_frame", false, null, false)]
		void SetDoNotRenderThisFrame(UIntPtr pointer, bool value);

		// Token: 0x06000540 RID: 1344
		[EngineMethod("set_delete_after_rendering", false, null, false)]
		void SetDeleteAfterRendering(UIntPtr pointer, bool value);
	}
}
