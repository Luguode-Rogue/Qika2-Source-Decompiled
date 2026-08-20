using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200018C RID: 396
	public abstract class TeamAISiegeComponent : TeamAIComponent
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x0004EBB4 File Offset: 0x0004CDB4
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x0004EBBB File Offset: 0x0004CDBB
		public static List<SiegeLane> SiegeLanes { get; private set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x0004EBC3 File Offset: 0x0004CDC3
		// (set) Token: 0x0600152D RID: 5421 RVA: 0x0004EBCA File Offset: 0x0004CDCA
		public static SiegeQuerySystem QuerySystem { get; protected set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x0004EBD2 File Offset: 0x0004CDD2
		public CastleGate OuterGate { get; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0004EBDA File Offset: 0x0004CDDA
		public List<IPrimarySiegeWeapon> PrimarySiegeWeapons { get; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x0004EBE2 File Offset: 0x0004CDE2
		public CastleGate InnerGate { get; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x0004EBEA File Offset: 0x0004CDEA
		public MBReadOnlyList<SiegeLadder> Ladders
		{
			get
			{
				return this._ladders;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x0004EBF2 File Offset: 0x0004CDF2
		// (set) Token: 0x06001533 RID: 5427 RVA: 0x0004EBFA File Offset: 0x0004CDFA
		public bool AreLaddersReady { get; private set; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x0004EC03 File Offset: 0x0004CE03
		// (set) Token: 0x06001535 RID: 5429 RVA: 0x0004EC0B File Offset: 0x0004CE0B
		public List<int> DifficultNavmeshIDs { get; private set; }

		// Token: 0x06001536 RID: 5430 RVA: 0x0004EC14 File Offset: 0x0004CE14
		protected TeamAISiegeComponent(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			this.CastleGates = currentMission.ActiveMissionObjects.FindAllWithType<CastleGate>().ToList<CastleGate>();
			this.WallSegments = currentMission.ActiveMissionObjects.FindAllWithType<WallSegment>().ToList<WallSegment>();
			this.OuterGate = this.CastleGates.FirstOrDefault((CastleGate g) => g.GameEntity.HasTag("outer_gate"));
			this.InnerGate = this.CastleGates.FirstOrDefault((CastleGate g) => g.GameEntity.HasTag("inner_gate"));
			this.SceneSiegeWeapons = Mission.Current.MissionObjects.FindAllWithType<SiegeWeapon>().ToList<SiegeWeapon>();
			this._ladders = this.SceneSiegeWeapons.OfType<SiegeLadder>().ToMBList<SiegeLadder>();
			this.Ram = (this.SceneSiegeWeapons.FirstOrDefault((SiegeWeapon ssw) => ssw is BatteringRam) as BatteringRam);
			this.SiegeTowers = this.SceneSiegeWeapons.OfType<SiegeTower>().ToList<SiegeTower>();
			this.PrimarySiegeWeapons = new List<IPrimarySiegeWeapon>();
			this.PrimarySiegeWeapons.AddRange(this._ladders);
			if (this.Ram != null)
			{
				this.PrimarySiegeWeapons.Add(this.Ram);
			}
			this.PrimarySiegeWeapons.AddRange(this.SiegeTowers);
			this.PrimarySiegeWeaponNavMeshFaceIDs = new HashSet<int>();
			using (List<IPrimarySiegeWeapon>.Enumerator enumerator = this.PrimarySiegeWeapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IPrimarySiegeWeapon primarySiegeWeapon;
					List<int> other;
					if ((primarySiegeWeapon = enumerator.Current) != null && primarySiegeWeapon.GetNavmeshFaceIds(out other))
					{
						this.PrimarySiegeWeaponNavMeshFaceIDs.UnionWith(other);
					}
				}
			}
			this.CastleKeyPositions = new List<MissionObject>();
			this.CastleKeyPositions.AddRange(this.CastleGates);
			this.CastleKeyPositions.AddRange(this.WallSegments);
			TeamAISiegeComponent.SiegeLanes = new List<SiegeLane>();
			int i;
			int j;
			for (i = 0; i < 3; i = j + 1)
			{
				TeamAISiegeComponent.SiegeLanes.Add(new SiegeLane((FormationAI.BehaviorSide)i, TeamAISiegeComponent.QuerySystem));
				TeamAISiegeComponent.SiegeLanes[i].SetPrimarySiegeWeapons((from psw in this.PrimarySiegeWeapons
				where psw.WeaponSide == (FormationAI.BehaviorSide)i
				select psw into um
				select um).ToList<IPrimarySiegeWeapon>());
				TeamAISiegeComponent.SiegeLanes[i].SetDefensePoints((from ckp in this.CastleKeyPositions
				where ((ICastleKeyPosition)ckp).DefenseSide == (FormationAI.BehaviorSide)i
				select ckp into dp
				select (ICastleKeyPosition)dp).ToList<ICastleKeyPosition>());
				TeamAISiegeComponent.SiegeLanes[i].RefreshLane();
				j = i;
			}
			TeamAISiegeComponent.SiegeLanes.ForEach(delegate(SiegeLane sl)
			{
				sl.SetSiegeQuerySystem(TeamAISiegeComponent.QuerySystem);
			});
			this.DifficultNavmeshIDs = new List<int>();
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0004EF50 File Offset: 0x0004D150
		protected internal override void Tick(float dt)
		{
			if (!this._noProperLaneRemains)
			{
				int num = 0;
				SiegeLane siegeLane = null;
				foreach (SiegeLane siegeLane2 in TeamAISiegeComponent.SiegeLanes)
				{
					siegeLane2.RefreshLane();
					siegeLane2.DetermineLaneState();
					if (siegeLane2.IsBreach)
					{
						num++;
					}
					else
					{
						siegeLane = siegeLane2;
					}
				}
				if (siegeLane != null && num >= 2 && !siegeLane.IsOpen && siegeLane.LaneState >= SiegeLane.LaneStateEnum.Used)
				{
					siegeLane.SetLaneState(SiegeLane.LaneStateEnum.Unused);
				}
				if (TeamAISiegeComponent.SiegeLanes.Count != 0)
				{
					goto IL_1D0;
				}
				this._noProperLaneRemains = true;
				using (IEnumerator<FormationAI.BehaviorSide> enumerator2 = (from ckp in this.CastleKeyPositions.Where(delegate(MissionObject ckp)
				{
					CastleGate castleGate;
					return (castleGate = (ckp as CastleGate)) != null && castleGate.DefenseSide != FormationAI.BehaviorSide.BehaviorSideNotSet;
				})
				select ((CastleGate)ckp).DefenseSide).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						FormationAI.BehaviorSide difficultLaneSide = enumerator2.Current;
						SiegeLane siegeLane3 = new SiegeLane(difficultLaneSide, TeamAISiegeComponent.QuerySystem);
						siegeLane3.SetPrimarySiegeWeapons(new List<IPrimarySiegeWeapon>());
						siegeLane3.SetDefensePoints((from ckp in this.CastleKeyPositions
						where ((ICastleKeyPosition)ckp).DefenseSide == difficultLaneSide && ckp is CastleGate
						select ckp into dp
						select dp as ICastleKeyPosition).ToList<ICastleKeyPosition>());
						siegeLane3.RefreshLane();
						siegeLane3.DetermineLaneState();
						TeamAISiegeComponent.SiegeLanes.Add(siegeLane3);
					}
					goto IL_1D0;
				}
			}
			foreach (SiegeLane siegeLane4 in TeamAISiegeComponent.SiegeLanes)
			{
				siegeLane4.RefreshLane();
				siegeLane4.DetermineLaneState();
			}
			IL_1D0:
			base.Tick(dt);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0004F15C File Offset: 0x0004D35C
		public static void OnMissionFinalize()
		{
			if (TeamAISiegeComponent.SiegeLanes != null)
			{
				TeamAISiegeComponent.SiegeLanes.Clear();
				TeamAISiegeComponent.SiegeLanes = null;
			}
			TeamAISiegeComponent.QuerySystem = null;
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0004F17C File Offset: 0x0004D37C
		public bool CalculateIsChargePastWallsApplicable(FormationAI.BehaviorSide side)
		{
			if (Mission.Current.MissionTeamAIType == Mission.MissionTeamAITypeEnum.SallyOut)
			{
				return false;
			}
			if (side == FormationAI.BehaviorSide.BehaviorSideNotSet && this.InnerGate != null && !this.InnerGate.IsGateOpen)
			{
				return false;
			}
			foreach (SiegeLane siegeLane in TeamAISiegeComponent.SiegeLanes)
			{
				if (side == FormationAI.BehaviorSide.BehaviorSideNotSet)
				{
					if (!siegeLane.IsOpen)
					{
						return false;
					}
				}
				else if (side == siegeLane.LaneSide)
				{
					return siegeLane.IsOpen && (siegeLane.IsBreach || (siegeLane.HasGate && (this.InnerGate == null || this.InnerGate.IsGateOpen)));
				}
			}
			return true;
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0004F248 File Offset: 0x0004D448
		public void SetAreLaddersReady(bool areLaddersReady)
		{
			this.AreLaddersReady = areLaddersReady;
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0004F251 File Offset: 0x0004D451
		public bool CalculateIsAnyLaneOpenToGetInside()
		{
			return TeamAISiegeComponent.SiegeLanes.Any((SiegeLane sl) => sl.IsOpen);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0004F27C File Offset: 0x0004D47C
		public bool CalculateIsAnyLaneOpenToGoOutside()
		{
			return TeamAISiegeComponent.SiegeLanes.Any(delegate(SiegeLane sl)
			{
				if (!sl.IsOpen)
				{
					return false;
				}
				if (!sl.IsBreach && !sl.HasGate)
				{
					return sl.PrimarySiegeWeapons.Any((IPrimarySiegeWeapon psw) => psw is SiegeTower);
				}
				return true;
			});
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0004F2A7 File Offset: 0x0004D4A7
		public bool IsPrimarySiegeWeaponNavmeshFaceId(int id)
		{
			return this.PrimarySiegeWeaponNavMeshFaceIDs.Contains(id);
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0004F2B8 File Offset: 0x0004D4B8
		public static bool IsFormationGroupInsideCastle(MBList<Formation> formationGroup, bool includeOnlyPositionedUnits, float thresholdPercentage = 0.4f)
		{
			int num = 0;
			foreach (Formation formation in formationGroup)
			{
				num += (includeOnlyPositionedUnits ? formation.Arrangement.PositionedUnitCount : formation.CountOfUnits);
			}
			float num2 = (float)num * thresholdPercentage;
			foreach (Formation formation2 in formationGroup)
			{
				if (formation2.CountOfUnits > 0)
				{
					num2 -= (float)formation2.CountUnitsOnNavMeshIDMod10(1, includeOnlyPositionedUnits);
					if (num2 <= 0f)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x0004F380 File Offset: 0x0004D580
		public static bool IsFormationInsideCastle(Formation formation, bool includeOnlyPositionedUnits, float thresholdPercentage = 0.4f)
		{
			int num = includeOnlyPositionedUnits ? formation.Arrangement.PositionedUnitCount : formation.CountOfUnits;
			float num2 = (float)num * thresholdPercentage;
			if (num == 0)
			{
				return !(formation.Team.TeamAI is TeamAISiegeAttacker) && !(formation.Team.TeamAI is TeamAISallyOutDefender) && (formation.Team.TeamAI is TeamAISiegeDefender || formation.Team.TeamAI is TeamAISallyOutAttacker);
			}
			if (includeOnlyPositionedUnits)
			{
				return (float)formation.QuerySystem.InsideCastleUnitCountPositioned >= num2;
			}
			return (float)formation.QuerySystem.InsideCastleUnitCountIncludingUnpositioned >= num2;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0004F420 File Offset: 0x0004D620
		public bool IsCastleBreached()
		{
			int num = 0;
			int num2 = 0;
			foreach (Formation formation in this.Mission.AttackerTeam.FormationsIncludingSpecialAndEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					num2++;
					if (TeamAISiegeComponent.IsFormationInsideCastle(formation, true, 0.4f))
					{
						num++;
					}
				}
			}
			if (this.Mission.AttackerAllyTeam != null)
			{
				foreach (Formation formation2 in this.Mission.AttackerAllyTeam.FormationsIncludingSpecialAndEmpty)
				{
					if (formation2.CountOfUnits > 0)
					{
						num2++;
						if (TeamAISiegeComponent.IsFormationInsideCastle(formation2, true, 0.4f))
						{
							num++;
						}
					}
				}
			}
			return (float)num >= (float)num2 * 0.7f;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0004F51C File Offset: 0x0004D71C
		public override void OnDeploymentFinished()
		{
			foreach (SiegeLadder siegeLadder in from l in this._ladders
			where !l.IsDisabled
			select l)
			{
				this.DifficultNavmeshIDs.Add(siegeLadder.OnWallNavMeshId);
			}
			foreach (SiegeTower siegeTower in this.SiegeTowers)
			{
				this.DifficultNavmeshIDs.AddRange(siegeTower.CollectGetDifficultNavmeshIDs());
			}
			foreach (Formation formation in this.Team.FormationsIncludingEmpty)
			{
				formation.OnDeploymentFinished();
			}
		}

		// Token: 0x040005B8 RID: 1464
		public const int InsideCastleNavMeshID = 1;

		// Token: 0x040005B9 RID: 1465
		public const int SiegeTokenForceSize = 15;

		// Token: 0x040005BA RID: 1466
		private const float FormationInsideCastleThresholdPercentage = 0.4f;

		// Token: 0x040005BB RID: 1467
		private const float CastleBreachThresholdPercentage = 0.7f;

		// Token: 0x040005BE RID: 1470
		public readonly IEnumerable<WallSegment> WallSegments;

		// Token: 0x040005BF RID: 1471
		public readonly List<SiegeWeapon> SceneSiegeWeapons;

		// Token: 0x040005C0 RID: 1472
		protected readonly IEnumerable<CastleGate> CastleGates;

		// Token: 0x040005C1 RID: 1473
		protected readonly List<SiegeTower> SiegeTowers;

		// Token: 0x040005C2 RID: 1474
		protected readonly HashSet<int> PrimarySiegeWeaponNavMeshFaceIDs;

		// Token: 0x040005C3 RID: 1475
		protected BatteringRam Ram;

		// Token: 0x040005C4 RID: 1476
		protected List<MissionObject> CastleKeyPositions;

		// Token: 0x040005C5 RID: 1477
		private readonly MBList<SiegeLadder> _ladders;

		// Token: 0x040005C6 RID: 1478
		private bool _noProperLaneRemains;
	}
}
