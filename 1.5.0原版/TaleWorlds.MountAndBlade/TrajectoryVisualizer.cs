using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000361 RID: 865
	public class TrajectoryVisualizer : ScriptComponentBehavior
	{
		// Token: 0x060031BF RID: 12735 RVA: 0x000CA6F8 File Offset: 0x000C88F8
		public void SetTrajectoryParams(Vec3 missileShootingPositionOffset, float missileSpeed, float verticalAngleMinInDegrees, float verticalAngleMaxInDegrees, float horizontalAngleRangeInDegrees, float airFrictionConstant)
		{
			this._trajectoryParams.MissileShootingPositionOffset = missileShootingPositionOffset;
			this._trajectoryParams.MissileSpeed = missileSpeed;
			this._trajectoryParams.VerticalAngleMinInDegrees = verticalAngleMinInDegrees;
			this._trajectoryParams.VerticalAngleMaxInDegrees = verticalAngleMaxInDegrees;
			this._trajectoryParams.HorizontalAngleRangeInDegrees = horizontalAngleRangeInDegrees;
			this._trajectoryParams.AirFrictionConstant = airFrictionConstant;
			this._trajectoryParams.IsValid = true;
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000CA75C File Offset: 0x000C895C
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000CA764 File Offset: 0x000C8964
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "ShowTrajectory")
			{
				if (this.ShowTrajectory && this._trajectoryMeshHolder == null && !base.GameEntity.IsGhostObject() && this._trajectoryParams.IsValid)
				{
					this._trajectoryMeshHolder = TaleWorlds.Engine.GameEntity.CreateEmpty(base.Scene, false, true, true);
					if (this._trajectoryMeshHolder != null)
					{
						this._trajectoryMeshHolder.EntityFlags |= EntityFlags.DontSaveToScene;
						MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
						Vec3 origin = globalFrame.origin + (globalFrame.rotation.s * this._trajectoryParams.MissileShootingPositionOffset.x + globalFrame.rotation.f * this._trajectoryParams.MissileShootingPositionOffset.y + globalFrame.rotation.u * this._trajectoryParams.MissileShootingPositionOffset.z);
						globalFrame.origin = origin;
						this._trajectoryMeshHolder.SetGlobalFrame(globalFrame, true);
						this._trajectoryMeshHolder.ComputeTrajectoryVolume(this._trajectoryParams.MissileSpeed, this._trajectoryParams.VerticalAngleMaxInDegrees, this._trajectoryParams.VerticalAngleMinInDegrees, this._trajectoryParams.HorizontalAngleRangeInDegrees, this._trajectoryParams.AirFrictionConstant);
						base.GameEntity.AddChild(this._trajectoryMeshHolder.WeakEntity, true);
						this._trajectoryMeshHolder.SetVisibilityExcludeParents(false);
					}
				}
				if (this._trajectoryMeshHolder != null)
				{
					this._trajectoryMeshHolder.SetVisibilityExcludeParents(this.ShowTrajectory);
				}
			}
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000CA91E File Offset: 0x000C8B1E
		protected override void OnRemoved(int removeReason)
		{
			if (this._trajectoryMeshHolder != null)
			{
				this._trajectoryMeshHolder.Remove(removeReason);
			}
		}

		// Token: 0x040014DF RID: 5343
		public bool ShowTrajectory;

		// Token: 0x040014E0 RID: 5344
		private GameEntity _trajectoryMeshHolder;

		// Token: 0x040014E1 RID: 5345
		private TrajectoryVisualizer.TrajectoryParams _trajectoryParams;

		// Token: 0x02000645 RID: 1605
		private struct TrajectoryParams
		{
			// Token: 0x0400213E RID: 8510
			public Vec3 MissileShootingPositionOffset;

			// Token: 0x0400213F RID: 8511
			public float MissileSpeed;

			// Token: 0x04002140 RID: 8512
			public float VerticalAngleMinInDegrees;

			// Token: 0x04002141 RID: 8513
			public float VerticalAngleMaxInDegrees;

			// Token: 0x04002142 RID: 8514
			public float HorizontalAngleRangeInDegrees;

			// Token: 0x04002143 RID: 8515
			public float AirFrictionConstant;

			// Token: 0x04002144 RID: 8516
			public bool IsValid;
		}
	}
}
