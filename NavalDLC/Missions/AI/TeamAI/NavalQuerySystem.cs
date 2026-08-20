using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000F0 RID: 240
	public class NavalQuerySystem
	{
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00085DC8 File Offset: 0x00083FC8
		public Vec2 AverageShipPosition
		{
			get
			{
				return this._averageShipPosition.Value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x00085DD5 File Offset: 0x00083FD5
		public Vec2 AverageEnemyShipPosition
		{
			get
			{
				return this._averageEnemyShipPosition.Value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00085DE2 File Offset: 0x00083FE2
		public MBReadOnlyList<Formation> FormationsInShipsInLeftToRightOrder
		{
			get
			{
				return this._formationsInShipsInLeftToRightOrder.Value.ToMBList<Formation>();
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x00085DF4 File Offset: 0x00083FF4
		public MBReadOnlyList<MissionShip> EnemyShipsInLeftToRightOrder
		{
			get
			{
				return this._enemyShipsInLeftToRightOrder.Value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x00085E01 File Offset: 0x00084001
		public MBReadOnlyList<MissionShip> EnemyShipsWithFormationsInLeftToRightOrder
		{
			get
			{
				return this._enemyShipsWithFormationsInLeftToRightOrder.Value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x00085E0E File Offset: 0x0008400E
		public MBReadOnlyList<MissionShip> TeamShipsWithFormationsInLeftToRightOrder
		{
			get
			{
				return this._teamShipsWithFormationsInLeftToRightOrder.Value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x00085E1B File Offset: 0x0008401B
		public float ClosestDistanceSquaredToEnemyShip
		{
			get
			{
				return this._closestDistanceSquaredToEnemyShip.Value;
			}
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00085E28 File Offset: 0x00084028
		public NavalQuerySystem(Team team)
		{
			Mission mission = Mission.Current;
			this._team = team;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._averageShipPosition = new QueryData<Vec2>(delegate()
			{
				Vec2 vec = new Vec2(0f, 0f);
				int num = 0;
				foreach (Formation formation in this._team.FormationsIncludingEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						MissionShip missionShip;
						this._navalShipsLogic.GetShip(this._team.TeamSide, formation.FormationIndex, out missionShip);
						vec += missionShip.GameEntity.GlobalPosition.AsVec2;
						num++;
					}
				}
				if (num <= 0)
				{
					return vec;
				}
				return vec / (float)num;
			}, 1f);
			this._averageEnemyShipPosition = new QueryData<Vec2>(delegate()
			{
				Vec2 vec = new Vec2(0f, 0f);
				int num = 0;
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (this._team.IsEnemyOf(team2))
					{
						foreach (Formation formation in team2.FormationsIncludingEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								MissionShip missionShip;
								this._navalShipsLogic.GetShip(team2.TeamSide, formation.FormationIndex, out missionShip);
								vec += missionShip.GameEntity.GlobalPosition.AsVec2;
								num++;
							}
						}
					}
				}
				if (num <= 0)
				{
					return vec;
				}
				return vec / (float)num;
			}, 1f);
			this._formationsInShipsInLeftToRightOrder = new QueryData<MBReadOnlyList<Formation>>(delegate()
			{
				this._temporaryFormationPositionTupleContainer.Clear();
				foreach (Formation formation in this._team.FormationsIncludingEmpty)
				{
					MissionShip missionShip;
					if (formation.CountOfUnits > 0 && this._navalShipsLogic.GetShip(this._team.TeamSide, formation.FormationIndex, out missionShip))
					{
						this._temporaryFormationPositionTupleContainer.Add(new Tuple<Formation, Vec2>(formation, missionShip.GameEntity.GlobalPosition.AsVec2));
					}
				}
				return (from fst in this._temporaryFormationPositionTupleContainer
				orderby (fst.Item2 - this.AverageShipPosition).DotProduct((this.AverageEnemyShipPosition - this.AverageShipPosition).LeftVec()) descending
				select fst.Item1).ToMBList<Formation>();
			}, 5f);
			this._enemyShipsInLeftToRightOrder = new QueryData<MBReadOnlyList<MissionShip>>(delegate()
			{
				this._temporaryMissionShipContainer.Clear();
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (this._team.Side.IsOpponentOf(team2.Side))
					{
						this._navalShipsLogic.FillTeamShips(team2.TeamSide, this._temporaryMissionShipContainer);
					}
				}
				return (from sl in this._temporaryMissionShipContainer
				orderby (sl.GameEntity.GlobalPosition.AsVec2 - this.AverageEnemyShipPosition).DotProduct((this.AverageShipPosition - this.AverageEnemyShipPosition).LeftVec()) descending
				select sl).ToMBList<MissionShip>();
			}, 5f);
			this._enemyShipsWithFormationsInLeftToRightOrder = new QueryData<MBReadOnlyList<MissionShip>>(delegate()
			{
				this._temporaryMissionShipContainer.Clear();
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (this._team.Side.IsOpponentOf(team2.Side))
					{
						foreach (Formation formation in team2.FormationsIncludingEmpty)
						{
							MissionShip item;
							if (formation.CountOfUnits > 0 && this._navalShipsLogic.GetShip(team2.TeamSide, formation.FormationIndex, out item))
							{
								this._temporaryMissionShipContainer.Add(item);
							}
						}
					}
				}
				return (from sl in this._temporaryMissionShipContainer
				orderby (sl.GameEntity.GlobalPosition.AsVec2 - this.AverageEnemyShipPosition).DotProduct((this.AverageShipPosition - this.AverageEnemyShipPosition).LeftVec()) descending
				select sl).ToMBList<MissionShip>();
			}, 5f);
			this._teamShipsWithFormationsInLeftToRightOrder = new QueryData<MBReadOnlyList<MissionShip>>(delegate()
			{
				this._temporaryMissionShipContainer.Clear();
				foreach (Formation formation in this._team.FormationsIncludingEmpty)
				{
					MissionShip item;
					if (formation.CountOfUnits > 0 && this._navalShipsLogic.GetShip(this._team.TeamSide, formation.FormationIndex, out item))
					{
						this._temporaryMissionShipContainer.Add(item);
					}
				}
				return (from sl in this._temporaryMissionShipContainer
				orderby (sl.GameEntity.GlobalPosition.AsVec2 - this.AverageShipPosition).DotProduct((this.AverageShipPosition - this.AverageShipPosition).LeftVec()) descending
				select sl).ToMBList<MissionShip>();
			}, 5f);
			this._shipInCriticalZoneDictionary = new QueryData<Dictionary<ValueTuple<MissionShip, MissionShip>, bool>>(delegate()
			{
				MBReadOnlyList<MissionShip> allShips = this._navalShipsLogic.AllShips;
				foreach (MissionShip missionShip in allShips)
				{
					foreach (MissionShip missionShip2 in missionShip.GetConnectedShips())
					{
						ValueTuple<MissionShip, MissionShip> key = (missionShip.GetHashCode() < missionShip2.GetHashCode()) ? new ValueTuple<MissionShip, MissionShip>(missionShip, missionShip2) : new ValueTuple<MissionShip, MissionShip>(missionShip2, missionShip);
						if (missionShip.IsShipInCriticalZoneBetween(missionShip2, allShips))
						{
							this._shipsInCriticalZoneContainer[key] = true;
						}
						else
						{
							this._shipsInCriticalZoneContainer[key] = false;
						}
					}
				}
				return this._shipsInCriticalZoneContainer;
			}, 5f);
			this._closestDistanceSquaredToEnemyShip = new QueryData<float>(delegate()
			{
				float num = float.MaxValue;
				foreach (Formation formation in this.FormationsInShipsInLeftToRightOrder)
				{
					if (formation.CountOfUnits > 0 && formation.CachedClosestEnemyFormationDistanceSquared < num)
					{
						num = formation.CachedClosestEnemyFormationDistanceSquared;
					}
				}
				return num;
			}, 1f);
			this.InitializeTelemetryScopeNames();
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00085F5F File Offset: 0x0008415F
		public void ForceExpireSameSideShipLists()
		{
			this._teamShipsWithFormationsInLeftToRightOrder.Expire();
			this._formationsInShipsInLeftToRightOrder.Expire();
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00085F78 File Offset: 0x00084178
		public void ForceExpireAll()
		{
			this._averageShipPosition.Expire();
			this._averageEnemyShipPosition.Expire();
			this._formationsInShipsInLeftToRightOrder.Expire();
			this._enemyShipsInLeftToRightOrder.Expire();
			this._enemyShipsWithFormationsInLeftToRightOrder.Expire();
			this._teamShipsWithFormationsInLeftToRightOrder.Expire();
			this._shipInCriticalZoneDictionary.Expire();
			this._closestDistanceSquaredToEnemyShip.Expire();
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00085FE0 File Offset: 0x000841E0
		public bool IsAnyShipInCriticalZoneBetween(MissionShip ship1, MissionShip ship2)
		{
			if (this._shipInCriticalZoneDictionary == null || this._shipInCriticalZoneDictionary.Value == null)
			{
				return false;
			}
			Dictionary<ValueTuple<MissionShip, MissionShip>, bool> value = this._shipInCriticalZoneDictionary.Value;
			ValueTuple<MissionShip, MissionShip> key = (ship1.GetHashCode() < ship2.GetHashCode()) ? new ValueTuple<MissionShip, MissionShip>(ship1, ship2) : new ValueTuple<MissionShip, MissionShip>(ship2, ship1);
			bool flag;
			return value.TryGetValue(key, out flag) && flag;
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00086038 File Offset: 0x00084238
		private void InitializeTelemetryScopeNames()
		{
		}

		// Token: 0x04000A78 RID: 2680
		private readonly MBList<Tuple<Formation, Vec2>> _temporaryFormationPositionTupleContainer = new MBList<Tuple<Formation, Vec2>>();

		// Token: 0x04000A79 RID: 2681
		private readonly MBList<MissionShip> _temporaryMissionShipContainer = new MBList<MissionShip>();

		// Token: 0x04000A7A RID: 2682
		private readonly Dictionary<ValueTuple<MissionShip, MissionShip>, bool> _shipsInCriticalZoneContainer = new Dictionary<ValueTuple<MissionShip, MissionShip>, bool>();

		// Token: 0x04000A7B RID: 2683
		private readonly QueryData<Vec2> _averageShipPosition;

		// Token: 0x04000A7C RID: 2684
		private readonly QueryData<Vec2> _averageEnemyShipPosition;

		// Token: 0x04000A7D RID: 2685
		private readonly QueryData<MBReadOnlyList<Formation>> _formationsInShipsInLeftToRightOrder;

		// Token: 0x04000A7E RID: 2686
		private readonly QueryData<MBReadOnlyList<MissionShip>> _enemyShipsInLeftToRightOrder;

		// Token: 0x04000A7F RID: 2687
		private readonly QueryData<MBReadOnlyList<MissionShip>> _enemyShipsWithFormationsInLeftToRightOrder;

		// Token: 0x04000A80 RID: 2688
		private readonly QueryData<MBReadOnlyList<MissionShip>> _teamShipsWithFormationsInLeftToRightOrder;

		// Token: 0x04000A81 RID: 2689
		private readonly QueryData<Dictionary<ValueTuple<MissionShip, MissionShip>, bool>> _shipInCriticalZoneDictionary;

		// Token: 0x04000A82 RID: 2690
		private readonly QueryData<float> _closestDistanceSquaredToEnemyShip;

		// Token: 0x04000A83 RID: 2691
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A84 RID: 2692
		private Team _team;
	}
}
