using System;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.DotNet;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000BA RID: 186
	public class ShipMangonel : Mangonel
	{
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00070490 File Offset: 0x0006E690
		public override string MultipleProjectileId
		{
			get
			{
				return "mangonel_c_grapeshot_stack";
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00070497 File Offset: 0x0006E697
		public override float DirectionRestriction
		{
			get
			{
				return this._directionRestriction;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0007049F File Offset: 0x0006E69F
		public override string MultipleProjectileFlyingId
		{
			get
			{
				return "mangonel_c_grapeshot_projectile";
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x000704A6 File Offset: 0x0006E6A6
		public override string MultipleFireProjectileId
		{
			get
			{
				return "mangonel_c_grapeshot_fire_stack";
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x000704AD File Offset: 0x0006E6AD
		public override string MultipleFireProjectileFlyingId
		{
			get
			{
				return "mangonel_c_grapeshot_fire_projectile";
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x000704B4 File Offset: 0x0006E6B4
		protected override float ReloadSpeedMultiplier
		{
			get
			{
				return 6.2f;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x000704BB File Offset: 0x0006E6BB
		protected override float HorizontalAimSensitivity
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x000704C4 File Offset: 0x0006E6C4
		protected override void OnInit()
		{
			this._ship = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
			base.OnInit();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.IsDisabledForPlayers = true;
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00070560 File Offset: 0x0006E760
		private void OnShipSpawned(MissionShip ship)
		{
			if (ship == this._ship)
			{
				this.DefaultSide = ship.BattleSide;
			}
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
		}

		// Token: 0x04000911 RID: 2321
		private MissionShip _ship;

		// Token: 0x04000912 RID: 2322
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000913 RID: 2323
		[EditableScriptComponentVariable(true, "")]
		private float _directionRestriction = 2.0943952f;
	}
}
