using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000084 RID: 132
	[EngineClass("rglScene_view")]
	public class SceneView : View
	{
		// Token: 0x06000C02 RID: 3074 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
		internal SceneView(UIntPtr meshPointer) : base(meshPointer)
		{
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0000D5B9 File Offset: 0x0000B7B9
		public static SceneView CreateSceneView()
		{
			return EngineApplicationInterface.ISceneView.CreateSceneView();
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0000D5C5 File Offset: 0x0000B7C5
		public void SetScene(Scene scene)
		{
			EngineApplicationInterface.ISceneView.SetScene(base.Pointer, scene.Pointer);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0000D5DD File Offset: 0x0000B7DD
		public void SetAcceptGlobalDebugRenderObjects(bool value)
		{
			EngineApplicationInterface.ISceneView.SetAcceptGlobalDebugRenderObjects(base.Pointer, value);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0000D5F0 File Offset: 0x0000B7F0
		public void SetRenderWithPostfx(bool value)
		{
			EngineApplicationInterface.ISceneView.SetRenderWithPostfx(base.Pointer, value);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0000D603 File Offset: 0x0000B803
		public void SetPostfxConfigParams(int value)
		{
			EngineApplicationInterface.ISceneView.SetPostfxConfigParams(base.Pointer, value);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0000D616 File Offset: 0x0000B816
		public void SetForceShaderCompilation(bool value)
		{
			EngineApplicationInterface.ISceneView.SetForceShaderCompilation(base.Pointer, value);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0000D629 File Offset: 0x0000B829
		public bool CheckSceneReadyToRender()
		{
			return EngineApplicationInterface.ISceneView.CheckSceneReadyToRender(base.Pointer);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0000D63B File Offset: 0x0000B83B
		public void SetDoQuickExposure(bool value)
		{
			EngineApplicationInterface.ISceneView.SetDoQuickExposure(base.Pointer, value);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0000D64E File Offset: 0x0000B84E
		public void SetCamera(Camera camera)
		{
			EngineApplicationInterface.ISceneView.SetCamera(base.Pointer, camera.Pointer);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0000D666 File Offset: 0x0000B866
		public void SetResolutionScaling(bool value)
		{
			EngineApplicationInterface.ISceneView.SetResolutionScaling(base.Pointer, value);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0000D679 File Offset: 0x0000B879
		public void SetPostfxFromConfig()
		{
			EngineApplicationInterface.ISceneView.SetPostfxFromConfig(base.Pointer);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0000D68B File Offset: 0x0000B88B
		public Vec2 WorldPointToScreenPoint(Vec3 position)
		{
			return EngineApplicationInterface.ISceneView.WorldPointToScreenPoint(base.Pointer, position);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0000D69E File Offset: 0x0000B89E
		public Vec2 ScreenPointToViewportPoint(Vec2 position)
		{
			return EngineApplicationInterface.ISceneView.ScreenPointToViewportPoint(base.Pointer, position.x, position.y);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0000D6BC File Offset: 0x0000B8BC
		public bool ProjectedMousePositionOnGround(out Vec3 groundPosition, out Vec3 groundNormal, bool mouseVisible, BodyFlags excludeBodyOwnerFlags, bool checkOccludedSurface)
		{
			return EngineApplicationInterface.ISceneView.ProjectedMousePositionOnGround(base.Pointer, out groundPosition, out groundNormal, mouseVisible, excludeBodyOwnerFlags, checkOccludedSurface);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0000D6D5 File Offset: 0x0000B8D5
		public bool ProjectedMousePositionOnWater(out Vec3 waterPosition, bool mouseVisible)
		{
			return EngineApplicationInterface.ISceneView.ProjectedMousePositionOnWater(base.Pointer, out waterPosition, mouseVisible);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0000D6E9 File Offset: 0x0000B8E9
		public void TranslateMouse(ref Vec3 worldMouseNear, ref Vec3 worldMouseFar, float maxDistance = -1f)
		{
			EngineApplicationInterface.ISceneView.TranslateMouse(base.Pointer, ref worldMouseNear, ref worldMouseFar, maxDistance);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0000D6FE File Offset: 0x0000B8FE
		public void SetSceneUsesSkybox(bool value)
		{
			EngineApplicationInterface.ISceneView.SetSceneUsesSkybox(base.Pointer, value);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0000D711 File Offset: 0x0000B911
		public void SetSceneUsesShadows(bool value)
		{
			EngineApplicationInterface.ISceneView.SetSceneUsesShadows(base.Pointer, value);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0000D724 File Offset: 0x0000B924
		public void SetSceneUsesContour(bool value)
		{
			EngineApplicationInterface.ISceneView.SetSceneUsesContour(base.Pointer, value);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0000D737 File Offset: 0x0000B937
		public void DoNotClear(bool value)
		{
			EngineApplicationInterface.ISceneView.DoNotClear(base.Pointer, value);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0000D74A File Offset: 0x0000B94A
		public void AddClearTask(bool clearOnlySceneview = false)
		{
			EngineApplicationInterface.ISceneView.AddClearTask(base.Pointer, clearOnlySceneview);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0000D75D File Offset: 0x0000B95D
		public bool ReadyToRender()
		{
			return EngineApplicationInterface.ISceneView.ReadyToRender(base.Pointer);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0000D76F File Offset: 0x0000B96F
		public void SetClearAndDisableAfterSucessfullRender(bool value)
		{
			EngineApplicationInterface.ISceneView.SetClearAndDisableAfterSucessfullRender(base.Pointer, value);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0000D782 File Offset: 0x0000B982
		public void SetClearGbuffer(bool value)
		{
			EngineApplicationInterface.ISceneView.SetClearGbuffer(base.Pointer, value);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0000D795 File Offset: 0x0000B995
		public void SetShadowmapResolutionMultiplier(float value)
		{
			EngineApplicationInterface.ISceneView.SetShadowmapResolutionMultiplier(base.Pointer, value);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		public void SetPointlightResolutionMultiplier(float value)
		{
			EngineApplicationInterface.ISceneView.SetPointlightResolutionMultiplier(base.Pointer, value);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0000D7BB File Offset: 0x0000B9BB
		public void SetCleanScreenUntilLoadingDone(bool value)
		{
			EngineApplicationInterface.ISceneView.SetCleanScreenUntilLoadingDone(base.Pointer, value);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0000D7CE File Offset: 0x0000B9CE
		public void ClearAll(bool clearScene, bool removeTerrain)
		{
			EngineApplicationInterface.ISceneView.ClearAll(base.Pointer, clearScene, removeTerrain);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0000D7E2 File Offset: 0x0000B9E2
		public void SetFocusedShadowmap(bool enable, ref Vec3 center, float radius)
		{
			EngineApplicationInterface.ISceneView.SetFocusedShadowmap(base.Pointer, enable, ref center, radius);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0000D7F7 File Offset: 0x0000B9F7
		public Scene GetScene()
		{
			return EngineApplicationInterface.ISceneView.GetScene(base.Pointer);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0000D80C File Offset: 0x0000BA0C
		public bool RayCastForClosestEntityOrTerrain(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out Vec3 closestPoint, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			return EngineApplicationInterface.ISceneView.RayCastForClosestEntityOrTerrain(base.Pointer, ref sourcePoint, ref targetPoint, rayThickness, ref collisionDistance, ref closestPoint, ref zero, excludeBodyFlags);
		}
	}
}
