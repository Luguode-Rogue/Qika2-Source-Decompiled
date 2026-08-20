using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x02000093 RID: 147
	[EngineClass("rglThumbnail_creator_view")]
	public sealed class ThumbnailCreatorView : View
	{
		// Token: 0x06000D24 RID: 3364 RVA: 0x0000ED18 File Offset: 0x0000CF18
		internal ThumbnailCreatorView(UIntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0000ED21 File Offset: 0x0000CF21
		[EngineCallback(null, false)]
		internal static void OnThumbnailRenderComplete(string renderId, Texture renderTarget)
		{
			ThumbnailCreatorView.renderCallback(renderId, renderTarget);
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0000ED2F File Offset: 0x0000CF2F
		public static ThumbnailCreatorView CreateThumbnailCreatorView()
		{
			return EngineApplicationInterface.IThumbnailCreatorView.CreateThumbnailCreatorView();
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0000ED3B File Offset: 0x0000CF3B
		public void RegisterScene(Scene scene, bool usePostFx = true)
		{
			EngineApplicationInterface.IThumbnailCreatorView.RegisterScene(base.Pointer, scene.Pointer, usePostFx);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0000ED54 File Offset: 0x0000CF54
		public void RegisterCachedEntity(Scene scene, GameEntity entity, string cacheId)
		{
			EngineApplicationInterface.IThumbnailCreatorView.RegisterCachedEntity(base.Pointer, scene.Pointer, entity.Pointer, cacheId);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0000ED73 File Offset: 0x0000CF73
		public void UnregisterCachedEntity(string cacheId)
		{
			EngineApplicationInterface.IThumbnailCreatorView.UnregisterCachedEntity(base.Pointer, cacheId);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0000ED86 File Offset: 0x0000CF86
		public void RegisterRenderRequest(ref ThumbnailRenderRequest request)
		{
			EngineApplicationInterface.IThumbnailCreatorView.RegisterRenderRequest(base.Pointer, ref request);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0000ED99 File Offset: 0x0000CF99
		public void ClearRequests()
		{
			EngineApplicationInterface.IThumbnailCreatorView.ClearRequests(base.Pointer);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0000EDAB File Offset: 0x0000CFAB
		public void CancelRequest(string renderID)
		{
			EngineApplicationInterface.IThumbnailCreatorView.CancelRequest(base.Pointer, renderID);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0000EDBE File Offset: 0x0000CFBE
		public int GetNumberOfPendingRequests()
		{
			return EngineApplicationInterface.IThumbnailCreatorView.GetNumberOfPendingRequests(base.Pointer);
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0000EDD0 File Offset: 0x0000CFD0
		public bool IsMemoryCleared()
		{
			return EngineApplicationInterface.IThumbnailCreatorView.IsMemoryCleared(base.Pointer);
		}

		// Token: 0x040001CD RID: 461
		public static ThumbnailCreatorView.OnThumbnailRenderCompleteDelegate renderCallback;

		// Token: 0x020000D2 RID: 210
		// (Invoke) Token: 0x06001028 RID: 4136
		public delegate void OnThumbnailRenderCompleteDelegate(string renderId, Texture renderTarget);
	}
}
