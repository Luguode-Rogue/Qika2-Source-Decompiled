using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000AC RID: 172
	[ScriptComponentParams("ship_visual_only", "")]
	public class signed_distance_field : ScriptComponentBehavior
	{
		// Token: 0x06000D2C RID: 3372 RVA: 0x000659B0 File Offset: 0x00063BB0
		public void DummyFunc()
		{
			Debug.Print(this._visualizeSDF.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x000659CE File Offset: 0x00063BCE
		private signed_distance_field()
		{
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x000659DD File Offset: 0x00063BDD
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000659E0 File Offset: 0x00063BE0
		protected override void OnInit()
		{
			if (base.GameEntity.IsGhostObject())
			{
				return;
			}
			this._sdfIndex = base.GameEntity.RegisterWaterSDFClip(this._sdfTexture);
			this.SetSDFParams();
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00065A20 File Offset: 0x00063C20
		protected override void OnEditorInit()
		{
			if (base.GameEntity.IsGhostObject())
			{
				return;
			}
			this._sdfIndex = base.GameEntity.RegisterWaterSDFClip(this._sdfTexture);
			this.SetSDFParams();
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00065A5E File Offset: 0x00063C5E
		protected override void OnTickParallel(float dt)
		{
			this.SetSDFParams();
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00065A66 File Offset: 0x00063C66
		protected override void OnEditorVariableChanged(string variableName)
		{
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00065A68 File Offset: 0x00063C68
		protected override void OnRemoved(int removeReason)
		{
			if (this._sdfIndex != -1)
			{
				base.GameEntity.DeRegisterWaterSDFClip(this._sdfIndex);
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00065A94 File Offset: 0x00063C94
		private MatrixFrame ComputeBBOXFrame(ref Vec3 sdfBBExtend)
		{
			Vec3 vec = default(Vec3);
			Vec3 vec2 = default(Vec3);
			this._sdfTexture.GetSDFBoundingBoxData(ref vec, ref vec2);
			BoundingBox boundingBox = default(BoundingBox);
			boundingBox.BeginRelaxation();
			boundingBox.RelaxMinMaxWithPoint(vec);
			boundingBox.RelaxMinMaxWithPoint(vec2);
			boundingBox.RecomputeRadius();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = boundingBox.center;
			sdfBBExtend = boundingBox.max - boundingBox.min;
			identity.rotation.s = identity.rotation.s * (sdfBBExtend.x * 0.5f);
			identity.rotation.f = identity.rotation.f * (sdfBBExtend.y * 0.5f);
			identity.rotation.u = identity.rotation.u * (sdfBBExtend.z * 0.5f);
			return identity;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00065B8C File Offset: 0x00063D8C
		private void SetSDFParams()
		{
			if (this._sdfTexture != null && this._sdfIndex != -1)
			{
				Vec3 vec = default(Vec3);
				MatrixFrame matrixFrame = this.ComputeBBOXFrame(ref vec);
				matrixFrame = base.GameEntity.GetGlobalFrame().TransformToParent(matrixFrame);
				matrixFrame.Fill();
				MatrixFrame matrixFrame2 = matrixFrame.Inverse();
				matrixFrame2.Fill();
				base.GameEntity.SetWaterSDFClipData(this._sdfIndex, matrixFrame2, base.GameEntity.IsVisibleIncludeParents());
			}
		}

		// Token: 0x040007F8 RID: 2040
		[EditableScriptComponentVariable(true, "SDF Texture")]
		private Texture _sdfTexture;

		// Token: 0x040007F9 RID: 2041
		[EditableScriptComponentVariable(true, "Visualize SDF")]
		private bool _visualizeSDF;

		// Token: 0x040007FA RID: 2042
		private int _sdfIndex = -1;
	}
}
