using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000182 RID: 386
	public class SiegeLane
	{
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x0004C9C8 File Offset: 0x0004ABC8
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x0004C9D0 File Offset: 0x0004ABD0
		public SiegeLane.LaneStateEnum LaneState { get; private set; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0004C9D9 File Offset: 0x0004ABD9
		public FormationAI.BehaviorSide LaneSide { get; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0004C9E1 File Offset: 0x0004ABE1
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0004C9E9 File Offset: 0x0004ABE9
		public List<IPrimarySiegeWeapon> PrimarySiegeWeapons { get; private set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0004C9F2 File Offset: 0x0004ABF2
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x0004C9FA File Offset: 0x0004ABFA
		public bool IsOpen { get; private set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0004CA03 File Offset: 0x0004AC03
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x0004CA0B File Offset: 0x0004AC0B
		public bool IsBreach { get; private set; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x0004CA14 File Offset: 0x0004AC14
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x0004CA1C File Offset: 0x0004AC1C
		public bool HasGate { get; private set; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x0004CA25 File Offset: 0x0004AC25
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x0004CA2D File Offset: 0x0004AC2D
		public List<ICastleKeyPosition> DefensePoints { get; private set; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0004CA36 File Offset: 0x0004AC36
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x0004CA3E File Offset: 0x0004AC3E
		public WorldPosition DefenderOrigin { get; private set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x0004CA47 File Offset: 0x0004AC47
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x0004CA4F File Offset: 0x0004AC4F
		public WorldPosition AttackerOrigin { get; private set; }

		// Token: 0x060014D2 RID: 5330 RVA: 0x0004CA58 File Offset: 0x0004AC58
		public SiegeLane(FormationAI.BehaviorSide laneSide, SiegeQuerySystem siegeQuerySystem)
		{
			this.LaneSide = laneSide;
			this.IsOpen = false;
			this.PrimarySiegeWeapons = new List<IPrimarySiegeWeapon>();
			this.DefensePoints = new List<ICastleKeyPosition>();
			this.IsBreach = false;
			this._siegeQuerySystem = siegeQuerySystem;
			this._lastAssignedFormations = new Formation[Mission.Current.Teams.Count];
			this.HasGate = false;
			this.LaneState = SiegeLane.LaneStateEnum.Active;
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x0004CAC8 File Offset: 0x0004ACC8
		public bool CalculateIsLaneUnusable()
		{
			if (this.IsOpen)
			{
				return false;
			}
			if (this.HasGate)
			{
				for (int i = 0; i < this.DefensePoints.Count; i++)
				{
					CastleGate castleGate;
					if ((castleGate = (this.DefensePoints[i] as CastleGate)) != null && castleGate.IsGateOpen && castleGate.GameEntity.HasTag("outer_gate"))
					{
						return false;
					}
				}
			}
			for (int j = 0; j < this.PrimarySiegeWeapons.Count; j++)
			{
				IPrimarySiegeWeapon primarySiegeWeapon = this.PrimarySiegeWeapons[j];
				UsableMachine usableMachine;
				SiegeTower siegeTower;
				BatteringRam batteringRam;
				if (((usableMachine = (primarySiegeWeapon as UsableMachine)) == null || usableMachine.GameEntity.IsValid) && ((siegeTower = (primarySiegeWeapon as SiegeTower)) == null || !siegeTower.IsDestroyed) && (primarySiegeWeapon.HasCompletedAction() || (batteringRam = (primarySiegeWeapon as BatteringRam)) == null || !batteringRam.IsDestroyed))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0004CBA8 File Offset: 0x0004ADA8
		public Formation GetLastAssignedFormation(int teamIndex)
		{
			if (teamIndex >= 0)
			{
				return this._lastAssignedFormations[teamIndex];
			}
			return null;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0004CBB8 File Offset: 0x0004ADB8
		public void SetLaneState(SiegeLane.LaneStateEnum newLaneState)
		{
			this.LaneState = newLaneState;
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0004CBC1 File Offset: 0x0004ADC1
		public void SetLastAssignedFormation(int teamIndex, Formation formation)
		{
			if (teamIndex >= 0)
			{
				this._lastAssignedFormations[teamIndex] = formation;
			}
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0004CBD0 File Offset: 0x0004ADD0
		public void SetSiegeQuerySystem(SiegeQuerySystem siegeQuerySystem)
		{
			this._siegeQuerySystem = siegeQuerySystem;
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0004CBDC File Offset: 0x0004ADDC
		public float CalculateLaneCapacity()
		{
			bool flag = false;
			for (int i = 0; i < this.DefensePoints.Count; i++)
			{
				WallSegment wallSegment;
				if ((wallSegment = (this.DefensePoints[i] as WallSegment)) != null && wallSegment.IsBreachedWall)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return 60f;
			}
			if (this.HasGate)
			{
				bool flag2 = true;
				for (int j = 0; j < this.DefensePoints.Count; j++)
				{
					CastleGate castleGate;
					if ((castleGate = (this.DefensePoints[j] as CastleGate)) != null && !castleGate.IsGateOpen)
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					return 60f;
				}
			}
			float num = 0f;
			for (int k = 0; k < this.PrimarySiegeWeapons.Count; k++)
			{
				SiegeWeapon siegeWeapon = this.PrimarySiegeWeapons[k] as SiegeWeapon;
				if ((this.PrimarySiegeWeapons[k].HasCompletedAction() || !siegeWeapon.IsDeactivated) && !siegeWeapon.IsDestroyed)
				{
					num += this.PrimarySiegeWeapons[k].SiegeWeaponPriority;
				}
			}
			return num;
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0004CCF0 File Offset: 0x0004AEF0
		public SiegeLane.LaneDefenseStates GetDefenseState()
		{
			switch (this.LaneState)
			{
			case SiegeLane.LaneStateEnum.Safe:
			case SiegeLane.LaneStateEnum.Unused:
				return SiegeLane.LaneDefenseStates.Empty;
			case SiegeLane.LaneStateEnum.Used:
			case SiegeLane.LaneStateEnum.Abandoned:
				return SiegeLane.LaneDefenseStates.Token;
			case SiegeLane.LaneStateEnum.Active:
			case SiegeLane.LaneStateEnum.Contested:
			case SiegeLane.LaneStateEnum.Conceited:
				return SiegeLane.LaneDefenseStates.Full;
			default:
				return SiegeLane.LaneDefenseStates.Full;
			}
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0004CD30 File Offset: 0x0004AF30
		private bool IsPowerBehindLane()
		{
			switch (this.LaneSide)
			{
			case FormationAI.BehaviorSide.Left:
				return this._siegeQuerySystem.LeftRegionMemberCount >= 30;
			case FormationAI.BehaviorSide.Middle:
				return this._siegeQuerySystem.MiddleRegionMemberCount >= 30;
			case FormationAI.BehaviorSide.Right:
				return this._siegeQuerySystem.RightRegionMemberCount >= 30;
			default:
				MBDebug.ShowWarning("Lane without side");
				return false;
			}
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0004CD9C File Offset: 0x0004AF9C
		public bool IsUnderAttack()
		{
			switch (this.LaneSide)
			{
			case FormationAI.BehaviorSide.Left:
				return this._siegeQuerySystem.LeftCloseAttackerCount >= 15;
			case FormationAI.BehaviorSide.Middle:
				return this._siegeQuerySystem.MiddleCloseAttackerCount >= 15;
			case FormationAI.BehaviorSide.Right:
				return this._siegeQuerySystem.RightCloseAttackerCount >= 15;
			default:
				MBDebug.ShowWarning("Lane without side");
				return false;
			}
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0004CE08 File Offset: 0x0004B008
		public bool IsDefended()
		{
			switch (this.LaneSide)
			{
			case FormationAI.BehaviorSide.Left:
				return this._siegeQuerySystem.LeftDefenderCount >= 15;
			case FormationAI.BehaviorSide.Middle:
				return this._siegeQuerySystem.MiddleDefenderCount >= 15;
			case FormationAI.BehaviorSide.Right:
				return this._siegeQuerySystem.RightDefenderCount >= 15;
			default:
				MBDebug.ShowWarning("Lane without side");
				return false;
			}
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0004CE74 File Offset: 0x0004B074
		public void DetermineLaneState()
		{
			if (this.LaneState != SiegeLane.LaneStateEnum.Conceited || this.IsDefended())
			{
				if (this.CalculateIsLaneUnusable())
				{
					this.LaneState = SiegeLane.LaneStateEnum.Safe;
				}
				else if (Mission.Current.IsTeleportingAgents)
				{
					this.LaneState = SiegeLane.LaneStateEnum.Active;
				}
				else if (!this.IsOpen)
				{
					bool flag = true;
					foreach (IPrimarySiegeWeapon primarySiegeWeapon in this.PrimarySiegeWeapons)
					{
						if (!(primarySiegeWeapon is IMoveableSiegeWeapon) || primarySiegeWeapon.HasCompletedAction() || ((SiegeWeapon)primarySiegeWeapon).IsUsed)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						this.LaneState = SiegeLane.LaneStateEnum.Unused;
					}
					else
					{
						this.LaneState = ((!this.IsPowerBehindLane()) ? SiegeLane.LaneStateEnum.Used : SiegeLane.LaneStateEnum.Active);
					}
				}
				else if (!this.IsPowerBehindLane())
				{
					this.LaneState = SiegeLane.LaneStateEnum.Abandoned;
				}
				else
				{
					this.LaneState = ((!this.IsUnderAttack() || this.IsDefended()) ? SiegeLane.LaneStateEnum.Contested : SiegeLane.LaneStateEnum.Conceited);
				}
				if (this.HasGate && this.LaneState < SiegeLane.LaneStateEnum.Active && TeamAISiegeComponent.QuerySystem.InsideAttackerCount >= 15)
				{
					this.LaneState = SiegeLane.LaneStateEnum.Active;
				}
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x0004CF9C File Offset: 0x0004B19C
		public WorldPosition GetCurrentAttackerPosition()
		{
			if (this.IsBreach)
			{
				return this.DefenderOrigin;
			}
			if (this._attackerMovableWeapon != null)
			{
				return this._attackerMovableWeapon.WaitFrame.origin.ToWorldPosition();
			}
			return this.AttackerOrigin;
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x0004CFD4 File Offset: 0x0004B1D4
		public void DetermineOrigins()
		{
			this._attackerMovableWeapon = null;
			if (this.IsBreach)
			{
				WallSegment wallSegment = this.DefensePoints.FirstOrDefault((ICastleKeyPosition dp) => dp is WallSegment && (dp as WallSegment).IsBreachedWall) as WallSegment;
				this.DefenderOrigin = wallSegment.MiddleFrame.Origin;
				this.AttackerOrigin = wallSegment.AttackerWaitFrame.Origin;
				return;
			}
			this.HasGate = this.DefensePoints.Any((ICastleKeyPosition dp) => dp is CastleGate);
			IEnumerable<IPrimarySiegeWeapon> enumerable;
			if (this.PrimarySiegeWeapons.Count != 0)
			{
				IEnumerable<IPrimarySiegeWeapon> primarySiegeWeapons = this.PrimarySiegeWeapons;
				enumerable = primarySiegeWeapons;
			}
			else
			{
				enumerable = from sw in Mission.Current.MissionObjects.FindAllWithType<SiegeWeapon>().Where(delegate(SiegeWeapon sw)
				{
					IPrimarySiegeWeapon primarySiegeWeapon;
					return (primarySiegeWeapon = (sw as IPrimarySiegeWeapon)) != null && primarySiegeWeapon.WeaponSide == this.LaneSide;
				})
				select sw as IPrimarySiegeWeapon;
			}
			IEnumerable<IPrimarySiegeWeapon> source = enumerable;
			IMoveableSiegeWeapon moveableSiegeWeapon;
			if ((moveableSiegeWeapon = (source.FirstOrDefault((IPrimarySiegeWeapon psw) => psw is IMoveableSiegeWeapon) as IMoveableSiegeWeapon)) != null)
			{
				this._attackerMovableWeapon = (moveableSiegeWeapon as SiegeWeapon);
				this.DefenderOrigin = ((moveableSiegeWeapon as IPrimarySiegeWeapon).TargetCastlePosition as ICastleKeyPosition).MiddleFrame.Origin;
				this.AttackerOrigin = moveableSiegeWeapon.GetInitialFrame().origin.ToWorldPosition();
				return;
			}
			SiegeLadder siegeLadder = source.FirstOrDefault((IPrimarySiegeWeapon psw) => psw is SiegeLadder) as SiegeLadder;
			this.DefenderOrigin = (siegeLadder.TargetCastlePosition as ICastleKeyPosition).MiddleFrame.Origin;
			this.AttackerOrigin = siegeLadder.InitialWaitPosition.GetGlobalFrame().origin.ToWorldPosition();
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0004D1A4 File Offset: 0x0004B3A4
		public void RefreshLane()
		{
			for (int i = this.PrimarySiegeWeapons.Count - 1; i >= 0; i--)
			{
				SiegeWeapon siegeWeapon;
				if ((siegeWeapon = (this.PrimarySiegeWeapons[i] as SiegeWeapon)) != null && siegeWeapon.IsDisabled)
				{
					this.PrimarySiegeWeapons.RemoveAt(i);
				}
			}
			bool flag = false;
			for (int j = 0; j < this.DefensePoints.Count; j++)
			{
				WallSegment wallSegment;
				if ((wallSegment = (this.DefensePoints[j] as WallSegment)) != null && wallSegment.IsBreachedWall)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				this.IsOpen = true;
				this.IsBreach = true;
				return;
			}
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = true;
			for (int k = 0; k < this.DefensePoints.Count; k++)
			{
				ICastleKeyPosition castleKeyPosition = this.DefensePoints[k];
				CastleGate castleGate;
				if (flag4 && (castleGate = (castleKeyPosition as CastleGate)) != null)
				{
					flag2 = true;
					flag3 = true;
					if (!castleGate.IsDestroyed && castleGate.State != CastleGate.GateState.Open)
					{
						flag4 = false;
						break;
					}
				}
				else if (!flag3 && !(castleKeyPosition is WallSegment))
				{
					flag3 = true;
				}
			}
			bool flag5 = false;
			if (!flag3)
			{
				for (int l = 0; l < this.PrimarySiegeWeapons.Count; l++)
				{
					IPrimarySiegeWeapon primarySiegeWeapon = this.PrimarySiegeWeapons[l];
					if (primarySiegeWeapon.HasCompletedAction() && !(primarySiegeWeapon as UsableMachine).IsDestroyed)
					{
						flag5 = true;
						break;
					}
				}
			}
			this.IsOpen = ((flag2 && flag4) || flag5);
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0004D308 File Offset: 0x0004B508
		public void SetPrimarySiegeWeapons(List<IPrimarySiegeWeapon> primarySiegeWeapons)
		{
			this.PrimarySiegeWeapons = primarySiegeWeapons;
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0004D314 File Offset: 0x0004B514
		public void SetDefensePoints(List<ICastleKeyPosition> defensePoints)
		{
			this.DefensePoints = defensePoints;
			foreach (ICastleKeyPosition castleKeyPosition in from psw in this.PrimarySiegeWeapons
			select psw.TargetCastlePosition as ICastleKeyPosition)
			{
				if (castleKeyPosition != null && !this.DefensePoints.Contains(castleKeyPosition))
				{
					this.DefensePoints.Add(castleKeyPosition);
				}
			}
		}

		// Token: 0x04000584 RID: 1412
		private readonly Formation[] _lastAssignedFormations;

		// Token: 0x04000585 RID: 1413
		private SiegeQuerySystem _siegeQuerySystem;

		// Token: 0x04000586 RID: 1414
		private SiegeWeapon _attackerMovableWeapon;

		// Token: 0x020004D7 RID: 1239
		public enum LaneStateEnum
		{
			// Token: 0x04001C45 RID: 7237
			Safe,
			// Token: 0x04001C46 RID: 7238
			Unused,
			// Token: 0x04001C47 RID: 7239
			Used,
			// Token: 0x04001C48 RID: 7240
			Active,
			// Token: 0x04001C49 RID: 7241
			Abandoned,
			// Token: 0x04001C4A RID: 7242
			Contested,
			// Token: 0x04001C4B RID: 7243
			Conceited
		}

		// Token: 0x020004D8 RID: 1240
		public enum LaneDefenseStates
		{
			// Token: 0x04001C4D RID: 7245
			Empty,
			// Token: 0x04001C4E RID: 7246
			Token,
			// Token: 0x04001C4F RID: 7247
			Full
		}
	}
}
