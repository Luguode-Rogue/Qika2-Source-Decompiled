using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003BD RID: 957
	public class SiegeLadderSpawner : SpawnerBase
	{
		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x000DDA3C File Offset: 0x000DBC3C
		public float UpperStateRotationRadian
		{
			get
			{
				return this.UpperStateRotationDegree * 0.017453292f;
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x060035D5 RID: 13781 RVA: 0x000DDA4A File Offset: 0x000DBC4A
		public float DownStateRotationRadian
		{
			get
			{
				return this.DownStateRotationDegree * 0.017453292f;
			}
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x000DDA58 File Offset: 0x000DBC58
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this._spawnerEditorHelper = new SpawnerEntityEditorHelper(this);
			if (this._spawnerEditorHelper.IsValid)
			{
				this._spawnerEditorHelper.GivePermission("ladder_up_state", new SpawnerEntityEditorHelper.Permission(SpawnerEntityEditorHelper.PermissionType.rotation, SpawnerEntityEditorHelper.Axis.x), new Action<float>(this.OnLadderUpStateChange));
				this._spawnerEditorHelper.GivePermission("ladder_down_state", new SpawnerEntityEditorHelper.Permission(SpawnerEntityEditorHelper.PermissionType.rotation, SpawnerEntityEditorHelper.Axis.x), new Action<float>(this.OnLadderDownStateChange));
			}
			this.OnEditorVariableChanged("UpperStateRotationDegree");
			this.OnEditorVariableChanged("DownStateRotationDegree");
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x000DDAE0 File Offset: 0x000DBCE0
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this._spawnerEditorHelper.Tick(dt);
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x000DDAF5 File Offset: 0x000DBCF5
		private void OnLadderUpStateChange(float rotation)
		{
			if (rotation > -0.20135832f)
			{
				rotation = -0.20135832f;
				this.UpperStateRotationDegree = rotation * 57.29578f;
				this.OnEditorVariableChanged("UpperStateRotationDegree");
				return;
			}
			this.UpperStateRotationDegree = rotation * 57.29578f;
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x000DDB2C File Offset: 0x000DBD2C
		private void OnLadderDownStateChange(float unusedArgument)
		{
			GameEntity ghostEntityOrChild = this._spawnerEditorHelper.GetGhostEntityOrChild("ladder_down_state");
			this.DownStateRotationDegree = Vec3.AngleBetweenTwoVectors(Vec3.Up, ghostEntityOrChild.GetFrame().rotation.u) * 57.29578f;
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x000DDB70 File Offset: 0x000DBD70
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "UpperStateRotationDegree")
			{
				if (this.UpperStateRotationDegree > -11.536982f)
				{
					this.UpperStateRotationDegree = -11.536982f;
				}
				MatrixFrame frame = this._spawnerEditorHelper.GetGhostEntityOrChild("ladder_up_state").GetFrame();
				frame.rotation = Mat3.Identity;
				frame.rotation.RotateAboutSide(this.UpperStateRotationRadian);
				this._spawnerEditorHelper.ChangeStableChildMatrixFrameAndApply("ladder_up_state", frame, true);
				return;
			}
			if (variableName == "DownStateRotationDegree")
			{
				MatrixFrame frame2 = this._spawnerEditorHelper.GetGhostEntityOrChild("ladder_down_state").GetFrame();
				frame2.rotation = Mat3.Identity;
				frame2.rotation.RotateAboutUp(1.5707964f);
				frame2.rotation.RotateAboutSide(this.DownStateRotationRadian);
				this._spawnerEditorHelper.ChangeStableChildMatrixFrameAndApply("ladder_down_state", frame2, true);
			}
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x000DDC54 File Offset: 0x000DBE54
		protected internal override bool OnCheckForProblems()
		{
			bool result = base.OnCheckForProblems();
			if (base.Scene.IsMultiplayerScene())
			{
				if (this.OnWallNavMeshId == 0 || this.OnWallNavMeshId % 10 == 1)
				{
					MBEditor.AddEntityWarning(base.GameEntity, "OnWallNavMeshId's ones digit cannot be 1 and OnWallNavMeshId cannot be 0 in a multiplayer scene.");
					result = true;
				}
			}
			else if (this.OnWallNavMeshId == -1 || this.OnWallNavMeshId == 0 || this.OnWallNavMeshId % 10 == 1)
			{
				MBEditor.AddEntityWarning(base.GameEntity, "OnWallNavMeshId's ones digit cannot be 1 and OnWallNavMeshId cannot be -1 or 0 in a singleplayer scene.");
				result = true;
			}
			if (this.OnWallNavMeshId != -1)
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.Scene.GetEntitiesAsWeak(ref list);
				foreach (WeakGameEntity weakGameEntity in list)
				{
					SiegeLadderSpawner firstScriptOfType = weakGameEntity.GetFirstScriptOfType<SiegeLadderSpawner>();
					if (firstScriptOfType != null && weakGameEntity != base.GameEntity && this.OnWallNavMeshId == firstScriptOfType.OnWallNavMeshId && base.GameEntity.GetVisibilityLevelMaskIncludingParents() == weakGameEntity.GetVisibilityLevelMaskIncludingParents())
					{
						MBEditor.AddEntityWarning(base.GameEntity, "OnWallNavMeshId must not be shared with any other siege ladder.");
					}
				}
			}
			return result;
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x000DDD78 File Offset: 0x000DBF78
		protected internal override void OnPreInit()
		{
			base.OnPreInit();
			this._spawnerMissionHelper = new SpawnerEntityMissionHelper(this, false);
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x000DDD90 File Offset: 0x000DBF90
		public override void AssignParameters(SpawnerEntityMissionHelper _spawnerMissionHelper)
		{
			SiegeLadder firstScriptOfType = _spawnerMissionHelper.SpawnedEntity.GetFirstScriptOfType<SiegeLadder>();
			firstScriptOfType.AddOnDeployTag = this.AddOnDeployTag;
			firstScriptOfType.RemoveOnDeployTag = this.RemoveOnDeployTag;
			firstScriptOfType.AssignParametersFromSpawner(this.SideTag, this.TargetWallSegmentTag, this.OnWallNavMeshId, this.DownStateRotationRadian, this.UpperStateRotationRadian, this.BarrierTagToRemove, this.IndestructibleMerlonsTag);
			List<GameEntity> list = new List<GameEntity>();
			_spawnerMissionHelper.SpawnedEntity.GetChildrenRecursive(ref list);
			list.Find((GameEntity x) => x.Name == "initial_wait_pos").GetFirstScriptOfType<TacticalPosition>().SetWidth(this.TacticalPositionWidth);
		}

		// Token: 0x040016EF RID: 5871
		[SpawnerBase.SpawnerPermissionField]
		public MatrixFrame fork_holder = MatrixFrame.Zero;

		// Token: 0x040016F0 RID: 5872
		[SpawnerBase.SpawnerPermissionField]
		public MatrixFrame initial_wait_pos = MatrixFrame.Zero;

		// Token: 0x040016F1 RID: 5873
		[SpawnerBase.SpawnerPermissionField]
		public MatrixFrame use_push = MatrixFrame.Zero;

		// Token: 0x040016F2 RID: 5874
		[SpawnerBase.SpawnerPermissionField]
		public MatrixFrame stand_position_wall_push = MatrixFrame.Zero;

		// Token: 0x040016F3 RID: 5875
		[SpawnerBase.SpawnerPermissionField]
		public MatrixFrame distance_holder = MatrixFrame.Zero;

		// Token: 0x040016F4 RID: 5876
		[SpawnerBase.SpawnerPermissionField]
		public MatrixFrame stand_position_ground_wait = MatrixFrame.Zero;

		// Token: 0x040016F5 RID: 5877
		[EditorVisibleScriptComponentVariable(true)]
		public string SideTag;

		// Token: 0x040016F6 RID: 5878
		[EditorVisibleScriptComponentVariable(true)]
		public string TargetWallSegmentTag = "";

		// Token: 0x040016F7 RID: 5879
		[EditorVisibleScriptComponentVariable(true)]
		public int OnWallNavMeshId = -1;

		// Token: 0x040016F8 RID: 5880
		[EditorVisibleScriptComponentVariable(true)]
		public string AddOnDeployTag = "";

		// Token: 0x040016F9 RID: 5881
		[EditorVisibleScriptComponentVariable(true)]
		public string RemoveOnDeployTag = "";

		// Token: 0x040016FA RID: 5882
		[EditorVisibleScriptComponentVariable(true)]
		public float UpperStateRotationDegree;

		// Token: 0x040016FB RID: 5883
		[EditorVisibleScriptComponentVariable(true)]
		public float DownStateRotationDegree = 90f;

		// Token: 0x040016FC RID: 5884
		public float TacticalPositionWidth = 1f;

		// Token: 0x040016FD RID: 5885
		[EditorVisibleScriptComponentVariable(true)]
		public string BarrierTagToRemove = string.Empty;

		// Token: 0x040016FE RID: 5886
		[EditorVisibleScriptComponentVariable(true)]
		public string IndestructibleMerlonsTag = string.Empty;
	}
}
