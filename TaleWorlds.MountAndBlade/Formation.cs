using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000222 RID: 546
	public sealed class Formation : IFormation
	{
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06001FCE RID: 8142 RVA: 0x0006E6AC File Offset: 0x0006C8AC
		// (remove) Token: 0x06001FCF RID: 8143 RVA: 0x0006E6E4 File Offset: 0x0006C8E4
		public event Action<Formation, Agent> OnUnitAdded;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06001FD0 RID: 8144 RVA: 0x0006E71C File Offset: 0x0006C91C
		// (remove) Token: 0x06001FD1 RID: 8145 RVA: 0x0006E754 File Offset: 0x0006C954
		public event Action<Formation, Agent> OnUnitRemoved;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06001FD2 RID: 8146 RVA: 0x0006E78C File Offset: 0x0006C98C
		// (remove) Token: 0x06001FD3 RID: 8147 RVA: 0x0006E7C4 File Offset: 0x0006C9C4
		public event Action<Formation, Agent> OnUnitAttached;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06001FD4 RID: 8148 RVA: 0x0006E7FC File Offset: 0x0006C9FC
		// (remove) Token: 0x06001FD5 RID: 8149 RVA: 0x0006E834 File Offset: 0x0006CA34
		public event Action<Formation> OnUnitCountChanged;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06001FD6 RID: 8150 RVA: 0x0006E86C File Offset: 0x0006CA6C
		// (remove) Token: 0x06001FD7 RID: 8151 RVA: 0x0006E8A4 File Offset: 0x0006CAA4
		public event Action<Formation> OnUnitSpacingChanged;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06001FD8 RID: 8152 RVA: 0x0006E8DC File Offset: 0x0006CADC
		// (remove) Token: 0x06001FD9 RID: 8153 RVA: 0x0006E914 File Offset: 0x0006CB14
		public event Action<Formation> OnTick;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001FDA RID: 8154 RVA: 0x0006E94C File Offset: 0x0006CB4C
		// (remove) Token: 0x06001FDB RID: 8155 RVA: 0x0006E984 File Offset: 0x0006CB84
		public event Action<Formation> OnWidthChanged;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06001FDC RID: 8156 RVA: 0x0006E9BC File Offset: 0x0006CBBC
		// (remove) Token: 0x06001FDD RID: 8157 RVA: 0x0006E9F4 File Offset: 0x0006CBF4
		public event Action<Formation, MovementOrder.MovementOrderEnum> OnBeforeMovementOrderApplied;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06001FDE RID: 8158 RVA: 0x0006EA2C File Offset: 0x0006CC2C
		// (remove) Token: 0x06001FDF RID: 8159 RVA: 0x0006EA64 File Offset: 0x0006CC64
		public event Action<Formation, ArrangementOrder.ArrangementOrderEnum> OnAfterArrangementOrderApplied;

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x0006EA99 File Offset: 0x0006CC99
		// (set) Token: 0x06001FE1 RID: 8161 RVA: 0x0006EAA1 File Offset: 0x0006CCA1
		public Formation.RetreatPositionCacheSystem RetreatPositionCache { get; private set; } = new Formation.RetreatPositionCacheSystem(2);

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x0006EAAA File Offset: 0x0006CCAA
		// (set) Token: 0x06001FE3 RID: 8163 RVA: 0x0006EAB2 File Offset: 0x0006CCB2
		public FormationClass RepresentativeClass { get; private set; } = FormationClass.NumberOfAllFormations;

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x0006EABB File Offset: 0x0006CCBB
		// (set) Token: 0x06001FE5 RID: 8165 RVA: 0x0006EAC3 File Offset: 0x0006CCC3
		public bool IsAIControlled { get; private set; } = true;

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x0006EACC File Offset: 0x0006CCCC
		// (set) Token: 0x06001FE7 RID: 8167 RVA: 0x0006EAD4 File Offset: 0x0006CCD4
		public Vec2 Direction { get; private set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x0006EADD File Offset: 0x0006CCDD
		// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x0006EAE5 File Offset: 0x0006CCE5
		public int UnitSpacing { get; private set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001FEA RID: 8170 RVA: 0x0006EAEE File Offset: 0x0006CCEE
		// (set) Token: 0x06001FEB RID: 8171 RVA: 0x0006EAF6 File Offset: 0x0006CCF6
		public object MovementOrderPositionLock { get; private set; } = new object();

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x0006EAFF File Offset: 0x0006CCFF
		// (set) Token: 0x06001FED RID: 8173 RVA: 0x0006EB07 File Offset: 0x0006CD07
		public object SimulationFormationLock { get; private set; } = new object();

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x0006EB10 File Offset: 0x0006CD10
		public int CountOfUnits
		{
			get
			{
				return this.Arrangement.UnitCount + this._detachedUnits.Count;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x0006EB29 File Offset: 0x0006CD29
		public int CountOfDetachedUnits
		{
			get
			{
				return this._detachedUnits.Count;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x0006EB36 File Offset: 0x0006CD36
		public int CountOfUndetachableNonPlayerUnits
		{
			get
			{
				return this._undetachableNonPlayerUnitCount;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x0006EB3E File Offset: 0x0006CD3E
		public int CountOfUnitsWithoutDetachedOnes
		{
			get
			{
				return this.Arrangement.UnitCount + this._looseDetachedUnits.Count;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x0006EB57 File Offset: 0x0006CD57
		public MBReadOnlyList<IFormationUnit> UnitsWithoutLooseDetachedOnes
		{
			get
			{
				return this.Arrangement.GetAllUnits();
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x0006EB64 File Offset: 0x0006CD64
		public int CountOfUnitsWithoutLooseDetachedOnes
		{
			get
			{
				return this.Arrangement.UnitCount;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x0006EB71 File Offset: 0x0006CD71
		public int CountOfDetachableNonPlayerUnits
		{
			get
			{
				return this.Arrangement.UnitCount - ((this.IsPlayerTroopInFormation || this.HasPlayerControlledTroop) ? 1 : 0) - this.CountOfUndetachableNonPlayerUnits;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x0006EB9A File Offset: 0x0006CD9A
		public Vec2 OrderPosition
		{
			get
			{
				return this._orderPosition.AsVec2;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x0006EBA7 File Offset: 0x0006CDA7
		public Vec3 OrderGroundPosition
		{
			get
			{
				return this._orderPosition.GetGroundVec3();
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x0006EBB4 File Offset: 0x0006CDB4
		public Vec3 OrderGroundPositionMT
		{
			get
			{
				return this._orderPosition.GetGroundVec3MT();
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x0006EBC1 File Offset: 0x0006CDC1
		public bool OrderPositionIsValid
		{
			get
			{
				return this._orderPosition.IsValid;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x0006EBCE File Offset: 0x0006CDCE
		public float Depth
		{
			get
			{
				return this.Arrangement.Depth;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x0006EBDB File Offset: 0x0006CDDB
		public float MinimumWidth
		{
			get
			{
				return this.Arrangement.MinimumWidth;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x0006EBE8 File Offset: 0x0006CDE8
		public float MaximumWidth
		{
			get
			{
				return this.Arrangement.MaximumWidth;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x0006EBF5 File Offset: 0x0006CDF5
		public float UnitDiameter
		{
			get
			{
				return Formation.GetDefaultUnitDiameter(this.CalculateHasSignificantNumberOfMounted && !(this.RidingOrder == RidingOrder.RidingOrderDismount));
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x0006EC1C File Offset: 0x0006CE1C
		public Vec2 CurrentDirection
		{
			get
			{
				return (this.QuerySystem.EstimatedDirection * 0.8f + this.Direction * 0.2f).Normalized();
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x0006EC5B File Offset: 0x0006CE5B
		public Vec2 SmoothedAverageUnitPosition
		{
			get
			{
				return this._smoothedAverageUnitPosition;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x0006EC63 File Offset: 0x0006CE63
		public MBReadOnlyList<Agent> LooseDetachedUnits
		{
			get
			{
				return this._looseDetachedUnits;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x0006EC6B File Offset: 0x0006CE6B
		public MBReadOnlyList<Agent> DetachedUnits
		{
			get
			{
				return this._detachedUnits;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x0006EC73 File Offset: 0x0006CE73
		// (set) Token: 0x06002002 RID: 8194 RVA: 0x0006EC7B File Offset: 0x0006CE7B
		public AttackEntityOrderSecondaryDetachment AttackEntityOrderSecondaryDetachment { get; private set; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x0006EC84 File Offset: 0x0006CE84
		// (set) Token: 0x06002004 RID: 8196 RVA: 0x0006EC8C File Offset: 0x0006CE8C
		public FormationAI AI { get; private set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x0006EC95 File Offset: 0x0006CE95
		// (set) Token: 0x06002006 RID: 8198 RVA: 0x0006ECA0 File Offset: 0x0006CEA0
		public Formation TargetFormation
		{
			get
			{
				return this._targetFormation;
			}
			private set
			{
				if (this._targetFormation != value)
				{
					this._targetFormation = value;
					this.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						Formation value2 = value;
						agent.SetTargetFormationIndex((value2 != null) ? value2.Index : -1);
					}, null);
				}
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002007 RID: 8199 RVA: 0x0006ECE7 File Offset: 0x0006CEE7
		// (set) Token: 0x06002008 RID: 8200 RVA: 0x0006ECEF File Offset: 0x0006CEEF
		public FormationQuerySystem QuerySystem { get; private set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x0006ECF8 File Offset: 0x0006CEF8
		// (set) Token: 0x0600200A RID: 8202 RVA: 0x0006ED00 File Offset: 0x0006CF00
		public Formation.FormationIntegrityDataGroup CachedFormationIntegrityData { get; private set; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x0006ED09 File Offset: 0x0006CF09
		// (set) Token: 0x0600200C RID: 8204 RVA: 0x0006ED11 File Offset: 0x0006CF11
		public Vec2 CachedAveragePosition { get; private set; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x0006ED1A File Offset: 0x0006CF1A
		// (set) Token: 0x0600200E RID: 8206 RVA: 0x0006ED22 File Offset: 0x0006CF22
		public WorldPosition CachedMedianPosition { get; private set; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600200F RID: 8207 RVA: 0x0006ED2B File Offset: 0x0006CF2B
		// (set) Token: 0x06002010 RID: 8208 RVA: 0x0006ED33 File Offset: 0x0006CF33
		public Vec2 CachedCurrentVelocity { get; private set; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002011 RID: 8209 RVA: 0x0006ED3C File Offset: 0x0006CF3C
		// (set) Token: 0x06002012 RID: 8210 RVA: 0x0006ED44 File Offset: 0x0006CF44
		public float CachedMovementSpeed { get; private set; } = 1f;

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002013 RID: 8211 RVA: 0x0006ED4D File Offset: 0x0006CF4D
		// (set) Token: 0x06002014 RID: 8212 RVA: 0x0006ED55 File Offset: 0x0006CF55
		public float CachedClosestEnemyFormationDistanceSquared { get; private set; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002015 RID: 8213 RVA: 0x0006ED5E File Offset: 0x0006CF5E
		public FormationQuerySystem CachedClosestEnemyFormation
		{
			get
			{
				Formation cachedClosestEnemyFormation = this._cachedClosestEnemyFormation;
				if (cachedClosestEnemyFormation == null)
				{
					return null;
				}
				return cachedClosestEnemyFormation.QuerySystem;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x0006ED71 File Offset: 0x0006CF71
		public MBReadOnlyList<IDetachment> Detachments
		{
			get
			{
				return this._detachments;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x0006ED79 File Offset: 0x0006CF79
		// (set) Token: 0x06002018 RID: 8216 RVA: 0x0006ED81 File Offset: 0x0006CF81
		public int? OverridenUnitCount { get; private set; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x0006ED8A File Offset: 0x0006CF8A
		// (set) Token: 0x0600201A RID: 8218 RVA: 0x0006ED92 File Offset: 0x0006CF92
		public bool IsSpawning { get; private set; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600201B RID: 8219 RVA: 0x0006ED9B File Offset: 0x0006CF9B
		// (set) Token: 0x0600201C RID: 8220 RVA: 0x0006EDA3 File Offset: 0x0006CFA3
		public bool IsAITickedAfterSplit { get; set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600201D RID: 8221 RVA: 0x0006EDAC File Offset: 0x0006CFAC
		// (set) Token: 0x0600201E RID: 8222 RVA: 0x0006EDB4 File Offset: 0x0006CFB4
		public bool HasPlayerControlledTroop { get; private set; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x0600201F RID: 8223 RVA: 0x0006EDBD File Offset: 0x0006CFBD
		// (set) Token: 0x06002020 RID: 8224 RVA: 0x0006EDC5 File Offset: 0x0006CFC5
		public bool IsPlayerTroopInFormation { get; private set; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002021 RID: 8225 RVA: 0x0006EDCE File Offset: 0x0006CFCE
		// (set) Token: 0x06002022 RID: 8226 RVA: 0x0006EDD6 File Offset: 0x0006CFD6
		public bool ContainsAgentVisuals { get; set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002023 RID: 8227 RVA: 0x0006EDDF File Offset: 0x0006CFDF
		// (set) Token: 0x06002024 RID: 8228 RVA: 0x0006EDE7 File Offset: 0x0006CFE7
		public Agent PlayerOwner
		{
			get
			{
				return this._playerOwner;
			}
			set
			{
				this._playerOwner = value;
				this.SetControlledByAI(value == null, false);
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x0006EE33 File Offset: 0x0006D033
		// (set) Token: 0x06002025 RID: 8229 RVA: 0x0006EDFB File Offset: 0x0006CFFB
		public string BannerCode
		{
			get
			{
				return this._bannerCode;
			}
			set
			{
				this._bannerCode = value;
				if (GameNetwork.IsServer)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new InitializeFormation(this, this.Team.TeamIndex, this._bannerCode));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06002027 RID: 8231 RVA: 0x0006EE3B File Offset: 0x0006D03B
		public bool IsSplittableByAI
		{
			get
			{
				return this.IsAIOwned && this.IsConvenientForTransfer;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x0006EE50 File Offset: 0x0006D050
		public bool IsAIOwned
		{
			get
			{
				return !this._enforceNotSplittableByAI && (this.IsAIControlled || (!this.Team.IsPlayerGeneral && (!this.Team.IsPlayerSergeant || this.PlayerOwner != Agent.Main)));
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002029 RID: 8233 RVA: 0x0006EE9F File Offset: 0x0006D09F
		public bool IsConvenientForTransfer
		{
			get
			{
				return Mission.Current.MissionTeamAIType != Mission.MissionTeamAITypeEnum.Siege || this.Team.Side != BattleSideEnum.Attacker || this.QuerySystem.InsideCastleUnitCountIncludingUnpositioned == 0;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x0006EECC File Offset: 0x0006D0CC
		public Vec2 OrderLocalAveragePosition
		{
			get
			{
				if (this._orderLocalAveragePositionIsDirty)
				{
					this._orderLocalAveragePositionIsDirty = false;
					this._orderLocalAveragePosition = default(Vec2);
					if (this.UnitsWithoutLooseDetachedOnes.Count > 0)
					{
						int num = 0;
						foreach (IFormationUnit unit in this.UnitsWithoutLooseDetachedOnes)
						{
							Vec2? localPositionOfUnitOrDefault = this.Arrangement.GetLocalPositionOfUnitOrDefault(unit);
							if (localPositionOfUnitOrDefault != null)
							{
								this._orderLocalAveragePosition += localPositionOfUnitOrDefault.Value;
								num++;
							}
						}
						if (num > 0)
						{
							this._orderLocalAveragePosition *= 1f / (float)num;
						}
					}
				}
				return this._orderLocalAveragePosition;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x0600202B RID: 8235 RVA: 0x0006EFA0 File Offset: 0x0006D1A0
		// (set) Token: 0x0600202C RID: 8236 RVA: 0x0006EFA8 File Offset: 0x0006D1A8
		public FacingOrder FacingOrder { get; private set; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x0600202D RID: 8237 RVA: 0x0006EFB1 File Offset: 0x0006D1B1
		// (set) Token: 0x0600202E RID: 8238 RVA: 0x0006EFB9 File Offset: 0x0006D1B9
		public ArrangementOrder ArrangementOrder { get; private set; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600202F RID: 8239 RVA: 0x0006EFC2 File Offset: 0x0006D1C2
		// (set) Token: 0x06002030 RID: 8240 RVA: 0x0006EFCA File Offset: 0x0006D1CA
		public FormOrder FormOrder { get; private set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002031 RID: 8241 RVA: 0x0006EFD3 File Offset: 0x0006D1D3
		// (set) Token: 0x06002032 RID: 8242 RVA: 0x0006EFDB File Offset: 0x0006D1DB
		public RidingOrder RidingOrder { get; private set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x0006EFE4 File Offset: 0x0006D1E4
		// (set) Token: 0x06002034 RID: 8244 RVA: 0x0006EFEC File Offset: 0x0006D1EC
		public FiringOrder FiringOrder { get; private set; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002035 RID: 8245 RVA: 0x0006EFF5 File Offset: 0x0006D1F5
		private bool IsSimulationFormation
		{
			get
			{
				return this.Team == null;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0006F000 File Offset: 0x0006D200
		public bool HasAnyMountedUnit
		{
			get
			{
				if (this._overridenHasAnyMountedUnit != null)
				{
					return this._overridenHasAnyMountedUnit.Value;
				}
				int num = (int)(this.QuerySystem.RangedCavalryUnitRatioReadOnly * (float)this.CountOfUnits + 1E-05f);
				int num2 = (int)(this.QuerySystem.CavalryUnitRatioReadOnly * (float)this.CountOfUnits + 1E-05f);
				return num + num2 > 0;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x0006F060 File Offset: 0x0006D260
		// (set) Token: 0x06002038 RID: 8248 RVA: 0x0006F06D File Offset: 0x0006D26D
		public float Width
		{
			get
			{
				return this.Arrangement.Width;
			}
			private set
			{
				this.Arrangement.Width = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x0006F07B File Offset: 0x0006D27B
		public bool IsDeployment
		{
			get
			{
				return Mission.Current.Mode == MissionMode.Deployment;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600203A RID: 8250 RVA: 0x0006F08A File Offset: 0x0006D28A
		public FormationClass LogicalClass
		{
			get
			{
				return this._logicalClass;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x0006F092 File Offset: 0x0006D292
		public IEnumerable<FormationClass> SecondaryLogicalClasses
		{
			get
			{
				FormationClass primaryLogicalClass = this.LogicalClass;
				if (primaryLogicalClass == FormationClass.NumberOfAllFormations)
				{
					yield break;
				}
				List<ValueTuple<FormationClass, int>> list = new List<ValueTuple<FormationClass, int>>();
				for (int i = 0; i < this._logicalClassCounts.Length; i++)
				{
					if (this._logicalClassCounts[i] > 0)
					{
						list.Add(new ValueTuple<FormationClass, int>((FormationClass)i, this._logicalClassCounts[i]));
					}
				}
				if (list.Count > 0)
				{
					list.Sort(Comparer<ValueTuple<FormationClass, int>>.Create(delegate([TupleElementNames(new string[]
					{
						"fClass",
						"count"
					})] ValueTuple<FormationClass, int> x, [TupleElementNames(new string[]
					{
						"fClass",
						"count"
					})] ValueTuple<FormationClass, int> y)
					{
						if (x.Item2 < y.Item2)
						{
							return 1;
						}
						if (x.Item2 <= y.Item2)
						{
							return 0;
						}
						return -1;
					}));
					foreach (ValueTuple<FormationClass, int> valueTuple in list)
					{
						if (valueTuple.Item1 != primaryLogicalClass)
						{
							yield return valueTuple.Item1;
						}
					}
					List<ValueTuple<FormationClass, int>>.Enumerator enumerator = default(List<ValueTuple<FormationClass, int>>.Enumerator);
				}
				yield break;
				yield break;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x0006F0A2 File Offset: 0x0006D2A2
		// (set) Token: 0x0600203D RID: 8253 RVA: 0x0006F0AC File Offset: 0x0006D2AC
		public IFormationArrangement Arrangement
		{
			get
			{
				return this._arrangement;
			}
			set
			{
				if (this._arrangement != null)
				{
					this._arrangement.OnWidthChanged -= this.Arrangement_OnWidthChanged;
					this._arrangement.OnShapeChanged -= this.Arrangement_OnShapeChanged;
				}
				this._arrangement = value;
				if (this._arrangement != null)
				{
					this._arrangement.OnWidthChanged += this.Arrangement_OnWidthChanged;
					this._arrangement.OnShapeChanged += this.Arrangement_OnShapeChanged;
				}
				this.Arrangement_OnWidthChanged();
				this.Arrangement_OnShapeChanged();
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x0006F138 File Offset: 0x0006D338
		public FormationClass PhysicalClass
		{
			get
			{
				return this.QuerySystem.MainClass;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x0006F145 File Offset: 0x0006D345
		public IEnumerable<FormationClass> SecondaryPhysicalClasses
		{
			get
			{
				FormationClass primaryPhysicalClass = this.PhysicalClass;
				if (primaryPhysicalClass != FormationClass.Infantry && this.QuerySystem.InfantryUnitRatio > 0f)
				{
					yield return FormationClass.Infantry;
				}
				if (primaryPhysicalClass != FormationClass.Ranged && this.QuerySystem.RangedUnitRatio > 0f)
				{
					yield return FormationClass.Ranged;
				}
				if (primaryPhysicalClass != FormationClass.Cavalry && this.QuerySystem.CavalryUnitRatio > 0f)
				{
					yield return FormationClass.Cavalry;
				}
				if (primaryPhysicalClass != FormationClass.HorseArcher && this.QuerySystem.RangedCavalryUnitRatio > 0f)
				{
					yield return FormationClass.HorseArcher;
				}
				yield break;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x0006F158 File Offset: 0x0006D358
		public float Interval
		{
			get
			{
				if (this.CalculateHasSignificantNumberOfMounted && !(this.RidingOrder == RidingOrder.RidingOrderDismount))
				{
					return Formation.CavalryInterval(this.UnitSpacing) * this.Arrangement.IntervalMultiplier;
				}
				return Formation.InfantryInterval(this.UnitSpacing) * this.Arrangement.IntervalMultiplier;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x0006F1AE File Offset: 0x0006D3AE
		public bool CalculateHasSignificantNumberOfMounted
		{
			get
			{
				if (this._overridenHasAnyMountedUnit != null)
				{
					return this._overridenHasAnyMountedUnit.Value;
				}
				return this.QuerySystem.CavalryUnitRatio + this.QuerySystem.RangedCavalryUnitRatio >= 0.1f;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x0006F1EC File Offset: 0x0006D3EC
		public float Distance
		{
			get
			{
				if (this.CalculateHasSignificantNumberOfMounted && !(this.RidingOrder == RidingOrder.RidingOrderDismount))
				{
					return Formation.CavalryDistance(this.UnitSpacing) * this.Arrangement.DistanceMultiplier;
				}
				return Formation.InfantryDistance(this.UnitSpacing) * this.Arrangement.DistanceMultiplier;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x0006F244 File Offset: 0x0006D444
		public Vec2 CurrentPosition
		{
			get
			{
				ColumnFormation columnFormation;
				if ((columnFormation = (this.Arrangement as ColumnFormation)) != null)
				{
					if (this.CountOfUnitsWithoutDetachedOnes <= 0)
					{
						return this.OrderPosition;
					}
					Agent agent = (columnFormation.GetUnit(columnFormation.VanguardFileIndex, 0) ?? columnFormation.Vanguard) as Agent;
					if (agent != null)
					{
						return agent.Position.AsVec2;
					}
				}
				return this.CachedAveragePosition + this.CurrentDirection.TransformToParentUnitF(-this.OrderLocalAveragePosition);
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x0006F2C3 File Offset: 0x0006D4C3
		// (set) Token: 0x06002045 RID: 8261 RVA: 0x0006F2CB File Offset: 0x0006D4CB
		public Agent Captain
		{
			get
			{
				return this._captain;
			}
			set
			{
				if (this._captain != value)
				{
					this._captain = value;
					this.OnCaptainChanged();
				}
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x0006F2E3 File Offset: 0x0006D4E3
		public float MinimumDistance
		{
			get
			{
				return Formation.GetDefaultMinimumUnitDistance(this.HasAnyMountedUnit && !(this.RidingOrder == RidingOrder.RidingOrderDismount));
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0006F308 File Offset: 0x0006D508
		public bool IsLoose
		{
			get
			{
				return ArrangementOrder.GetUnitLooseness(this.ArrangementOrder.OrderEnum);
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x0006F31A File Offset: 0x0006D51A
		public float MinimumInterval
		{
			get
			{
				return Formation.GetDefaultMinimumUnitInterval(this.HasAnyMountedUnit && !(this.RidingOrder == RidingOrder.RidingOrderDismount));
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x0006F33F File Offset: 0x0006D53F
		public float MaximumInterval
		{
			get
			{
				return Formation.GetDefaultUnitInterval(this.HasAnyMountedUnit && !(this.RidingOrder == RidingOrder.RidingOrderDismount), ArrangementOrder.GetUnitSpacingOf(this.ArrangementOrder.OrderEnum));
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600204A RID: 8266 RVA: 0x0006F374 File Offset: 0x0006D574
		public float MaximumDistance
		{
			get
			{
				return Formation.GetDefaultUnitDistance(this.HasAnyMountedUnit && !(this.RidingOrder == RidingOrder.RidingOrderDismount), ArrangementOrder.GetUnitSpacingOf(this.ArrangementOrder.OrderEnum));
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x0006F3A9 File Offset: 0x0006D5A9
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x0006F3B1 File Offset: 0x0006D5B1
		internal bool PostponeCostlyOperations { get; private set; }

		// Token: 0x0600204D RID: 8269 RVA: 0x0006F3BC File Offset: 0x0006D5BC
		public Formation(Team team, int index)
		{
			this.Team = team;
			this.Index = index;
			this.FormationIndex = (FormationClass)index;
			this.IsSpawning = false;
			this.Reset();
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x0006F464 File Offset: 0x0006D664
		~Formation()
		{
			if (!this.IsSimulationFormation)
			{
				Formation._simulationFormationTemp = null;
			}
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x0006F498 File Offset: 0x0006D698
		bool IFormation.GetIsLocalPositionAvailable(Vec2 localPosition, Vec2? nearestAvailableUnitPositionLocal)
		{
			Vec2 v = this.Direction.TransformToParentUnitF(localPosition);
			WorldPosition worldPosition = this.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.NavMeshVec3);
			worldPosition.SetVec2(this.OrderPosition + v);
			WorldPosition worldPosition2 = WorldPosition.Invalid;
			if (nearestAvailableUnitPositionLocal != null)
			{
				v = this.Direction.TransformToParentUnitF(nearestAvailableUnitPositionLocal.Value);
				worldPosition2 = this.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.NavMeshVec3);
				worldPosition2.SetVec2(this.OrderPosition + v);
			}
			float manhattanDistance = MathF.Abs(localPosition.x) + MathF.Abs(localPosition.y) + (this.Interval + this.Distance) * 2f;
			return Mission.Current.IsFormationUnitPositionAvailableMT(ref this._orderPosition, ref worldPosition, ref worldPosition2, manhattanDistance, this.Team);
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x0006F55C File Offset: 0x0006D75C
		IFormationUnit IFormation.GetClosestUnitTo(Vec2 localPosition, MBList<IFormationUnit> unitsWithSpaces, float? maxDistance)
		{
			Vec2 v = this.Direction.TransformToParentUnitF(localPosition);
			Vec2 position = this.OrderPosition + v;
			return this.GetClosestUnitToAux(position, unitsWithSpaces, maxDistance);
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x0006F590 File Offset: 0x0006D790
		IFormationUnit IFormation.GetClosestUnitTo(IFormationUnit targetUnit, MBList<IFormationUnit> unitsWithSpaces, float? maxDistance)
		{
			return this.GetClosestUnitToAux(((Agent)targetUnit).Position.AsVec2, unitsWithSpaces, maxDistance);
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x0006F5B8 File Offset: 0x0006D7B8
		void IFormation.SetUnitToFollow(IFormationUnit unit, IFormationUnit toFollow, Vec2 vector)
		{
			Agent agent = unit as Agent;
			Agent followAgent = toFollow as Agent;
			agent.SetColumnwiseFollowAgent(followAgent, ref vector);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x0006F5DC File Offset: 0x0006D7DC
		bool IFormation.BatchUnitPositions(MBArrayList<Vec2i> orderedPositionIndices, MBArrayList<Vec2> orderedLocalPositions, MBList2D<int> availabilityTable, MBList2D<WorldPosition> globalPositionTable, int fileCount, int rankCount)
		{
			if (this._orderPosition.IsValid && this._orderPosition.GetNavMesh() != UIntPtr.Zero)
			{
				Mission.Current.BatchFormationUnitPositions(orderedPositionIndices, orderedLocalPositions, availabilityTable, globalPositionTable, this._orderPosition, this.Direction, fileCount, rankCount, Mission.Current.IsSiegeBattle);
				return true;
			}
			return false;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x0006F639 File Offset: 0x0006D839
		public WorldPosition CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			if (worldPositionEnforcedCache != WorldPosition.WorldPositionEnforcedCache.NavMeshVec3)
			{
				if (worldPositionEnforcedCache == WorldPosition.WorldPositionEnforcedCache.GroundVec3)
				{
					this._orderPosition.GetGroundVec3();
				}
			}
			else
			{
				this._orderPosition.GetNavMeshVec3();
			}
			return this._orderPosition;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0006F665 File Offset: 0x0006D865
		public WorldPosition CreateNewOrderWorldPositionMT(WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			if (worldPositionEnforcedCache != WorldPosition.WorldPositionEnforcedCache.NavMeshVec3)
			{
				if (worldPositionEnforcedCache == WorldPosition.WorldPositionEnforcedCache.GroundVec3)
				{
					this._orderPosition.GetGroundVec3MT();
				}
			}
			else
			{
				this._orderPosition.GetNavMeshVec3MT();
			}
			return this._orderPosition;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0006F694 File Offset: 0x0006D894
		public void SetMovementOrder(MovementOrder input)
		{
			Action<Formation, MovementOrder.MovementOrderEnum> onBeforeMovementOrderApplied = this.OnBeforeMovementOrderApplied;
			if (onBeforeMovementOrderApplied != null)
			{
				onBeforeMovementOrderApplied(this, input.OrderEnum);
			}
			if (input.OrderEnum == MovementOrder.MovementOrderEnum.Invalid)
			{
				input = MovementOrder.MovementOrderStop;
			}
			bool flag = !this._movementOrder.AreOrdersPracticallySame(this._movementOrder, input, this.IsAIControlled);
			if (flag)
			{
				this._movementOrder.OnCancel(this);
			}
			if (flag)
			{
				if (MovementOrder.GetMovementOrderDefensivenessChange(this._movementOrder.OrderEnum, input.OrderEnum) != 0)
				{
					if (MovementOrder.GetMovementOrderDefensiveness(input.OrderEnum) == 0)
					{
						this._formationOrderDefensivenessFactor = 0;
					}
					else
					{
						this._formationOrderDefensivenessFactor = MovementOrder.GetMovementOrderDefensiveness(input.OrderEnum) + ArrangementOrder.GetArrangementOrderDefensiveness(this.ArrangementOrder.OrderEnum);
					}
					this.UpdateAgentDrivenPropertiesBasedOnOrderDefensiveness();
				}
				this._movementOrder = input;
				this._movementOrder.OnApply(this);
			}
			this.SetTargetFormation(null);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0006F764 File Offset: 0x0006D964
		public void SetFacingOrder(FacingOrder order)
		{
			this.FacingOrder = order;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0006F770 File Offset: 0x0006D970
		public void SetArrangementOrder(ArrangementOrder order)
		{
			if (order.OrderType != this.ArrangementOrder.OrderType)
			{
				this.ArrangementOrder.OnCancel(this);
				int arrangementOrderDefensivenessChange = ArrangementOrder.GetArrangementOrderDefensivenessChange(this.ArrangementOrder.OrderEnum, order.OrderEnum);
				if (arrangementOrderDefensivenessChange != 0 && MovementOrder.GetMovementOrderDefensiveness(this._movementOrder.OrderEnum) != 0)
				{
					this._formationOrderDefensivenessFactor += arrangementOrderDefensivenessChange;
					this.UpdateAgentDrivenPropertiesBasedOnOrderDefensiveness();
				}
				this.ArrangementOrder = order;
				this.ArrangementOrder.OnApply(this);
				Action<Formation, ArrangementOrder.ArrangementOrderEnum> onAfterArrangementOrderApplied = this.OnAfterArrangementOrderApplied;
				if (onAfterArrangementOrderApplied != null)
				{
					onAfterArrangementOrderApplied(this, this.ArrangementOrder.OrderEnum);
				}
				if (this.FormOrder.OrderEnum == FormOrder.FormOrderEnum.Custom && order.OrderEnum != ArrangementOrder.ArrangementOrderEnum.Column)
				{
					this.SetFormOrder(FormOrder.FormOrderCustom(this.CalculateDesiredWidth()), false);
				}
				this.QuerySystem.Expire();
				if (this.CountOfUnitsWithoutLooseDetachedOnes > 0)
				{
					this.ForceCalculateCaches();
					return;
				}
			}
			else
			{
				this.ArrangementOrder.SoftUpdate(this);
			}
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0006F86C File Offset: 0x0006DA6C
		public void SetFormOrder(FormOrder order, bool updateDesiredFileCount = true)
		{
			if (order.OrderEnum == FormOrder.FormOrderEnum.Custom && updateDesiredFileCount)
			{
				this._desiredFileCount = (int)((order.CustomFlankWidth - this.UnitDiameter) / (this.UnitDiameter + this.Interval)) + 1;
			}
			this.FormOrder = order;
			this.FormOrder.OnApply(this);
			this.QuerySystem.Expire();
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0006F8CC File Offset: 0x0006DACC
		public void SetRidingOrder(RidingOrder order)
		{
			if (this.RidingOrder != order)
			{
				this.RidingOrder = order;
				this.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.SetRidingOrder(order.OrderEnum);
				}, null);
				this.Arrangement_OnShapeChanged();
			}
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0006F920 File Offset: 0x0006DB20
		public void SetFiringOrder(FiringOrder order)
		{
			if (this.FiringOrder != order)
			{
				this.FiringOrder = order;
				this.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.SetFiringOrder(order.OrderEnum);
				}, null);
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0006F96C File Offset: 0x0006DB6C
		public void SetControlledByAI(bool isControlledByAI, bool enforceNotSplittableByAI = false)
		{
			if (this.IsAIControlled != isControlledByAI)
			{
				this.IsAIControlled = isControlledByAI;
				if (this.IsAIControlled)
				{
					if (this.AI.ActiveBehavior != null && this.CountOfUnits > 0)
					{
						bool forceTickOccasionally = Mission.Current.ForceTickOccasionally;
						Mission.Current.ForceTickOccasionally = true;
						BehaviorComponent activeBehavior = this.AI.ActiveBehavior;
						this.AI.Tick();
						Mission.Current.ForceTickOccasionally = forceTickOccasionally;
						if (activeBehavior == this.AI.ActiveBehavior)
						{
							this.AI.ActiveBehavior.OnBehaviorActivated();
						}
						this.SetMovementOrder(this.AI.ActiveBehavior.CurrentOrder);
					}
					this._enforceNotSplittableByAI = enforceNotSplittableByAI;
					return;
				}
				this._enforceNotSplittableByAI = false;
				FormationAI ai = this.AI;
				if (ai == null)
				{
					return;
				}
				BehaviorComponent activeBehavior2 = ai.ActiveBehavior;
				if (activeBehavior2 == null)
				{
					return;
				}
				activeBehavior2.OnLostAIControl();
			}
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x0006FA40 File Offset: 0x0006DC40
		public void SetTargetFormation(Formation targetFormation)
		{
			this.TargetFormation = targetFormation;
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0006FA49 File Offset: 0x0006DC49
		public void OnDeploymentFinished()
		{
			FormationAI ai = this.AI;
			if (ai != null)
			{
				ai.OnDeploymentFinished();
			}
			OrderController.TryCancelStopOrder(this);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x0006FA62 File Offset: 0x0006DC62
		public void ResetArrangementOrderTickTimer()
		{
			this._arrangementOrderTickOccasionallyTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0006FA80 File Offset: 0x0006DC80
		public void SetPositioning(WorldPosition? position = null, Vec2? direction = null, int? unitSpacing = null)
		{
			Vec2 orderPosition = this.OrderPosition;
			Vec2 direction2 = this.Direction;
			WorldPosition? newPosition = null;
			bool flag = false;
			bool flag2 = false;
			if (position != null && position.Value.IsValid)
			{
				if (!this.HasBeenPositioned && !this.IsSimulationFormation)
				{
					this.HasBeenPositioned = true;
				}
				if (!position.Value.AsVec2.NearlyEquals(this.OrderPosition, 0.001f))
				{
					if (!Mission.Current.IsPositionInsideBoundaries(position.Value.AsVec2))
					{
						Vec2 closestBoundaryPosition = Mission.Current.GetClosestBoundaryPosition(position.Value.AsVec2);
						if (this.OrderPosition != closestBoundaryPosition)
						{
							WorldPosition value = position.Value;
							value.SetVec2(closestBoundaryPosition);
							newPosition = new WorldPosition?(value);
						}
					}
					else
					{
						newPosition = position;
					}
					if (!this.IsSimulationFormation && position.Value.AsVec2.DistanceSquared(this.OrderPosition) > this.UnitDiameter * this.UnitDiameter * 25f)
					{
						this.Arrangement.UpdateLocalPositionErrors(true);
					}
				}
			}
			if (direction != null && !this.Direction.NearlyEquals(direction.Value, 0.01f))
			{
				flag = true;
			}
			if (unitSpacing != null && this.UnitSpacing != unitSpacing.Value)
			{
				flag2 = true;
				if (!this.IsSimulationFormation)
				{
					this.Arrangement.UpdateLocalPositionErrors(false);
				}
			}
			if (newPosition != null || flag || flag2)
			{
				this.Arrangement.BeforeFormationFrameChange();
				if (newPosition != null)
				{
					this._orderPosition = newPosition.Value;
				}
				if (flag)
				{
					this.Direction = direction.Value;
				}
				if (flag2)
				{
					this.UnitSpacing = unitSpacing.Value;
					Action<Formation> onUnitSpacingChanged = this.OnUnitSpacingChanged;
					if (onUnitSpacingChanged != null)
					{
						onUnitSpacingChanged(this);
					}
					this.Arrangement_OnShapeChanged();
					this.Arrangement.AreLocalPositionsDirty = true;
				}
				if (!this.IsSimulationFormation && this.Arrangement.IsTurnBackwardsNecessary(orderPosition, newPosition, direction2, flag, direction))
				{
					this.Arrangement.TurnBackwards();
				}
				this.Arrangement.OnFormationFrameChanged(false);
				if (newPosition != null)
				{
					this.ArrangementOrder.OnOrderPositionChanged(this, orderPosition);
				}
			}
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0006FCD0 File Offset: 0x0006DED0
		public int GetCountOfUnitsWithCondition(Func<Agent, bool> function)
		{
			int num = 0;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				if (function((Agent)formationUnit))
				{
					num++;
				}
			}
			foreach (Agent arg in this._detachedUnits)
			{
				if (function(arg))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x0006FD80 File Offset: 0x0006DF80
		public ref readonly MovementOrder GetReadonlyMovementOrderReference()
		{
			return ref this._movementOrder;
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0006FD88 File Offset: 0x0006DF88
		public Agent GetFirstUnit()
		{
			return this.GetUnitWithIndex(0);
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x0006FD91 File Offset: 0x0006DF91
		public int GetCountOfUnitsBelongingToLogicalClass(FormationClass logicalClass)
		{
			return this._logicalClassCounts[(int)logicalClass];
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x0006FD9C File Offset: 0x0006DF9C
		public int GetCountOfUnitsBelongingToPhysicalClass(FormationClass physicalClass, bool excludeBannerBearers)
		{
			int num = 0;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				bool flag = false;
				switch (physicalClass)
				{
				case FormationClass.Infantry:
					flag = (excludeBannerBearers ? QueryLibrary.IsInfantryWithoutBanner((Agent)formationUnit) : QueryLibrary.IsInfantry((Agent)formationUnit));
					break;
				case FormationClass.Ranged:
					flag = (excludeBannerBearers ? QueryLibrary.IsRangedWithoutBanner((Agent)formationUnit) : QueryLibrary.IsRanged((Agent)formationUnit));
					break;
				case FormationClass.Cavalry:
					flag = (excludeBannerBearers ? QueryLibrary.IsCavalryWithoutBanner((Agent)formationUnit) : QueryLibrary.IsCavalry((Agent)formationUnit));
					break;
				case FormationClass.HorseArcher:
					flag = (excludeBannerBearers ? QueryLibrary.IsRangedCavalryWithoutBanner((Agent)formationUnit) : QueryLibrary.IsRangedCavalry((Agent)formationUnit));
					break;
				}
				if (flag)
				{
					num++;
				}
			}
			foreach (Agent a in this._detachedUnits)
			{
				bool flag2 = false;
				switch (physicalClass)
				{
				case FormationClass.Infantry:
					flag2 = (excludeBannerBearers ? QueryLibrary.IsInfantryWithoutBanner(a) : QueryLibrary.IsInfantry(a));
					break;
				case FormationClass.Ranged:
					flag2 = (excludeBannerBearers ? QueryLibrary.IsRangedWithoutBanner(a) : QueryLibrary.IsRanged(a));
					break;
				case FormationClass.Cavalry:
					flag2 = (excludeBannerBearers ? QueryLibrary.IsCavalryWithoutBanner(a) : QueryLibrary.IsCavalry(a));
					break;
				case FormationClass.HorseArcher:
					flag2 = (excludeBannerBearers ? QueryLibrary.IsRangedCavalryWithoutBanner(a) : QueryLibrary.IsRangedCavalry(a));
					break;
				}
				if (flag2)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x0006FF50 File Offset: 0x0006E150
		public void SetSpawnIndex(int value = 0)
		{
			this._currentSpawnIndex = value;
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x0006FF59 File Offset: 0x0006E159
		public int GetNextSpawnIndex()
		{
			int currentSpawnIndex = this._currentSpawnIndex;
			this._currentSpawnIndex++;
			return currentSpawnIndex;
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x0006FF70 File Offset: 0x0006E170
		public Agent GetUnitWithIndex(int unitIndex)
		{
			if (this.Arrangement.GetAllUnits().Count > unitIndex)
			{
				return (Agent)this.Arrangement.GetAllUnits()[unitIndex];
			}
			unitIndex -= this.Arrangement.GetAllUnits().Count;
			if (this._detachedUnits.Count > unitIndex)
			{
				return this._detachedUnits[unitIndex];
			}
			return null;
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x0006FFD8 File Offset: 0x0006E1D8
		public Vec2 GetAveragePositionOfUnits(bool excludeDetachedUnits, bool excludePlayer)
		{
			int num = excludeDetachedUnits ? this.CountOfUnitsWithoutDetachedOnes : this.CountOfUnits;
			if (num > 0)
			{
				Vec2 vec = Vec2.Zero;
				foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
				{
					Agent agent = (Agent)formationUnit;
					if (!excludePlayer || !agent.IsMainAgent)
					{
						vec += agent.Position.AsVec2;
					}
					else
					{
						num--;
					}
				}
				if (excludeDetachedUnits)
				{
					using (List<Agent>.Enumerator enumerator2 = this._looseDetachedUnits.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Agent agent2 = enumerator2.Current;
							vec += agent2.Position.AsVec2;
						}
						goto IL_112;
					}
				}
				foreach (Agent agent3 in this._detachedUnits)
				{
					vec += agent3.Position.AsVec2;
				}
				IL_112:
				if (num > 0)
				{
					return vec * (1f / (float)num);
				}
			}
			return Vec2.Invalid;
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x00070138 File Offset: 0x0006E338
		public Agent GetMedianAgent(bool excludeDetachedUnits, bool excludePlayer, Vec2 averagePosition)
		{
			excludeDetachedUnits = (excludeDetachedUnits && this.CountOfUnitsWithoutDetachedOnes > 0);
			excludePlayer = (excludePlayer && (this.CountOfUndetachableNonPlayerUnits > 0 || this.CountOfDetachableNonPlayerUnits > 0));
			float num = float.MaxValue;
			Agent agent = null;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				Agent agent2 = (Agent)formationUnit;
				if (!excludePlayer || !agent2.IsMainAgent)
				{
					float num2 = agent2.Position.AsVec2.DistanceSquared(averagePosition);
					if (agent2 == this._lastMedianAgent)
					{
						num2 *= 0.8f;
					}
					if (num2 <= num)
					{
						agent = agent2;
						num = num2;
					}
				}
			}
			if (excludeDetachedUnits)
			{
				using (List<Agent>.Enumerator enumerator2 = this._looseDetachedUnits.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Agent agent3 = enumerator2.Current;
						float num3 = agent3.Position.AsVec2.DistanceSquared(averagePosition);
						if (agent3 == this._lastMedianAgent)
						{
							num3 *= 0.8f;
						}
						if (num3 <= num)
						{
							agent = agent3;
							num = num3;
						}
					}
					goto IL_18D;
				}
			}
			foreach (Agent agent4 in this._detachedUnits)
			{
				float num4 = agent4.Position.AsVec2.DistanceSquared(averagePosition);
				if (agent4 == this._lastMedianAgent)
				{
					num4 *= 0.8f;
				}
				if (num4 <= num)
				{
					agent = agent4;
					num = num4;
				}
			}
			IL_18D:
			this._lastMedianAgent = agent;
			return agent;
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x00070304 File Offset: 0x0006E504
		public bool HasUnitWithLastRecievedAttackType(Agent.LastRecievedAttackType type, float timeLimit = 3f)
		{
			float currentTime = Mission.Current.CurrentTime;
			switch (type)
			{
			case Agent.LastRecievedAttackType.None:
				goto IL_157;
			case Agent.LastRecievedAttackType.MeleeHit:
				goto IL_C2;
			case Agent.LastRecievedAttackType.RangedHit:
				goto IL_10E;
			case Agent.LastRecievedAttackType.MeleeContact:
				using (List<IFormationUnit>.Enumerator enumerator = this.Arrangement.GetAllUnits().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((Agent)enumerator.Current).LastRecievedMeleeContactTime > currentTime - timeLimit)
						{
							return true;
						}
					}
					return false;
				}
				break;
			case Agent.LastRecievedAttackType.RangedContact:
				break;
			default:
				return false;
			}
			using (List<IFormationUnit>.Enumerator enumerator = this.Arrangement.GetAllUnits().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((Agent)enumerator.Current).LastRecievedRangedContactTime > currentTime - timeLimit)
					{
						return true;
					}
				}
				return false;
			}
			IL_C2:
			using (List<IFormationUnit>.Enumerator enumerator = this.Arrangement.GetAllUnits().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((Agent)enumerator.Current).LastRecievedMeleeHitTime > currentTime - timeLimit)
					{
						return true;
					}
				}
				return false;
			}
			IL_10E:
			using (List<IFormationUnit>.Enumerator enumerator = this.Arrangement.GetAllUnits().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((Agent)enumerator.Current).LastRecievedRangedHitTime > currentTime - timeLimit)
					{
						return true;
					}
				}
				return false;
			}
			IL_157:
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				Agent agent = (Agent)formationUnit;
				if (agent.LastRecievedMeleeContactTime < currentTime - timeLimit && agent.LastRecievedRangedContactTime < currentTime - timeLimit && agent.LastRecievedMeleeHitTime < currentTime - timeLimit && agent.LastRecievedRangedHitTime < currentTime - timeLimit)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x00070514 File Offset: 0x0006E714
		public Agent.LastRecievedAttackType GetLastRecievedHitTypeOfUnits(float timeLimit = 3f)
		{
			float currentTime = Mission.Current.CurrentTime;
			int num = 0;
			int num2 = 0;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				Agent agent = (Agent)formationUnit;
				if (agent.LastRecievedMeleeHitTime > currentTime - timeLimit)
				{
					num++;
				}
				if (agent.LastRecievedRangedHitTime > currentTime - timeLimit)
				{
					num2++;
				}
			}
			foreach (Agent agent2 in this.DetachedUnits)
			{
				if (agent2.LastRecievedMeleeHitTime > currentTime - timeLimit)
				{
					num++;
				}
				if (agent2.LastRecievedRangedHitTime > currentTime - timeLimit)
				{
					num2++;
				}
			}
			if (num >= num2)
			{
				return Agent.LastRecievedAttackType.MeleeHit;
			}
			return Agent.LastRecievedAttackType.RangedHit;
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000705F4 File Offset: 0x0006E7F4
		public Agent.LastRecievedAttackType GetLastRecievedContactTypeOfUnits(float timeLimit = 3f)
		{
			float currentTime = Mission.Current.CurrentTime;
			int num = 0;
			int num2 = 0;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				Agent agent = (Agent)formationUnit;
				if (agent.LastRecievedMeleeContactTime > currentTime - timeLimit)
				{
					num++;
				}
				if (agent.LastRecievedRangedContactTime > currentTime - timeLimit)
				{
					num2++;
				}
			}
			foreach (Agent agent2 in this.DetachedUnits)
			{
				if (agent2.LastRecievedMeleeContactTime > currentTime - timeLimit)
				{
					num++;
				}
				if (agent2.LastRecievedRangedContactTime > currentTime - timeLimit)
				{
					num2++;
				}
			}
			if (num >= num2)
			{
				return Agent.LastRecievedAttackType.MeleeContact;
			}
			return Agent.LastRecievedAttackType.RangedContact;
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000706D4 File Offset: 0x0006E8D4
		public Agent.MovementBehaviorType GetMovementTypeOfUnits()
		{
			float curMissionTime = Mission.Current.CurrentTime;
			int retreatingCount = 0;
			int attackingCount = 0;
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				if (agent.IsAIControlled && (agent.IsRetreating() || (agent.Formation != null && agent.Formation._movementOrder.OrderType == OrderType.Retreat)))
				{
					int num = retreatingCount;
					retreatingCount = num + 1;
				}
				if (curMissionTime - agent.LastMeleeHitTime < 3f)
				{
					int num = attackingCount;
					attackingCount = num + 1;
				}
			}, null);
			if (this.CountOfUnits > 0 && (float)retreatingCount / (float)this.CountOfUnits > 0.3f)
			{
				return Agent.MovementBehaviorType.Flee;
			}
			if (attackingCount > 0)
			{
				return Agent.MovementBehaviorType.Engaged;
			}
			return Agent.MovementBehaviorType.Idle;
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x00070745 File Offset: 0x0006E945
		public IEnumerable<Agent> GetUnitsWithoutDetachedOnes()
		{
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				yield return formationUnit as Agent;
			}
			List<IFormationUnit>.Enumerator enumerator = default(List<IFormationUnit>.Enumerator);
			int num;
			for (int i = 0; i < this._looseDetachedUnits.Count; i = num + 1)
			{
				yield return this._looseDetachedUnits[i];
				num = i;
			}
			yield break;
			yield break;
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x00070758 File Offset: 0x0006E958
		public Vec2 GetWallDirectionOfRelativeFormationLocation(Agent unit)
		{
			if (unit.IsDetachedFromFormation)
			{
				return Vec2.Invalid;
			}
			Vec2? localWallDirectionOfRelativeFormationLocation = this.Arrangement.GetLocalWallDirectionOfRelativeFormationLocation(unit);
			if (localWallDirectionOfRelativeFormationLocation != null)
			{
				return this.Direction.TransformToParentUnitF(localWallDirectionOfRelativeFormationLocation.Value);
			}
			return Vec2.Invalid;
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000707A4 File Offset: 0x0006E9A4
		public Vec2 GetDirectionOfUnit(Agent unit)
		{
			if (unit.IsDetachedFromFormation)
			{
				return unit.GetMovementDirection();
			}
			Vec2? localDirectionOfUnitOrDefault = this.Arrangement.GetLocalDirectionOfUnitOrDefault(unit);
			if (localDirectionOfUnitOrDefault != null)
			{
				return this.Direction.TransformToParentUnitF(localDirectionOfUnitOrDefault.Value);
			}
			return unit.GetMovementDirection();
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000707F4 File Offset: 0x0006E9F4
		private WorldPosition GetOrderPositionOfUnitAux(Agent unit)
		{
			WorldPosition? worldPositionOfUnitOrDefault = this.Arrangement.GetWorldPositionOfUnitOrDefault(unit);
			if (worldPositionOfUnitOrDefault != null)
			{
				return worldPositionOfUnitOrDefault.Value;
			}
			if (!this.OrderPositionIsValid)
			{
				WorldPosition worldPosition = unit.GetWorldPosition();
				Debug.Print(string.Concat(new object[]
				{
					"Formation order position is not valid. Team: ",
					this.Team.TeamIndex,
					", Formation: ",
					(int)this.FormationIndex,
					"Unit Pos: ",
					worldPosition.GetGroundVec3(),
					"Mission Mode: ",
					Mission.Current.Mode
				}), 0, Debug.DebugColor.Yellow, 17592186044416UL);
			}
			Mission mission = unit.Mission;
			WorldPosition result = this._movementOrder.CreateNewOrderWorldPositionMT(this, WorldPosition.WorldPositionEnforcedCache.NavMeshVec3);
			if (mission.IsTeleportingAgents)
			{
				float num = MathF.Sqrt((float)this.Arrangement.GetUnpositionedUnits().Count);
				Vec2 xy = new Vec2((MBRandom.RandomFloat - 0.5f) * num, (MBRandom.RandomFloat - 0.5f) * num);
				WorldPosition result2 = new WorldPosition(Mission.Current.Scene, result.GetVec3WithoutValidity() + new Vec3(xy, 0f, -1f));
				if (mission.IsFormationUnitPositionAvailable(ref result2, this.Team))
				{
					return result2;
				}
				if (mission.IsFormationUnitPositionAvailable(ref result, this.Team))
				{
					return result;
				}
				return unit.GetWorldPosition();
			}
			else
			{
				if (unit.Mission.IsFormationUnitPositionAvailable(ref result, this.Team))
				{
					return result;
				}
				return unit.GetWorldPosition();
			}
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x00070981 File Offset: 0x0006EB81
		public MovementOrder.MovementStateEnum GetMovementState()
		{
			return this._movementOrder.MovementState;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x00070990 File Offset: 0x0006EB90
		public WorldPosition GetOrderPositionOfUnit(Agent unit)
		{
			if (this._movementOrder.OrderEnum == MovementOrder.MovementOrderEnum.Follow && this._movementOrder._targetAgent != null && this._movementOrder._targetAgent == unit)
			{
				return unit.GetWorldPosition();
			}
			if (unit.IsDetachedFromFormation && (this._movementOrder.MovementState != MovementOrder.MovementStateEnum.Charge || !unit.Detachment.IsLoose || unit.Mission.Mode == MissionMode.Deployment || this._movementOrder.CreateNewOrderWorldPositionMT(this, WorldPosition.WorldPositionEnforcedCache.None).IsValid))
			{
				WorldFrame? detachmentFrame = this.GetDetachmentFrame(unit);
				if (detachmentFrame == null)
				{
					return WorldPosition.Invalid;
				}
				return detachmentFrame.GetValueOrDefault().Origin;
			}
			else
			{
				if (unit.Mission.IsDeploymentFinished && unit.GetAgentFlags().HasAnyFlag(AgentFlag.UnreachableViaNavMesh))
				{
					return WorldPosition.Invalid;
				}
				switch (this._movementOrder.MovementState)
				{
				case MovementOrder.MovementStateEnum.Charge:
					if (unit.Mission.Mode == MissionMode.Deployment)
					{
						return this.GetOrderPositionOfUnitAux(unit);
					}
					if (!this.OrderPositionIsValid)
					{
						WorldPosition worldPosition = unit.GetWorldPosition();
						Debug.Print(string.Concat(new object[]
						{
							"Formation order position is not valid. Team: ",
							this.Team.TeamIndex,
							", Formation: ",
							(int)this.FormationIndex,
							"Unit Pos: ",
							worldPosition.GetGroundVec3()
						}), 0, Debug.DebugColor.Yellow, 17592186044416UL);
					}
					return this._movementOrder.CreateNewOrderWorldPositionMT(this, WorldPosition.WorldPositionEnforcedCache.None);
				case MovementOrder.MovementStateEnum.Hold:
					return this.GetOrderPositionOfUnitAux(unit);
				case MovementOrder.MovementStateEnum.Retreat:
					return WorldPosition.Invalid;
				case MovementOrder.MovementStateEnum.StandGround:
					return unit.GetWorldPosition();
				default:
					Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Formation.cs", "GetOrderPositionOfUnit", 1813);
					return WorldPosition.Invalid;
				}
			}
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x00070B50 File Offset: 0x0006ED50
		public Vec2 GetCurrentGlobalPositionOfUnit(Agent unit, bool blendWithOrderDirection)
		{
			if (unit.IsDetachedFromFormation)
			{
				return unit.Position.AsVec2;
			}
			Vec2? localPositionOfUnitOrDefaultWithAdjustment = this.Arrangement.GetLocalPositionOfUnitOrDefaultWithAdjustment(unit, blendWithOrderDirection ? ((this.QuerySystem.EstimatedInterval - this.Interval) * 0.9f) : 0f);
			if (localPositionOfUnitOrDefaultWithAdjustment != null)
			{
				return (blendWithOrderDirection ? this.CurrentDirection : this.QuerySystem.EstimatedDirection).TransformToParentUnitF(localPositionOfUnitOrDefaultWithAdjustment.Value) + this.CurrentPosition;
			}
			return unit.Position.AsVec2;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x00070BEC File Offset: 0x0006EDEC
		public float GetAverageMaximumMovementSpeedOfUnits()
		{
			if (this.CountOfUnitsWithoutDetachedOnes == 0)
			{
				return 0.1f;
			}
			float num = 0f;
			foreach (Agent agent in this.GetUnitsWithoutDetachedOnes())
			{
				num += agent.GetMaximumForwardUnlimitedSpeed();
			}
			return num / (float)this.CountOfUnitsWithoutDetachedOnes;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x00070C58 File Offset: 0x0006EE58
		private void CacheMovementSpeedOfUnits()
		{
			float? num;
			float? num2;
			this.ArrangementOrder.GetMovementSpeedRestriction(out num, out num2);
			if (num == null && num2 == null)
			{
				num = new float?(1f);
			}
			if (num2 != null)
			{
				if (this.CountOfUnits == 0)
				{
					this.CachedMovementSpeed = 0.1f;
					return;
				}
				IEnumerable<Agent> source;
				if (this.CountOfUnitsWithoutDetachedOnes != 0)
				{
					source = this.GetUnitsWithoutDetachedOnes();
				}
				else
				{
					IEnumerable<Agent> detachedUnits = this._detachedUnits;
					source = detachedUnits;
				}
				float num3 = source.Min((Agent u) => u.WalkSpeedCached);
				this.CachedMovementSpeed = num3 * num2.Value;
				return;
			}
			else
			{
				if (this.CountOfUnits == 0)
				{
					this.CachedMovementSpeed = 0.1f;
					return;
				}
				IEnumerable<Agent> source2;
				if (this.CountOfUnitsWithoutDetachedOnes != 0)
				{
					source2 = this.GetUnitsWithoutDetachedOnes();
				}
				else
				{
					IEnumerable<Agent> detachedUnits = this._detachedUnits;
					source2 = detachedUnits;
				}
				float num4 = source2.Average((Agent u) => u.GetMaximumForwardUnlimitedSpeed());
				Formation.FormationIntegrityDataGroup cachedFormationIntegrityData = this.CachedFormationIntegrityData;
				if (cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents < cachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents * 0.5f)
				{
					this.CachedMovementSpeed = num4 * num.Value;
					return;
				}
				this.CachedMovementSpeed = num4;
				return;
			}
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x00070D8C File Offset: 0x0006EF8C
		private void CacheClosestEnemyFormation()
		{
			float num = float.MaxValue;
			this._cachedClosestEnemyFormation = null;
			foreach (Team team in Mission.Current.Teams)
			{
				if (team.IsEnemyOf(this.Team))
				{
					foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
					{
						if (formation.CountOfUnits > 0)
						{
							float num2 = formation.CachedMedianPosition.GetNavMeshVec3().DistanceSquared(new Vec3(this.CachedAveragePosition, this.CachedMedianPosition.GetNavMeshZ(), -1f));
							if (num2 < num)
							{
								num = num2;
								this._cachedClosestEnemyFormation = formation;
							}
						}
					}
				}
			}
			this.CachedClosestEnemyFormationDistanceSquared = num;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x00070E98 File Offset: 0x0006F098
		private void CacheFormationIntegrityData()
		{
			bool flag = false;
			if (this.CountOfUnitsWithoutLooseDetachedOnes > 0)
			{
				float num = 0f;
				MBReadOnlyList<IFormationUnit> allUnits = this.Arrangement.GetAllUnits();
				int num2 = 0;
				float distanceBetweenAgentsAdjustment = this.QuerySystem.EstimatedInterval - this.Interval;
				foreach (IFormationUnit formationUnit in allUnits)
				{
					Agent agent = (Agent)formationUnit;
					Vec2? localPositionOfUnitOrDefaultWithAdjustment = this.Arrangement.GetLocalPositionOfUnitOrDefaultWithAdjustment(agent, distanceBetweenAgentsAdjustment);
					if (localPositionOfUnitOrDefaultWithAdjustment != null)
					{
						Vec2 v = this.QuerySystem.EstimatedDirection.TransformToParentUnitF(localPositionOfUnitOrDefaultWithAdjustment.Value) + this.CurrentPosition;
						num2++;
						num += (v - agent.Position.AsVec2).LengthSquared;
					}
				}
				if (num2 > 0)
				{
					float num3 = num / (float)num2 * 4f;
					float num4 = 0f;
					float num5 = 0f;
					Vec2 vec = Vec2.Zero;
					float num6 = 0f;
					num2 = 0;
					foreach (IFormationUnit formationUnit2 in allUnits)
					{
						Agent agent2 = (Agent)formationUnit2;
						Vec2? localPositionOfUnitOrDefaultWithAdjustment2 = this.Arrangement.GetLocalPositionOfUnitOrDefaultWithAdjustment(agent2, distanceBetweenAgentsAdjustment);
						if (localPositionOfUnitOrDefaultWithAdjustment2 != null)
						{
							float lengthSquared = (this.QuerySystem.EstimatedDirection.TransformToParentUnitF(localPositionOfUnitOrDefaultWithAdjustment2.Value) + this.CurrentPosition - agent2.Position.AsVec2).LengthSquared;
							if (lengthSquared < num3)
							{
								if (lengthSquared > num5)
								{
									num5 = lengthSquared;
								}
								num4 += lengthSquared;
								vec += agent2.AverageVelocity.AsVec2;
								num6 += agent2.GetMaximumForwardUnlimitedSpeed();
								num2++;
							}
						}
					}
					if (num2 > 0)
					{
						vec *= 1f / (float)num2;
						num4 /= (float)num2;
						num6 /= (float)num2;
						this.CachedFormationIntegrityData = new Formation.FormationIntegrityDataGroup(vec, MathF.Sqrt(num4), MathF.Sqrt(num5), num6);
						flag = true;
					}
				}
			}
			if (!flag)
			{
				this.CachedFormationIntegrityData = new Formation.FormationIntegrityDataGroup(Vec2.Zero, 0f, 0f, 0f);
			}
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x00071100 File Offset: 0x0006F300
		private void CacheAverageAndMedianPositionAndVelocity()
		{
			Vec2 vec = (this.CountOfUnitsWithoutDetachedOnes > 1) ? this.GetAveragePositionOfUnits(true, true) : ((this.CountOfUnitsWithoutDetachedOnes > 0) ? this.GetAveragePositionOfUnits(true, false) : this.OrderPosition);
			float currentTime = Mission.Current.CurrentTime;
			float num = currentTime - this._lastAveragePositionCacheTime;
			if (num > 0f)
			{
				this.CachedCurrentVelocity = (vec - this.CachedAveragePosition) * (1f / num);
			}
			this._lastAveragePositionCacheTime = currentTime;
			this.CachedAveragePosition = vec;
			this.CachedMedianPosition = ((this.CountOfUnitsWithoutDetachedOnes == 0) ? ((this.CountOfUnits == 0) ? this.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None) : ((this.CountOfUnits == 1) ? this.GetFirstUnit().GetWorldPosition() : this.GetMedianAgent(false, true, this.CachedAveragePosition).GetWorldPosition())) : ((this.CountOfUnitsWithoutDetachedOnes == 1) ? this.GetMedianAgent(true, false, this.CachedAveragePosition).GetWorldPosition() : this.GetMedianAgent(true, true, this.CachedAveragePosition).GetWorldPosition()));
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x00071200 File Offset: 0x0006F400
		public float GetFormationPower()
		{
			float sum = 0f;
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				sum += agent.CharacterPowerCached;
			}, null);
			return sum;
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x00071238 File Offset: 0x0006F438
		public float GetFormationMeleeFightingPower()
		{
			float sum = 0f;
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				sum += agent.CharacterPowerCached * ((this.FormationIndex == FormationClass.Ranged || this.FormationIndex == FormationClass.HorseArcher) ? 0.4f : 1f);
			}, null);
			return sum;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x00071278 File Offset: 0x0006F478
		internal IDetachment GetDetachmentForDebug(Agent agent)
		{
			return this.Detachments.FirstOrDefault((IDetachment d) => d.IsAgentUsingOrInterested(agent));
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000712A9 File Offset: 0x0006F4A9
		public WorldFrame? GetDetachmentFrame(Agent agent)
		{
			return agent.Detachment.GetAgentFrame(agent);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000712B8 File Offset: 0x0006F4B8
		public Vec2 GetMiddleFrontUnitPositionOffset()
		{
			Vec2 localPositionOfReservedUnitPosition = this.Arrangement.GetLocalPositionOfReservedUnitPosition();
			return this.Direction.TransformToParentUnitF(localPositionOfReservedUnitPosition);
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000712E0 File Offset: 0x0006F4E0
		public List<IFormationUnit> GetUnitsToPopWithReferencePosition(int count, Vec3 targetPosition)
		{
			int num = MathF.Min(count, this.Arrangement.UnitCount);
			List<IFormationUnit> list = (num == 0) ? new List<IFormationUnit>() : this.Arrangement.GetUnitsToPop(num, targetPosition);
			int num2 = count - list.Count;
			if (num2 > 0)
			{
				List<Agent> list2 = this._looseDetachedUnits.Take(num2).ToList<Agent>();
				num2 -= list2.Count;
				list.AddRange(list2);
			}
			if (num2 > 0)
			{
				IEnumerable<Agent> enumerable = this._detachedUnits.Take(num2);
				num2 -= enumerable.Count<Agent>();
				list.AddRange(enumerable);
			}
			return list;
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0007136C File Offset: 0x0006F56C
		public List<IFormationUnit> GetUnitsToPop(int count)
		{
			int num = MathF.Min(count, this.Arrangement.UnitCount);
			List<IFormationUnit> list = (num == 0) ? new List<IFormationUnit>() : this.Arrangement.GetUnitsToPop(num);
			int num2 = count - list.Count;
			if (num2 > 0)
			{
				List<Agent> list2 = this._looseDetachedUnits.Take(num2).ToList<Agent>();
				num2 -= list2.Count;
				list.AddRange(list2);
			}
			if (num2 > 0)
			{
				IEnumerable<Agent> enumerable = this._detachedUnits.Take(num2);
				num2 -= enumerable.Count<Agent>();
				list.AddRange(enumerable);
			}
			return list;
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000713F6 File Offset: 0x0006F5F6
		public IEnumerable<ValueTuple<WorldPosition, Vec2>> GetUnavailableUnitPositionsAccordingToNewOrder(Formation simulationFormation, in WorldPosition position, in Vec2 direction, float width, int unitSpacing)
		{
			return Formation.GetUnavailableUnitPositionsAccordingToNewOrder(this, simulationFormation, position, direction, this.Arrangement, width, unitSpacing);
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x00071418 File Offset: 0x0006F618
		public void GetUnitSpawnFrameWithIndex(int unitIndex, in WorldPosition formationPosition, in Vec2 formationDirection, float width, int unitCount, int unitSpacing, bool isMountedFormation, out WorldPosition? unitSpawnPosition, out Vec2? unitSpawnDirection)
		{
			float num;
			Formation.GetUnitPositionWithIndexAccordingToNewOrder(null, unitIndex, formationPosition, formationDirection, this.Arrangement, width, unitSpacing, unitCount, isMountedFormation, this.Index, out unitSpawnPosition, out unitSpawnDirection, out num);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x00071448 File Offset: 0x0006F648
		public void GetUnitPositionWithIndexAccordingToNewOrder(Formation simulationFormation, int unitIndex, in WorldPosition formationPosition, in Vec2 formationDirection, float width, int unitSpacing, out WorldPosition? unitSpawnPosition, out Vec2? unitSpawnDirection)
		{
			float num;
			Formation.GetUnitPositionWithIndexAccordingToNewOrder(simulationFormation, unitIndex, formationPosition, formationDirection, this.Arrangement, width, unitSpacing, this.Arrangement.UnitCount, this.HasAnyMountedUnit, this.Index, out unitSpawnPosition, out unitSpawnDirection, out num);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x00071488 File Offset: 0x0006F688
		public void GetUnitPositionWithIndexAccordingToNewOrder(Formation simulationFormation, int unitIndex, in WorldPosition formationPosition, in Vec2 formationDirection, float width, int unitSpacing, int overridenUnitCount, out WorldPosition? unitPosition, out Vec2? unitDirection)
		{
			float num;
			Formation.GetUnitPositionWithIndexAccordingToNewOrder(simulationFormation, unitIndex, formationPosition, formationDirection, this.Arrangement, width, unitSpacing, overridenUnitCount, this.HasAnyMountedUnit, this.Index, out unitPosition, out unitDirection, out num);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000714C0 File Offset: 0x0006F6C0
		public void GetUnitPositionWithIndexAccordingToNewOrder(Formation simulationFormation, int unitIndex, in WorldPosition formationPosition, in Vec2 formationDirection, float width, int unitSpacing, out WorldPosition? unitSpawnPosition, out Vec2? unitSpawnDirection, out float actualWidth)
		{
			Formation.GetUnitPositionWithIndexAccordingToNewOrder(simulationFormation, unitIndex, formationPosition, formationDirection, this.Arrangement, width, unitSpacing, this.Arrangement.UnitCount, this.HasAnyMountedUnit, this.Index, out unitSpawnPosition, out unitSpawnDirection, out actualWidth);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x00071500 File Offset: 0x0006F700
		public bool HasUnitsWithCondition(Func<Agent, bool> function)
		{
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				if (function((Agent)formationUnit))
				{
					return true;
				}
			}
			for (int i = 0; i < this._detachedUnits.Count; i++)
			{
				if (function(this._detachedUnits[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x00071594 File Offset: 0x0006F794
		public bool HasUnitsWithCondition(Func<Agent, bool> function, out Agent result)
		{
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				if (function((Agent)formationUnit))
				{
					result = (Agent)formationUnit;
					return true;
				}
			}
			for (int i = 0; i < this._detachedUnits.Count; i++)
			{
				if (function(this._detachedUnits[i]))
				{
					result = this._detachedUnits[i];
					return true;
				}
			}
			result = null;
			return false;
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x00071640 File Offset: 0x0006F840
		public bool HasAnyEnemyFormationsThatIsNotEmpty()
		{
			foreach (Team team in Mission.Current.Teams)
			{
				if (team.IsEnemyOf(this.Team))
				{
					using (List<Formation>.Enumerator enumerator2 = team.FormationsIncludingSpecialAndEmpty.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.CountOfUnits > 0)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000716E8 File Offset: 0x0006F8E8
		public bool HasUnitWithConditionLimitedRandom(Func<Agent, bool> function, int startingIndex, int willBeCheckedUnitCount, out Agent resultAgent)
		{
			int unitCount = this.Arrangement.UnitCount;
			int count = this._detachedUnits.Count;
			if (unitCount + count <= willBeCheckedUnitCount)
			{
				return this.HasUnitsWithCondition(function, out resultAgent);
			}
			for (int i = 0; i < willBeCheckedUnitCount; i++)
			{
				if (startingIndex < unitCount)
				{
					int index = MBRandom.RandomInt(unitCount);
					if (function((Agent)this.Arrangement.GetAllUnits()[index]))
					{
						resultAgent = (Agent)this.Arrangement.GetAllUnits()[index];
						return true;
					}
				}
				else if (count > 0)
				{
					int index = MBRandom.RandomInt(count);
					if (function(this._detachedUnits[index]))
					{
						resultAgent = this._detachedUnits[index];
						return true;
					}
				}
			}
			resultAgent = null;
			return false;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000717A4 File Offset: 0x0006F9A4
		public int[] CollectUnitIndices()
		{
			if (this._agentIndicesCache == null || this._agentIndicesCache.Length != this.CountOfUnits)
			{
				this._agentIndicesCache = new int[this.CountOfUnits];
			}
			int num = 0;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				this._agentIndicesCache[num] = ((Agent)formationUnit).Index;
				num++;
			}
			for (int i = 0; i < this._detachedUnits.Count; i++)
			{
				this._agentIndicesCache[num] = this._detachedUnits[i].Index;
				num++;
			}
			return this._agentIndicesCache;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x00071870 File Offset: 0x0006FA70
		public void ApplyActionOnEachUnit(Action<Agent> action, Agent ignoreAgent = null)
		{
			if (ignoreAgent == null)
			{
				foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
				{
					Agent obj = (Agent)formationUnit;
					action(obj);
				}
				for (int i = 0; i < this._detachedUnits.Count; i++)
				{
					action(this._detachedUnits[i]);
				}
				return;
			}
			foreach (IFormationUnit formationUnit2 in this.Arrangement.GetAllUnits())
			{
				Agent agent = (Agent)formationUnit2;
				if (agent != ignoreAgent)
				{
					action(agent);
				}
			}
			for (int j = 0; j < this._detachedUnits.Count; j++)
			{
				Agent agent2 = this._detachedUnits[j];
				if (agent2 != ignoreAgent)
				{
					action(agent2);
				}
			}
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x00071980 File Offset: 0x0006FB80
		public void ApplyActionOnEachAttachedUnit(Action<Agent> action)
		{
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				Agent obj = (Agent)formationUnit;
				action(obj);
			}
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000719E0 File Offset: 0x0006FBE0
		public void ApplyActionOnEachDetachedUnit(Action<Agent> action)
		{
			for (int i = 0; i < this._detachedUnits.Count; i++)
			{
				action(this._detachedUnits[i]);
			}
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x00071A18 File Offset: 0x0006FC18
		public void ApplyActionOnEachUnitViaBackupList(Action<Agent> action)
		{
			if (this.Arrangement.GetAllUnits().Count > 0)
			{
				foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits().ToArray())
				{
					action((Agent)formationUnit);
				}
			}
			if (this._detachedUnits.Count > 0)
			{
				foreach (Agent obj in this._detachedUnits.ToArray())
				{
					action(obj);
				}
			}
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x00071A9C File Offset: 0x0006FC9C
		public void ApplyActionOnEachUnit(Action<Agent, List<WorldPosition>> action, List<WorldPosition> list)
		{
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				action((Agent)formationUnit, list);
			}
			for (int i = 0; i < this._detachedUnits.Count; i++)
			{
				action(this._detachedUnits[i], list);
			}
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x00071B24 File Offset: 0x0006FD24
		public int CountUnitsOnNavMeshIDMod10(int navMeshID, bool includeOnlyPositionedUnits)
		{
			int num = 0;
			foreach (IFormationUnit formationUnit in this.Arrangement.GetAllUnits())
			{
				if (((Agent)formationUnit).GetCurrentNavigationFaceId() % 10 == navMeshID && (!includeOnlyPositionedUnits || this.Arrangement.GetUnpositionedUnits() == null || this.Arrangement.GetUnpositionedUnits().IndexOf(formationUnit) < 0))
				{
					num++;
				}
			}
			if (!includeOnlyPositionedUnits)
			{
				using (List<Agent>.Enumerator enumerator2 = this._detachedUnits.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.GetCurrentNavigationFaceId() % 10 == navMeshID)
						{
							num++;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x00071C00 File Offset: 0x0006FE00
		public void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
		{
			AgentControllerType controller = agent.Controller;
			if (oldController != AgentControllerType.Player && controller == AgentControllerType.Player)
			{
				this.HasPlayerControlledTroop = true;
				if (!GameNetwork.IsMultiplayer)
				{
					this.TryRelocatePlayerUnit();
				}
				if (!agent.IsDetachableFromFormation)
				{
					this.OnUndetachableNonPlayerUnitRemoved(agent);
					return;
				}
			}
			else if (oldController == AgentControllerType.Player && controller != AgentControllerType.Player)
			{
				this.HasPlayerControlledTroop = false;
				if (!agent.IsDetachableFromFormation)
				{
					this.OnUndetachableNonPlayerUnitAdded(agent);
				}
			}
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x00071C5E File Offset: 0x0006FE5E
		public void OnMassUnitTransferStart()
		{
			this.PostponeCostlyOperations = true;
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x00071C68 File Offset: 0x0006FE68
		public void OnMassUnitTransferEnd()
		{
			this.ReapplyFormOrder();
			this.QuerySystem.Expire();
			this.Team.QuerySystem.ExpireAfterUnitAddRemove();
			if (this._logicalClassNeedsUpdate)
			{
				this.CalculateLogicalClass();
			}
			if (this.CountOfUnits == 0)
			{
				this.RepresentativeClass = FormationClass.NumberOfAllFormations;
			}
			if (Mission.Current.IsTeleportingAgents)
			{
				this.SetPositioning(new WorldPosition?(this._orderPosition), null, null);
				this.Arrangement.OnFormationFrameChanged(false);
				this.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.ForceUpdateCachedAndFormationValues(true, false);
				}, null);
				this.SetHasPendingUnitPositions(false);
			}
			this.PostponeCostlyOperations = false;
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x00071D23 File Offset: 0x0006FF23
		public void OnBatchUnitRemovalStart()
		{
			this.PostponeCostlyOperations = true;
			this.Arrangement.OnBatchRemoveStart();
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x00071D38 File Offset: 0x0006FF38
		public void OnBatchUnitRemovalEnd()
		{
			this.Arrangement.OnBatchRemoveEnd();
			if (this.PostponeCostlyOperations)
			{
				this.ReapplyFormOrder();
				this.QuerySystem.ExpireAfterUnitAddRemove();
				this.Team.QuerySystem.ExpireAfterUnitAddRemove();
				if (this._logicalClassNeedsUpdate)
				{
					this.CalculateLogicalClass();
				}
				this.PostponeCostlyOperations = false;
			}
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x00071D90 File Offset: 0x0006FF90
		public void OnUnitAddedOrRemoved()
		{
			if (!this.PostponeCostlyOperations)
			{
				this.ReapplyFormOrder();
				this.QuerySystem.ExpireAfterUnitAddRemove();
				Team team = this.Team;
				if (team != null)
				{
					team.QuerySystem.ExpireAfterUnitAddRemove();
				}
			}
			this.CacheAverageAndMedianPositionAndVelocity();
			this.CacheMovementSpeedOfUnits();
			this.CacheFormationIntegrityData();
			float currentTime = Mission.Current.CurrentTime;
			this._cachedMovementSpeedUpdateTimer.Reset(currentTime);
			this._cachedFormationIntegrityDataUpdateTimer.Reset(currentTime);
			this._cachedPositionAndVelocityUpdateTimer.Reset(currentTime);
			Action<Formation> onUnitCountChanged = this.OnUnitCountChanged;
			if (onUnitCountChanged == null)
			{
				return;
			}
			onUnitCountChanged(this);
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x00071E1E File Offset: 0x0007001E
		public void OnAgentLostMount(Agent agent)
		{
			if (!agent.IsDetachedFromFormation)
			{
				this._arrangement.OnUnitLostMount(agent);
			}
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x00071E34 File Offset: 0x00070034
		public void OnFormationDispersed()
		{
			this.Arrangement.OnFormationDispersed();
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.ForceUpdateCachedAndFormationValues(true, false);
			}, null);
			this.SetHasPendingUnitPositions(false);
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x00071E6E File Offset: 0x0007006E
		public void OnUnitDetachmentChanged(Agent unit, bool isOldDetachmentLoose, bool isNewDetachmentLoose)
		{
			if (isOldDetachmentLoose && !isNewDetachmentLoose)
			{
				this._looseDetachedUnits.Remove(unit);
				return;
			}
			if (!isOldDetachmentLoose && isNewDetachmentLoose)
			{
				this._looseDetachedUnits.Add(unit);
			}
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00071E98 File Offset: 0x00070098
		public void OnUndetachableNonPlayerUnitAdded(Agent unit)
		{
			if (unit.Formation == this && !unit.IsPlayerControlled)
			{
				this._undetachableNonPlayerUnitCount++;
			}
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x00071EBF File Offset: 0x000700BF
		public void OnUndetachableNonPlayerUnitRemoved(Agent unit)
		{
			if (unit.Formation == this && !unit.IsPlayerControlled)
			{
				this._undetachableNonPlayerUnitCount--;
			}
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x00071EE6 File Offset: 0x000700E6
		public void ResetMovementOrderPositionCache()
		{
			this._movementOrder.ResetPositionCache();
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x00071EF4 File Offset: 0x000700F4
		public void TestTaskForce(Agent victimAgent, Agent attackerAgent)
		{
			if ((this._movementOrder.MovementState == MovementOrder.MovementStateEnum.Hold || this._movementOrder.MovementState == MovementOrder.MovementStateEnum.StandGround) && !victimAgent.IsDetachedFromFormation && victimAgent.IsDetachableFromFormation && victimAgent.IsAIAtMoveDestination() && Mission.Current.Scene.DoesPathExistBetweenPositions(attackerAgent.GetWorldPosition(), victimAgent.GetWorldPosition()))
			{
				TaskForceDetachment taskForceDetachment;
				this._taskForces.TryGetValue(attackerAgent, out taskForceDetachment);
				if (taskForceDetachment == null)
				{
					if (this.QuerySystem.LocalEnemyPower <= attackerAgent.CharacterPowerCached)
					{
						float num = attackerAgent.Position.DistanceSquared(victimAgent.Position);
						if (num <= 400f || (attackerAgent.Formation != null && (attackerAgent.Formation.CountOfUnits == 1 || num <= attackerAgent.Position.AsVec2.DistanceSquared(attackerAgent.Formation.CachedAveragePosition) * 0.25f)) || num <= attackerAgent.Position.AsVec2.DistanceSquared(attackerAgent.Team.QuerySystem.AveragePosition) * 0.25f)
						{
							this._tempAgentList.Clear();
							Mission.Current.GetNearbyEnemyAgents(attackerAgent.Position.AsVec2, 10f, this.Team, this._tempAgentList);
							if (this._tempAgentList.Count <= 1)
							{
								TaskForceDetachment taskForceDetachment2 = new TaskForceDetachment(victimAgent, attackerAgent);
								this.JoinDetachment(taskForceDetachment2);
								this._taskForces.Add(attackerAgent, taskForceDetachment2);
								return;
							}
						}
					}
				}
				else if (taskForceDetachment.IsUsedByFormation(victimAgent.Formation))
				{
					taskForceDetachment.AddReinforcementAgent(victimAgent);
				}
			}
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x00072090 File Offset: 0x00070290
		public void Reset()
		{
			this.Arrangement = new LineFormation(this, true);
			this._arrangementOrderTickOccasionallyTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this._arrangementTickOccasionallyTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this._cachedFormationIntegrityDataUpdateTimer = new Timer(Mission.Current.CurrentTime, 0.9f + MBRandom.RandomFloat * 0.2f, true);
			this._cachedPositionAndVelocityUpdateTimer = new Timer(Mission.Current.CurrentTime, 0.075f + MBRandom.RandomFloat * 0.05f, true);
			this._cachedMovementSpeedUpdateTimer = new Timer(Mission.Current.CurrentTime, 1.9f + MBRandom.RandomFloat * 0.2f, true);
			this._cachedClosestEnemyFormationUpdateTimer = new Timer(Mission.Current.CurrentTime, 1.4f + MBRandom.RandomFloat * 0.2f, true);
			this._checkTaskForceDetachmentsTimer = new Timer(Mission.Current.CurrentTime, 0.9f + MBRandom.RandomFloat * 0.2f, true);
			this.ResetAux();
			this.FacingOrder = FacingOrder.FacingOrderLookAtEnemy;
			this._enforceNotSplittableByAI = false;
			this.ContainsAgentVisuals = false;
			this.PlayerOwner = null;
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000721CC File Offset: 0x000703CC
		public IEnumerable<Formation> Split(int count = 2)
		{
			foreach (Formation formation in this.Team.FormationsIncludingEmpty)
			{
				formation.PostponeCostlyOperations = true;
			}
			IEnumerable<Formation> enumerable = this.Team.MasterOrderController.SplitFormation(this, count);
			if (enumerable.Count<Formation>() > 1 && this.Team != null)
			{
				foreach (Formation formation2 in enumerable)
				{
					formation2.QuerySystem.Expire();
				}
			}
			foreach (Formation formation3 in this.Team.FormationsIncludingEmpty)
			{
				formation3.CalculateLogicalClass();
				formation3.PostponeCostlyOperations = false;
			}
			if (this.CountOfUnits == 0)
			{
				this.RepresentativeClass = FormationClass.NumberOfAllFormations;
			}
			return enumerable;
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000722DC File Offset: 0x000704DC
		public void TransferUnits(Formation target, int unitCount)
		{
			this.PostponeCostlyOperations = true;
			target.PostponeCostlyOperations = true;
			this.Team.MasterOrderController.TransferUnits(this, target, unitCount);
			this.CalculateLogicalClass();
			target.CalculateLogicalClass();
			if (this.CountOfUnits == 0)
			{
				this.RepresentativeClass = FormationClass.NumberOfAllFormations;
			}
			this.PostponeCostlyOperations = false;
			target.PostponeCostlyOperations = false;
			this.QuerySystem.Expire();
			target.QuerySystem.Expire();
			this.Team.QuerySystem.ExpireAfterUnitAddRemove();
			target.Team.QuerySystem.ExpireAfterUnitAddRemove();
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x0007236C File Offset: 0x0007056C
		public void TransferUnitsAux(Formation target, int unitCount, bool isPlayerOrder, bool useSelectivePop)
		{
			if (!isPlayerOrder && !this.IsSplittableByAI)
			{
				return;
			}
			MBDebug.Print(string.Concat(new object[]
			{
				this.FormationIndex.GetName(),
				" has ",
				this.CountOfUnits,
				" units, ",
				target.FormationIndex.GetName(),
				" has ",
				target.CountOfUnits,
				" units"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			MBDebug.Print(string.Concat(new object[]
			{
				this.Team.Side,
				" ",
				this.FormationIndex.GetName(),
				" transfers ",
				unitCount,
				" units to ",
				target.FormationIndex.GetName()
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			if (unitCount == 0)
			{
				return;
			}
			if (target.CountOfUnits == 0)
			{
				target.CopyOrdersFrom(this);
				target.SetPositioning(new WorldPosition?(this._orderPosition), new Vec2?(this.Direction), new int?(this.UnitSpacing));
			}
			BattleBannerBearersModel battleBannerBearersModel = MissionGameModels.Current.BattleBannerBearersModel;
			List<IFormationUnit> list;
			if (battleBannerBearersModel.GetFormationBanner(this) == null)
			{
				list = (useSelectivePop ? this.GetUnitsToPopWithReferencePosition(unitCount, target.OrderPositionIsValid ? target.OrderPosition.ToVec3(0f) : target.CachedMedianPosition.GetGroundVec3()) : this.GetUnitsToPop(unitCount).ToList<IFormationUnit>());
			}
			else
			{
				List<Agent> formationBannerBearers = battleBannerBearersModel.GetFormationBannerBearers(this);
				int count = Math.Min(this.CountOfUnits, unitCount + formationBannerBearers.Count);
				list = (useSelectivePop ? this.GetUnitsToPopWithReferencePosition(count, target.OrderPositionIsValid ? target.OrderPosition.ToVec3(0f) : target.CachedMedianPosition.GetGroundVec3()) : this.GetUnitsToPop(count).ToList<IFormationUnit>());
				foreach (Agent item in formationBannerBearers)
				{
					if (list.Count <= unitCount)
					{
						break;
					}
					list.Remove(item);
				}
				if (list.Count > unitCount)
				{
					int num = list.Count - unitCount;
					list.RemoveRange(list.Count - num, num);
				}
			}
			if (battleBannerBearersModel.GetFormationBanner(target) != null)
			{
				foreach (Agent agent in battleBannerBearersModel.GetFormationBannerBearers(target))
				{
					if (agent.Formation == this && !list.Contains(agent))
					{
						int num2 = list.FindIndex(delegate(IFormationUnit unit)
						{
							Agent agent2;
							return (agent2 = (unit as Agent)) != null && agent2.Banner == null;
						});
						if (num2 < 0)
						{
							break;
						}
						list[num2] = agent;
					}
				}
			}
			foreach (IFormationUnit formationUnit in list)
			{
				((Agent)formationUnit).Formation = target;
			}
			this.Team.TriggerOnFormationsChanged(this);
			this.Team.TriggerOnFormationsChanged(target);
			MBDebug.Print(string.Concat(new object[]
			{
				this.FormationIndex.GetName(),
				" has ",
				this.CountOfUnits,
				" units, ",
				target.FormationIndex.GetName(),
				" has ",
				target.CountOfUnits,
				" units"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x00072734 File Offset: 0x00070934
		[Conditional("DEBUG")]
		public void DebugArrangements()
		{
			foreach (Team team in Mission.Current.Teams)
			{
				foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							agent.AgentVisuals.SetContourColor(null, true);
						}, null);
					}
				}
			}
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.AgentVisuals.SetContourColor(new uint?(4294901760U), true);
			}, null);
			Vec3 v = this.Direction.ToVec3(0f);
			v.RotateAboutZ(1.5707964f);
			bool isSimulationFormation = this.IsSimulationFormation;
			v * this.Width * 0.5f;
			this.Direction.ToVec3(0f) * this.Depth * 0.5f;
			bool orderPositionIsValid = this.OrderPositionIsValid;
			this.CachedMedianPosition.SetVec2(this.CurrentPosition);
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				WorldPosition orderPositionOfUnit = this.GetOrderPositionOfUnit(agent);
				if (orderPositionOfUnit.IsValid)
				{
					Vec2 v2 = this.GetDirectionOfUnit(agent);
					v2.Normalize();
					v2 *= 0.1f;
					orderPositionOfUnit.GetGroundVec3() + v2.ToVec3(0f);
					orderPositionOfUnit.GetGroundVec3() - v2.LeftVec().ToVec3(0f);
					orderPositionOfUnit.GetGroundVec3() + v2.LeftVec().ToVec3(0f);
					string.Concat(new object[]
					{
						"(",
						((IFormationUnit)agent).FormationFileIndex,
						",",
						((IFormationUnit)agent).FormationRankIndex,
						")"
					});
				}
			}, null);
			bool orderPositionIsValid2 = this.OrderPositionIsValid;
			foreach (IDetachment detachment in this.Detachments)
			{
				UsableMachine usableMachine = detachment as UsableMachine;
				RangedSiegeWeapon rangedSiegeWeapon = detachment as RangedSiegeWeapon;
			}
			if (this.Arrangement is ColumnFormation)
			{
				this.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.GetFollowedUnit();
					string.Concat(new object[]
					{
						"(",
						((IFormationUnit)agent).FormationFileIndex,
						",",
						((IFormationUnit)agent).FormationRankIndex,
						")"
					});
				}, null);
			}
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x00072930 File Offset: 0x00070B30
		public void AddUnit(Agent unit)
		{
			bool countOfUnits = this.CountOfUnits != 0;
			if (this.Arrangement.AddUnit(unit) && Mission.Current.HasMissionBehavior<AmmoSupplyLogic>() && Mission.Current.GetMissionBehavior<AmmoSupplyLogic>().IsAgentEligibleForAmmoSupply(unit))
			{
				unit.SetScriptedCombatFlags(unit.GetScriptedCombatFlags() | Agent.AISpecialCombatModeFlags.IgnoreAmmoLimitForRangeCalculation);
				unit.ResetAiWaitBeforeShootFactor();
				unit.UpdateAgentStats();
			}
			if (unit.IsPlayerControlled)
			{
				this.HasPlayerControlledTroop = true;
			}
			if (unit.IsPlayerTroop)
			{
				this.IsPlayerTroopInFormation = true;
			}
			if (!unit.IsDetachableFromFormation && !unit.IsPlayerControlled)
			{
				this.OnUndetachableNonPlayerUnitAdded(unit);
			}
			if (unit.Character != null)
			{
				FormationClass formationClass = this.Team.Mission.GetAgentTroopClass(this.Team.Side, unit.Character).DefaultClass();
				this._logicalClassCounts[(int)formationClass]++;
				if (this._logicalClass != formationClass)
				{
					if (this.PostponeCostlyOperations)
					{
						this._logicalClassNeedsUpdate = true;
					}
					else
					{
						this.CalculateLogicalClass();
						this._logicalClassNeedsUpdate = false;
					}
				}
			}
			this._movementOrder.OnUnitJoinOrLeave(this, unit, true);
			Formation targetFormation = this.TargetFormation;
			unit.SetTargetFormationIndex((targetFormation != null) ? targetFormation.Index : -1);
			unit.SetFiringOrder(this.FiringOrder.OrderEnum);
			unit.SetRidingOrder(this.RidingOrder.OrderEnum);
			this.OnUnitAddedOrRemoved();
			Action<Formation, Agent> onUnitAdded = this.OnUnitAdded;
			if (onUnitAdded != null)
			{
				onUnitAdded(this, unit);
			}
			if (!countOfUnits && this.CountOfUnits > 0)
			{
				TeamAIComponent teamAI = this.Team.TeamAI;
				if (teamAI == null)
				{
					return;
				}
				teamAI.OnUnitAddedToFormationForTheFirstTime(this);
			}
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x00072AAC File Offset: 0x00070CAC
		public void RemoveUnit(Agent unit)
		{
			if (unit.IsDetachedFromFormation)
			{
				unit.Detachment.RemoveAgent(unit);
				this._detachedUnits.Remove(unit);
				this._looseDetachedUnits.Remove(unit);
				unit.Detachment = null;
				unit.SetDetachmentWeight(-1f);
			}
			else
			{
				this.Arrangement.RemoveUnit(unit);
			}
			if (unit.Character != null)
			{
				FormationClass formationClass = this.Team.Mission.GetAgentTroopClass(this.Team.Side, unit.Character).DefaultClass();
				this._logicalClassCounts[(int)formationClass]--;
				if (this._logicalClass == formationClass)
				{
					if (this.PostponeCostlyOperations)
					{
						this._logicalClassNeedsUpdate = true;
					}
					else
					{
						this.CalculateLogicalClass();
						this._logicalClassNeedsUpdate = false;
					}
				}
			}
			if (unit.IsPlayerTroop)
			{
				this.IsPlayerTroopInFormation = false;
			}
			if (unit.IsPlayerControlled)
			{
				this.HasPlayerControlledTroop = false;
			}
			if (unit == this.Captain && !unit.CanLeadFormationsRemotely)
			{
				this.Captain = null;
			}
			if (!unit.IsDetachableFromFormation && !unit.IsPlayerControlled)
			{
				this.OnUndetachableNonPlayerUnitRemoved(unit);
			}
			if (Mission.Current.Mode != MissionMode.Deployment && !this.IsAIControlled && this.CountOfUnits == 0)
			{
				this.SetControlledByAI(true, false);
			}
			this._movementOrder.OnUnitJoinOrLeave(this, unit, false);
			unit.SetTargetFormationIndex(-1);
			unit.SetFiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill);
			unit.SetRidingOrder(RidingOrder.RidingOrderEnum.Free);
			this.OnUnitAddedOrRemoved();
			Action<Formation, Agent> onUnitRemoved = this.OnUnitRemoved;
			if (onUnitRemoved == null)
			{
				return;
			}
			onUnitRemoved(this, unit);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x00072C1B File Offset: 0x00070E1B
		public void DetachUnit(Agent unit, bool isLoose)
		{
			this.Arrangement.RemoveUnit(unit);
			this._detachedUnits.Add(unit);
			if (isLoose)
			{
				this._looseDetachedUnits.Add(unit);
			}
			unit.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.DefaultDetached);
			this.OnUnitAttachedOrDetached();
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x00072C54 File Offset: 0x00070E54
		public void AttachUnit(Agent unit)
		{
			this._detachedUnits.Remove(unit);
			this._looseDetachedUnits.Remove(unit);
			this.Arrangement.AddUnit(unit);
			unit.Detachment = null;
			unit.SetDetachmentWeight(-1f);
			this._movementOrder.OnUnitJoinOrLeave(this, unit, true);
			this.OnUnitAttachedOrDetached();
			Action<Formation, Agent> onUnitAttached = this.OnUnitAttached;
			if (onUnitAttached == null)
			{
				return;
			}
			onUnitAttached(this, unit);
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x00072CC0 File Offset: 0x00070EC0
		public void SwitchUnitLocations(Agent firstUnit, Agent secondUnit)
		{
			if (!firstUnit.IsDetachedFromFormation && !secondUnit.IsDetachedFromFormation && (((IFormationUnit)firstUnit).FormationFileIndex != -1 || ((IFormationUnit)secondUnit).FormationFileIndex != -1))
			{
				if (((IFormationUnit)firstUnit).FormationFileIndex == -1)
				{
					this.Arrangement.SwitchUnitLocationsWithUnpositionedUnit(secondUnit, firstUnit);
					return;
				}
				if (((IFormationUnit)secondUnit).FormationFileIndex == -1)
				{
					this.Arrangement.SwitchUnitLocationsWithUnpositionedUnit(firstUnit, secondUnit);
					return;
				}
				this.Arrangement.SwitchUnitLocations(firstUnit, secondUnit);
			}
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x00072D2A File Offset: 0x00070F2A
		public void ForceCalculateCaches()
		{
			this.CacheAverageAndMedianPositionAndVelocity();
			this.CacheClosestEnemyFormation();
			this.CacheFormationIntegrityData();
			this.CacheMovementSpeedOfUnits();
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x00072D44 File Offset: 0x00070F44
		public void Tick(float dt)
		{
			float currentTime = Mission.Current.CurrentTime;
			if (this._cachedPositionAndVelocityUpdateTimer.Check(currentTime))
			{
				this.CacheAverageAndMedianPositionAndVelocity();
			}
			if (this._cachedClosestEnemyFormationUpdateTimer.Check(currentTime) || this._cachedClosestEnemyFormation == null || this._cachedClosestEnemyFormation.CountOfUnits == 0)
			{
				this.CacheClosestEnemyFormation();
			}
			if (this._cachedFormationIntegrityDataUpdateTimer.Check(currentTime))
			{
				this.CacheFormationIntegrityData();
			}
			if (this._cachedMovementSpeedUpdateTimer.Check(currentTime))
			{
				this.CacheMovementSpeedOfUnits();
			}
			if (this.Team.HasTeamAi && (this.IsAIControlled || this.Team.IsPlayerSergeant))
			{
				this.AI.Tick();
			}
			else
			{
				this.IsAITickedAfterSplit = true;
			}
			int num = 0;
			while (!this._movementOrder.IsApplicable(this) && num++ < 10)
			{
				this.SetMovementOrder(this._movementOrder.GetSubstituteOrder(this));
			}
			Formation targetFormation = this.TargetFormation;
			if (targetFormation != null && targetFormation.CountOfUnits <= 0)
			{
				this.TargetFormation = null;
			}
			if (this._arrangementOrderTickOccasionallyTimer.Check(currentTime))
			{
				this.ArrangementOrder.TickOccasionally(this);
			}
			if (this._arrangementTickOccasionallyTimer.Check(currentTime))
			{
				this.Arrangement.OnTickOccasionally();
			}
			this._movementOrder.Tick(this);
			WorldPosition value = this._movementOrder.CreateNewOrderWorldPositionMT(this, WorldPosition.WorldPositionEnforcedCache.None);
			Vec2 direction = this.FacingOrder.GetDirection(this, this._movementOrder._targetAgent);
			if (value.IsValid || direction.IsValid)
			{
				this.SetPositioning(new WorldPosition?(value), new Vec2?(direction), null);
			}
			this.TickDetachments(dt);
			if (this._checkTaskForceDetachmentsTimer.Check(currentTime))
			{
				this.CheckTaskForceDetachments();
			}
			Action<Formation> onTick = this.OnTick;
			if (onTick != null)
			{
				onTick(this);
			}
			if (this._hasPendingUnitPositions)
			{
				this.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.ForceUpdateCachedAndFormationValues(true, false);
				}, null);
				this.SetHasPendingUnitPositions(false);
			}
			this.SmoothAverageUnitPosition(dt);
			if (this._isArrangementShapeChanged)
			{
				this._isArrangementShapeChanged = false;
			}
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x00072F59 File Offset: 0x00071159
		public void SetHasPendingUnitPositions(bool hasPendingUnitPositions)
		{
			this._hasPendingUnitPositions = hasPendingUnitPositions;
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x00072F64 File Offset: 0x00071164
		public void JoinDetachment(IDetachment detachment)
		{
			if (!this.Team.DetachmentManager.ContainsDetachment(detachment))
			{
				this.Team.DetachmentManager.MakeDetachment(detachment);
			}
			this._detachments.Add(detachment);
			this.Team.DetachmentManager.OnFormationJoinDetachment(this, detachment);
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x00072FB3 File Offset: 0x000711B3
		public void FormAttackEntityDetachment(GameEntity targetEntity)
		{
			this.AttackEntityOrderSecondaryDetachment = new AttackEntityOrderSecondaryDetachment(targetEntity);
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x00072FC1 File Offset: 0x000711C1
		public void LeaveDetachment(IDetachment detachment)
		{
			detachment.OnFormationLeave(this);
			this._detachments.Remove(detachment);
			this.Team.DetachmentManager.OnFormationLeaveDetachment(this, detachment);
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x00072FE9 File Offset: 0x000711E9
		public void DisbandAttackEntityDetachment()
		{
			if (this.AttackEntityOrderSecondaryDetachment != null)
			{
				this.AttackEntityOrderSecondaryDetachment.Disband(this);
				this.AttackEntityOrderSecondaryDetachment = null;
			}
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x00073008 File Offset: 0x00071208
		public void Rearrange(IFormationArrangement arrangement)
		{
			if (this.Arrangement.GetType() == arrangement.GetType())
			{
				return;
			}
			IFormationArrangement arrangement2 = this.Arrangement;
			this.Arrangement = arrangement;
			arrangement2.RearrangeTo(arrangement);
			arrangement.RearrangeFrom(arrangement2);
			arrangement2.RearrangeTransferUnits(arrangement);
			this.ReapplyFormOrder();
			this._movementOrder.OnArrangementChanged(this);
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x00073068 File Offset: 0x00071268
		public void TickForColumnArrangementInitialPositioning(Formation formation)
		{
			if (!this.IsDeployment && (this.CachedFormationIntegrityData.MaxDeviationOfPositionExcludeFarAgents < MathF.Max(this.Distance, this.Interval) || (this.CachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents < MathF.Max(this.Distance, this.Interval) && this.OrderPosition.DistanceSquared(this.CurrentPosition) > this.Arrangement.RankDepth * this.Arrangement.RankDepth)))
			{
				this.ArrangementOrder.RearrangeAux(this, true);
			}
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000730F8 File Offset: 0x000712F8
		public float CalculateFormationDirectionEnforcingFactorForRank(int rankIndex)
		{
			if (rankIndex == -1)
			{
				return 0f;
			}
			return this.ArrangementOrder.CalculateFormationDirectionEnforcingFactorForRank(rankIndex, this.Arrangement.RankCount);
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x00073129 File Offset: 0x00071329
		public void BeginSpawn(int unitCount, bool isMounted)
		{
			this.IsSpawning = true;
			this.OverridenUnitCount = new int?(unitCount);
			this._overridenHasAnyMountedUnit = new bool?(isMounted);
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x0007314C File Offset: 0x0007134C
		public void EndSpawn()
		{
			this.IsSpawning = false;
			this.OverridenUnitCount = null;
			this._overridenHasAnyMountedUnit = null;
			this.Arrangement.UpdateLocalPositionErrors(true);
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00073187 File Offset: 0x00071387
		public override int GetHashCode()
		{
			return (int)(this.Team.TeamIndex * 10 + this.FormationIndex);
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x0007319E File Offset: 0x0007139E
		internal bool IsUnitDetachedForDebug(Agent unit)
		{
			return this._detachedUnits.Contains(unit);
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000731AC File Offset: 0x000713AC
		internal IEnumerable<IFormationUnit> GetUnitsToPopWithPriorityFunction(int count, Func<Agent, int> priorityFunction, List<Agent> excludedHeroes, bool excludeBannerman)
		{
			Formation.<>c__DisplayClass398_0 CS$<>8__locals1 = new Formation.<>c__DisplayClass398_0();
			CS$<>8__locals1.excludedHeroes = excludedHeroes;
			CS$<>8__locals1.excludeBannerman = excludeBannerman;
			CS$<>8__locals1.priorityFunction = priorityFunction;
			List<IFormationUnit> list = new List<IFormationUnit>();
			if (count <= 0)
			{
				return list;
			}
			CS$<>8__locals1.selectCondition = ((Agent agent) => !CS$<>8__locals1.excludedHeroes.Contains(agent) && (!CS$<>8__locals1.excludeBannerman || agent.Banner == null));
			List<Agent> list2 = (from unit in this._arrangement.GetAllUnits().Concat(this._detachedUnits).Where(delegate(IFormationUnit unit)
			{
				Agent arg;
				return (arg = (unit as Agent)) != null && CS$<>8__locals1.selectCondition(arg);
			})
			select unit as Agent).ToList<Agent>();
			if (list2.IsEmpty<Agent>())
			{
				return list;
			}
			int num = count;
			CS$<>8__locals1.bestFit = int.MaxValue;
			while (num > 0 && CS$<>8__locals1.bestFit > 0 && list2.Count > 0)
			{
				Formation.<>c__DisplayClass398_1 CS$<>8__locals2 = new Formation.<>c__DisplayClass398_1();
				Formation.<>c__DisplayClass398_0 CS$<>8__locals3 = CS$<>8__locals1;
				IEnumerable<Agent> source = list2;
				Func<Agent, int> selector;
				if ((selector = CS$<>8__locals1.<>9__3) == null)
				{
					selector = (CS$<>8__locals1.<>9__3 = ((Agent unit) => CS$<>8__locals1.priorityFunction(unit)));
				}
				CS$<>8__locals3.bestFit = source.Max(selector);
				Formation.<>c__DisplayClass398_1 CS$<>8__locals4 = CS$<>8__locals2;
				Func<IFormationUnit, bool> bestFitCondition;
				if ((bestFitCondition = CS$<>8__locals1.<>9__4) == null)
				{
					bestFitCondition = (CS$<>8__locals1.<>9__4 = delegate(IFormationUnit unit)
					{
						Agent arg;
						return (arg = (unit as Agent)) != null && CS$<>8__locals1.selectCondition(arg) && CS$<>8__locals1.priorityFunction(arg) == CS$<>8__locals1.bestFit;
					});
				}
				CS$<>8__locals4.bestFitCondition = bestFitCondition;
				int num2 = Math.Min(num, this._arrangement.GetAllUnits().Count((IFormationUnit unit) => CS$<>8__locals2.bestFitCondition(unit)));
				if (num2 > 0)
				{
					IEnumerable<IFormationUnit> toPop = this._arrangement.GetUnitsToPopWithCondition(num2, CS$<>8__locals2.bestFitCondition);
					if (!toPop.IsEmpty<IFormationUnit>())
					{
						list.AddRange(toPop);
						num -= toPop.Count<IFormationUnit>();
						list2.RemoveAll((Agent unit) => toPop.Contains(unit));
					}
				}
				if (num > 0)
				{
					IEnumerable<Agent> toPop = (from agent in this._looseDetachedUnits
					where CS$<>8__locals2.bestFitCondition(agent)
					select agent).Take(num);
					if (!toPop.IsEmpty<Agent>())
					{
						list.AddRange(toPop);
						num -= toPop.Count<Agent>();
						list2.RemoveAll((Agent unit) => toPop.Contains(unit));
					}
				}
				if (num > 0)
				{
					IEnumerable<Agent> toPop = (from agent in this._detachedUnits
					where CS$<>8__locals2.bestFitCondition(agent)
					select agent).Take(num);
					if (!toPop.IsEmpty<Agent>())
					{
						list.AddRange(toPop);
						num -= toPop.Count<Agent>();
						list2.RemoveAll((Agent unit) => toPop.Contains(unit));
					}
				}
			}
			return list;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x0007343C File Offset: 0x0007163C
		internal void TransferUnitsWithPriorityFunction(Formation target, int unitCount, Func<Agent, int> priorityFunction, bool excludeBannerman, List<Agent> excludedAgents)
		{
			MBDebug.Print(string.Concat(new object[]
			{
				this.FormationIndex.GetName(),
				" has ",
				this.CountOfUnits,
				" units, ",
				target.FormationIndex.GetName(),
				" has ",
				target.CountOfUnits,
				" units"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			MBDebug.Print(string.Concat(new object[]
			{
				this.Team.Side.ToString(),
				" ",
				this.FormationIndex.GetName(),
				" transfers ",
				unitCount,
				" units to ",
				target.FormationIndex.GetName()
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			if (unitCount == 0)
			{
				return;
			}
			if (target.CountOfUnits == 0)
			{
				target.CopyOrdersFrom(this);
				target.SetPositioning(new WorldPosition?(this._orderPosition), new Vec2?(this.Direction), new int?(this.UnitSpacing));
			}
			foreach (IFormationUnit formationUnit in new List<IFormationUnit>(this.GetUnitsToPopWithPriorityFunction(unitCount, priorityFunction, excludedAgents, excludeBannerman)))
			{
				((Agent)formationUnit).Formation = target;
			}
			this.Team.TriggerOnFormationsChanged(this);
			this.Team.TriggerOnFormationsChanged(target);
			MBDebug.Print(string.Concat(new object[]
			{
				this.FormationIndex.GetName(),
				" has ",
				this.CountOfUnits,
				" units, ",
				target.FormationIndex.GetName(),
				" has ",
				target.CountOfUnits,
				" units"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x0007364C File Offset: 0x0007184C
		private IFormationUnit GetClosestUnitToAux(Vec2 position, MBReadOnlyList<IFormationUnit> unitsWithSpaces, float? maxDistance)
		{
			if (unitsWithSpaces == null)
			{
				unitsWithSpaces = this.Arrangement.GetAllUnits();
			}
			IFormationUnit result = null;
			float num = (maxDistance != null) ? (maxDistance.Value * maxDistance.Value) : float.MaxValue;
			for (int i = 0; i < unitsWithSpaces.Count; i++)
			{
				IFormationUnit formationUnit = unitsWithSpaces[i];
				if (formationUnit != null)
				{
					float num2 = ((Agent)formationUnit).Position.AsVec2.DistanceSquared(position);
					if (num > num2)
					{
						num = num2;
						result = formationUnit;
					}
				}
			}
			return result;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000736D4 File Offset: 0x000718D4
		private void CopyOrdersFrom(Formation target)
		{
			this.SetMovementOrder(target._movementOrder);
			this.SetFormOrder(target.FormOrder, true);
			this.SetPositioning(null, null, new int?(target.UnitSpacing));
			this.SetRidingOrder(target.RidingOrder);
			this.SetFiringOrder(target.FiringOrder);
			this.SetControlledByAI(target.IsAIControlled || !target.Team.IsPlayerGeneral, false);
			if (target.AI.Side != FormationAI.BehaviorSide.BehaviorSideNotSet)
			{
				this.AI.Side = target.AI.Side;
			}
			this.SetMovementOrder(target._movementOrder);
			this.TargetFormation = target.TargetFormation;
			this.FacingOrder = target.FacingOrder;
			this.SetArrangementOrder(target.ArrangementOrder);
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000737AC File Offset: 0x000719AC
		private void TickDetachments(float dt)
		{
			if (!this.IsDeployment)
			{
				for (int i = this._detachments.Count - 1; i >= 0; i--)
				{
					IDetachment detachment = this._detachments[i];
					UsableMachine usableMachine = detachment as UsableMachine;
					if (((usableMachine != null) ? usableMachine.Ai : null) != null)
					{
						usableMachine.Ai.Tick(null, (usableMachine.UserFormations.Count > 1) ? this : null, this.Team, dt);
						if (usableMachine.Ai.HasActionCompleted || (usableMachine.IsDisabledForBattleSideAI(this.Team.Side) && usableMachine.ShouldAutoLeaveDetachmentWhenDisabled(this.Team.Side)))
						{
							this.LeaveDetachment(detachment);
						}
					}
				}
			}
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x00073864 File Offset: 0x00071A64
		private void CheckTaskForceDetachments()
		{
			this._temporaryTaskForceDetachmentList.Clear();
			if (this._movementOrder.MovementState != MovementOrder.MovementStateEnum.Hold && this._movementOrder.MovementState != MovementOrder.MovementStateEnum.StandGround)
			{
				using (Dictionary<Agent, TaskForceDetachment>.Enumerator enumerator = this._taskForces.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Agent, TaskForceDetachment> keyValuePair = enumerator.Current;
						this._temporaryTaskForceDetachmentList.Add(keyValuePair.Value);
					}
					goto IL_B7;
				}
			}
			foreach (KeyValuePair<Agent, TaskForceDetachment> keyValuePair2 in this._taskForces)
			{
				if (keyValuePair2.Value.CalculateShouldBeDisbanded())
				{
					this._temporaryTaskForceDetachmentList.Add(keyValuePair2.Value);
				}
			}
			IL_B7:
			foreach (TaskForceDetachment taskForceDetachment in this._temporaryTaskForceDetachmentList)
			{
				this.LeaveDetachment(taskForceDetachment);
				this._taskForces.Remove(taskForceDetachment.TargetAgent);
			}
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x0007399C File Offset: 0x00071B9C
		[Conditional("DEBUG")]
		private void TickOrderDebug()
		{
			WorldPosition cachedMedianPosition = this.CachedMedianPosition;
			WorldPosition worldPosition = this.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.GroundVec3);
			cachedMedianPosition.SetVec2(this.CachedAveragePosition);
			if (worldPosition.IsValid)
			{
				if (!this._movementOrder.GetPosition(this).IsValid)
				{
					if (this.AI != null)
					{
						BehaviorComponent activeBehavior = this.AI.ActiveBehavior;
						return;
					}
				}
				else if (this.AI != null)
				{
					BehaviorComponent activeBehavior2 = this.AI.ActiveBehavior;
					return;
				}
			}
			else if (this.AI != null)
			{
				BehaviorComponent activeBehavior3 = this.AI.ActiveBehavior;
			}
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x00073A22 File Offset: 0x00071C22
		[Conditional("DEBUG")]
		private void TickDebug(float dt)
		{
			if (!MBDebug.IsDisplayingHighLevelAI)
			{
				return;
			}
			if (!this.IsSimulationFormation && this._movementOrder.OrderEnum == MovementOrder.MovementOrderEnum.FollowEntity)
			{
				string name = this._movementOrder.TargetEntity.Name;
			}
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x00073A53 File Offset: 0x00071C53
		private void OnUnitAttachedOrDetached()
		{
			this.ReapplyFormOrder();
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x00073A5B File Offset: 0x00071C5B
		[Conditional("DEBUG")]
		private void DebugAssertDetachments()
		{
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x00073A5D File Offset: 0x00071C5D
		private void SetOrderPosition(WorldPosition pos)
		{
			this._orderPosition = pos;
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x00073A66 File Offset: 0x00071C66
		private int GetHeroPointForCaptainSelection(Agent agent)
		{
			return agent.Character.Level + 100 * agent.Character.GetSkillValue(DefaultSkills.Charm);
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x00073A87 File Offset: 0x00071C87
		private void OnCaptainChanged()
		{
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.UpdateAgentProperties();
			}, null);
			Mission.Current.OnFormationCaptainChanged(this);
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x00073ABA File Offset: 0x00071CBA
		private void UpdateAgentDrivenPropertiesBasedOnOrderDefensiveness()
		{
			this.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.Defensiveness = (float)this._formationOrderDefensivenessFactor;
			}, null);
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x00073AD0 File Offset: 0x00071CD0
		private void ResetAux()
		{
			if (this._detachments != null)
			{
				for (int i = this._detachments.Count - 1; i >= 0; i--)
				{
					this.LeaveDetachment(this._detachments[i]);
				}
			}
			else
			{
				this._detachments = new MBList<IDetachment>();
			}
			if (this._taskForces != null)
			{
				this._taskForces.Clear();
			}
			else
			{
				this._taskForces = new Dictionary<Agent, TaskForceDetachment>();
			}
			if (this._temporaryTaskForceDetachmentList == null)
			{
				this._temporaryTaskForceDetachmentList = new MBList<TaskForceDetachment>();
			}
			this._detachedUnits = new MBList<Agent>();
			this._looseDetachedUnits = new MBList<Agent>();
			this.AttackEntityOrderSecondaryDetachment = null;
			this._tempAgentList = new MBList<Agent>();
			this.AI = new FormationAI(this);
			this.QuerySystem = new FormationQuerySystem(this);
			this.SetPositioning(null, new Vec2?(Vec2.Forward), new int?(1));
			this.SetMovementOrder(MovementOrder.MovementOrderStop);
			if (this._overridenHasAnyMountedUnit != null)
			{
				bool? overridenHasAnyMountedUnit = this._overridenHasAnyMountedUnit;
				bool flag = true;
				if (overridenHasAnyMountedUnit.GetValueOrDefault() == flag & overridenHasAnyMountedUnit != null)
				{
					this.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
					goto IL_12A;
				}
			}
			this.SetFormOrder(FormOrder.FormOrderWide, true);
			this.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			IL_12A:
			this.SetRidingOrder(RidingOrder.RidingOrderFree);
			this.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			this.Width = 0f * (this.Interval + this.UnitDiameter) + this.UnitDiameter;
			this.HasBeenPositioned = false;
			this._currentSpawnIndex = 0;
			this.IsPlayerTroopInFormation = false;
			this.HasPlayerControlledTroop = false;
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x00073C59 File Offset: 0x00071E59
		private void ResetForSimulation()
		{
			this.Arrangement.Reset();
			this.ResetAux();
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x00073C6C File Offset: 0x00071E6C
		private void TryRelocatePlayerUnit()
		{
			if (this.HasPlayerControlledTroop || this.IsPlayerTroopInFormation)
			{
				IFormationUnit playerUnit = this.Arrangement.GetPlayerUnit();
				if (playerUnit != null && playerUnit.FormationFileIndex >= 0 && playerUnit.FormationRankIndex >= 0)
				{
					this.Arrangement.SwitchUnitLocationsWithBackMostUnit(playerUnit);
				}
			}
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x00073CB8 File Offset: 0x00071EB8
		private void ReapplyFormOrder()
		{
			FormOrder formOrder = this.FormOrder;
			if (this.FormOrder.OrderEnum == FormOrder.FormOrderEnum.Custom && this.ArrangementOrder.OrderEnum != ArrangementOrder.ArrangementOrderEnum.Circle)
			{
				formOrder.CustomFlankWidth = this.Arrangement.FlankWidth;
			}
			this.SetFormOrder(formOrder, false);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x00073D01 File Offset: 0x00071F01
		private float CalculateDesiredWidth()
		{
			return MathF.Max(0f, (float)(this._desiredFileCount - 1) * (this.UnitDiameter + this.Interval) + this.UnitDiameter);
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x00073D2C File Offset: 0x00071F2C
		private void CalculateLogicalClass()
		{
			int num = 0;
			FormationClass logicalClass = FormationClass.NumberOfAllFormations;
			for (int i = 0; i < this._logicalClassCounts.Length; i++)
			{
				FormationClass formationClass = (FormationClass)i;
				int num2 = this._logicalClassCounts[i];
				if (num2 > num)
				{
					num = num2;
					logicalClass = formationClass;
				}
			}
			this._logicalClass = logicalClass;
			if (this._logicalClass != FormationClass.NumberOfAllFormations)
			{
				this.RepresentativeClass = this._logicalClass;
			}
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x00073D84 File Offset: 0x00071F84
		private void SmoothAverageUnitPosition(float dt)
		{
			this._smoothedAverageUnitPosition = ((!this._smoothedAverageUnitPosition.IsValid) ? this.CachedAveragePosition : Vec2.Lerp(this._smoothedAverageUnitPosition, this.CachedAveragePosition, dt * 3f));
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x00073DB9 File Offset: 0x00071FB9
		private void Arrangement_OnWidthChanged()
		{
			Action<Formation> onWidthChanged = this.OnWidthChanged;
			if (onWidthChanged == null)
			{
				return;
			}
			onWidthChanged(this);
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x00073DCC File Offset: 0x00071FCC
		private void Arrangement_OnShapeChanged()
		{
			this._orderLocalAveragePositionIsDirty = true;
			this._isArrangementShapeChanged = true;
			if (!GameNetwork.IsMultiplayer)
			{
				this.TryRelocatePlayerUnit();
			}
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x00073DEC File Offset: 0x00071FEC
		public static float GetLastSimulatedFormationsOccupationWidthIfLesserThanActualWidth(Formation simulationFormation)
		{
			float occupationWidth = simulationFormation.Arrangement.GetOccupationWidth(simulationFormation.OverridenUnitCount.GetValueOrDefault());
			if (simulationFormation.Width > occupationWidth)
			{
				return occupationWidth;
			}
			return -1f;
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x00073E24 File Offset: 0x00072024
		public static List<WorldFrame> GetFormationFramesForBeforeFormationCreation(float width, int manCount, bool areMounted, WorldPosition spawnOrigin, Mat3 spawnRotation)
		{
			List<Formation.AgentArrangementData> list = new List<Formation.AgentArrangementData>();
			Formation formation = new Formation(null, -1);
			formation.SetOrderPosition(spawnOrigin);
			formation.Direction = spawnRotation.f.AsVec2.Normalized();
			LineFormation lineFormation = new LineFormation(formation, true);
			lineFormation.Width = width;
			for (int i = 0; i < manCount; i++)
			{
				list.Add(new Formation.AgentArrangementData(i, lineFormation));
			}
			lineFormation.OnFormationFrameChanged(false);
			foreach (Formation.AgentArrangementData unit in list)
			{
				lineFormation.AddUnit(unit);
			}
			List<WorldFrame> list2 = new List<WorldFrame>();
			int cachedOrderedAndAvailableUnitPositionIndicesCount = lineFormation.GetCachedOrderedAndAvailableUnitPositionIndicesCount();
			for (int j = 0; j < cachedOrderedAndAvailableUnitPositionIndicesCount; j++)
			{
				Vec2i cachedOrderedAndAvailableUnitPositionIndexAt = lineFormation.GetCachedOrderedAndAvailableUnitPositionIndexAt(j);
				WorldPosition globalPositionAtIndex = lineFormation.GetGlobalPositionAtIndex(cachedOrderedAndAvailableUnitPositionIndexAt.X, cachedOrderedAndAvailableUnitPositionIndexAt.Y);
				list2.Add(new WorldFrame(spawnRotation, globalPositionAtIndex));
			}
			return list2;
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x00073F28 File Offset: 0x00072128
		public static float GetDefaultUnitDiameter(bool isMounted)
		{
			if (isMounted)
			{
				return ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.QuadrupedalRadius) * 2f;
			}
			return ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRadius) * 2f;
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x00073F50 File Offset: 0x00072150
		public static float GetDefaultMinimumUnitInterval(bool isMounted)
		{
			if (!isMounted)
			{
				return Formation.InfantryInterval(0);
			}
			return Formation.CavalryInterval(0);
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x00073F62 File Offset: 0x00072162
		public static float GetDefaultUnitInterval(bool isMounted, int unitSpacing)
		{
			if (!isMounted)
			{
				return Formation.InfantryInterval(unitSpacing);
			}
			return Formation.CavalryInterval(unitSpacing);
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x00073F74 File Offset: 0x00072174
		public static float GetDefaultMinimumUnitDistance(bool isMounted)
		{
			if (!isMounted)
			{
				return Formation.InfantryDistance(0);
			}
			return Formation.CavalryDistance(0);
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x00073F86 File Offset: 0x00072186
		public static float GetDefaultUnitDistance(bool isMounted, int unitSpacing)
		{
			if (!isMounted)
			{
				return Formation.InfantryDistance(unitSpacing);
			}
			return Formation.CavalryDistance(unitSpacing);
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x00073F98 File Offset: 0x00072198
		public static float GetDefaultFileWidth(int fileUnitCount, int unitSpacing, bool isMounted)
		{
			float defaultUnitInterval = Formation.GetDefaultUnitInterval(isMounted, unitSpacing);
			float defaultUnitDiameter = Formation.GetDefaultUnitDiameter(isMounted);
			return (float)(fileUnitCount - 1) * (defaultUnitInterval + defaultUnitDiameter);
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x00073FBC File Offset: 0x000721BC
		public static float GetDefaultRankDepth(int rankUnitCount, int unitSpacing, bool isMounted)
		{
			float defaultUnitDistance = Formation.GetDefaultUnitDistance(isMounted, unitSpacing);
			float defaultUnitDiameter = Formation.GetDefaultUnitDiameter(isMounted);
			return (float)(rankUnitCount - 1) * (defaultUnitDistance + defaultUnitDiameter);
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x00073FE0 File Offset: 0x000721E0
		public static float InfantryInterval(int unitSpacing)
		{
			return 0.38f * (float)unitSpacing;
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x00073FEA File Offset: 0x000721EA
		public static float CavalryInterval(int unitSpacing)
		{
			return 0.18f + 0.32f * (float)unitSpacing;
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x00073FFA File Offset: 0x000721FA
		public static float InfantryDistance(int unitSpacing)
		{
			return 0.4f * (float)unitSpacing;
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x00074004 File Offset: 0x00072204
		public static float CavalryDistance(int unitSpacing)
		{
			return 1.7f + 0.3f * (float)unitSpacing;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x00074014 File Offset: 0x00072214
		public static bool IsDefenseRelatedAIDrivenComponent(DrivenProperty drivenProperty)
		{
			return drivenProperty == DrivenProperty.AIDecideOnAttackChance || drivenProperty == DrivenProperty.AIAttackOnDecideChance || drivenProperty == DrivenProperty.AIAttackOnParryChance || drivenProperty == DrivenProperty.AiUseShieldAgainstEnemyMissileProbability || drivenProperty == DrivenProperty.AiDefendWithShieldDecisionChanceValue;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x00074030 File Offset: 0x00072230
		private static void GetUnitPositionWithIndexAccordingToNewOrder(Formation simulationFormation, int unitIndex, in WorldPosition formationPosition, in Vec2 formationDirection, IFormationArrangement arrangement, float width, int unitSpacing, int unitCount, bool isMounted, int index, out WorldPosition? unitPosition, out Vec2? unitDirection, out float actualWidth)
		{
			unitPosition = null;
			unitDirection = null;
			if (simulationFormation == null)
			{
				if (Formation._simulationFormationTemp == null || Formation._simulationFormationUniqueIdentifier != index)
				{
					Formation._simulationFormationTemp = new Formation(null, -1);
				}
				simulationFormation = Formation._simulationFormationTemp;
			}
			object simulationFormationLock = simulationFormation.SimulationFormationLock;
			lock (simulationFormationLock)
			{
				if (simulationFormation.UnitSpacing == unitSpacing && (MathF.Abs(simulationFormation.Width - width + 1E-05f) < simulationFormation.Interval + simulationFormation.UnitDiameter - 1E-05f || (width < simulationFormation.MinimumWidth && MathF.Abs(simulationFormation.Width - simulationFormation.MinimumWidth) < 1E-05f)) && simulationFormation.OrderPositionIsValid)
				{
					Vec3 orderGroundPositionMT = simulationFormation.OrderGroundPositionMT;
					WorldPosition worldPosition = formationPosition;
					Vec3 vec = worldPosition.GetGroundVec3MT();
					if (orderGroundPositionMT.NearlyEquals(vec, 0.1f) && simulationFormation.Direction.NearlyEquals(formationDirection, 0.1f) && !(simulationFormation.Arrangement.GetType() != arrangement.GetType()))
					{
						goto IL_273;
					}
				}
				simulationFormation._overridenHasAnyMountedUnit = new bool?(isMounted);
				simulationFormation.ResetForSimulation();
				simulationFormation.SetPositioning(null, null, new int?(unitSpacing));
				simulationFormation.OverridenUnitCount = new int?(unitCount);
				simulationFormation.SetPositioning(new WorldPosition?(formationPosition), new Vec2?(formationDirection), null);
				simulationFormation.Rearrange(arrangement.Clone(simulationFormation));
				simulationFormation.Arrangement.DeepCopyFrom(arrangement);
				simulationFormation.Width = width;
				Formation._simulationFormationUniqueIdentifier = index;
				ColumnFormation columnFormation;
				if ((columnFormation = (arrangement as ColumnFormation)) != null && arrangement.RankCount > 1)
				{
					Vec3 vec = ((columnFormation.Vanguard ?? arrangement.GetUnit(columnFormation.VanguardFileIndex, 0)) as Agent).Position;
					Vec2 asVec = vec.AsVec2;
					vec = (arrangement.GetUnit(columnFormation.VanguardFileIndex, 1) as Agent).Position;
					Vec2 asVec2 = vec.AsVec2;
					Vec2 previousDirection = (asVec - asVec2).Normalized();
					WorldPosition worldPosition = formationPosition;
					Vec2 value = (worldPosition.AsVec2 - asVec).Normalized();
					if (arrangement.IsTurnBackwardsNecessary(asVec, new WorldPosition?(formationPosition), previousDirection, true, new Vec2?(value)))
					{
						(simulationFormation.Arrangement as ColumnFormation).UnitPositionsOnVanguardFileIndex.Reverse();
					}
				}
				IL_273:
				actualWidth = simulationFormation.Width;
				if (width >= actualWidth)
				{
					Vec2? vec2 = simulationFormation.Arrangement.GetLocalPositionOfUnitOrDefault(unitIndex);
					if (vec2 == null)
					{
						vec2 = simulationFormation.Arrangement.CreateNewPosition(unitIndex);
					}
					if (vec2 != null)
					{
						Vec2 v = simulationFormation.Direction.TransformToParentUnitF(vec2.Value);
						WorldPosition value2 = simulationFormation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None);
						value2.SetVec2(value2.AsVec2 + v);
						unitPosition = new WorldPosition?(value2);
						unitDirection = new Vec2?(formationDirection);
					}
				}
			}
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x00074370 File Offset: 0x00072570
		private static IEnumerable<ValueTuple<WorldPosition, Vec2>> GetUnavailableUnitPositionsAccordingToNewOrder(Formation formation, Formation simulationFormation, WorldPosition position, Vec2 direction, IFormationArrangement arrangement, float width, int unitSpacing)
		{
			if (simulationFormation == null)
			{
				if (Formation._simulationFormationTemp == null || Formation._simulationFormationUniqueIdentifier != formation.Index)
				{
					Formation._simulationFormationTemp = new Formation(null, -1);
				}
				simulationFormation = Formation._simulationFormationTemp;
			}
			object obj = simulationFormation.SimulationFormationLock;
			lock (obj)
			{
				if (simulationFormation.UnitSpacing == unitSpacing && MathF.Abs(simulationFormation.Width - width) < simulationFormation.Interval + simulationFormation.UnitDiameter && simulationFormation.OrderPositionIsValid)
				{
					Vec3 orderGroundPositionMT = simulationFormation.OrderGroundPositionMT;
					Vec3 groundVec3MT = position.GetGroundVec3MT();
					if (orderGroundPositionMT.NearlyEquals(groundVec3MT, 0.1f) && simulationFormation.Direction.NearlyEquals(direction, 0.1f) && !(simulationFormation.Arrangement.GetType() != arrangement.GetType()))
					{
						goto IL_233;
					}
				}
				simulationFormation._overridenHasAnyMountedUnit = new bool?(formation.HasAnyMountedUnit);
				simulationFormation.ResetForSimulation();
				simulationFormation.SetPositioning(null, null, new int?(unitSpacing));
				simulationFormation.OverridenUnitCount = new int?(formation.CountOfUnitsWithoutDetachedOnes);
				simulationFormation.SetPositioning(new WorldPosition?(position), new Vec2?(direction), null);
				simulationFormation.Rearrange(arrangement.Clone(simulationFormation));
				simulationFormation.Arrangement.DeepCopyFrom(arrangement);
				simulationFormation.Width = width;
				Formation._simulationFormationUniqueIdentifier = formation.Index;
				IL_233:
				IEnumerable<Vec2> unavailableUnitPositions = simulationFormation.Arrangement.GetUnavailableUnitPositions();
				foreach (Vec2 a in unavailableUnitPositions)
				{
					Vec2 v = simulationFormation.Direction.TransformToParentUnitF(a);
					WorldPosition item = simulationFormation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None);
					item.SetVec2(item.AsVec2 + v);
					yield return new ValueTuple<WorldPosition, Vec2>(item, direction);
				}
				IEnumerator<Vec2> enumerator = null;
			}
			obj = null;
			yield break;
			yield break;
		}

		// Token: 0x04000AFF RID: 2815
		public const float AveragePositionCalculatePeriod = 0.1f;

		// Token: 0x04000B00 RID: 2816
		public const int MinimumUnitSpacing = 0;

		// Token: 0x04000B01 RID: 2817
		public const int RetreatPositionDistanceCacheCount = 2;

		// Token: 0x04000B02 RID: 2818
		public const float RetreatPositionCacheUseDistanceSquared = 400f;

		// Token: 0x04000B03 RID: 2819
		private static Formation _simulationFormationTemp;

		// Token: 0x04000B04 RID: 2820
		private static int _simulationFormationUniqueIdentifier;

		// Token: 0x04000B0F RID: 2831
		public readonly Team Team;

		// Token: 0x04000B10 RID: 2832
		public readonly int Index;

		// Token: 0x04000B11 RID: 2833
		public readonly FormationClass FormationIndex;

		// Token: 0x04000B12 RID: 2834
		public Banner Banner;

		// Token: 0x04000B13 RID: 2835
		public bool HasBeenPositioned;

		// Token: 0x04000B14 RID: 2836
		public Vec2? ReferencePosition;

		// Token: 0x04000B16 RID: 2838
		private bool _logicalClassNeedsUpdate;

		// Token: 0x04000B17 RID: 2839
		private FormationClass _logicalClass = FormationClass.NumberOfAllFormations;

		// Token: 0x04000B18 RID: 2840
		private readonly int[] _logicalClassCounts = new int[4];

		// Token: 0x04000B19 RID: 2841
		private Agent _playerOwner;

		// Token: 0x04000B1A RID: 2842
		private string _bannerCode;

		// Token: 0x04000B1C RID: 2844
		private bool _enforceNotSplittableByAI = true;

		// Token: 0x04000B1D RID: 2845
		private WorldPosition _orderPosition;

		// Token: 0x04000B20 RID: 2848
		private Vec2 _orderLocalAveragePosition;

		// Token: 0x04000B21 RID: 2849
		private bool _orderLocalAveragePositionIsDirty = true;

		// Token: 0x04000B22 RID: 2850
		private int _formationOrderDefensivenessFactor = 2;

		// Token: 0x04000B23 RID: 2851
		private MovementOrder _movementOrder;

		// Token: 0x04000B24 RID: 2852
		private Timer _arrangementOrderTickOccasionallyTimer;

		// Token: 0x04000B25 RID: 2853
		private Timer _arrangementTickOccasionallyTimer;

		// Token: 0x04000B26 RID: 2854
		private Agent _captain;

		// Token: 0x04000B27 RID: 2855
		private Vec2 _smoothedAverageUnitPosition = Vec2.Invalid;

		// Token: 0x04000B28 RID: 2856
		private MBList<IDetachment> _detachments;

		// Token: 0x04000B29 RID: 2857
		private IFormationArrangement _arrangement;

		// Token: 0x04000B2A RID: 2858
		private int[] _agentIndicesCache;

		// Token: 0x04000B2B RID: 2859
		private MBList<Agent> _detachedUnits;

		// Token: 0x04000B2C RID: 2860
		private int _undetachableNonPlayerUnitCount;

		// Token: 0x04000B2D RID: 2861
		private MBList<Agent> _looseDetachedUnits;

		// Token: 0x04000B2E RID: 2862
		private bool? _overridenHasAnyMountedUnit;

		// Token: 0x04000B2F RID: 2863
		private bool _isArrangementShapeChanged;

		// Token: 0x04000B30 RID: 2864
		private bool _hasPendingUnitPositions;

		// Token: 0x04000B31 RID: 2865
		private int _currentSpawnIndex;

		// Token: 0x04000B32 RID: 2866
		private int _desiredFileCount;

		// Token: 0x04000B33 RID: 2867
		private MBList<Agent> _tempAgentList;

		// Token: 0x04000B34 RID: 2868
		private Agent _lastMedianAgent;

		// Token: 0x04000B35 RID: 2869
		private MBList<TaskForceDetachment> _temporaryTaskForceDetachmentList;

		// Token: 0x04000B36 RID: 2870
		private Dictionary<Agent, TaskForceDetachment> _taskForces;

		// Token: 0x04000B3B RID: 2875
		private Formation _targetFormation;

		// Token: 0x04000B3E RID: 2878
		private Timer _cachedFormationIntegrityDataUpdateTimer;

		// Token: 0x04000B42 RID: 2882
		private Timer _cachedPositionAndVelocityUpdateTimer;

		// Token: 0x04000B43 RID: 2883
		private float _lastAveragePositionCacheTime;

		// Token: 0x04000B45 RID: 2885
		private Timer _cachedMovementSpeedUpdateTimer;

		// Token: 0x04000B47 RID: 2887
		private Formation _cachedClosestEnemyFormation;

		// Token: 0x04000B48 RID: 2888
		private Timer _cachedClosestEnemyFormationUpdateTimer;

		// Token: 0x04000B49 RID: 2889
		private Timer _checkTaskForceDetachmentsTimer;

		// Token: 0x02000526 RID: 1318
		private class AgentArrangementData : IFormationUnit
		{
			// Token: 0x17000A5D RID: 2653
			// (get) Token: 0x06003C72 RID: 15474 RVA: 0x000F264D File Offset: 0x000F084D
			// (set) Token: 0x06003C73 RID: 15475 RVA: 0x000F2655 File Offset: 0x000F0855
			public IFormationArrangement Formation { get; private set; }

			// Token: 0x17000A5E RID: 2654
			// (get) Token: 0x06003C74 RID: 15476 RVA: 0x000F265E File Offset: 0x000F085E
			// (set) Token: 0x06003C75 RID: 15477 RVA: 0x000F2666 File Offset: 0x000F0866
			public int FormationFileIndex { get; set; } = -1;

			// Token: 0x17000A5F RID: 2655
			// (get) Token: 0x06003C76 RID: 15478 RVA: 0x000F266F File Offset: 0x000F086F
			// (set) Token: 0x06003C77 RID: 15479 RVA: 0x000F2677 File Offset: 0x000F0877
			public int FormationRankIndex { get; set; } = -1;

			// Token: 0x17000A60 RID: 2656
			// (get) Token: 0x06003C78 RID: 15480 RVA: 0x000F2680 File Offset: 0x000F0880
			public IFormationUnit FollowedUnit { get; }

			// Token: 0x17000A61 RID: 2657
			// (get) Token: 0x06003C79 RID: 15481 RVA: 0x000F2688 File Offset: 0x000F0888
			public bool IsShieldUsageEncouraged
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000A62 RID: 2658
			// (get) Token: 0x06003C7A RID: 15482 RVA: 0x000F268B File Offset: 0x000F088B
			public bool IsPlayerUnit
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06003C7B RID: 15483 RVA: 0x000F268E File Offset: 0x000F088E
			public AgentArrangementData(int index, IFormationArrangement arrangement)
			{
				this.Formation = arrangement;
			}
		}

		// Token: 0x02000527 RID: 1319
		public struct FormationIntegrityDataGroup
		{
			// Token: 0x06003C7C RID: 15484 RVA: 0x000F26AB File Offset: 0x000F08AB
			public FormationIntegrityDataGroup(Vec2 averageVelocityExcludeFarAgents, float deviationOfPositionsExcludeFarAgents, float maxDeviationOfPositionExcludeFarAgents, float averageMaxUnlimitedSpeedExcludeFarAgents)
			{
				this.AverageVelocityExcludeFarAgents = averageVelocityExcludeFarAgents;
				this.DeviationOfPositionsExcludeFarAgents = deviationOfPositionsExcludeFarAgents;
				this.MaxDeviationOfPositionExcludeFarAgents = maxDeviationOfPositionExcludeFarAgents;
				this.AverageMaxUnlimitedSpeedExcludeFarAgents = averageMaxUnlimitedSpeedExcludeFarAgents;
			}

			// Token: 0x04001D5D RID: 7517
			public Vec2 AverageVelocityExcludeFarAgents;

			// Token: 0x04001D5E RID: 7518
			public float DeviationOfPositionsExcludeFarAgents;

			// Token: 0x04001D5F RID: 7519
			public float MaxDeviationOfPositionExcludeFarAgents;

			// Token: 0x04001D60 RID: 7520
			public float AverageMaxUnlimitedSpeedExcludeFarAgents;
		}

		// Token: 0x02000528 RID: 1320
		public class RetreatPositionCacheSystem
		{
			// Token: 0x06003C7D RID: 15485 RVA: 0x000F26CA File Offset: 0x000F08CA
			public RetreatPositionCacheSystem(int cacheCount)
			{
				this._retreatPositionDistance = new List<ValueTuple<Vec2, WorldPosition>>(2);
			}

			// Token: 0x06003C7E RID: 15486 RVA: 0x000F26E0 File Offset: 0x000F08E0
			public WorldPosition GetRetreatPositionFromCache(Vec2 agentPosition)
			{
				for (int i = this._retreatPositionDistance.Count - 1; i >= 0; i--)
				{
					if (this._retreatPositionDistance[i].Item1.DistanceSquared(agentPosition) < 400f)
					{
						return this._retreatPositionDistance[i].Item2;
					}
				}
				return WorldPosition.Invalid;
			}

			// Token: 0x06003C7F RID: 15487 RVA: 0x000F273D File Offset: 0x000F093D
			public void AddNewPositionToCache(Vec2 agentPostion, WorldPosition retreatingPosition)
			{
				if (this._retreatPositionDistance.Count >= 2)
				{
					this._retreatPositionDistance.RemoveAt(0);
				}
				this._retreatPositionDistance.Add(new ValueTuple<Vec2, WorldPosition>(agentPostion, retreatingPosition));
			}

			// Token: 0x04001D61 RID: 7521
			private List<ValueTuple<Vec2, WorldPosition>> _retreatPositionDistance;
		}
	}
}
