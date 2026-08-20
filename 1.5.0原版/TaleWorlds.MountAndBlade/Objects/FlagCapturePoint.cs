using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A4 RID: 932
	public class FlagCapturePoint : SynchedMissionObject
	{
		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06003554 RID: 13652 RVA: 0x000DBE8C File Offset: 0x000DA08C
		[EditableScriptComponentVariable(false, "")]
		public Vec3 Position
		{
			get
			{
				return base.GameEntity.GlobalPosition;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06003555 RID: 13653 RVA: 0x000DBEA7 File Offset: 0x000DA0A7
		public int FlagChar
		{
			get
			{
				return 65 + this.FlagIndex;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06003556 RID: 13654 RVA: 0x000DBEB2 File Offset: 0x000DA0B2
		public bool IsContested
		{
			get
			{
				return this._currentDirection == CaptureTheFlagFlagDirection.Down;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06003557 RID: 13655 RVA: 0x000DBEBD File Offset: 0x000DA0BD
		public bool IsFullyRaised
		{
			get
			{
				return this._currentDirection == CaptureTheFlagFlagDirection.None;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06003558 RID: 13656 RVA: 0x000DBEC8 File Offset: 0x000DA0C8
		public bool IsDeactivated
		{
			get
			{
				return !base.GameEntity.IsVisibleIncludeParents();
			}
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000DBEE6 File Offset: 0x000DA0E6
		protected internal override void OnMissionReset()
		{
			this._currentDirection = CaptureTheFlagFlagDirection.None;
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x000DBEF0 File Offset: 0x000DA0F0
		public void ResetPointAsServer(uint defaultColor, uint defaultColor2)
		{
			MatrixFrame globalFrame = this._flagTopBoundary.GetGlobalFrame();
			this._flagHolder.SetGlobalFrameSynched(ref globalFrame, false);
			this.SetTeamColorsWithAllSynched(defaultColor, defaultColor2);
			this.SetVisibleWithAllSynched(true, false);
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x000DBF27 File Offset: 0x000DA127
		public void RemovePointAsServer()
		{
			this.SetVisibleWithAllSynched(false, false);
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x000DBF34 File Offset: 0x000DA134
		protected internal override void OnInit()
		{
			this._flagHolder = base.GameEntity.GetFirstChildEntityWithTag("score_stand").GetFirstScriptOfType<SynchedMissionObject>();
			this._theFlag = this._flagHolder.GameEntity.GetFirstChildEntityWithTag("flag_white").GetFirstScriptOfType<SynchedMissionObject>();
			this._flagBottomBoundary = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("flag_raising_bottom"));
			this._flagTopBoundary = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("flag_raising_top"));
			MatrixFrame globalFrame = this._flagTopBoundary.GetGlobalFrame();
			this._flagHolder.GameEntity.SetGlobalFrame(globalFrame, true);
			this._flagDependentObjects = new List<SynchedMissionObject>();
			foreach (WeakGameEntity weakGameEntity in Mission.Current.Scene.FindWeakEntitiesWithTag("depends_flag_" + this.FlagIndex).ToList<WeakGameEntity>())
			{
				SynchedMissionObject firstScriptOfType = weakGameEntity.GetFirstScriptOfType<SynchedMissionObject>();
				this._flagDependentObjects.Add(firstScriptOfType);
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x000DC06C File Offset: 0x000DA26C
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (MBEditor.IsEntitySelected(base.GameEntity))
			{
				DebugExtensions.RenderDebugCircleOnTerrain(base.Scene, base.GameEntity.GetGlobalFrame(), 4f, 2852192000U, true, false);
				DebugExtensions.RenderDebugCircleOnTerrain(base.Scene, base.GameEntity.GetGlobalFrame(), 6f, 2868838400U, true, false);
			}
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x000DC0D8 File Offset: 0x000DA2D8
		public void OnAfterTick(bool canOwnershipChange, out bool ownerTeamChanged)
		{
			ownerTeamChanged = false;
			if (this._flagHolder.SynchronizeCompleted)
			{
				bool flag = this._flagHolder.GameEntity.GlobalPosition.DistanceSquared(this._flagTopBoundary.GlobalPosition).ApproximatelyEqualsTo(0f, 1E-05f);
				if (canOwnershipChange)
				{
					if (!flag)
					{
						ownerTeamChanged = true;
						return;
					}
					this._currentDirection = CaptureTheFlagFlagDirection.None;
					return;
				}
				else if (flag)
				{
					this._currentDirection = CaptureTheFlagFlagDirection.None;
				}
			}
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x000DC148 File Offset: 0x000DA348
		public void SetMoveFlag(CaptureTheFlagFlagDirection directionTo, float speedMultiplier = 1f)
		{
			float flagProgress = this.GetFlagProgress();
			float num = 1f / speedMultiplier;
			float num2 = (directionTo == CaptureTheFlagFlagDirection.Up) ? (1f - flagProgress) : flagProgress;
			float num3 = 10f * num;
			float duration = num2 * num3;
			this._currentDirection = directionTo;
			MatrixFrame frame;
			if (directionTo != CaptureTheFlagFlagDirection.Up)
			{
				if (directionTo != CaptureTheFlagFlagDirection.Down)
				{
					throw new ArgumentOutOfRangeException("directionTo", directionTo, null);
				}
				frame = this._flagBottomBoundary.GetFrame();
			}
			else
			{
				frame = this._flagTopBoundary.GetFrame();
			}
			this._flagHolder.SetFrameSynchedOverTime(ref frame, duration, false);
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x000DC1CB File Offset: 0x000DA3CB
		public void ChangeMovementSpeed(float speedMultiplier)
		{
			if (this._currentDirection != CaptureTheFlagFlagDirection.None)
			{
				this.SetMoveFlag(this._currentDirection, speedMultiplier);
			}
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x000DC1E4 File Offset: 0x000DA3E4
		public void SetMoveNone()
		{
			this._currentDirection = CaptureTheFlagFlagDirection.None;
			MatrixFrame frame = this._flagHolder.GameEntity.GetFrame();
			this._flagHolder.SetFrameSynched(ref frame, false);
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x000DC21C File Offset: 0x000DA41C
		public void SetVisibleWithAllSynched(bool value, bool forceChildrenVisible = false)
		{
			this.SetVisibleSynched(value, forceChildrenVisible);
			foreach (SynchedMissionObject synchedMissionObject in this._flagDependentObjects)
			{
				synchedMissionObject.SetVisibleSynched(value, false);
			}
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x000DC278 File Offset: 0x000DA478
		public void SetTeamColorsWithAllSynched(uint color, uint color2)
		{
			this._theFlag.SetTeamColorsSynched(color, color2);
			foreach (SynchedMissionObject synchedMissionObject in this._flagDependentObjects)
			{
				synchedMissionObject.SetTeamColorsSynched(color, color2);
			}
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x000DC2D8 File Offset: 0x000DA4D8
		public uint GetFlagColor()
		{
			return this._theFlag.Color;
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x000DC2E5 File Offset: 0x000DA4E5
		public uint GetFlagColor2()
		{
			return this._theFlag.Color2;
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x000DC2F4 File Offset: 0x000DA4F4
		public float GetFlagProgress()
		{
			return MathF.Clamp((this._theFlag.GameEntity.GlobalPosition.z - this._flagBottomBoundary.GlobalPosition.z) / (this._flagTopBoundary.GlobalPosition.z - this._flagBottomBoundary.GlobalPosition.z), 0f, 1f);
		}

		// Token: 0x0400169E RID: 5790
		public const float PointRadius = 4f;

		// Token: 0x0400169F RID: 5791
		public const float RadiusMultiplierForContestedArea = 1.5f;

		// Token: 0x040016A0 RID: 5792
		private const float TimeToTravelBetweenBoundaries = 10f;

		// Token: 0x040016A1 RID: 5793
		public int FlagIndex;

		// Token: 0x040016A2 RID: 5794
		private SynchedMissionObject _theFlag;

		// Token: 0x040016A3 RID: 5795
		private SynchedMissionObject _flagHolder;

		// Token: 0x040016A4 RID: 5796
		private GameEntity _flagBottomBoundary;

		// Token: 0x040016A5 RID: 5797
		private GameEntity _flagTopBoundary;

		// Token: 0x040016A6 RID: 5798
		private List<SynchedMissionObject> _flagDependentObjects;

		// Token: 0x040016A7 RID: 5799
		private CaptureTheFlagFlagDirection _currentDirection = CaptureTheFlagFlagDirection.None;
	}
}
