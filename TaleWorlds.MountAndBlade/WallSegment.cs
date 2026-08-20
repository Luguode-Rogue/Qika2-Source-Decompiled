using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000364 RID: 868
	public class WallSegment : SynchedMissionObject, IPointDefendable, ICastleKeyPosition
	{
		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060031E4 RID: 12772 RVA: 0x000CBF44 File Offset: 0x000CA144
		// (set) Token: 0x060031E5 RID: 12773 RVA: 0x000CBF4C File Offset: 0x000CA14C
		public TacticalPosition MiddlePosition { get; private set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x000CBF55 File Offset: 0x000CA155
		// (set) Token: 0x060031E7 RID: 12775 RVA: 0x000CBF5D File Offset: 0x000CA15D
		public TacticalPosition WaitPosition { get; private set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060031E8 RID: 12776 RVA: 0x000CBF66 File Offset: 0x000CA166
		// (set) Token: 0x060031E9 RID: 12777 RVA: 0x000CBF6E File Offset: 0x000CA16E
		public TacticalPosition AttackerWaitPosition { get; private set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060031EA RID: 12778 RVA: 0x000CBF77 File Offset: 0x000CA177
		// (set) Token: 0x060031EB RID: 12779 RVA: 0x000CBF7F File Offset: 0x000CA17F
		public IPrimarySiegeWeapon AttackerSiegeWeapon { get; set; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000CBF88 File Offset: 0x000CA188
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x000CBF90 File Offset: 0x000CA190
		public IEnumerable<DefencePoint> DefencePoints { get; protected set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000CBF99 File Offset: 0x000CA199
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x000CBFA1 File Offset: 0x000CA1A1
		public bool IsBreachedWall { get; private set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x000CBFAA File Offset: 0x000CA1AA
		// (set) Token: 0x060031F1 RID: 12785 RVA: 0x000CBFB2 File Offset: 0x000CA1B2
		public WorldFrame MiddleFrame { get; private set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x000CBFBB File Offset: 0x000CA1BB
		// (set) Token: 0x060031F3 RID: 12787 RVA: 0x000CBFC3 File Offset: 0x000CA1C3
		public WorldFrame DefenseWaitFrame { get; private set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000CBFCC File Offset: 0x000CA1CC
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x000CBFD4 File Offset: 0x000CA1D4
		public WorldFrame AttackerWaitFrame { get; private set; } = WorldFrame.Invalid;

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060031F6 RID: 12790 RVA: 0x000CBFDD File Offset: 0x000CA1DD
		// (set) Token: 0x060031F7 RID: 12791 RVA: 0x000CBFE5 File Offset: 0x000CA1E5
		public FormationAI.BehaviorSide DefenseSide { get; private set; }

		// Token: 0x060031F8 RID: 12792 RVA: 0x000CBFF0 File Offset: 0x000CA1F0
		public Vec3 GetPosition()
		{
			return base.GameEntity.GlobalPosition;
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x000CC00C File Offset: 0x000CA20C
		public WallSegment()
		{
			this.AttackerSiegeWeapon = null;
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x000CC070 File Offset: 0x000CA270
		protected internal override void OnInit()
		{
			base.OnInit();
			string sideTag = this.SideTag;
			if (!(sideTag == "left"))
			{
				if (!(sideTag == "middle"))
				{
					if (!(sideTag == "right"))
					{
						this.DefenseSide = FormationAI.BehaviorSide.BehaviorSideNotSet;
					}
					else
					{
						this.DefenseSide = FormationAI.BehaviorSide.Right;
					}
				}
				else
				{
					this.DefenseSide = FormationAI.BehaviorSide.Middle;
				}
			}
			else
			{
				this.DefenseSide = FormationAI.BehaviorSide.Left;
			}
			WeakGameEntity weakGameEntity = base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity ce) => ce.HasTag("solid_child"));
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			List<WeakGameEntity> list2 = new List<WeakGameEntity>();
			if (weakGameEntity.IsValid)
			{
				list = weakGameEntity.CollectChildrenEntitiesWithTag("middle_pos");
				list2 = weakGameEntity.CollectChildrenEntitiesWithTag("wait_pos");
			}
			else
			{
				list = base.GameEntity.CollectChildrenEntitiesWithTag("middle_pos");
				list2 = base.GameEntity.CollectChildrenEntitiesWithTag("wait_pos");
			}
			MatrixFrame globalFrame;
			if (list.Count > 0)
			{
				WeakGameEntity weakGameEntity2 = list[0];
				this.MiddlePosition = weakGameEntity2.GetFirstScriptOfType<TacticalPosition>();
				globalFrame = weakGameEntity2.GetGlobalFrame();
			}
			else
			{
				globalFrame = base.GameEntity.GetGlobalFrame();
			}
			this.MiddleFrame = new WorldFrame(globalFrame.rotation, globalFrame.origin.ToWorldPosition());
			if (list2.Count > 0)
			{
				WeakGameEntity weakGameEntity3 = list2[0];
				this.WaitPosition = weakGameEntity3.GetFirstScriptOfType<TacticalPosition>();
				globalFrame = weakGameEntity3.GetGlobalFrame();
				this.DefenseWaitFrame = new WorldFrame(globalFrame.rotation, globalFrame.origin.ToWorldPosition());
				return;
			}
			this.DefenseWaitFrame = this.MiddleFrame;
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x000CC20D File Offset: 0x000CA40D
		protected internal override bool MovesEntity()
		{
			return false;
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x000CC210 File Offset: 0x000CA410
		public void OnChooseUsedWallSegment(bool isBroken)
		{
			WeakGameEntity firstChildEntityWithTag = base.GameEntity.GetFirstChildEntityWithTag("solid_child");
			WeakGameEntity firstChildEntityWithTag2 = base.GameEntity.GetFirstChildEntityWithTag("broken_child");
			Scene scene = base.GameEntity.Scene;
			if (isBroken)
			{
				firstChildEntityWithTag.GetFirstScriptOfType<WallSegment>().SetDisabledSynched();
				firstChildEntityWithTag2.GetFirstScriptOfType<WallSegment>().SetVisibleSynched(true, false);
				if (!GameNetwork.IsClientOrReplay)
				{
					if (this._properGroundOutsideNavmeshID > 0 && this._underDebrisOutsideNavmeshID > 0)
					{
						scene.SeparateFacesWithId(this._properGroundOutsideNavmeshID, this._underDebrisOutsideNavmeshID);
					}
					if (this._properGroundInsideNavmeshID > 0 && this._underDebrisInsideNavmeshID > 0)
					{
						scene.SeparateFacesWithId(this._properGroundInsideNavmeshID, this._underDebrisInsideNavmeshID);
					}
					if (this._underDebrisOutsideNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._underDebrisOutsideNavmeshID, false);
					}
					if (this._underDebrisInsideNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._underDebrisInsideNavmeshID, false);
					}
					if (this._underDebrisGenericNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._underDebrisGenericNavmeshID, false);
					}
					if (this._overDebrisOutsideNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._overDebrisOutsideNavmeshID, true);
						if (this._properGroundOutsideNavmeshID > 0)
						{
							scene.MergeFacesWithId(this._overDebrisOutsideNavmeshID, this._properGroundOutsideNavmeshID, 0);
						}
					}
					if (this._overDebrisInsideNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._overDebrisInsideNavmeshID, true);
						if (this._properGroundInsideNavmeshID > 0)
						{
							scene.MergeFacesWithId(this._overDebrisInsideNavmeshID, this._properGroundInsideNavmeshID, 1);
						}
					}
					if (this._overDebrisGenericNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._overDebrisGenericNavmeshID, true);
					}
					if (this._onSolidWallGenericNavmeshID > 0)
					{
						scene.SetAbilityOfFacesWithId(this._onSolidWallGenericNavmeshID, false);
					}
					foreach (StrategicArea strategicArea in from c in firstChildEntityWithTag.GetChildren()
					where c.HasScriptOfType<StrategicArea>()
					select c.GetFirstScriptOfType<StrategicArea>())
					{
						strategicArea.OnParentGameEntityVisibilityChanged(false);
					}
					foreach (StrategicArea strategicArea2 in from c in firstChildEntityWithTag2.GetChildren()
					where c.HasScriptOfType<StrategicArea>()
					select c.GetFirstScriptOfType<StrategicArea>())
					{
						strategicArea2.OnParentGameEntityVisibilityChanged(true);
					}
				}
				this.IsBreachedWall = true;
				List<WeakGameEntity> list = firstChildEntityWithTag2.CollectChildrenEntitiesWithTag("middle_pos");
				if (list.Count > 0)
				{
					WeakGameEntity weakGameEntity = list.FirstOrDefault<WeakGameEntity>();
					this.MiddlePosition = weakGameEntity.GetFirstScriptOfType<TacticalPosition>();
					MatrixFrame globalFrame = weakGameEntity.GetGlobalFrame();
					this.MiddleFrame = new WorldFrame(globalFrame.rotation, globalFrame.origin.ToWorldPosition());
				}
				else
				{
					MBDebug.ShowWarning("Broken child of wall does not have middle position");
					MatrixFrame globalFrame2 = firstChildEntityWithTag2.GetGlobalFrame();
					this.MiddleFrame = new WorldFrame(globalFrame2.rotation, new WorldPosition(scene, UIntPtr.Zero, globalFrame2.origin, false));
				}
				List<WeakGameEntity> list2 = firstChildEntityWithTag2.CollectChildrenEntitiesWithTag("wait_pos");
				if (list2.Count > 0)
				{
					WeakGameEntity weakGameEntity2 = list2.FirstOrDefault<WeakGameEntity>();
					this.WaitPosition = weakGameEntity2.GetFirstScriptOfType<TacticalPosition>();
					MatrixFrame globalFrame3 = weakGameEntity2.GetGlobalFrame();
					this.DefenseWaitFrame = new WorldFrame(globalFrame3.rotation, globalFrame3.origin.ToWorldPosition());
				}
				else
				{
					this.DefenseWaitFrame = this.MiddleFrame;
				}
				WallSegment firstScriptOfType = firstChildEntityWithTag.GetFirstScriptOfType<WallSegment>();
				if (firstScriptOfType != null)
				{
					firstScriptOfType.SetDisabledAndMakeInvisible(true, false);
				}
				WeakGameEntity weakGameEntity3 = firstChildEntityWithTag2.CollectChildrenEntitiesWithTag("attacker_wait_pos").FirstOrDefault<WeakGameEntity>();
				if (weakGameEntity3.IsValid)
				{
					MatrixFrame globalFrame4 = weakGameEntity3.GetGlobalFrame();
					this.AttackerWaitFrame = new WorldFrame(globalFrame4.rotation, globalFrame4.origin.ToWorldPosition());
					this.AttackerWaitPosition = weakGameEntity3.GetFirstScriptOfType<TacticalPosition>();
					return;
				}
			}
			else if (!GameNetwork.IsClientOrReplay)
			{
				firstChildEntityWithTag.GetFirstScriptOfType<WallSegment>().SetVisibleSynched(true, false);
				firstChildEntityWithTag2.GetFirstScriptOfType<WallSegment>().SetDisabledSynched();
				if (this._overDebrisOutsideNavmeshID > 0)
				{
					scene.SetAbilityOfFacesWithId(this._overDebrisOutsideNavmeshID, false);
				}
				if (this._overDebrisInsideNavmeshID > 0)
				{
					scene.SetAbilityOfFacesWithId(this._overDebrisInsideNavmeshID, false);
				}
				if (this._overDebrisGenericNavmeshID > 0)
				{
					scene.SetAbilityOfFacesWithId(this._overDebrisGenericNavmeshID, false);
				}
				foreach (StrategicArea strategicArea3 in from c in firstChildEntityWithTag.GetChildren()
				where c.HasScriptOfType<StrategicArea>()
				select c.GetFirstScriptOfType<StrategicArea>())
				{
					strategicArea3.OnParentGameEntityVisibilityChanged(true);
				}
				foreach (StrategicArea strategicArea4 in from c in firstChildEntityWithTag2.GetChildren()
				where c.HasScriptOfType<StrategicArea>()
				select c.GetFirstScriptOfType<StrategicArea>())
				{
					strategicArea4.OnParentGameEntityVisibilityChanged(false);
				}
			}
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x000CC790 File Offset: 0x000CA990
		protected internal override void OnEditorValidate()
		{
			base.OnEditorValidate();
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x000CC798 File Offset: 0x000CA998
		protected internal override bool OnCheckForProblems()
		{
			bool result = base.OnCheckForProblems();
			if (!base.Scene.IsMultiplayerScene() && this.SideTag == "left")
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.Scene.GetEntitiesAsWeak(ref list);
				int num = 0;
				foreach (WeakGameEntity weakGameEntity in list)
				{
					if (base.GameEntity.GetUpgradeLevelOfEntity() == weakGameEntity.GetUpgradeLevelOfEntity() && weakGameEntity.GetFirstScriptOfType<SiegeLadderSpawner>() != null)
					{
						num++;
					}
				}
				if (num != 4)
				{
					MBEditor.AddEntityWarning(base.GameEntity, "The siege ladder count in the scene is not 4, for upgrade level " + base.GameEntity.GetUpgradeLevelOfEntity().ToString() + ". Current siege ladder count: " + num.ToString());
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0400150A RID: 5386
		private const string WaitPositionTag = "wait_pos";

		// Token: 0x0400150B RID: 5387
		private const string MiddlePositionTag = "middle_pos";

		// Token: 0x0400150C RID: 5388
		private const string AttackerWaitPositionTag = "attacker_wait_pos";

		// Token: 0x0400150D RID: 5389
		private const string SolidChildTag = "solid_child";

		// Token: 0x0400150E RID: 5390
		private const string BrokenChildTag = "broken_child";

		// Token: 0x0400150F RID: 5391
		[EditableScriptComponentVariable(true, "")]
		private int _properGroundOutsideNavmeshID = -1;

		// Token: 0x04001510 RID: 5392
		[EditableScriptComponentVariable(true, "")]
		private int _properGroundInsideNavmeshID = -1;

		// Token: 0x04001511 RID: 5393
		[EditableScriptComponentVariable(true, "")]
		private int _underDebrisOutsideNavmeshID = -1;

		// Token: 0x04001512 RID: 5394
		[EditableScriptComponentVariable(true, "")]
		private int _underDebrisInsideNavmeshID = -1;

		// Token: 0x04001513 RID: 5395
		[EditableScriptComponentVariable(true, "")]
		private int _overDebrisOutsideNavmeshID = -1;

		// Token: 0x04001514 RID: 5396
		[EditableScriptComponentVariable(true, "")]
		private int _overDebrisInsideNavmeshID = -1;

		// Token: 0x04001515 RID: 5397
		[EditableScriptComponentVariable(true, "")]
		private int _underDebrisGenericNavmeshID = -1;

		// Token: 0x04001516 RID: 5398
		[EditableScriptComponentVariable(true, "")]
		private int _overDebrisGenericNavmeshID = -1;

		// Token: 0x04001517 RID: 5399
		[EditableScriptComponentVariable(true, "")]
		private int _onSolidWallGenericNavmeshID = -1;

		// Token: 0x0400151D RID: 5405
		public string SideTag;
	}
}
