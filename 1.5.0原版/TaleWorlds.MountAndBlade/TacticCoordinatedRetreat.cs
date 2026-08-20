using System;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200016A RID: 362
	public class TacticCoordinatedRetreat : TacticComponent
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x0003E933 File Offset: 0x0003CB33
		public TacticCoordinatedRetreat(Team team) : base(team)
		{
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0003E947 File Offset: 0x0003CB47
		protected override void ManageFormationCounts()
		{
			if (!this._canWeSafelyRunAway)
			{
				base.AssignTacticFormations1121();
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0003E958 File Offset: 0x0003CB58
		private void OrganizedRetreat()
		{
			if (base.Team.IsPlayerTeam && !base.Team.IsPlayerGeneral && base.Team.IsPlayerSergeant)
			{
				base.SoundTacticalHorn(TacticComponent.RetreatHornSoundIndex);
			}
			if (this._mainInfantry != null)
			{
				this._mainInfantry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._mainInfantry);
				BehaviorDefend behaviorDefend = this._mainInfantry.AI.SetBehaviorWeight<BehaviorDefend>(1f);
				WorldPosition closestFleePositionForFormation = Mission.Current.GetClosestFleePositionForFormation(this._mainInfantry);
				closestFleePositionForFormation.SetVec2(Mission.Current.GetClosestBoundaryPosition(closestFleePositionForFormation.AsVec2));
				this._retreatPosition = closestFleePositionForFormation.AsVec2;
				behaviorDefend.DefensePosition = closestFleePositionForFormation;
				this._mainInfantry.AI.SetBehaviorWeight<BehaviorPullBack>(1f);
			}
			if (this._archers != null)
			{
				this._archers.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._archers);
				this._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
				this._archers.AI.SetBehaviorWeight<BehaviorPullBack>(1.5f);
			}
			if (this._leftCavalry != null)
			{
				this._leftCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._leftCavalry);
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = FormationAI.BehaviorSide.Left;
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorCavalryScreen>(1f);
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorPullBack>(1.5f);
			}
			if (this._rightCavalry != null)
			{
				this._rightCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._rightCavalry);
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = FormationAI.BehaviorSide.Right;
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorCavalryScreen>(1f);
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorPullBack>(1.5f);
			}
			if (this._rangedCavalry != null)
			{
				this._rangedCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._rangedCavalry);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorPullBack>(1.5f);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorHorseArcherSkirmish>(1f);
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0003EBAC File Offset: 0x0003CDAC
		private void RunForTheBorder()
		{
			if (base.Team.IsPlayerTeam && !base.Team.IsPlayerGeneral && base.Team.IsPlayerSergeant)
			{
				base.SoundTacticalHorn(TacticComponent.RetreatHornSoundIndex);
			}
			foreach (Formation formation in base.FormationsIncludingSpecialAndEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.AI.ResetBehaviorWeights();
					formation.AI.SetBehaviorWeight<BehaviorRetreat>(1f);
				}
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0003EC50 File Offset: 0x0003CE50
		private bool HasRetreatDestinationBeenReached()
		{
			return base.FormationsIncludingEmpty.All((Formation f) => f.CountOfUnits == 0 || !f.QuerySystem.IsInfantryFormation || f.CachedAveragePosition.DistanceSquared(this._retreatPosition) < 5625f);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0003EC6C File Offset: 0x0003CE6C
		protected override bool CheckAndSetAvailableFormationsChanged()
		{
			int aicontrolledFormationCount = base.Team.GetAIControlledFormationCount();
			bool flag = aicontrolledFormationCount != this._AIControlledFormationCount;
			if (flag)
			{
				this._AIControlledFormationCount = aicontrolledFormationCount;
				this.IsTacticReapplyNeeded = true;
			}
			return flag || (this._mainInfantry != null && (this._mainInfantry.CountOfUnits == 0 || !this._mainInfantry.QuerySystem.IsInfantryFormation)) || (this._archers != null && (this._archers.CountOfUnits == 0 || !this._archers.QuerySystem.IsRangedFormation)) || (this._leftCavalry != null && (this._leftCavalry.CountOfUnits == 0 || !this._leftCavalry.QuerySystem.IsCavalryFormation)) || (this._rightCavalry != null && (this._rightCavalry.CountOfUnits == 0 || !this._rightCavalry.QuerySystem.IsCavalryFormation)) || (this._rangedCavalry != null && (this._rangedCavalry.CountOfUnits == 0 || !this._rangedCavalry.QuerySystem.IsRangedCavalryFormation));
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0003ED7C File Offset: 0x0003CF7C
		public override void TickOccasionally()
		{
			if (!base.AreFormationsCreated)
			{
				return;
			}
			bool flag = this.HasRetreatDestinationBeenReached();
			if (this.CheckAndSetAvailableFormationsChanged())
			{
				this._canWeSafelyRunAway = flag;
				this.ManageFormationCounts();
				if (this._canWeSafelyRunAway)
				{
					this.RunForTheBorder();
				}
				else
				{
					this.OrganizedRetreat();
				}
				this.IsTacticReapplyNeeded = false;
			}
			if (flag != this._canWeSafelyRunAway || this.IsTacticReapplyNeeded)
			{
				this._canWeSafelyRunAway = flag;
				if (this._canWeSafelyRunAway)
				{
					this.RunForTheBorder();
				}
				else
				{
					this.OrganizedRetreat();
				}
				this.IsTacticReapplyNeeded = false;
			}
			base.TickOccasionally();
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0003EE08 File Offset: 0x0003D008
		protected internal override float GetTacticWeight()
		{
			float value = base.Team.QuerySystem.TotalPowerRatio / base.Team.QuerySystem.RemainingPowerRatio;
			float valueTo = MathF.Max(base.Team.QuerySystem.InfantryRatio, MathF.Max(base.Team.QuerySystem.RangedRatio, base.Team.QuerySystem.CavalryRatio));
			float num = MBMath.LinearExtrapolation(0f, valueTo, MBMath.ClampFloat(value, 0f, 4f) / 2f);
			float num2 = 0f;
			int num3 = 0;
			foreach (Team team in base.Team.Mission.Teams)
			{
				if (team.IsEnemyOf(base.Team))
				{
					num3++;
					num2 += team.QuerySystem.CavalryRatio + team.QuerySystem.RangedCavalryRatio;
				}
			}
			if (num3 > 0)
			{
				num2 /= (float)num3;
			}
			float num4 = (num2 == 0f) ? 1.2f : MBMath.Lerp(0.8f, 1.2f, MBMath.ClampFloat((base.Team.QuerySystem.CavalryRatio + base.Team.QuerySystem.RangedCavalryRatio) / num2, 0f, 2f) / 2f, 1E-05f);
			return num * num4 * MathF.Min(1f, MathF.Sqrt(base.Team.QuerySystem.RemainingPowerRatio));
		}

		// Token: 0x040004C7 RID: 1223
		private bool _canWeSafelyRunAway;

		// Token: 0x040004C8 RID: 1224
		private Vec2 _retreatPosition = Vec2.Invalid;

		// Token: 0x040004C9 RID: 1225
		private const float RetreatThresholdValue = 2f;
	}
}
