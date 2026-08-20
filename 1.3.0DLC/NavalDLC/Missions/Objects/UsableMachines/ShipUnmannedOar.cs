using System;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000BE RID: 190
	public class ShipUnmannedOar : ScriptComponentBehavior, IShipOarScriptComponent
	{
		// Token: 0x06000E92 RID: 3730 RVA: 0x000718D8 File Offset: 0x0006FAD8
		protected override void OnInit()
		{
			base.OnInit();
			WeakGameEntity weakEntity;
			WeakGameEntity gameEntity;
			ShipOarDeck.LoadOarScriptEntity(base.GameEntity, out weakEntity, ref this._oarExtractedEntitialFrame, ref this._oarRetractedEntitialFrame, out gameEntity);
			this._oarEntity = (weakEntity.IsValid ? TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity) : null);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			gameEntity = base.GameEntity;
			this._destructableComponent = gameEntity.GetFirstScriptOfType<DestructableComponent>();
			gameEntity = base.GameEntity;
			gameEntity.SetHasCustomBoundingBoxValidationSystem(true);
			gameEntity = base.GameEntity;
			this._unmannedOarBaseBoundingBox = gameEntity.ComputeBoundingBoxFromLongestHalfDimension(2f);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00071966 File Offset: 0x0006FB66
		public void InitializeOar(MissionOar oar)
		{
			this._oar = oar;
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0007196F File Offset: 0x0006FB6F
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0007197C File Offset: 0x0006FB7C
		public void ArrangeOarBoundingBox()
		{
			base.GameEntity.SetManualLocalBoundingBox(this._unmannedOarBaseBoundingBox);
			base.GameEntity.Parent.SetBoundingboxDirty();
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x000719B4 File Offset: 0x0006FBB4
		protected override void OnBoundingBoxValidate()
		{
			BoundingBox boundingBox = base.GameEntity.ComputeBoundingBoxIncludeChildren();
			boundingBox.RelaxWithBoundingBox(this._unmannedOarBaseBoundingBox);
			boundingBox.RecomputeRadius();
			base.GameEntity.RelaxLocalBoundingBox(boundingBox);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x000719F4 File Offset: 0x0006FBF4
		public bool CheckOarMachineFlags(bool editMode)
		{
			foreach (WeakGameEntity entityId in base.GameEntity.GetChildren())
			{
				if (!entityId.EntityFlags.HasAnyFlag(EntityFlags.DontSaveToScene) && !entityId.EntityFlags.HasAnyFlag(EntityFlags.DoesNotAffectParentsLocalBb))
				{
					string msg = string.Format("Root Entity: {0} {1}'s child {2} must have Does not Affect Parent's Local Bounding Box flag.", base.GameEntity.Root.Name, base.GameEntity.Name, entityId.Name);
					if (editMode)
					{
						MBEditor.AddEntityWarning(entityId, msg);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00071AB4 File Offset: 0x0006FCB4
		public void SetSlowDownPhaseForDuration(float slowDownMultiplier, float slowDownDuration)
		{
			this._oar.SetSlowDownPhaseForDuration(slowDownMultiplier, slowDownDuration);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00071AC4 File Offset: 0x0006FCC4
		protected override void OnTickParallel(float dt)
		{
			bool newIsUsed = !this._oar.OwnerShip.BeingAbandoned && this._oar.OwnerShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Floating && (this._destructableComponent == null || !this._destructableComponent.IsDestroyed);
			this._oar.SetUsed(newIsUsed, -1);
			MissionOar oar = this._oar;
			MatrixFrame localFrame = base.GameEntity.GetLocalFrame();
			MatrixFrame localFrame2 = this._oarEntity.GetLocalFrame();
			MatrixFrame matrixFrame = oar.ComputeOarEntityFrame(dt, localFrame, localFrame2, this._oarExtractedEntitialFrame, this._oarRetractedEntitialFrame, this._lastIdleTime, true);
			this._oarEntity.SetLocalFrame(ref matrixFrame, false);
			if (!this._oar.IsExtracted)
			{
				this._lastIdleTime = Mission.Current.CurrentTime;
			}
		}

		// Token: 0x04000931 RID: 2353
		private GameEntity _oarEntity;

		// Token: 0x04000932 RID: 2354
		private MatrixFrame _oarExtractedEntitialFrame;

		// Token: 0x04000933 RID: 2355
		private MatrixFrame _oarRetractedEntitialFrame;

		// Token: 0x04000934 RID: 2356
		private MissionOar _oar;

		// Token: 0x04000935 RID: 2357
		private float _lastIdleTime;

		// Token: 0x04000936 RID: 2358
		private DestructableComponent _destructableComponent;

		// Token: 0x04000937 RID: 2359
		private BoundingBox _unmannedOarBaseBoundingBox;
	}
}
