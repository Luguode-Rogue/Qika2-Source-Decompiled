using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200019A RID: 410
	public static class BannerlordTableauManager
	{
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00051D1A File Offset: 0x0004FF1A
		public static Scene[] TableauCharacterScenes
		{
			get
			{
				return BannerlordTableauManager._tableauCharacterScenes;
			}
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x00051D21 File Offset: 0x0004FF21
		public static void RequestCharacterTableauRender(int characterCodeId, string path, GameEntity poseEntity, Camera cameraObject, int tableauType)
		{
			MBAPI.IMBBannerlordTableauManager.RequestCharacterTableauRender(characterCodeId, path, poseEntity.Pointer, cameraObject.Pointer, tableauType);
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00051D3D File Offset: 0x0004FF3D
		public static void ClearManager()
		{
			BannerlordTableauManager._tableauCharacterScenes = null;
			BannerlordTableauManager.RequestCallback = null;
			BannerlordTableauManager._isTableauRenderSystemInitialized = false;
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x00051D51 File Offset: 0x0004FF51
		public static void InitializeCharacterTableauRenderSystem()
		{
			if (!BannerlordTableauManager._isTableauRenderSystemInitialized)
			{
				MBAPI.IMBBannerlordTableauManager.InitializeCharacterTableauRenderSystem();
				BannerlordTableauManager._isTableauRenderSystemInitialized = true;
			}
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00051D6A File Offset: 0x0004FF6A
		public static int GetNumberOfPendingTableauRequests()
		{
			return MBAPI.IMBBannerlordTableauManager.GetNumberOfPendingTableauRequests();
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x00051D76 File Offset: 0x0004FF76
		[MBCallback(null, false)]
		internal static void RequestCharacterTableauSetup(int characterCodeId, Scene scene, GameEntity poseEntity)
		{
			BannerlordTableauManager.RequestCallback(characterCodeId, scene, poseEntity);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00051D85 File Offset: 0x0004FF85
		[MBCallback(null, false)]
		internal static void RegisterCharacterTableauScene(Scene scene, int type)
		{
			BannerlordTableauManager.TableauCharacterScenes[type] = scene;
		}

		// Token: 0x04000724 RID: 1828
		private static Scene[] _tableauCharacterScenes = new Scene[5];

		// Token: 0x04000725 RID: 1829
		private static bool _isTableauRenderSystemInitialized = false;

		// Token: 0x04000726 RID: 1830
		public static BannerlordTableauManager.RequestCharacterTableauSetupDelegate RequestCallback;

		// Token: 0x020004EC RID: 1260
		// (Invoke) Token: 0x06003BB6 RID: 15286
		public delegate void RequestCharacterTableauSetupDelegate(int characterCodeId, Scene scene, GameEntity poseEntity);
	}
}
