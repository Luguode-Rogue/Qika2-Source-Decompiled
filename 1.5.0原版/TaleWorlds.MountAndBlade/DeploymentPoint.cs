using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Missions;
using TaleWorlds.MountAndBlade.Objects.Siege;
using TaleWorlds.MountAndBlade.Objects.Usables;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000346 RID: 838
	public class DeploymentPoint : SynchedMissionObject
	{
		// Token: 0x1400009A RID: 154
		// (add) Token: 0x06002F60 RID: 12128 RVA: 0x000B91D0 File Offset: 0x000B73D0
		// (remove) Token: 0x06002F61 RID: 12129 RVA: 0x000B9208 File Offset: 0x000B7408
		public event Action<DeploymentPoint, SynchedMissionObject> OnDeploymentStateChanged;

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x06002F62 RID: 12130 RVA: 0x000B9240 File Offset: 0x000B7440
		// (remove) Token: 0x06002F63 RID: 12131 RVA: 0x000B9278 File Offset: 0x000B7478
		public event Action<DeploymentPoint> OnDeploymentPointTypeDetermined;

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x06002F64 RID: 12132 RVA: 0x000B92B0 File Offset: 0x000B74B0
		// (remove) Token: 0x06002F65 RID: 12133 RVA: 0x000B92E8 File Offset: 0x000B74E8
		public event Action<DeploymentPoint> OnDeployOrDisband;

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002F66 RID: 12134 RVA: 0x000B931D File Offset: 0x000B751D
		// (set) Token: 0x06002F67 RID: 12135 RVA: 0x000B9325 File Offset: 0x000B7525
		public Vec3 DeploymentTargetPosition { get; private set; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06002F68 RID: 12136 RVA: 0x000B932E File Offset: 0x000B752E
		// (set) Token: 0x06002F69 RID: 12137 RVA: 0x000B9336 File Offset: 0x000B7536
		public WallSegment AssociatedWallSegment { get; private set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x000B933F File Offset: 0x000B753F
		public IEnumerable<SynchedMissionObject> DeployableWeapons
		{
			get
			{
				return from w in this._weapons
				where !w.IsDisabled
				select w;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000B936B File Offset: 0x000B756B
		public bool IsDeployed
		{
			get
			{
				return this.DeployedWeapon != null;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x000B9376 File Offset: 0x000B7576
		// (set) Token: 0x06002F6D RID: 12141 RVA: 0x000B937E File Offset: 0x000B757E
		public SynchedMissionObject DeployedWeapon { get; private set; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x000B9387 File Offset: 0x000B7587
		// (set) Token: 0x06002F6F RID: 12143 RVA: 0x000B938F File Offset: 0x000B758F
		public SynchedMissionObject DisbandedWeapon { get; private set; }

		// Token: 0x06002F70 RID: 12144 RVA: 0x000B9398 File Offset: 0x000B7598
		protected internal override void OnInit()
		{
			this._weapons = new MBList<SynchedMissionObject>();
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000B93A8 File Offset: 0x000B75A8
		public override void AfterMissionStart()
		{
			base.OnInit();
			if (!GameNetwork.IsClientOrReplay)
			{
				this._weapons = this.GetWeaponsUnder();
				this._associatedSiegeLadders = new List<SiegeLadder>();
				if (this.DeployableWeapons.IsEmpty<SynchedMissionObject>())
				{
					this.SetVisibleSynched(false, false);
					this.SetBreachSideDeploymentPoint();
				}
				base.AfterMissionStart();
				if (!GameNetwork.IsClientOrReplay)
				{
					this.DetermineDeploymentPointType();
				}
				this.HideAllWeapons();
			}
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x000B9410 File Offset: 0x000B7610
		private void SetBreachSideDeploymentPoint()
		{
			Debug.Print("Deployment point " + (base.GameEntity.IsValid ? ("upgrade level mask " + base.GameEntity.GetUpgradeLevelMask().ToString()) : "no game entity.") + "\n", 0, Debug.DebugColor.White, 17592186044416UL);
			this._isBreachSideDeploymentPoint = true;
			this._deploymentPointType = DeploymentPoint.DeploymentPointType.Breach;
			FormationAI.BehaviorSide deploymentPointSide = (this._weapons.FirstOrDefault((SynchedMissionObject w) => w is SiegeTower) as IPrimarySiegeWeapon).WeaponSide;
			this.AssociatedWallSegment = Mission.Current.ActiveMissionObjects.FindAllWithType<WallSegment>().FirstOrDefault((WallSegment ws) => ws.DefenseSide == deploymentPointSide);
			this.DeploymentTargetPosition = this.AssociatedWallSegment.GameEntity.GlobalPosition;
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000B9508 File Offset: 0x000B7708
		public Vec3 GetDeploymentOrigin()
		{
			return base.GameEntity.GlobalPosition;
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x000B9524 File Offset: 0x000B7724
		public DeploymentPoint.DeploymentPointState GetDeploymentPointState()
		{
			switch (this._deploymentPointType)
			{
			case DeploymentPoint.DeploymentPointType.BatteringRam:
				if (!this.IsDeployed)
				{
					return DeploymentPoint.DeploymentPointState.NotDeployed;
				}
				return DeploymentPoint.DeploymentPointState.BatteringRam;
			case DeploymentPoint.DeploymentPointType.TowerLadder:
				if (!this.IsDeployed)
				{
					return DeploymentPoint.DeploymentPointState.SiegeLadder;
				}
				return DeploymentPoint.DeploymentPointState.SiegeTower;
			case DeploymentPoint.DeploymentPointType.Breach:
				return DeploymentPoint.DeploymentPointState.Breach;
			case DeploymentPoint.DeploymentPointType.Ranged:
				if (!this.IsDeployed)
				{
					return DeploymentPoint.DeploymentPointState.NotDeployed;
				}
				return DeploymentPoint.DeploymentPointState.Ranged;
			default:
				MBDebug.ShowWarning("Undefined deployment point type fetched.");
				return DeploymentPoint.DeploymentPointState.NotDeployed;
			}
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x000B9581 File Offset: 0x000B7781
		public DeploymentPoint.DeploymentPointType GetDeploymentPointType()
		{
			return this._deploymentPointType;
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000B9589 File Offset: 0x000B7789
		public List<SiegeLadder> GetAssociatedSiegeLadders()
		{
			return this._associatedSiegeLadders;
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000B9594 File Offset: 0x000B7794
		private void DetermineDeploymentPointType()
		{
			if (this._isBreachSideDeploymentPoint)
			{
				this._deploymentPointType = DeploymentPoint.DeploymentPointType.Breach;
			}
			else if (this._weapons.Any((SynchedMissionObject w) => w is BatteringRam))
			{
				this._deploymentPointType = DeploymentPoint.DeploymentPointType.BatteringRam;
				this.DeploymentTargetPosition = (this._weapons.First((SynchedMissionObject w) => w is BatteringRam) as IPrimarySiegeWeapon).TargetCastlePosition.GameEntity.GlobalPosition;
			}
			else if (this._weapons.Any((SynchedMissionObject w) => w is SiegeTower))
			{
				SiegeTower tower = this._weapons.FirstOrDefault((SynchedMissionObject w) => w is SiegeTower) as SiegeTower;
				this._deploymentPointType = DeploymentPoint.DeploymentPointType.TowerLadder;
				this.DeploymentTargetPosition = tower.TargetCastlePosition.GameEntity.GlobalPosition;
				this._associatedSiegeLadders = (from sl in Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeLadder>()
				where sl.WeaponSide == tower.WeaponSide
				select sl).ToList<SiegeLadder>();
			}
			else
			{
				this._deploymentPointType = DeploymentPoint.DeploymentPointType.Ranged;
				this.DeploymentTargetPosition = Vec3.Invalid;
			}
			Action<DeploymentPoint> onDeploymentPointTypeDetermined = this.OnDeploymentPointTypeDetermined;
			if (onDeploymentPointTypeDetermined == null)
			{
				return;
			}
			onDeploymentPointTypeDetermined(this);
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000B9714 File Offset: 0x000B7914
		public MBList<SynchedMissionObject> GetWeaponsUnder()
		{
			TeamAISiegeComponent teamAISiegeComponent;
			List<SiegeWeapon> list;
			if ((teamAISiegeComponent = (Mission.Current.Teams[0].TeamAI as TeamAISiegeComponent)) != null)
			{
				list = teamAISiegeComponent.SceneSiegeWeapons;
			}
			else
			{
				List<GameEntity> source = new List<GameEntity>();
				base.GameEntity.Scene.GetEntities(ref source);
				list = (from se in source
				where se.HasScriptOfType<SiegeWeapon>()
				select se.GetScriptComponents<SiegeWeapon>().FirstOrDefault<SiegeWeapon>()).ToList<SiegeWeapon>();
			}
			MBList<SynchedMissionObject> mblist = new MBList<SynchedMissionObject>();
			float num = this.Radius * this.Radius;
			foreach (SiegeWeapon siegeWeapon in list)
			{
				if (siegeWeapon.GameEntity.HasTag(this.SiegeWeaponTag) || (siegeWeapon.GameEntity.Parent.IsValid && siegeWeapon.GameEntity.Parent.HasTag(this.SiegeWeaponTag)) || (siegeWeapon.GameEntity != base.GameEntity && siegeWeapon.GameEntity.GlobalPosition.DistanceSquared(base.GameEntity.GlobalPosition) < num))
				{
					mblist.Add(siegeWeapon);
				}
			}
			return mblist;
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000B98A8 File Offset: 0x000B7AA8
		public IEnumerable<SpawnerBase> GetSpawnersForEditor()
		{
			List<GameEntity> source = new List<GameEntity>();
			base.GameEntity.Scene.GetEntities(ref source);
			IEnumerable<SpawnerBase> source2 = from se in source
			where se.HasScriptOfType<SpawnerBase>()
			select se.GetScriptComponents<SpawnerBase>().FirstOrDefault<SpawnerBase>();
			IEnumerable<SpawnerBase> first = from ssw in source2
			where ssw.GameEntity.HasTag(this.SiegeWeaponTag)
			select ssw;
			Vec3 globalPosition = base.GameEntity.GlobalPosition;
			float radiusSquared = this.Radius * this.Radius;
			IEnumerable<SpawnerBase> second = from ssw in source2
			where ssw.GameEntity != this.GameEntity && ssw.GameEntity.GlobalPosition.DistanceSquared(globalPosition) < radiusSquared
			select ssw;
			return first.Concat(second).Distinct<SpawnerBase>();
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000B99C8 File Offset: 0x000B7BC8
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this._weapons = null;
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000B99D8 File Offset: 0x000B7BD8
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			foreach (GameEntity gameEntity in this._highlightedEntites)
			{
				gameEntity.SetContourColor(null, true);
			}
			this._highlightedEntites.Clear();
			if (MBEditor.IsEntitySelected(base.GameEntity))
			{
				uint num = 4294901760U;
				if (this.Radius > 0f)
				{
					DebugExtensions.RenderDebugCircleOnTerrain(base.Scene, base.GameEntity.GetGlobalFrame(), this.Radius, num, true, false);
				}
				foreach (SpawnerBase spawnerBase in this.GetSpawnersForEditor())
				{
					spawnerBase.GameEntity.SetContourColor(new uint?(num), true);
					this._highlightedEntites.Add(TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(spawnerBase.GameEntity));
				}
			}
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000B9AF4 File Offset: 0x000B7CF4
		private void OnDeploymentStateChangedAux(SynchedMissionObject targetObject)
		{
			if (this.IsDeployed)
			{
				targetObject.SetVisibleSynched(true, false);
				targetObject.SetPhysicsStateSynched(true, true);
			}
			else
			{
				targetObject.SetVisibleSynched(false, false);
				targetObject.SetPhysicsStateSynched(false, true);
			}
			Action<DeploymentPoint, SynchedMissionObject> onDeploymentStateChanged = this.OnDeploymentStateChanged;
			if (onDeploymentStateChanged != null)
			{
				onDeploymentStateChanged(this, targetObject);
			}
			SiegeWeapon siegeWeapon;
			if ((siegeWeapon = (targetObject as SiegeWeapon)) != null)
			{
				siegeWeapon.OnDeploymentStateChanged(this.IsDeployed);
			}
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000B9B54 File Offset: 0x000B7D54
		public void Deploy(Type t)
		{
			this.DeployedWeapon = this._weapons.First((SynchedMissionObject w) => MissionSiegeWeaponsController.GetWeaponType(w) == t);
			this.OnDeploymentStateChangedAux(this.DeployedWeapon);
			this.ToggleDeploymentPointVisibility(false);
			this.ToggleDeployedWeaponVisibility(true);
			Action<DeploymentPoint> onDeployOrDisband = this.OnDeployOrDisband;
			if (onDeployOrDisband == null)
			{
				return;
			}
			onDeployOrDisband(this);
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000B9BB6 File Offset: 0x000B7DB6
		public void Deploy(SiegeWeapon s)
		{
			this.DeployedWeapon = s;
			this.DisbandedWeapon = null;
			this.OnDeploymentStateChangedAux(s);
			this.ToggleDeploymentPointVisibility(false);
			this.ToggleDeployedWeaponVisibility(true);
			Action<DeploymentPoint> onDeployOrDisband = this.OnDeployOrDisband;
			if (onDeployOrDisband == null)
			{
				return;
			}
			onDeployOrDisband(this);
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000B9BEC File Offset: 0x000B7DEC
		public ScriptComponentBehavior Disband()
		{
			this.ToggleDeploymentPointVisibility(true);
			this.ToggleDeployedWeaponVisibility(false);
			this.DisbandedWeapon = this.DeployedWeapon;
			this.DeployedWeapon = null;
			this.OnDeploymentStateChangedAux(this.DisbandedWeapon);
			Action<DeploymentPoint> onDeployOrDisband = this.OnDeployOrDisband;
			if (onDeployOrDisband != null)
			{
				onDeployOrDisband(this);
			}
			return this.DisbandedWeapon;
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x000B9C3E File Offset: 0x000B7E3E
		public IEnumerable<Type> DeployableWeaponTypes
		{
			get
			{
				return this.DeployableWeapons.Select(new Func<SynchedMissionObject, Type>(MissionSiegeWeaponsController.GetWeaponType));
			}
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000B9C58 File Offset: 0x000B7E58
		public void Hide()
		{
			this.ToggleDeploymentPointVisibility(false);
			foreach (SynchedMissionObject synchedMissionObject in this.GetWeaponsUnder())
			{
				if (synchedMissionObject != null)
				{
					synchedMissionObject.SetVisibleSynched(false, false);
					synchedMissionObject.SetPhysicsStateSynched(false, true);
				}
			}
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000B9CC0 File Offset: 0x000B7EC0
		public void Show()
		{
			this.ToggleDeploymentPointVisibility(!this.IsDeployed);
			if (this.IsDeployed)
			{
				this.ToggleDeployedWeaponVisibility(true);
			}
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000B9CE0 File Offset: 0x000B7EE0
		private void ToggleDeploymentPointVisibility(bool visible)
		{
			this.SetVisibleSynched(visible, false);
			this.SetPhysicsStateSynched(visible, true);
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000B9CF2 File Offset: 0x000B7EF2
		private void ToggleDeployedWeaponVisibility(bool visible)
		{
			this.ToggleWeaponVisibility(visible, this.DeployedWeapon);
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x000B9D04 File Offset: 0x000B7F04
		public void ToggleWeaponVisibility(bool visible, SynchedMissionObject weapon)
		{
			WeakGameEntity weakGameEntity = (weapon != null) ? weapon.GameEntity.Parent : WeakGameEntity.Invalid;
			SynchedMissionObject synchedMissionObject = weakGameEntity.IsValid ? weakGameEntity.GetFirstScriptOfType<SynchedMissionObject>() : null;
			if (synchedMissionObject != null)
			{
				synchedMissionObject.SetVisibleSynched(visible, false);
				synchedMissionObject.SetPhysicsStateSynched(visible, true);
			}
			else
			{
				if (weapon != null)
				{
					weapon.SetVisibleSynched(visible, false);
				}
				if (weapon != null)
				{
					weapon.SetPhysicsStateSynched(visible, true);
				}
			}
			if (weapon is SiegeWeapon && weapon.GameEntity.Parent.IsValid)
			{
				foreach (WeakGameEntity weakGameEntity2 in weapon.GameEntity.Parent.GetChildren())
				{
					SiegeMachineStonePile firstScriptOfType = weakGameEntity2.GetFirstScriptOfType<SiegeMachineStonePile>();
					if (firstScriptOfType != null)
					{
						firstScriptOfType.SetPhysicsStateSynched(visible, true);
						break;
					}
				}
			}
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x000B9DEC File Offset: 0x000B7FEC
		public void HideAllWeapons()
		{
			foreach (SynchedMissionObject weapon in this.DeployableWeapons)
			{
				this.ToggleWeaponVisibility(false, weapon);
			}
		}

		// Token: 0x0400132F RID: 4911
		public BattleSideEnum Side = BattleSideEnum.Attacker;

		// Token: 0x04001330 RID: 4912
		public float Radius = 3f;

		// Token: 0x04001331 RID: 4913
		public string SiegeWeaponTag = "dpWeapon";

		// Token: 0x04001332 RID: 4914
		private readonly List<GameEntity> _highlightedEntites = new List<GameEntity>();

		// Token: 0x04001333 RID: 4915
		private DeploymentPoint.DeploymentPointType _deploymentPointType;

		// Token: 0x04001334 RID: 4916
		private List<SiegeLadder> _associatedSiegeLadders;

		// Token: 0x04001335 RID: 4917
		private bool _isBreachSideDeploymentPoint;

		// Token: 0x04001336 RID: 4918
		private MBList<SynchedMissionObject> _weapons;

		// Token: 0x0200061A RID: 1562
		public enum DeploymentPointType
		{
			// Token: 0x040020A0 RID: 8352
			BatteringRam,
			// Token: 0x040020A1 RID: 8353
			TowerLadder,
			// Token: 0x040020A2 RID: 8354
			Breach,
			// Token: 0x040020A3 RID: 8355
			Ranged
		}

		// Token: 0x0200061B RID: 1563
		public enum DeploymentPointState
		{
			// Token: 0x040020A5 RID: 8357
			NotDeployed,
			// Token: 0x040020A6 RID: 8358
			BatteringRam,
			// Token: 0x040020A7 RID: 8359
			SiegeLadder,
			// Token: 0x040020A8 RID: 8360
			SiegeTower,
			// Token: 0x040020A9 RID: 8361
			Breach,
			// Token: 0x040020AA RID: 8362
			Ranged
		}
	}
}
