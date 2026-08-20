using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000172 RID: 370
	public class TacticPerimeterDefense : TacticComponent
	{
		// Token: 0x06001364 RID: 4964 RVA: 0x00045724 File Offset: 0x00043924
		public TacticPerimeterDefense(Team team) : base(team)
		{
			Scene scene = Mission.Current.Scene;
			FleePosition fleePosition = Mission.Current.GetFleePositionsForSide(BattleSideEnum.Defender).FirstOrDefault((FleePosition fp) => fp.GetSide() == BattleSideEnum.Defender);
			if (fleePosition != null)
			{
				this._defendPosition = fleePosition.GameEntity.GlobalPosition.ToWorldPosition();
			}
			else
			{
				this._defendPosition = WorldPosition.Invalid;
			}
			this._enemyClusters = new List<TacticPerimeterDefense.EnemyCluster>();
			this._defenseFronts = new List<TacticPerimeterDefense.DefenseFront>();
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x000457B4 File Offset: 0x000439B4
		private void DetermineEnemyClusters()
		{
			List<Formation> list = new List<Formation>();
			float num = 0f;
			foreach (Team team in base.Team.Mission.Teams)
			{
				if (team.IsEnemyOf(base.Team))
				{
					num += team.QuerySystem.TeamPower;
				}
			}
			foreach (Team team2 in base.Team.Mission.Teams)
			{
				if (team2.IsEnemyOf(base.Team))
				{
					for (int i = 0; i < Math.Min(team2.FormationsIncludingSpecialAndEmpty.Count, 8); i++)
					{
						Formation enemyFormation = team2.FormationsIncludingSpecialAndEmpty[i];
						if (enemyFormation.CountOfUnits > 0 && enemyFormation.QuerySystem.FormationPower < MathF.Min(base.Team.QuerySystem.TeamPower, num) / 4f)
						{
							if (!this._enemyClusters.Any((TacticPerimeterDefense.EnemyCluster ec) => ec.EnemyFormations.IndexOf(enemyFormation) >= 0))
							{
								list.Add(enemyFormation);
							}
						}
						else
						{
							TacticPerimeterDefense.EnemyCluster enemyCluster = this._enemyClusters.FirstOrDefault((TacticPerimeterDefense.EnemyCluster ec) => ec.EnemyFormations.IndexOf(enemyFormation) >= 0);
							if (enemyCluster != null)
							{
								if ((double)(this._defendPosition.AsVec2 - enemyCluster.AggregatePosition).DotProduct(this._defendPosition.AsVec2 - enemyFormation.CachedAveragePosition) >= 0.70710678118)
								{
									goto IL_211;
								}
								enemyCluster.RemoveFromCluster(enemyFormation);
							}
							List<TacticPerimeterDefense.EnemyCluster> list2 = (from c in this._enemyClusters
							where (double)(this._defendPosition.AsVec2 - c.AggregatePosition).DotProduct(this._defendPosition.AsVec2 - enemyFormation.CachedMedianPosition.AsVec2) >= 0.70710678118
							select c).ToList<TacticPerimeterDefense.EnemyCluster>();
							if (list2.Count > 0)
							{
								list2.MaxBy((TacticPerimeterDefense.EnemyCluster ec) => (this._defendPosition.AsVec2 - ec.AggregatePosition).DotProduct(this._defendPosition.AsVec2 - enemyFormation.CachedMedianPosition.AsVec2)).AddToCluster(enemyFormation);
							}
							else
							{
								TacticPerimeterDefense.EnemyCluster enemyCluster2 = new TacticPerimeterDefense.EnemyCluster();
								enemyCluster2.AddToCluster(enemyFormation);
								this._enemyClusters.Add(enemyCluster2);
							}
						}
						IL_211:;
					}
				}
			}
			if (this._enemyClusters.Count > 0)
			{
				using (List<Formation>.Enumerator enumerator2 = list.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Formation skippedFormation = enumerator2.Current;
						this._enemyClusters.MaxBy((TacticPerimeterDefense.EnemyCluster ec) => (this._defendPosition.AsVec2 - ec.AggregatePosition).DotProduct(this._defendPosition.AsVec2 - skippedFormation.CachedMedianPosition.AsVec2)).AddToCluster(skippedFormation);
					}
				}
			}
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00045ACC File Offset: 0x00043CCC
		private bool MustRetreatToCastle()
		{
			return base.Team.QuerySystem.TotalPowerRatio / base.Team.QuerySystem.RemainingPowerRatio > 2f;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00045AF8 File Offset: 0x00043CF8
		private void StartRetreatToKeep()
		{
			foreach (Formation formation in base.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.AI.ResetBehaviorWeights();
					TacticComponent.SetDefaultBehaviorWeights(formation);
					formation.AI.SetBehaviorWeight<BehaviorRetreatToKeep>(1f);
				}
			}
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00045B70 File Offset: 0x00043D70
		private void CheckAndChangeState()
		{
			if (this.MustRetreatToCastle())
			{
				if (this._isRetreatingToKeep)
				{
					return;
				}
				this._isRetreatingToKeep = true;
				this.StartRetreatToKeep();
			}
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x00045B90 File Offset: 0x00043D90
		private void ArrangeDefenseFronts()
		{
			this._meleeFormations = (from f in base.FormationsIncludingEmpty
			where f.CountOfUnits > 0 && (f.QuerySystem.IsInfantryFormation || f.QuerySystem.IsCavalryFormation)
			select f).ToList<Formation>();
			this._rangedFormations = (from f in base.FormationsIncludingEmpty
			where f.CountOfUnits > 0 && (f.QuerySystem.IsRangedFormation || f.QuerySystem.IsRangedCavalryFormation)
			select f).ToList<Formation>();
			int num = MathF.Min(8 - this._rangedFormations.Count, this._enemyClusters.Count);
			if (this._meleeFormations.Count != num)
			{
				base.SplitFormationClassIntoGivenNumber((Formation f) => f.QuerySystem.IsInfantryFormation || f.QuerySystem.IsCavalryFormation, num);
				this._meleeFormations = (from f in base.FormationsIncludingEmpty
				where f.CountOfUnits > 0 && (f.QuerySystem.IsInfantryFormation || f.QuerySystem.IsCavalryFormation)
				select f).ToList<Formation>();
			}
			int num2 = MathF.Min(8 - num, this._enemyClusters.Count);
			if (this._rangedFormations.Count != num2)
			{
				base.SplitFormationClassIntoGivenNumber((Formation f) => f.QuerySystem.IsRangedFormation || f.QuerySystem.IsRangedCavalryFormation, num2);
				this._rangedFormations = (from f in base.FormationsIncludingEmpty
				where f.CountOfUnits > 0 && (f.QuerySystem.IsRangedFormation || f.QuerySystem.IsRangedCavalryFormation)
				select f).ToList<Formation>();
			}
			foreach (TacticPerimeterDefense.DefenseFront defenseFront in this._defenseFronts)
			{
				defenseFront.MatchedEnemyCluster.UpdateClusterData();
				BehaviorDefendKeyPosition behaviorDefendKeyPosition = defenseFront.MeleeFormation.AI.SetBehaviorWeight<BehaviorDefendKeyPosition>(1f);
				behaviorDefendKeyPosition.EnemyClusterPosition = defenseFront.MatchedEnemyCluster.MedianAggregatePosition;
				behaviorDefendKeyPosition.EnemyClusterPosition.SetVec2(defenseFront.MatchedEnemyCluster.AggregatePosition);
			}
			IEnumerable<TacticPerimeterDefense.EnemyCluster> enumerable = from ec in this._enemyClusters
			where this._defenseFronts.All((TacticPerimeterDefense.DefenseFront df) => df.MatchedEnemyCluster != ec)
			select ec;
			List<Formation> list = (from mf in this._meleeFormations
			where this._defenseFronts.All((TacticPerimeterDefense.DefenseFront df) => df.MeleeFormation != mf)
			select mf).ToList<Formation>();
			List<Formation> list2 = (from rf in this._rangedFormations
			where this._defenseFronts.All((TacticPerimeterDefense.DefenseFront df) => df.RangedFormation != rf)
			select rf).ToList<Formation>();
			foreach (TacticPerimeterDefense.EnemyCluster enemyCluster in enumerable)
			{
				if (list.IsEmpty<Formation>())
				{
					break;
				}
				Formation formation = list[list.Count - 1];
				TacticPerimeterDefense.DefenseFront defenseFront2 = new TacticPerimeterDefense.DefenseFront(enemyCluster, formation);
				formation.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(formation);
				BehaviorDefendKeyPosition behaviorDefendKeyPosition2 = formation.AI.SetBehaviorWeight<BehaviorDefendKeyPosition>(1f);
				behaviorDefendKeyPosition2.DefensePosition = this._defendPosition;
				behaviorDefendKeyPosition2.EnemyClusterPosition = enemyCluster.MedianAggregatePosition;
				behaviorDefendKeyPosition2.EnemyClusterPosition.SetVec2(enemyCluster.AggregatePosition);
				list.Remove(formation);
				if (!list2.IsEmpty<Formation>())
				{
					Formation formation2 = list2[list2.Count - 1];
					formation2.AI.ResetBehaviorWeights();
					TacticComponent.SetDefaultBehaviorWeights(formation2);
					formation2.AI.SetBehaviorWeight<BehaviorSkirmishBehindFormation>(1f).ReferenceFormation = formation;
					defenseFront2.RangedFormation = formation2;
					list2.Remove(formation2);
					this._defenseFronts.Add(defenseFront2);
				}
			}
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00045F04 File Offset: 0x00044104
		public override void TickOccasionally()
		{
			if (!base.AreFormationsCreated)
			{
				return;
			}
			this.CheckAndChangeState();
			if (!this._isRetreatingToKeep)
			{
				this.DetermineEnemyClusters();
				this.ArrangeDefenseFronts();
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00045F29 File Offset: 0x00044129
		protected internal override float GetTacticWeight()
		{
			if (this._defendPosition.IsValid)
			{
				return 10f;
			}
			return 0f;
		}

		// Token: 0x040004EE RID: 1262
		private WorldPosition _defendPosition;

		// Token: 0x040004EF RID: 1263
		private readonly List<TacticPerimeterDefense.EnemyCluster> _enemyClusters;

		// Token: 0x040004F0 RID: 1264
		private readonly List<TacticPerimeterDefense.DefenseFront> _defenseFronts;

		// Token: 0x040004F1 RID: 1265
		private const float RetreatThresholdValue = 2f;

		// Token: 0x040004F2 RID: 1266
		private List<Formation> _meleeFormations;

		// Token: 0x040004F3 RID: 1267
		private List<Formation> _rangedFormations;

		// Token: 0x040004F4 RID: 1268
		private bool _isRetreatingToKeep;

		// Token: 0x020004B9 RID: 1209
		private class DefenseFront
		{
			// Token: 0x06003A99 RID: 15001 RVA: 0x000EC897 File Offset: 0x000EAA97
			public DefenseFront(TacticPerimeterDefense.EnemyCluster matchedEnemyCluster, Formation meleeFormation)
			{
				this.MatchedEnemyCluster = matchedEnemyCluster;
				this.MeleeFormation = meleeFormation;
				this.RangedFormation = null;
			}

			// Token: 0x04001BC1 RID: 7105
			public Formation MeleeFormation;

			// Token: 0x04001BC2 RID: 7106
			public Formation RangedFormation;

			// Token: 0x04001BC3 RID: 7107
			public TacticPerimeterDefense.EnemyCluster MatchedEnemyCluster;
		}

		// Token: 0x020004BA RID: 1210
		private class EnemyCluster
		{
			// Token: 0x17000A40 RID: 2624
			// (get) Token: 0x06003A9A RID: 15002 RVA: 0x000EC8B4 File Offset: 0x000EAAB4
			// (set) Token: 0x06003A9B RID: 15003 RVA: 0x000EC8BC File Offset: 0x000EAABC
			public Vec2 AggregatePosition { get; private set; }

			// Token: 0x17000A41 RID: 2625
			// (get) Token: 0x06003A9C RID: 15004 RVA: 0x000EC8C5 File Offset: 0x000EAAC5
			// (set) Token: 0x06003A9D RID: 15005 RVA: 0x000EC8CD File Offset: 0x000EAACD
			public WorldPosition MedianAggregatePosition { get; private set; }

			// Token: 0x17000A42 RID: 2626
			// (get) Token: 0x06003A9E RID: 15006 RVA: 0x000EC8D6 File Offset: 0x000EAAD6
			public MBReadOnlyList<Formation> EnemyFormations
			{
				get
				{
					return this._enemyFormations;
				}
			}

			// Token: 0x06003A9F RID: 15007 RVA: 0x000EC8E0 File Offset: 0x000EAAE0
			public void UpdateClusterData()
			{
				this._totalPower = this._enemyFormations.Sum((Formation ef) => ef.QuerySystem.FormationPower);
				this.AggregatePosition = Vec2.Zero;
				foreach (Formation formation in this._enemyFormations)
				{
					this.AggregatePosition += formation.CachedAveragePosition * (formation.QuerySystem.FormationPower / this._totalPower);
				}
				this.UpdateMedianPosition();
			}

			// Token: 0x06003AA0 RID: 15008 RVA: 0x000EC99C File Offset: 0x000EAB9C
			public void AddToCluster(Formation formation)
			{
				this._enemyFormations.Add(formation);
				float totalPower = this._totalPower;
				this._totalPower += formation.QuerySystem.FormationPower;
				this.AggregatePosition = this.AggregatePosition * (totalPower / this._totalPower) + formation.CachedAveragePosition * (formation.QuerySystem.FormationPower / this._totalPower);
				this.UpdateMedianPosition();
			}

			// Token: 0x06003AA1 RID: 15009 RVA: 0x000ECA18 File Offset: 0x000EAC18
			public void RemoveFromCluster(Formation formation)
			{
				this._enemyFormations.Remove(formation);
				float totalPower = this._totalPower;
				this._totalPower -= formation.QuerySystem.FormationPower;
				this.AggregatePosition -= formation.CachedAveragePosition * (formation.QuerySystem.FormationPower / totalPower);
				this.AggregatePosition *= totalPower / this._totalPower;
				this.UpdateMedianPosition();
			}

			// Token: 0x06003AA2 RID: 15010 RVA: 0x000ECA9C File Offset: 0x000EAC9C
			private void UpdateMedianPosition()
			{
				float num = float.MaxValue;
				foreach (Formation formation in this._enemyFormations)
				{
					float num2 = formation.CachedMedianPosition.AsVec2.DistanceSquared(this.AggregatePosition);
					if (num2 < num)
					{
						num = num2;
						this.MedianAggregatePosition = formation.CachedMedianPosition;
					}
				}
			}

			// Token: 0x04001BC4 RID: 7108
			private readonly MBList<Formation> _enemyFormations = new MBList<Formation>();

			// Token: 0x04001BC5 RID: 7109
			private float _totalPower;
		}
	}
}
