using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000034 RID: 52
	[ApplicationInterfaceBase]
	internal interface IThumbnailCreatorView
	{
		// Token: 0x06000548 RID: 1352
		[EngineMethod("create_thumbnail_creator_view", false, null, false)]
		ThumbnailCreatorView CreateThumbnailCreatorView();

		// Token: 0x06000549 RID: 1353
		[EngineMethod("register_scene", false, null, false)]
		void RegisterScene(UIntPtr pointer, UIntPtr scene_ptr, bool use_postfx);

		// Token: 0x0600054A RID: 1354
		[EngineMethod("clear_requests", false, null, false)]
		void ClearRequests(UIntPtr pointer);

		// Token: 0x0600054B RID: 1355
		[EngineMethod("cancel_request", false, null, false)]
		void CancelRequest(UIntPtr pointer, string render_id);

		// Token: 0x0600054C RID: 1356
		[EngineMethod("register_cached_entity", false, null, false)]
		void RegisterCachedEntity(UIntPtr pointer, UIntPtr scene, UIntPtr entity_ptr, string cacheId);

		// Token: 0x0600054D RID: 1357
		[EngineMethod("unregister_cached_entity", false, null, false)]
		void UnregisterCachedEntity(UIntPtr pointer, string cacheId);

		// Token: 0x0600054E RID: 1358
		[EngineMethod("register_render_request", false, null, false)]
		void RegisterRenderRequest(UIntPtr pointer, ref ThumbnailRenderRequest request);

		// Token: 0x0600054F RID: 1359
		[EngineMethod("get_number_of_pending_requests", false, null, false)]
		int GetNumberOfPendingRequests(UIntPtr pointer);

		// Token: 0x06000550 RID: 1360
		[EngineMethod("is_memory_cleared", false, null, false)]
		bool IsMemoryCleared(UIntPtr pointer);
	}
}
