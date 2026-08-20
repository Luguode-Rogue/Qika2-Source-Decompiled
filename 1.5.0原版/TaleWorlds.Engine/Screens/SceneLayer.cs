using System;
using System.Numerics;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.Engine.Screens
{
	// Token: 0x020000A2 RID: 162
	public class SceneLayer : ScreenLayer
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00011F98 File Offset: 0x00010198
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x00011FA0 File Offset: 0x000101A0
		public bool ClearSceneOnFinalize { get; private set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x00011FA9 File Offset: 0x000101A9
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00011FB1 File Offset: 0x000101B1
		public bool AutoToggleSceneView { get; private set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00011FBA File Offset: 0x000101BA
		public SceneView SceneView
		{
			get
			{
				return this._sceneView;
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00011FC2 File Offset: 0x000101C2
		public SceneLayer(bool clearSceneOnFinalize = true, bool autoToggleSceneView = true) : base("SceneLayer", -100)
		{
			this.ClearSceneOnFinalize = clearSceneOnFinalize;
			base.InputRestrictions.SetInputRestrictions(false, InputUsageMask.All);
			this._sceneView = SceneView.CreateSceneView();
			this.AutoToggleSceneView = autoToggleSceneView;
			base.IsFocusLayer = true;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00011FFE File Offset: 0x000101FE
		protected override void OnActivate()
		{
			base.OnActivate();
			if (this.AutoToggleSceneView)
			{
				this._sceneView.SetEnable(true);
			}
			ScreenManager.TrySetFocus(this);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00012020 File Offset: 0x00010220
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			if (this.AutoToggleSceneView)
			{
				this._sceneView.SetEnable(false);
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0001203C File Offset: 0x0001023C
		protected override void OnFinalize()
		{
			if (this.ClearSceneOnFinalize)
			{
				this._sceneView.ClearAll(true, true);
			}
			base.OnFinalize();
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00012059 File Offset: 0x00010259
		public void SetScene(Scene scene)
		{
			this._sceneView.SetScene(scene);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00012067 File Offset: 0x00010267
		public void SetRenderWithPostfx(bool value)
		{
			this._sceneView.SetRenderWithPostfx(value);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00012075 File Offset: 0x00010275
		public void SetPostfxConfigParams(int value)
		{
			this._sceneView.SetPostfxConfigParams(value);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00012083 File Offset: 0x00010283
		public void SetCamera(Camera camera)
		{
			this._sceneView.SetCamera(camera);
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00012091 File Offset: 0x00010291
		public void SetPostfxFromConfig()
		{
			this._sceneView.SetPostfxFromConfig();
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0001209E File Offset: 0x0001029E
		public Vec2 WorldPointToScreenPoint(Vec3 position)
		{
			return this._sceneView.WorldPointToScreenPoint(position);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000120AC File Offset: 0x000102AC
		public Vec2 ScreenPointToViewportPoint(Vec2 position)
		{
			return this._sceneView.ScreenPointToViewportPoint(position);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000120BA File Offset: 0x000102BA
		public bool ProjectedMousePositionOnGround(out Vec3 groundPosition, out Vec3 groundNormal, bool mouseVisible, BodyFlags excludeBodyOwnerFlags, bool checkOccludedSurface)
		{
			return this._sceneView.ProjectedMousePositionOnGround(out groundPosition, out groundNormal, mouseVisible, excludeBodyOwnerFlags, checkOccludedSurface);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000120CE File Offset: 0x000102CE
		public void TranslateMouse(ref Vec3 worldMouseNear, ref Vec3 worldMouseFar, float maxDistance = -1f)
		{
			this._sceneView.TranslateMouse(ref worldMouseNear, ref worldMouseFar, maxDistance);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000120DE File Offset: 0x000102DE
		public void SetSceneUsesSkybox(bool value)
		{
			this._sceneView.SetSceneUsesSkybox(value);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000120EC File Offset: 0x000102EC
		public void SetSceneUsesShadows(bool value)
		{
			this._sceneView.SetSceneUsesShadows(value);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000120FA File Offset: 0x000102FA
		public void SetSceneUsesContour(bool value)
		{
			this._sceneView.SetSceneUsesContour(value);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00012108 File Offset: 0x00010308
		public void SetShadowmapResolutionMultiplier(float value)
		{
			this._sceneView.SetShadowmapResolutionMultiplier(value);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00012116 File Offset: 0x00010316
		public void SetFocusedShadowmap(bool enable, ref Vec3 center, float radius)
		{
			this._sceneView.SetFocusedShadowmap(enable, ref center, radius);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00012126 File Offset: 0x00010326
		public void DoNotClear(bool value)
		{
			this._sceneView.DoNotClear(value);
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00012134 File Offset: 0x00010334
		public bool ReadyToRender()
		{
			return this._sceneView.ReadyToRender();
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00012141 File Offset: 0x00010341
		public void SetCleanScreenUntilLoadingDone(bool value)
		{
			this._sceneView.SetCleanScreenUntilLoadingDone(value);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0001214F File Offset: 0x0001034F
		public void ClearAll()
		{
			this._sceneView.ClearAll(true, true);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0001215E File Offset: 0x0001035E
		public void ClearRuntimeGPUMemory(bool remove_terrain)
		{
			this._sceneView.ClearAll(false, remove_terrain);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0001216D File Offset: 0x0001036D
		protected override void RefreshGlobalOrder(ref int currentOrder)
		{
			this._sceneView.SetRenderOrder(currentOrder);
			currentOrder++;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00012184 File Offset: 0x00010384
		public override bool HitTest(Vector2 position)
		{
			bool flag = position.X >= 0f && position.X < Screen.RealScreenResolutionWidth;
			bool flag2 = position.Y >= 0f && position.Y < Screen.RealScreenResolutionHeight;
			return flag && flag2;
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x000121D0 File Offset: 0x000103D0
		public override bool HitTest()
		{
			Vector2 vector = (Vector2)base.Input.GetMousePositionPixel();
			bool flag = vector.X >= 0f && vector.X < Screen.RealScreenResolutionWidth;
			bool flag2 = vector.Y >= 0f && vector.Y < Screen.RealScreenResolutionHeight;
			return flag && flag2;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0001222B File Offset: 0x0001042B
		public override bool FocusTest()
		{
			return true;
		}

		// Token: 0x0400021A RID: 538
		private SceneView _sceneView;
	}
}
