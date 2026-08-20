using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200032C RID: 812
	public class CameraDisplay : ScriptComponentBehavior
	{
		// Token: 0x06002E33 RID: 11827 RVA: 0x000B3118 File Offset: 0x000B1318
		private void BuildView()
		{
			this._sceneView = SceneView.CreateSceneView();
			this._myCamera = Camera.CreateCamera();
			this._sceneView.SetScene(base.GameEntity.Scene);
			this._sceneView.SetPostfxFromConfig();
			this._sceneView.SetRenderOption(View.ViewRenderOptions.ClearColor, false);
			this._sceneView.SetRenderOption(View.ViewRenderOptions.ClearDepth, true);
			this._sceneView.SetScale(new Vec2(0.2f, 0.2f));
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x000B3194 File Offset: 0x000B1394
		private void SetCamera()
		{
			Vec2 realScreenResolution = Screen.RealScreenResolution;
			float aspectRatioXY = realScreenResolution.x / realScreenResolution.y;
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			this._myCamera.SetFovVertical(0.7853982f, aspectRatioXY, 0.2f, 200f);
			this._myCamera.Frame = globalFrame;
			this._sceneView.SetCamera(this._myCamera);
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x000B31FC File Offset: 0x000B13FC
		private void RenderCameraFrustrum()
		{
			this._myCamera.RenderFrustrum();
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x000B3209 File Offset: 0x000B1409
		protected internal override void OnEditorInit()
		{
			this.BuildView();
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x000B3211 File Offset: 0x000B1411
		protected internal override void OnInit()
		{
			this.BuildView();
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x000B3219 File Offset: 0x000B1419
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (MBEditor.IsEntitySelected(base.GameEntity))
			{
				this.RenderCameraFrustrum();
				this._sceneView.SetEnable(true);
				return;
			}
			this._sceneView.SetEnable(false);
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x000B324E File Offset: 0x000B144E
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this._sceneView = null;
			this._myCamera = null;
		}

		// Token: 0x04001238 RID: 4664
		private Camera _myCamera;

		// Token: 0x04001239 RID: 4665
		private SceneView _sceneView;

		// Token: 0x0400123A RID: 4666
		public int renderOrder;
	}
}
