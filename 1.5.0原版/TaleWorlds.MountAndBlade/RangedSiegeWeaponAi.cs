using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade.DividableTasks;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200015F RID: 351
	public abstract class RangedSiegeWeaponAi : UsableMachineAIBase
	{
		// Token: 0x06001256 RID: 4694 RVA: 0x00039A44 File Offset: 0x00037C44
		public RangedSiegeWeaponAi(RangedSiegeWeapon rangedSiegeWeapon) : base(rangedSiegeWeapon)
		{
			this._threatSeeker = new RangedSiegeWeaponAi.ThreatSeeker(rangedSiegeWeapon);
			((RangedSiegeWeapon)this.UsableMachine).OnReloadDone += this.FindNextTarget;
			this._delayTimer = this._delayDuration;
			this._targetEvaluationTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00039AB2 File Offset: 0x00037CB2
		public void ResetThreatSeeker()
		{
			this._threatSeeker.ResetTargetableObjects();
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00039AC0 File Offset: 0x00037CC0
		protected override void OnTick(Agent agentToCompareTo, Formation formationToCompareTo, Team potentialUsersTeam, float dt)
		{
			base.OnTick(agentToCompareTo, formationToCompareTo, potentialUsersTeam, dt);
			if (this.UsableMachine.PilotAgent != null && this.UsableMachine.PilotAgent.IsAIControlled)
			{
				RangedSiegeWeapon rangedSiegeWeapon = this.UsableMachine as RangedSiegeWeapon;
				if (rangedSiegeWeapon.State == RangedSiegeWeapon.WeaponState.WaitingAfterShooting && rangedSiegeWeapon.PilotAgent != null && rangedSiegeWeapon.PilotAgent.IsAIControlled)
				{
					rangedSiegeWeapon.AiRequestsManualReload();
				}
				this.UpdateAim(rangedSiegeWeapon, dt);
			}
			this.AfterTick(agentToCompareTo, formationToCompareTo, potentialUsersTeam, dt);
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00039B3C File Offset: 0x00037D3C
		protected virtual void UpdateAim(RangedSiegeWeapon rangedSiegeWeapon, float dt)
		{
			if (this._threatSeeker.UpdateThreatSeekerTask() && dt > 0f && this._target == null && rangedSiegeWeapon.State == RangedSiegeWeapon.WeaponState.Idle)
			{
				if (this._delayTimer <= 0f)
				{
					this.FindNextTarget();
				}
				this._delayTimer -= dt;
			}
			if (this._target != null)
			{
				if (this._target.Agent != null && !this._target.Agent.IsActive())
				{
					this._target = null;
					return;
				}
				if (rangedSiegeWeapon.State == RangedSiegeWeapon.WeaponState.Idle && rangedSiegeWeapon.UserCountNotInStruckAction > 0)
				{
					if (DebugSiegeBehavior.ToggleTargetDebug && this.UsableMachine.PilotAgent != null)
					{
						this._target.ComputeGlobalTargetingBoundingBoxMinMax();
						Vec3 targetingPosition = this._target.TargetingPosition;
					}
					if (this._targetEvaluationTimer.Check(Mission.Current.CurrentTime) && !((RangedSiegeWeapon)this.UsableMachine).CanShootAtThreat(this._target, 5))
					{
						this._cannotShootCounter++;
					}
					if (this._cannotShootCounter >= 4)
					{
						this._target = null;
						this.SetTargetingTimer();
						this._cannotShootCounter = 0;
						return;
					}
					if (rangedSiegeWeapon.AimAtThreat(this._target) && rangedSiegeWeapon.PilotAgent != null)
					{
						this._delayTimer -= dt;
						if (this._delayTimer <= 0f && rangedSiegeWeapon.CanShootAtThreat(this._target, 5))
						{
							rangedSiegeWeapon.AiRequestsShoot();
							this._target = null;
							this.SetTargetingTimer();
							this._cannotShootCounter = 0;
							this._targetEvaluationTimer.Reset(Mission.Current.CurrentTime);
							return;
						}
					}
				}
				else
				{
					this._targetEvaluationTimer.Reset(Mission.Current.CurrentTime);
				}
			}
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00039CEB File Offset: 0x00037EEB
		private void SetTargetFromThreatSeeker()
		{
			this._target = this._threatSeeker.PrepareTargetFromTask();
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00039CFE File Offset: 0x00037EFE
		public void FindNextTarget()
		{
			if (this.UsableMachine.PilotAgent != null && this.UsableMachine.PilotAgent.IsAIControlled)
			{
				this._threatSeeker.PrepareThreatSeekerTask(new Action(this.SetTargetFromThreatSeeker));
				this.SetTargetingTimer();
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00039D3C File Offset: 0x00037F3C
		private void AfterTick(Agent agentToCompareTo, Formation formationToCompareTo, Team potentialUsersTeam, float dt)
		{
			if ((dt <= 0f || (agentToCompareTo != null && this.UsableMachine.PilotAgent != agentToCompareTo) || (formationToCompareTo != null && (this.UsableMachine.PilotAgent == null || !this.UsableMachine.PilotAgent.IsAIControlled || this.UsableMachine.PilotAgent.Formation != formationToCompareTo))) && this.UsableMachine.PilotAgent == null)
			{
				this._threatSeeker.Release();
				this._target = null;
			}
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00039DB7 File Offset: 0x00037FB7
		private void SetTargetingTimer()
		{
			this._delayTimer = this._delayDuration + MBRandom.RandomFloat * 0.5f;
		}

		// Token: 0x0400047B RID: 1147
		private const float TargetEvaluationDelay = 0.5f;

		// Token: 0x0400047C RID: 1148
		private const int MaxTargetEvaluationCount = 4;

		// Token: 0x0400047D RID: 1149
		public const string ForceTargetEntityTag = "attackMe";

		// Token: 0x0400047E RID: 1150
		private readonly RangedSiegeWeaponAi.ThreatSeeker _threatSeeker;

		// Token: 0x0400047F RID: 1151
		private Threat _target;

		// Token: 0x04000480 RID: 1152
		private float _delayTimer;

		// Token: 0x04000481 RID: 1153
		private float _delayDuration = 1f;

		// Token: 0x04000482 RID: 1154
		private int _cannotShootCounter;

		// Token: 0x04000483 RID: 1155
		private readonly Timer _targetEvaluationTimer;

		// Token: 0x0200048A RID: 1162
		public class ThreatSeeker
		{
			// Token: 0x060039B2 RID: 14770 RVA: 0x000EAFEC File Offset: 0x000E91EC
			public ThreatSeeker(RangedSiegeWeapon weapon)
			{
				this.Weapon = weapon;
				this.WeaponPositions = new List<Vec3>
				{
					this.Weapon.GameEntity.GlobalPosition
				};
				this._targetAgent = null;
				this._getMostDangerousThreat = new FindMostDangerousThreat(null);
			}

			// Token: 0x060039B3 RID: 14771 RVA: 0x000EB040 File Offset: 0x000E9240
			public void ResetTargetableObjects()
			{
				IEnumerable<MissionObject> source = Mission.Current.ActiveMissionObjects.WhereQ((MissionObject mo) => mo is ITargetable);
				this._potentialTargetObjects = (from to in source.WhereQ(delegate(MissionObject to)
				{
					ITargetable targetable;
					return (targetable = (to as ITargetable)) != null && targetable.IsDestructable() && targetable.GetTargetEntity() != null;
				})
				select to as ITargetable).ToList<ITargetable>();
				this._referencePositions = source.OfType<ICastleKeyPosition>().ToList<ICastleKeyPosition>();
			}

			// Token: 0x060039B4 RID: 14772 RVA: 0x000EB0E4 File Offset: 0x000E92E4
			public Threat PrepareTargetFromTask()
			{
				Agent agent2;
				this._currentThreat = this._getMostDangerousThreat.GetResult(out agent2);
				if (this._currentThreat != null && this._currentThreat.TargetableObject == null)
				{
					this._currentThreat.Agent = this._targetAgent;
					if (this._targetAgent == null || !this._targetAgent.IsActive() || this._targetAgent.Formation != this._currentThreat.Formation || !this.Weapon.CanShootAtAgent(this._targetAgent, 5))
					{
						this._targetAgent = agent2;
						float selectedAgentScore = float.MaxValue;
						Agent selectedAgent = this._targetAgent;
						Action<Agent> action = delegate(Agent agent)
						{
							float num = agent.Position.DistanceSquared(this.Weapon.GameEntity.GlobalPosition) * (MBRandom.RandomFloat * 0.2f + 0.8f);
							if (agent == this._targetAgent)
							{
								num *= 0.5f;
							}
							if (selectedAgentScore > num && this.Weapon.CanShootAtAgent(agent, 5))
							{
								selectedAgent = agent;
								selectedAgentScore = num;
							}
						};
						if (agent2.Detachment == null)
						{
							this._currentThreat.Formation.ApplyActionOnEachAttachedUnit(action);
						}
						else
						{
							this._currentThreat.Formation.ApplyActionOnEachDetachedUnit(action);
						}
						this._targetAgent = (selectedAgent ?? this._currentThreat.Formation.GetUnitWithIndex(MBRandom.RandomInt(this._currentThreat.Formation.CountOfUnits)));
						this._currentThreat.Agent = this._targetAgent;
					}
				}
				if (this._currentThreat != null && this._currentThreat.TargetableObject == null && this._currentThreat.Agent == null)
				{
					this._currentThreat = null;
				}
				return this._currentThreat;
			}

			// Token: 0x060039B5 RID: 14773 RVA: 0x000EB24D File Offset: 0x000E944D
			public bool UpdateThreatSeekerTask()
			{
				Agent targetAgent = this._targetAgent;
				if (targetAgent != null && !targetAgent.IsActive())
				{
					this._targetAgent = null;
				}
				return this._getMostDangerousThreat.Update();
			}

			// Token: 0x060039B6 RID: 14774 RVA: 0x000EB278 File Offset: 0x000E9478
			public void PrepareThreatSeekerTask(Action lastAction)
			{
				this._getMostDangerousThreat.Prepare(this.GetAllThreats(), this.Weapon);
				this._getMostDangerousThreat.SetLastAction(lastAction);
			}

			// Token: 0x060039B7 RID: 14775 RVA: 0x000EB29D File Offset: 0x000E949D
			public void Release()
			{
				this._targetAgent = null;
				this._currentThreat = null;
			}

			// Token: 0x060039B8 RID: 14776 RVA: 0x000EB2B0 File Offset: 0x000E94B0
			public List<Threat> GetAllThreats()
			{
				List<Threat> list = new List<Threat>();
				for (int i = this._potentialTargetObjects.Count - 1; i >= 0; i--)
				{
					ITargetable targetable = this._potentialTargetObjects[i];
					UsableMachine usableMachine;
					MissionObject missionObject;
					if (((usableMachine = (targetable as UsableMachine)) != null && (usableMachine.IsDestroyed || usableMachine.IsDeactivated || !usableMachine.GameEntity.IsValid)) || ((missionObject = (targetable as MissionObject)) != null && missionObject.IsDisabled) || targetable.GetSide() == this.Weapon.Side)
					{
						this._potentialTargetObjects.RemoveAt(i);
					}
					else
					{
						Threat item = new Threat
						{
							TargetableObject = targetable,
							ThreatValue = this.Weapon.ProcessTargetValue(targetable.GetTargetValue(this.WeaponPositions), targetable.GetTargetFlags()),
							ForceTarget = targetable.Entity().HasTag("attackMe")
						};
						list.Add(item);
					}
				}
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.Side.GetOppositeSide() == this.Weapon.Side)
					{
						foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								float targetValueOfFormation = RangedSiegeWeaponAi.ThreatSeeker.GetTargetValueOfFormation(formation, this._referencePositions);
								if (targetValueOfFormation != -1f)
								{
									list.Add(new Threat
									{
										Formation = formation,
										ThreatValue = this.Weapon.ProcessTargetValue(targetValueOfFormation, RangedSiegeWeaponAi.ThreatSeeker.GetTargetFlagsOfFormation()),
										ForceTarget = false
									});
								}
							}
						}
					}
				}
				return list;
			}

			// Token: 0x060039B9 RID: 14777 RVA: 0x000EB49C File Offset: 0x000E969C
			private static float GetTargetValueOfFormation(Formation formation, IEnumerable<ICastleKeyPosition> referencePositions)
			{
				if (formation.QuerySystem.LocalEnemyPower / formation.QuerySystem.LocalAllyPower > 0.5f)
				{
					return -1f;
				}
				float num = (float)formation.CountOfUnits * 3f;
				if (TeamAISiegeComponent.IsFormationInsideCastle(formation, true, 0.4f))
				{
					num *= 3f;
				}
				num *= RangedSiegeWeaponAi.ThreatSeeker.GetPositionMultiplierOfFormation(formation, referencePositions);
				float num2 = MBMath.ClampFloat(formation.QuerySystem.LocalAllyPower / (formation.QuerySystem.LocalEnemyPower + 0.01f), 0f, 5f) / 5f;
				return num * num2;
			}

			// Token: 0x060039BA RID: 14778 RVA: 0x000EB533 File Offset: 0x000E9733
			public static TargetFlags GetTargetFlagsOfFormation()
			{
				return TargetFlags.None | TargetFlags.IsMoving | TargetFlags.IsFlammable | TargetFlags.IsAttacker;
			}

			// Token: 0x060039BB RID: 14779 RVA: 0x000EB540 File Offset: 0x000E9740
			private static float GetPositionMultiplierOfFormation(Formation formation, IEnumerable<ICastleKeyPosition> referencePositions)
			{
				ICastleKeyPosition castleKeyPosition;
				float minimumDistanceBetweenPositions = RangedSiegeWeaponAi.ThreatSeeker.GetMinimumDistanceBetweenPositions(formation.GetMedianAgent(false, false, formation.GetAveragePositionOfUnits(false, false)).Position, referencePositions, out castleKeyPosition);
				bool flag = castleKeyPosition != null && castleKeyPosition.AttackerSiegeWeapon != null && castleKeyPosition.AttackerSiegeWeapon.HasCompletedAction();
				float num;
				if (formation.PhysicalClass.IsRanged())
				{
					if (minimumDistanceBetweenPositions < 20f)
					{
						num = 1f;
					}
					else if (minimumDistanceBetweenPositions < 35f)
					{
						num = 0.8f;
					}
					else
					{
						num = 0.6f;
					}
					return num + (flag ? 0.2f : 0f);
				}
				if (minimumDistanceBetweenPositions < 15f)
				{
					num = 0.2f;
				}
				else if (minimumDistanceBetweenPositions < 40f)
				{
					num = 0.15f;
				}
				else
				{
					num = 0.12f;
				}
				return num * (flag ? 7.5f : 1f);
			}

			// Token: 0x060039BC RID: 14780 RVA: 0x000EB604 File Offset: 0x000E9804
			private static float GetMinimumDistanceBetweenPositions(Vec3 position, IEnumerable<ICastleKeyPosition> referencePositions, out ICastleKeyPosition closestCastlePosition)
			{
				if (referencePositions != null && referencePositions.Count<ICastleKeyPosition>() != 0)
				{
					closestCastlePosition = referencePositions.MinBy((ICastleKeyPosition rp) => rp.GetPosition().DistanceSquared(position));
					return MathF.Sqrt(closestCastlePosition.GetPosition().DistanceSquared(position));
				}
				closestCastlePosition = null;
				return -1f;
			}

			// Token: 0x060039BD RID: 14781 RVA: 0x000EB660 File Offset: 0x000E9860
			public static Threat GetMaxThreat(List<ICastleKeyPosition> castleKeyPositions)
			{
				List<ITargetable> list = new List<ITargetable>();
				List<Threat> list2 = new List<Threat>();
				foreach (WeakGameEntity weakGameEntity in from amo in Mission.Current.ActiveMissionObjects
				select amo.GameEntity)
				{
					ITargetable item;
					if ((item = (weakGameEntity.GetFirstScriptOfType<UsableMachine>() as ITargetable)) != null)
					{
						list.Add(item);
					}
				}
				list.RemoveAll((ITargetable um) => um.GetSide() == BattleSideEnum.Defender);
				list2.AddRange(list.Select(delegate(ITargetable um)
				{
					Threat threat = new Threat();
					threat.TargetableObject = um;
					threat.ThreatValue = um.GetTargetValue((from c in castleKeyPositions
					select c.GetPosition()).ToList<Vec3>());
					threat.ForceTarget = um.Entity().HasTag("attackMe");
					return threat;
				}));
				return list2.MaxBy((Threat t) => t.ThreatValue);
			}

			// Token: 0x04001AE2 RID: 6882
			private FindMostDangerousThreat _getMostDangerousThreat;

			// Token: 0x04001AE3 RID: 6883
			private const float SingleUnitThreatValue = 3f;

			// Token: 0x04001AE4 RID: 6884
			private const float InsideWallsThreatMultiplier = 3f;

			// Token: 0x04001AE5 RID: 6885
			private Threat _currentThreat;

			// Token: 0x04001AE6 RID: 6886
			private Agent _targetAgent;

			// Token: 0x04001AE7 RID: 6887
			public RangedSiegeWeapon Weapon;

			// Token: 0x04001AE8 RID: 6888
			public List<Vec3> WeaponPositions;

			// Token: 0x04001AE9 RID: 6889
			private List<ITargetable> _potentialTargetObjects;

			// Token: 0x04001AEA RID: 6890
			private List<ICastleKeyPosition> _referencePositions;
		}
	}
}
