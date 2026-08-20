using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200025B RID: 603
	public abstract class MissionObject : ScriptComponentBehavior
	{
		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600227C RID: 8828 RVA: 0x00079BD6 File Offset: 0x00077DD6
		private Mission Mission
		{
			get
			{
				return Mission.Current;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x00079BDD File Offset: 0x00077DDD
		// (set) Token: 0x0600227E RID: 8830 RVA: 0x00079BE5 File Offset: 0x00077DE5
		public MissionObjectId Id { get; set; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x00079BEE File Offset: 0x00077DEE
		// (set) Token: 0x06002280 RID: 8832 RVA: 0x00079BF6 File Offset: 0x00077DF6
		public bool IsDisabled { get; private set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x00079BFF File Offset: 0x00077DFF
		public virtual TextObject HitObjectName { get; }

		// Token: 0x06002282 RID: 8834 RVA: 0x00079C08 File Offset: 0x00077E08
		public MissionObject()
		{
			MissionObjectId id = new MissionObjectId(-1, false);
			this.Id = id;
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x00079C38 File Offset: 0x00077E38
		public virtual void SetAbilityOfFaces(bool enabled)
		{
			if (this.DynamicNavmeshIdStart > 0)
			{
				for (int i = this.DynamicNavmeshIdStart; i < this.DynamicNavmeshIdStart + 10; i++)
				{
					base.GameEntity.Scene.SetAbilityOfFacesWithId(i, enabled);
				}
			}
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x00079C80 File Offset: 0x00077E80
		protected void SetAbilityOfConditionalFaces(bool enabled)
		{
			if (this.DynamicNavmeshIdStart > 0)
			{
				base.GameEntity.Scene.SetAbilityOfFacesWithId(this.DynamicNavmeshIdStart + 8, enabled);
			}
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x00079CB4 File Offset: 0x00077EB4
		protected internal override void OnInit()
		{
			base.OnInit();
			if (!GameNetwork.IsClientOrReplay)
			{
				this.AttachDynamicNavmeshToEntity();
				this.SetAbilityOfFaces(base.GameEntity.IsValid && base.GameEntity.IsVisibleIncludeParents());
				this.SetAbilityOfConditionalFaces(base.GameEntity.IsValid && base.GameEntity.IsVisibleIncludeParents());
			}
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x00079D24 File Offset: 0x00077F24
		protected virtual void AttachDynamicNavmeshToEntity()
		{
			if (this.NavMeshPrefabName.Length > 0)
			{
				this.DynamicNavmeshIdStart = Mission.Current.GetNextDynamicNavMeshIdStart();
				base.GameEntity.Scene.ImportNavigationMeshPrefab(this.NavMeshPrefabName, this.DynamicNavmeshIdStart);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 1, false, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 2, true, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 3, true, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 4, false, true, false, false, false);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 8, false, true, false, true, true);
				this.SetAbilityOfFaces(base.GameEntity.IsValid && base.GameEntity.GetPhysicsState());
			}
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x00079E1C File Offset: 0x0007801C
		protected virtual WeakGameEntity GetEntityToAttachNavMeshFaces()
		{
			return base.GameEntity;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x00079E24 File Offset: 0x00078024
		protected internal override bool OnCheckForProblems()
		{
			base.OnCheckForProblems();
			bool result = false;
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			list.Add(base.GameEntity);
			base.GameEntity.GetChildrenRecursive(ref list);
			bool flag = false;
			foreach (WeakGameEntity gameEntity in list)
			{
				flag = (flag || (gameEntity.HasPhysicsDefinitionWithoutFlags(1) && !gameEntity.PhysicsDescBodyFlag.HasAnyFlag(BodyFlags.CommonCollisionExcludeFlagsForMissile)));
			}
			Vec3 scaleVector = base.GameEntity.GetGlobalFrame().rotation.GetScaleVector();
			bool flag2 = MathF.Abs(scaleVector.x - scaleVector.y) >= 0.01f || MathF.Abs(scaleVector.x - scaleVector.z) >= 0.01f;
			if (flag && flag2)
			{
				MBEditor.AddEntityWarning(base.GameEntity, "Mission object has non-uniform scale and physics object. This is not supported because any attached focusable item to this mesh will not work within this configuration.");
				result = true;
			}
			return result;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x00079F34 File Offset: 0x00078134
		protected internal override void OnPreInit()
		{
			base.OnPreInit();
			if (this.Mission != null)
			{
				int id = -1;
				bool createdAtRuntime;
				if (this.Mission.IsLoadingFinished)
				{
					createdAtRuntime = true;
					if (!GameNetwork.IsClientOrReplay)
					{
						id = this.Mission.GetFreeRuntimeMissionObjectId();
					}
				}
				else
				{
					createdAtRuntime = false;
					id = this.Mission.GetFreeSceneMissionObjectId();
				}
				this.Id = new MissionObjectId(id, createdAtRuntime);
				this.Mission.AddActiveMissionObject(this);
			}
			base.GameEntity.SetAsReplayEntity();
			WeakGameEntity firstChildEntityWithTag = base.GameEntity.GetFirstChildEntityWithTag("batched_physics_entity");
			if (firstChildEntityWithTag != WeakGameEntity.Invalid)
			{
				firstChildEntityWithTag.CreateVariableRatePhysics(true);
			}
			string name = base.GameEntity.Name;
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				BodyFlags bodyFlag = weakGameEntity.BodyFlag;
				if (weakGameEntity != firstChildEntityWithTag)
				{
					weakGameEntity.CreateVariableRatePhysics(true);
				}
			}
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x0007A044 File Offset: 0x00078244
		public override int GetHashCode()
		{
			return this.Id.GetHashCode();
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x0007A065 File Offset: 0x00078265
		protected internal virtual void OnMissionReset()
		{
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x0007A067 File Offset: 0x00078267
		public virtual void AfterMissionStart()
		{
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x0007A069 File Offset: 0x00078269
		public virtual void OnMissionEnded()
		{
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x0007A06B File Offset: 0x0007826B
		public virtual void OnDeploymentFinished()
		{
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x0007A06D File Offset: 0x0007826D
		protected internal virtual bool OnHit(Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage, out float finalDamage, out float fireDamage, out float modifiedFireDamage)
		{
			reportDamage = false;
			finalDamage = (float)damage;
			fireDamage = -1f;
			modifiedFireDamage = -1f;
			return false;
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x0007A08C File Offset: 0x0007828C
		public void SetEnabled(bool isParentObject = false)
		{
			if (this.IsDisabled)
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this.SetAbilityOfFaces(true);
				}
				if (isParentObject && base.GameEntity != null)
				{
					List<WeakGameEntity> source = new List<WeakGameEntity>();
					base.GameEntity.GetChildrenRecursive(ref source);
					foreach (MissionObject missionObject in from sc in source.SelectMany((WeakGameEntity ac) => ac.GetScriptComponents())
					where sc is MissionObject
					select sc as MissionObject)
					{
						missionObject.SetEnabled(false);
					}
				}
				Mission.Current.ActivateMissionObject(this);
				this.IsDisabled = false;
			}
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x0007A198 File Offset: 0x00078398
		public void SetEnabledAndMakeVisible(bool isParentObject = false, bool enableFaces = false)
		{
			this.SetEnabledAndMakeVisibleAux(isParentObject, enableFaces);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			if (base.GameEntity != null)
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref list);
				foreach (WeakGameEntity weakGameEntity in list)
				{
					int scriptCount = weakGameEntity.GetScriptCount();
					for (int i = 0; i < scriptCount; i++)
					{
						ScriptComponentBehavior scriptAtIndex = weakGameEntity.GetScriptAtIndex(i);
						if (scriptAtIndex != null)
						{
							scriptAtIndex.SetScriptComponentToTick(scriptAtIndex.GetTickRequirement());
						}
					}
				}
			}
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x0007A250 File Offset: 0x00078450
		private void SetEnabledAndMakeVisibleAux(bool isParentObject, bool enableFaces)
		{
			if (enableFaces && !GameNetwork.IsClientOrReplay)
			{
				this.SetAbilityOfFaces(true);
			}
			if (isParentObject && base.GameEntity != null)
			{
				List<WeakGameEntity> source = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref source);
				foreach (MissionObject missionObject in source.SelectMany((WeakGameEntity ac) => ac.GetScriptComponents<MissionObject>()))
				{
					missionObject.SetEnabledAndMakeVisibleAux(false, enableFaces);
				}
			}
			Mission.Current.ActivateMissionObject(this);
			this.IsDisabled = false;
			if (base.GameEntity != null)
			{
				base.GameEntity.SetVisibilityExcludeParents(true);
				base.GameEntity.SetPhysicsState(true, false);
			}
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x0007A330 File Offset: 0x00078530
		public void SetDisabled(bool isParentObject = false)
		{
			if (!this.IsDisabled)
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this.SetAbilityOfFaces(false);
				}
				if (isParentObject && base.GameEntity.IsValid)
				{
					List<WeakGameEntity> source = new List<WeakGameEntity>();
					base.GameEntity.GetChildrenRecursive(ref source);
					foreach (MissionObject missionObject in source.SelectMany((WeakGameEntity ac) => ac.GetScriptComponents<MissionObject>()))
					{
						missionObject.SetDisabled(false);
					}
				}
				Mission.Current.DeactivateMissionObject(this);
				this.IsDisabled = true;
			}
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x0007A3F0 File Offset: 0x000785F0
		public void SetDisabledAndMakeInvisible(bool isParentObject = false, bool disableFaces = false)
		{
			if (disableFaces && !GameNetwork.IsClientOrReplay)
			{
				this.SetAbilityOfFaces(false);
			}
			if (isParentObject && base.GameEntity.IsValid)
			{
				List<WeakGameEntity> source = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref source);
				foreach (MissionObject missionObject in source.SelectMany((WeakGameEntity ac) => ac.GetScriptComponents<MissionObject>()))
				{
					missionObject.SetDisabledAndMakeInvisible(false, disableFaces);
				}
			}
			Mission.Current.DeactivateMissionObject(this);
			this.IsDisabled = true;
			if (base.GameEntity.IsValid)
			{
				base.GameEntity.SetVisibilityExcludeParents(false);
				base.GameEntity.SetPhysicsState(false, false);
				base.SetScriptComponentToTick(this.GetTickRequirement());
			}
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x0007A4E0 File Offset: 0x000786E0
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			if (!GameNetwork.IsClientOrReplay)
			{
				this.SetAbilityOfFaces(false);
			}
			if (this.Mission != null)
			{
				this.Mission.OnMissionObjectRemoved(this, removeReason);
			}
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x0007A50D File Offset: 0x0007870D
		public virtual void OnEndMission()
		{
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x0007A50F File Offset: 0x0007870F
		public bool CreatedAtRuntime
		{
			get
			{
				return this.Id.CreatedAtRuntime;
			}
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x0007A51C File Offset: 0x0007871C
		protected internal override bool MovesEntity()
		{
			return true;
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0007A520 File Offset: 0x00078720
		public virtual void AddStuckMissile(GameEntity missileEntity)
		{
			base.GameEntity.AddChild(missileEntity.WeakEntity, false);
		}

		// Token: 0x04000D6D RID: 3437
		public const int MaxNavMeshPerDynamicObject = 50;

		// Token: 0x04000D70 RID: 3440
		[EditableScriptComponentVariable(true, "")]
		protected string NavMeshPrefabName = "";

		// Token: 0x04000D71 RID: 3441
		protected int DynamicNavmeshIdStart;

		// Token: 0x02000545 RID: 1349
		protected enum DynamicNavmeshLocalIds
		{
			// Token: 0x04001DC4 RID: 7620
			Inside = 1,
			// Token: 0x04001DC5 RID: 7621
			Enter,
			// Token: 0x04001DC6 RID: 7622
			Exit,
			// Token: 0x04001DC7 RID: 7623
			Blocker,
			// Token: 0x04001DC8 RID: 7624
			Extra1,
			// Token: 0x04001DC9 RID: 7625
			Extra2,
			// Token: 0x04001DCA RID: 7626
			Extra3,
			// Token: 0x04001DCB RID: 7627
			ConditionalBlocker,
			// Token: 0x04001DCC RID: 7628
			Reserved1,
			// Token: 0x04001DCD RID: 7629
			Count
		}
	}
}
