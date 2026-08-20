using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC
{
	// Token: 0x02000028 RID: 40
	public class ShipAssignment
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000A7C7 File Offset: 0x000089C7
		// (set) Token: 0x0600019F RID: 415 RVA: 0x0000A7CF File Offset: 0x000089CF
		public TeamSideEnum TeamSide { get; private set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000A7D8 File Offset: 0x000089D8
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x0000A7E0 File Offset: 0x000089E0
		public FormationClass FormationIndex { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000A7E9 File Offset: 0x000089E9
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000A7F1 File Offset: 0x000089F1
		public MissionShipObject MissionShipObject { get; private set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000A7FA File Offset: 0x000089FA
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000A802 File Offset: 0x00008A02
		public IShipOrigin ShipOrigin { get; private set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000A80B File Offset: 0x00008A0B
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000A813 File Offset: 0x00008A13
		public MissionShip MissionShip { get; private set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000A81C File Offset: 0x00008A1C
		public Formation Formation
		{
			get
			{
				MissionShip missionShip = this.MissionShip;
				if (missionShip == null)
				{
					return null;
				}
				return missionShip.Formation;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000A82F File Offset: 0x00008A2F
		public bool IsSet
		{
			get
			{
				return this.ShipOrigin != null && this.MissionShipObject != null;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000A844 File Offset: 0x00008A44
		public bool HasMissionShip
		{
			get
			{
				return this.IsSet && this.MissionShip != null;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000A85C File Offset: 0x00008A5C
		internal void Set(IShipOrigin shipOrigin)
		{
			this.ShipOrigin = shipOrigin;
			IShipOrigin shipOrigin2 = this.ShipOrigin;
			if (!string.IsNullOrEmpty((shipOrigin2 != null) ? shipOrigin2.OriginShipId : null))
			{
				this.MissionShipObject = MBObjectManager.Instance.GetObject<MissionShipObject>(this.ShipOrigin.OriginShipId);
			}
			this.MissionShip = null;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000A8AB File Offset: 0x00008AAB
		internal void RemoveShip()
		{
			this.MissionShip = null;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000A8B4 File Offset: 0x00008AB4
		internal void Clear()
		{
			this.ShipOrigin = null;
			this.MissionShipObject = null;
			this.MissionShip = null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000A8CB File Offset: 0x00008ACB
		internal void SetMissionShip(MissionShip missionShip)
		{
			this.MissionShip = missionShip;
			this.ShipOrigin = missionShip.ShipOrigin;
			this.MissionShipObject = missionShip.MissionShipObject;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000A8EC File Offset: 0x00008AEC
		internal static ShipAssignment Create(TeamSideEnum teamSide, FormationClass formationIndex, IShipOrigin shipOrigin = null)
		{
			return new ShipAssignment(teamSide, formationIndex, shipOrigin);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A8F6 File Offset: 0x00008AF6
		private ShipAssignment(TeamSideEnum teamSide, FormationClass formationIndex, IShipOrigin shipOrigin = null)
		{
			this.ShipOrigin = shipOrigin;
			this.TeamSide = teamSide;
			this.FormationIndex = formationIndex;
			if (shipOrigin != null)
			{
				this.Set(shipOrigin);
				return;
			}
			this.ShipOrigin = null;
			this.MissionShipObject = null;
			this.MissionShip = null;
		}
	}
}
