using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Missions.Handlers;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200017E RID: 382
	public class TeamQuerySystem
	{
		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x0004B201 File Offset: 0x00049401
		public int MemberCount
		{
			get
			{
				return this._memberCount.Value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x0004B20E File Offset: 0x0004940E
		public WorldPosition MedianPosition
		{
			get
			{
				return this._medianPosition.Value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0004B21B File Offset: 0x0004941B
		public Vec2 AveragePosition
		{
			get
			{
				return this._averagePosition.Value;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0004B228 File Offset: 0x00049428
		public Vec2 AverageEnemyPosition
		{
			get
			{
				return this._averageEnemyPosition.Value;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0004B235 File Offset: 0x00049435
		public FormationQuerySystem MedianTargetFormation
		{
			get
			{
				return this._medianTargetFormation.Value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x0004B242 File Offset: 0x00049442
		public WorldPosition MedianTargetFormationPosition
		{
			get
			{
				return this._medianTargetFormationPosition.Value;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x0004B24F File Offset: 0x0004944F
		public WorldPosition LeftFlankEdgePosition
		{
			get
			{
				return this._leftFlankEdgePosition.Value;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0004B25C File Offset: 0x0004945C
		public WorldPosition RightFlankEdgePosition
		{
			get
			{
				return this._rightFlankEdgePosition.Value;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x0004B269 File Offset: 0x00049469
		public float InfantryRatio
		{
			get
			{
				return this._infantryRatio.Value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x0004B276 File Offset: 0x00049476
		public float RangedRatio
		{
			get
			{
				return this._rangedRatio.Value;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x0004B283 File Offset: 0x00049483
		public float CavalryRatio
		{
			get
			{
				return this._cavalryRatio.Value;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x0004B290 File Offset: 0x00049490
		public float RangedCavalryRatio
		{
			get
			{
				return this._rangedCavalryRatio.Value;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x0004B29D File Offset: 0x0004949D
		public int AllyUnitCount
		{
			get
			{
				return this._allyMemberCount.Value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x0004B2AA File Offset: 0x000494AA
		public int EnemyUnitCount
		{
			get
			{
				return this._enemyMemberCount.Value;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x0004B2B7 File Offset: 0x000494B7
		public float AllyInfantryRatio
		{
			get
			{
				return this._allyInfantryRatio.Value;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x0004B2C4 File Offset: 0x000494C4
		public float AllyRangedRatio
		{
			get
			{
				return this._allyRangedRatio.Value;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x0004B2D1 File Offset: 0x000494D1
		public float AllyCavalryRatio
		{
			get
			{
				return this._allyCavalryRatio.Value;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x0004B2DE File Offset: 0x000494DE
		public float AllyRangedCavalryRatio
		{
			get
			{
				return this._allyRangedCavalryRatio.Value;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x0004B2EB File Offset: 0x000494EB
		public float EnemyInfantryRatio
		{
			get
			{
				return this._enemyInfantryRatio.Value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x0004B2F8 File Offset: 0x000494F8
		public float EnemyRangedRatio
		{
			get
			{
				return this._enemyRangedRatio.Value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x0004B305 File Offset: 0x00049505
		public float EnemyCavalryRatio
		{
			get
			{
				return this._enemyCavalryRatio.Value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x0004B312 File Offset: 0x00049512
		public float EnemyRangedCavalryRatio
		{
			get
			{
				return this._enemyRangedCavalryRatio.Value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x0004B31F File Offset: 0x0004951F
		public float RemainingPowerRatio
		{
			get
			{
				return this._remainingPowerRatio.Value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001474 RID: 5236 RVA: 0x0004B32C File Offset: 0x0004952C
		public float TeamPower
		{
			get
			{
				return this._teamPower.Value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x0004B339 File Offset: 0x00049539
		public float TotalPowerRatio
		{
			get
			{
				return this._totalPowerRatio.Value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x0004B346 File Offset: 0x00049546
		public float InsideWallsRatio
		{
			get
			{
				return this._insideWallsRatio.Value;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x0004B353 File Offset: 0x00049553
		public IBattlePowerCalculationLogic BattlePowerLogic
		{
			get
			{
				if (this._battlePowerLogic == null)
				{
					this._battlePowerLogic = this._mission.GetMissionBehavior<IBattlePowerCalculationLogic>();
				}
				return this._battlePowerLogic;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x0004B374 File Offset: 0x00049574
		public CasualtyHandler CasualtyHandler
		{
			get
			{
				if (this._casualtyHandler == null)
				{
					this._casualtyHandler = this._mission.GetMissionBehavior<CasualtyHandler>();
				}
				return this._casualtyHandler;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x0004B395 File Offset: 0x00049595
		public float MaxUnderRangedAttackRatio
		{
			get
			{
				return this._maxUnderRangedAttackRatio.Value;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x0004B3A2 File Offset: 0x000495A2
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x0004B3AA File Offset: 0x000495AA
		public int DeathCount { get; private set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x0004B3B3 File Offset: 0x000495B3
		// (set) Token: 0x0600147D RID: 5245 RVA: 0x0004B3BB File Offset: 0x000495BB
		public int DeathByRangedCount { get; private set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x0004B3C4 File Offset: 0x000495C4
		public int AllyRangedUnitCount
		{
			get
			{
				return (int)(this.AllyRangedRatio * (float)this.AllyUnitCount);
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x0004B3D5 File Offset: 0x000495D5
		public int AllCavalryUnitCount
		{
			get
			{
				return (int)(this.AllyCavalryRatio * (float)this.AllyUnitCount);
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x0004B3E6 File Offset: 0x000495E6
		public int EnemyRangedUnitCount
		{
			get
			{
				return (int)(this.EnemyRangedRatio * (float)this.EnemyUnitCount);
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0004B3F8 File Offset: 0x000495F8
		public void Expire()
		{
			this._memberCount.Expire();
			this._medianPosition.Expire();
			this._averagePosition.Expire();
			this._averageEnemyPosition.Expire();
			this._medianTargetFormationPosition.Expire();
			this._leftFlankEdgePosition.Expire();
			this._rightFlankEdgePosition.Expire();
			this._infantryRatio.Expire();
			this._rangedRatio.Expire();
			this._cavalryRatio.Expire();
			this._rangedCavalryRatio.Expire();
			this._allyMemberCount.Expire();
			this._enemyMemberCount.Expire();
			this._allyInfantryRatio.Expire();
			this._allyRangedRatio.Expire();
			this._allyCavalryRatio.Expire();
			this._allyRangedCavalryRatio.Expire();
			this._enemyInfantryRatio.Expire();
			this._enemyRangedRatio.Expire();
			this._enemyCavalryRatio.Expire();
			this._enemyRangedCavalryRatio.Expire();
			this._remainingPowerRatio.Expire();
			this._teamPower.Expire();
			this._totalPowerRatio.Expire();
			this._insideWallsRatio.Expire();
			this._maxUnderRangedAttackRatio.Expire();
			foreach (Formation formation in this.Team.FormationsIncludingSpecialAndEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.QuerySystem.Expire();
				}
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0004B57C File Offset: 0x0004977C
		public void ExpireAfterUnitAddRemove()
		{
			this._memberCount.Expire();
			this._medianPosition.Expire();
			this._averagePosition.Expire();
			this._leftFlankEdgePosition.Expire();
			this._rightFlankEdgePosition.Expire();
			this._infantryRatio.Expire();
			this._rangedRatio.Expire();
			this._cavalryRatio.Expire();
			this._rangedCavalryRatio.Expire();
			this._allyMemberCount.Expire();
			this._allyInfantryRatio.Expire();
			this._allyRangedRatio.Expire();
			this._allyCavalryRatio.Expire();
			this._allyRangedCavalryRatio.Expire();
			this._remainingPowerRatio.Expire();
			this._teamPower.Expire();
			this._totalPowerRatio.Expire();
			this._insideWallsRatio.Expire();
			this._maxUnderRangedAttackRatio.Expire();
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0004B65A File Offset: 0x0004985A
		private void InitializeTelemetryScopeNames()
		{
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0004B65C File Offset: 0x0004985C
		public TeamQuerySystem(Team team)
		{
			TeamQuerySystem <>4__this = this;
			this.Team = team;
			this._mission = Mission.Current;
			this._memberCount = new QueryData<int>(delegate()
			{
				int num = 0;
				foreach (Formation formation in <>4__this.Team.FormationsIncludingSpecialAndEmpty)
				{
					num += formation.CountOfUnits;
				}
				return num;
			}, 2f);
			this._allyMemberCount = new QueryData<int>(delegate()
			{
				int num = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsFriendOf(<>4__this.Team))
					{
						num += team2.QuerySystem.MemberCount;
					}
				}
				return num;
			}, 2f);
			this._enemyMemberCount = new QueryData<int>(delegate()
			{
				int num = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						num += team2.QuerySystem.MemberCount;
					}
				}
				return num;
			}, 2f);
			this._averagePosition = new QueryData<Vec2>(new Func<Vec2>(team.GetAveragePosition), 5f);
			this._medianPosition = new QueryData<WorldPosition>(() => team.GetMedianPosition(<>4__this.AveragePosition), 5f);
			this._averageEnemyPosition = new QueryData<Vec2>(delegate()
			{
				Vec2 averagePositionOfEnemies = team.GetAveragePositionOfEnemies();
				if (averagePositionOfEnemies.IsValid)
				{
					return averagePositionOfEnemies;
				}
				if (team.Side == BattleSideEnum.Attacker)
				{
					SiegeDeploymentHandler missionBehavior = <>4__this._mission.GetMissionBehavior<SiegeDeploymentHandler>();
					if (missionBehavior != null)
					{
						return missionBehavior.GetEstimatedAverageDefenderPosition();
					}
				}
				if (!<>4__this.AveragePosition.IsValid)
				{
					return team.GetAveragePosition();
				}
				return <>4__this.AveragePosition;
			}, 5f);
			this._medianTargetFormation = new QueryData<FormationQuerySystem>(delegate()
			{
				float num = float.MaxValue;
				Formation formation = null;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						foreach (Formation formation2 in team2.FormationsIncludingSpecialAndEmpty)
						{
							if (formation2.CountOfUnits > 0)
							{
								float num2 = formation2.CachedMedianPosition.AsVec2.DistanceSquared(<>4__this.AverageEnemyPosition);
								if (num > num2)
								{
									num = num2;
									formation = formation2;
								}
							}
						}
					}
				}
				if (formation != null)
				{
					return formation.QuerySystem;
				}
				return null;
			}, 1f);
			this._medianTargetFormationPosition = new QueryData<WorldPosition>(delegate()
			{
				if (<>4__this.MedianTargetFormation != null)
				{
					return <>4__this.MedianTargetFormation.Formation.CachedMedianPosition;
				}
				return <>4__this.MedianPosition;
			}, 1f);
			QueryData<WorldPosition>.SetupSyncGroup(new IQueryData[]
			{
				this._averageEnemyPosition,
				this._medianTargetFormationPosition
			});
			this._leftFlankEdgePosition = new QueryData<WorldPosition>(delegate()
			{
				Vec2 v = (<>4__this.MedianTargetFormationPosition.AsVec2 - <>4__this.AveragePosition).RightVec();
				v.Normalize();
				WorldPosition medianTargetFormationPosition = <>4__this.MedianTargetFormationPosition;
				medianTargetFormationPosition.SetVec2(medianTargetFormationPosition.AsVec2 - v * 50f);
				return medianTargetFormationPosition;
			}, 5f);
			this._rightFlankEdgePosition = new QueryData<WorldPosition>(delegate()
			{
				Vec2 v = (<>4__this.MedianTargetFormationPosition.AsVec2 - <>4__this.AveragePosition).RightVec();
				v.Normalize();
				WorldPosition medianTargetFormationPosition = <>4__this.MedianTargetFormationPosition;
				medianTargetFormationPosition.SetVec2(medianTargetFormationPosition.AsVec2 + v * 50f);
				return medianTargetFormationPosition;
			}, 5f);
			this._infantryRatio = new QueryData<float>(delegate()
			{
				if (<>4__this.MemberCount != 0)
				{
					return (<>4__this.Team.FormationsIncludingSpecialAndEmpty.Sum(delegate(Formation f)
					{
						if (f.CountOfUnits <= 0)
						{
							return 0f;
						}
						return f.QuerySystem.InfantryUnitRatio * (float)f.CountOfUnits;
					}) + (float)team.Heroes.Count((Agent h) => QueryLibrary.IsInfantry(h))) / (float)<>4__this.MemberCount;
				}
				return 0f;
			}, 15f);
			this._rangedRatio = new QueryData<float>(delegate()
			{
				if (<>4__this.MemberCount != 0)
				{
					return (<>4__this.Team.FormationsIncludingSpecialAndEmpty.Sum(delegate(Formation f)
					{
						if (f.CountOfUnits <= 0)
						{
							return 0f;
						}
						return f.QuerySystem.RangedUnitRatio * (float)f.CountOfUnits;
					}) + (float)team.Heroes.Count((Agent h) => QueryLibrary.IsRanged(h))) / (float)<>4__this.MemberCount;
				}
				return 0f;
			}, 15f);
			this._cavalryRatio = new QueryData<float>(delegate()
			{
				if (<>4__this.MemberCount != 0)
				{
					return (<>4__this.Team.FormationsIncludingSpecialAndEmpty.Sum(delegate(Formation f)
					{
						if (f.CountOfUnits <= 0)
						{
							return 0f;
						}
						return f.QuerySystem.CavalryUnitRatio * (float)f.CountOfUnits;
					}) + (float)team.Heroes.Count((Agent h) => QueryLibrary.IsCavalry(h))) / (float)<>4__this.MemberCount;
				}
				return 0f;
			}, 15f);
			this._rangedCavalryRatio = new QueryData<float>(delegate()
			{
				if (<>4__this.MemberCount != 0)
				{
					return (<>4__this.Team.FormationsIncludingSpecialAndEmpty.Sum(delegate(Formation f)
					{
						if (f.CountOfUnits <= 0)
						{
							return 0f;
						}
						return f.QuerySystem.RangedCavalryUnitRatio * (float)f.CountOfUnits;
					}) + (float)team.Heroes.Count((Agent h) => QueryLibrary.IsRangedCavalry(h))) / (float)<>4__this.MemberCount;
				}
				return 0f;
			}, 15f);
			QueryData<float>.SetupSyncGroup(new IQueryData[]
			{
				this._infantryRatio,
				this._rangedRatio,
				this._cavalryRatio,
				this._rangedCavalryRatio
			});
			this._allyInfantryRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsFriendOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.InfantryRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._allyRangedRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsFriendOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.RangedRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._allyCavalryRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsFriendOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.CavalryRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._allyRangedCavalryRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsFriendOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.RangedCavalryRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			QueryData<float>.SetupSyncGroup(new IQueryData[]
			{
				this._allyInfantryRatio,
				this._allyRangedRatio,
				this._allyCavalryRatio,
				this._allyRangedCavalryRatio
			});
			this._enemyInfantryRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.InfantryRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._enemyRangedRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.RangedRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._enemyCavalryRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.CavalryRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._enemyRangedCavalryRatio = new QueryData<float>(delegate()
			{
				float num = 0f;
				int num2 = 0;
				foreach (Team team2 in <>4__this._mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						int memberCount = team2.QuerySystem.MemberCount;
						num += team2.QuerySystem.RangedCavalryRatio * (float)memberCount;
						num2 += memberCount;
					}
				}
				if (num2 != 0)
				{
					return num / (float)num2;
				}
				return 0f;
			}, 15f);
			this._teamPower = new QueryData<float>(() => team.FormationsIncludingSpecialAndEmpty.Sum(delegate(Formation f)
			{
				if (f.CountOfUnits <= 0)
				{
					return 0f;
				}
				return f.GetFormationPower();
			}), 5f);
			this._remainingPowerRatio = new QueryData<float>(delegate()
			{
				IBattlePowerCalculationLogic battlePowerLogic = <>4__this.BattlePowerLogic;
				CasualtyHandler casualtyHandler = <>4__this.CasualtyHandler;
				float num = 0f;
				float num2 = 0f;
				foreach (Team team2 in <>4__this.Team.Mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						num2 += battlePowerLogic.GetTotalTeamPower(team2);
						using (List<Formation>.Enumerator enumerator2 = team2.FormationsIncludingSpecialAndEmpty.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Formation formation = enumerator2.Current;
								num2 -= casualtyHandler.GetCasualtyPowerLossOfFormation(formation);
							}
							continue;
						}
					}
					num += battlePowerLogic.GetTotalTeamPower(team2);
					foreach (Formation formation2 in team2.FormationsIncludingSpecialAndEmpty)
					{
						num -= casualtyHandler.GetCasualtyPowerLossOfFormation(formation2);
					}
				}
				num = MathF.Max(0f, num);
				num2 = MathF.Max(0f, num2);
				return (num + 1f) / (num2 + 1f);
			}, 5f);
			this._totalPowerRatio = new QueryData<float>(delegate()
			{
				IBattlePowerCalculationLogic battlePowerLogic = <>4__this.BattlePowerLogic;
				float num = 0f;
				float num2 = 0f;
				foreach (Team team2 in <>4__this.Team.Mission.Teams)
				{
					if (team2.IsEnemyOf(<>4__this.Team))
					{
						num2 += battlePowerLogic.GetTotalTeamPower(team2);
					}
					else
					{
						num += battlePowerLogic.GetTotalTeamPower(team2);
					}
				}
				return (num + 1f) / (num2 + 1f);
			}, 10f);
			this._insideWallsRatio = new QueryData<float>(delegate()
			{
				if (!(team.TeamAI is TeamAISiegeComponent))
				{
					return 1f;
				}
				if (<>4__this.AllyUnitCount == 0)
				{
					return 0f;
				}
				int num = 0;
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (team2.IsFriendOf(team))
					{
						foreach (Formation formation in team2.FormationsIncludingSpecialAndEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								num += formation.CountUnitsOnNavMeshIDMod10(1, false);
							}
						}
					}
				}
				return (float)num / (float)<>4__this.AllyUnitCount;
			}, 10f);
			this._maxUnderRangedAttackRatio = new QueryData<float>(delegate()
			{
				float num;
				if (<>4__this.AllyUnitCount == 0)
				{
					num = 0f;
				}
				else
				{
					float currentTime = Mission.Current.CurrentTime;
					int num2 = 0;
					Func<Agent, bool> <>9__35;
					foreach (Team team2 in <>4__this._mission.Teams)
					{
						if (team2.IsFriendOf(<>4__this.Team))
						{
							for (int i = 0; i < Math.Min(team2.FormationsIncludingSpecialAndEmpty.Count, 8); i++)
							{
								Formation formation = team2.FormationsIncludingSpecialAndEmpty[i];
								if (formation.CountOfUnits > 0)
								{
									int num3 = num2;
									Formation formation2 = formation;
									Func<Agent, bool> function;
									if ((function = <>9__35) == null)
									{
										function = (<>9__35 = ((Agent agent) => currentTime - agent.LastRecievedRangedHitTime < 10f && !agent.Equipment.HasShield()));
									}
									num2 = num3 + formation2.GetCountOfUnitsWithCondition(function);
								}
							}
						}
					}
					num = (float)num2 / (float)<>4__this.AllyUnitCount;
				}
				if (num <= <>4__this._maxUnderRangedAttackRatio.GetCachedValue())
				{
					return <>4__this._maxUnderRangedAttackRatio.GetCachedValue();
				}
				return num;
			}, 3f);
			this.DeathCount = 0;
			this.DeathByRangedCount = 0;
			this.InitializeTelemetryScopeNames();
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0004BA24 File Offset: 0x00049C24
		public void RegisterDeath()
		{
			int deathCount = this.DeathCount;
			this.DeathCount = deathCount + 1;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0004BA44 File Offset: 0x00049C44
		public void RegisterDeathByRanged()
		{
			int deathByRangedCount = this.DeathByRangedCount;
			this.DeathByRangedCount = deathByRangedCount + 1;
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0004BA64 File Offset: 0x00049C64
		public float GetLocalAllyPower(Vec2 target)
		{
			return this.Team.FormationsIncludingSpecialAndEmpty.Sum(delegate(Formation f)
			{
				if (f.CountOfUnits <= 0)
				{
					return 0f;
				}
				return f.QuerySystem.FormationPower / f.CachedAveragePosition.Distance(target);
			});
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0004BA9C File Offset: 0x00049C9C
		public float GetLocalEnemyPower(Vec2 target)
		{
			float num = 0f;
			foreach (Team team in Mission.Current.Teams)
			{
				if (this.Team.IsEnemyOf(team))
				{
					foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
					{
						if (formation.CountOfUnits > 0)
						{
							num += formation.QuerySystem.FormationPower / formation.CachedAveragePosition.Distance(target);
						}
					}
				}
			}
			return num;
		}

		// Token: 0x04000555 RID: 1365
		public readonly Team Team;

		// Token: 0x04000556 RID: 1366
		private readonly Mission _mission;

		// Token: 0x04000557 RID: 1367
		private readonly QueryData<int> _memberCount;

		// Token: 0x04000558 RID: 1368
		private readonly QueryData<WorldPosition> _medianPosition;

		// Token: 0x04000559 RID: 1369
		private readonly QueryData<Vec2> _averagePosition;

		// Token: 0x0400055A RID: 1370
		private readonly QueryData<Vec2> _averageEnemyPosition;

		// Token: 0x0400055B RID: 1371
		private readonly QueryData<FormationQuerySystem> _medianTargetFormation;

		// Token: 0x0400055C RID: 1372
		private readonly QueryData<WorldPosition> _medianTargetFormationPosition;

		// Token: 0x0400055D RID: 1373
		private readonly QueryData<WorldPosition> _leftFlankEdgePosition;

		// Token: 0x0400055E RID: 1374
		private readonly QueryData<WorldPosition> _rightFlankEdgePosition;

		// Token: 0x0400055F RID: 1375
		private readonly QueryData<float> _infantryRatio;

		// Token: 0x04000560 RID: 1376
		private readonly QueryData<float> _rangedRatio;

		// Token: 0x04000561 RID: 1377
		private readonly QueryData<float> _cavalryRatio;

		// Token: 0x04000562 RID: 1378
		private readonly QueryData<float> _rangedCavalryRatio;

		// Token: 0x04000563 RID: 1379
		private readonly QueryData<int> _allyMemberCount;

		// Token: 0x04000564 RID: 1380
		private readonly QueryData<int> _enemyMemberCount;

		// Token: 0x04000565 RID: 1381
		private readonly QueryData<float> _allyInfantryRatio;

		// Token: 0x04000566 RID: 1382
		private readonly QueryData<float> _allyRangedRatio;

		// Token: 0x04000567 RID: 1383
		private readonly QueryData<float> _allyCavalryRatio;

		// Token: 0x04000568 RID: 1384
		private readonly QueryData<float> _allyRangedCavalryRatio;

		// Token: 0x04000569 RID: 1385
		private readonly QueryData<float> _enemyInfantryRatio;

		// Token: 0x0400056A RID: 1386
		private readonly QueryData<float> _enemyRangedRatio;

		// Token: 0x0400056B RID: 1387
		private readonly QueryData<float> _enemyCavalryRatio;

		// Token: 0x0400056C RID: 1388
		private readonly QueryData<float> _enemyRangedCavalryRatio;

		// Token: 0x0400056D RID: 1389
		private readonly QueryData<float> _remainingPowerRatio;

		// Token: 0x0400056E RID: 1390
		private readonly QueryData<float> _teamPower;

		// Token: 0x0400056F RID: 1391
		private readonly QueryData<float> _totalPowerRatio;

		// Token: 0x04000570 RID: 1392
		private readonly QueryData<float> _insideWallsRatio;

		// Token: 0x04000571 RID: 1393
		private IBattlePowerCalculationLogic _battlePowerLogic;

		// Token: 0x04000572 RID: 1394
		private CasualtyHandler _casualtyHandler;

		// Token: 0x04000573 RID: 1395
		private readonly QueryData<float> _maxUnderRangedAttackRatio;
	}
}
