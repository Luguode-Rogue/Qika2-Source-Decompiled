using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000355 RID: 853
	public abstract class SiegeWeapon : UsableMachine, ITargetable
	{
		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x000C67CE File Offset: 0x000C49CE
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x000C67D6 File Offset: 0x000C49D6
		[EditorVisibleScriptComponentVariable(false)]
		public bool ForcedUse { get; private set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x000C67E0 File Offset: 0x000C49E0
		public bool IsUsed
		{
			get
			{
				using (List<Formation>.Enumerator enumerator = base.UserFormations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Team.Side == this.Side)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000C6844 File Offset: 0x000C4A44
		public void SetForcedUse(bool value)
		{
			this.ForcedUse = value;
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x000C684D File Offset: 0x000C4A4D
		public virtual BattleSideEnum Side
		{
			get
			{
				return BattleSideEnum.Attacker;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x000C6850 File Offset: 0x000C4A50
		public override TextObject HitObjectName
		{
			get
			{
				return GameTexts.FindText("str_siege_engine", this.GetSiegeEngineType().StringId);
			}
		}

		// Token: 0x0600310E RID: 12558
		public abstract SiegeEngineType GetSiegeEngineType();

		// Token: 0x0600310F RID: 12559 RVA: 0x000C6868 File Offset: 0x000C4A68
		protected virtual bool CalculateIsSufficientlyManned(BattleSideEnum battleSide)
		{
			if (this.GetDetachmentWeightAux(battleSide) < 1f)
			{
				return true;
			}
			foreach (Team team in Mission.Current.Teams)
			{
				if (team.Side == this.Side)
				{
					foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
					{
						if (formation.CountOfUnits > 0 && base.IsUsedByFormation(formation) && (formation.Arrangement.UnitCount > 1 || (formation.Arrangement.UnitCount > 0 && !formation.HasPlayerControlledTroop)))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x000C6958 File Offset: 0x000C4B58
		private bool HasNewMovingAgents()
		{
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				if (standingPoint.HasAIMovingTo && standingPoint.PreviousUserAgent != standingPoint.MovingAgent)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x000C69C4 File Offset: 0x000C4BC4
		protected internal override void OnInit()
		{
			base.OnInit();
			this.ForcedUse = true;
			this._potentialUsingFormations = new List<Formation>();
			this._forcedUseFormations = new List<Formation>();
			base.GameEntity.SetAnimationSoundActivation(true);
			this._removeOnDeployEntities = Mission.Current.Scene.FindEntitiesWithTag(this.RemoveOnDeployTag).ToList<GameEntity>();
			this._addOnDeployEntities = Mission.Current.Scene.FindEntitiesWithTag(this.AddOnDeployTag).ToList<GameEntity>();
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				if (!(standingPoint is StandingPointWithWeaponRequirement))
				{
					standingPoint.AutoEquipWeaponsOnUseStopped = true;
				}
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
			WeakGameEntity firstChildEntityWithTag = base.GameEntity.GetFirstChildEntityWithTag("targeting_entity");
			if (firstChildEntityWithTag.IsValid)
			{
				Vec3 v = base.GameEntity.ComputeGlobalPhysicsBoundingBoxCenter();
				this._targetingPositionOffset = new Vec3?(firstChildEntityWithTag.GlobalPosition - v);
			}
			this.EnemyRangeToStopUsing = 5f;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x000C6AF0 File Offset: 0x000C4CF0
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents() && !GameNetwork.IsClientOrReplay)
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000C6B28 File Offset: 0x000C4D28
		private void TickAux(bool isParallel)
		{
			if (!GameNetwork.IsClientOrReplay && base.GameEntity.IsVisibleIncludeParents())
			{
				if (this.IsDisabledForBattleSide(this.Side))
				{
					using (List<StandingPoint>.Enumerator enumerator = base.StandingPoints.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							StandingPoint standingPoint = enumerator.Current;
							Agent userAgent = standingPoint.UserAgent;
							if (userAgent != null && !userAgent.IsPlayerControlled && userAgent.Formation != null && userAgent.Formation.Team.Side == this.Side)
							{
								if (isParallel)
								{
									this._needsSingleThreadTickOnce = true;
								}
								else
								{
									userAgent.Formation.StopUsingMachine(this, false);
									this._forcedUseFormations.Remove(userAgent.Formation);
									this._isValidated = false;
								}
							}
						}
						return;
					}
				}
				if (this.ForcedUse)
				{
					bool flag = false;
					foreach (Team team in Mission.Current.Teams)
					{
						if (team.Side == this.Side)
						{
							if (!this.CalculateIsSufficientlyManned(team.Side))
							{
								foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
								{
									if (formation.CountOfUnits > 0 && formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Retreat && (formation.Arrangement.UnitCount > 1 || (formation.Arrangement.UnitCount > 0 && !formation.HasPlayerControlledTroop)) && !formation.Detachments.Contains(this))
									{
										if (isParallel)
										{
											this._needsSingleThreadTickOnce = true;
										}
										else
										{
											this._potentialUsingFormations.Add(formation);
										}
									}
								}
								this._areMovingAgentsProcessed = false;
							}
							else if (this.HasNewMovingAgents())
							{
								if (!this._areMovingAgentsProcessed)
								{
									float num = float.MaxValue;
									Formation formation2 = null;
									foreach (Formation formation3 in team.FormationsIncludingSpecialAndEmpty)
									{
										if (formation3.CountOfUnits > 0 && formation3.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Retreat && (formation3.Arrangement.UnitCount > 1 || (formation3.Arrangement.UnitCount > 0 && !formation3.HasPlayerControlledTroop)))
										{
											WorldPosition cachedMedianPosition = formation3.CachedMedianPosition;
											Vec3 vec = base.GameEntity.GlobalPosition;
											float num2 = cachedMedianPosition.DistanceSquaredWithLimit(vec, 10000f);
											if (num2 < num)
											{
												num = num2;
												formation2 = formation3;
											}
										}
									}
									if (formation2 != null && !base.IsUsedByFormation(formation2))
									{
										if (isParallel)
										{
											this._needsSingleThreadTickOnce = true;
										}
										else
										{
											this._potentialUsingFormations.Clear();
											this._potentialUsingFormations.Add(formation2);
											flag = true;
											this._areMovingAgentsProcessed = true;
										}
									}
									else
									{
										this._areMovingAgentsProcessed = true;
									}
								}
							}
							else
							{
								this._areMovingAgentsProcessed = false;
							}
							if (flag)
							{
								this._potentialUsingFormations[0].StartUsingMachine(this, !this._potentialUsingFormations[0].IsAIControlled);
								this._forcedUseFormations.Add(this._potentialUsingFormations[0]);
								this._potentialUsingFormations.Clear();
								this._isValidated = false;
								flag = false;
							}
							else if (this._potentialUsingFormations.Count > 0)
							{
								float num3 = float.MaxValue;
								Formation formation4 = null;
								foreach (Formation formation5 in this._potentialUsingFormations)
								{
									Vec2 cachedAveragePosition = formation5.CachedAveragePosition;
									Vec3 vec = base.GameEntity.GlobalPosition;
									float num4 = cachedAveragePosition.DistanceSquared(vec.AsVec2);
									if (num4 < num3)
									{
										num3 = num4;
										formation4 = formation5;
									}
								}
								int count = base.StandingPoints.Count;
								int num5 = 0;
								Formation formation6 = null;
								Vec2 vec2 = Vec2.Zero;
								for (int i = 0; i < count; i++)
								{
									Agent previousUserAgent = base.StandingPoints[i].PreviousUserAgent;
									if (previousUserAgent != null)
									{
										if (!previousUserAgent.IsActive() || previousUserAgent.Formation == null || (formation6 != null && previousUserAgent.Formation != formation6))
										{
											num5 = -1;
											break;
										}
										num5++;
										Vec2 v = vec2;
										Vec3 vec = previousUserAgent.Position;
										vec2 = v + vec.AsVec2;
										formation6 = previousUserAgent.Formation;
									}
								}
								Formation formation7 = formation4;
								if (num5 > 0 && this._potentialUsingFormations.Contains(formation6))
								{
									vec2 *= 1f / (float)num5;
									Vec3 vec = base.GameEntity.GlobalPosition;
									if (vec2.DistanceSquared(vec.AsVec2) < num3)
									{
										formation7 = formation6;
									}
								}
								formation7.StartUsingMachine(this, !formation7.IsAIControlled);
								this._forcedUseFormations.Add(formation7);
								this._potentialUsingFormations.Clear();
								this._isValidated = false;
							}
							else if (!this._isValidated)
							{
								if (!this.HasToBeDefendedByUser(team.Side) && this.GetDetachmentWeightAux(team.Side) == -3.4028235E+38f)
								{
									for (int j = this._forcedUseFormations.Count - 1; j >= 0; j--)
									{
										Formation formation8 = this._forcedUseFormations[j];
										if (formation8.Team.Side == this.Side && !this.IsAnyUserBelongsToFormation(formation8))
										{
											if (isParallel)
											{
												if (base.IsUsedByFormation(formation8))
												{
													this._needsSingleThreadTickOnce = true;
													break;
												}
												this._forcedUseFormations.Remove(formation8);
											}
											else
											{
												if (base.IsUsedByFormation(formation8))
												{
													formation8.StopUsingMachine(this, !formation8.IsAIControlled);
												}
												this._forcedUseFormations.Remove(formation8);
											}
										}
									}
									if (isParallel && this._needsSingleThreadTickOnce)
									{
										break;
									}
								}
								if (!isParallel)
								{
									this._isValidated = true;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x000C7180 File Offset: 0x000C5380
		protected virtual bool IsAnyUserBelongsToFormation(Formation formation)
		{
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				if (standingPoint.UserAgent != null && standingPoint.UserAgent.Formation == formation)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x000C71EC File Offset: 0x000C53EC
		protected internal override void OnTickParallel(float dt)
		{
			this.TickAux(true);
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x000C71F5 File Offset: 0x000C53F5
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._needsSingleThreadTickOnce)
			{
				this._needsSingleThreadTickOnce = false;
				this.TickAux(false);
			}
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x000C7214 File Offset: 0x000C5414
		public void TickAuxForInit()
		{
			this.TickAux(false);
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x000C7220 File Offset: 0x000C5420
		protected internal virtual void OnDeploymentStateChanged(bool isDeployed)
		{
			foreach (GameEntity gameEntity in this._removeOnDeployEntities)
			{
				gameEntity.SetVisibilityExcludeParents(!isDeployed);
				StrategicArea firstScriptOfType = gameEntity.GetFirstScriptOfType<StrategicArea>();
				if (firstScriptOfType != null)
				{
					firstScriptOfType.OnParentGameEntityVisibilityChanged(!isDeployed);
				}
				else
				{
					foreach (StrategicArea strategicArea in from c in gameEntity.GetChildren()
					where c.HasScriptOfType<StrategicArea>()
					select c.GetFirstScriptOfType<StrategicArea>())
					{
						strategicArea.OnParentGameEntityVisibilityChanged(!isDeployed);
					}
				}
			}
			foreach (GameEntity gameEntity2 in this._addOnDeployEntities)
			{
				gameEntity2.SetVisibilityExcludeParents(isDeployed);
				MissionObject firstScriptOfType2 = gameEntity2.GetFirstScriptOfType<MissionObject>();
				if (firstScriptOfType2 != null)
				{
					firstScriptOfType2.SetAbilityOfFaces(isDeployed);
				}
				StrategicArea firstScriptOfType3 = gameEntity2.GetFirstScriptOfType<StrategicArea>();
				if (firstScriptOfType3 != null)
				{
					firstScriptOfType3.OnParentGameEntityVisibilityChanged(isDeployed);
				}
				else
				{
					foreach (StrategicArea strategicArea2 in from c in gameEntity2.GetChildren()
					where c.HasScriptOfType<StrategicArea>()
					select c.GetFirstScriptOfType<StrategicArea>())
					{
						strategicArea2.OnParentGameEntityVisibilityChanged(isDeployed);
					}
				}
			}
			if (this._addOnDeployEntities.Count > 0 || this._removeOnDeployEntities.Count > 0)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					standingPoint.RefreshGameEntityWithWorldPosition();
				}
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06003119 RID: 12569 RVA: 0x000C746C File Offset: 0x000C566C
		public override bool HasWaitFrame
		{
			get
			{
				return base.HasWaitFrame && (!(this is IPrimarySiegeWeapon) || !(this as IPrimarySiegeWeapon).HasCompletedAction());
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x0600311A RID: 12570 RVA: 0x000C7490 File Offset: 0x000C5690
		public override bool IsDeactivated
		{
			get
			{
				return base.IsDisabled || !base.GameEntity.IsValid || !base.GameEntity.IsVisibleIncludeParents() || base.IsDeactivated;
			}
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x000C74CD File Offset: 0x000C56CD
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return this.AutoAttachUserToFormation(sideEnum);
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x000C74D6 File Offset: 0x000C56D6
		public override bool AutoAttachUserToFormation(BattleSideEnum sideEnum)
		{
			return base.Ai.HasActionCompleted || !base.IsDisabledDueToEnemyInRange(sideEnum);
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x000C74F1 File Offset: 0x000C56F1
		public override bool HasToBeDefendedByUser(BattleSideEnum sideEnum)
		{
			return !base.Ai.HasActionCompleted && base.IsDisabledDueToEnemyInRange(sideEnum);
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x000C750C File Offset: 0x000C570C
		protected float GetUserMultiplierOfWeapon()
		{
			int userCountIncludingInStruckAction = base.UserCountIncludingInStruckAction;
			if (userCountIncludingInStruckAction == 0)
			{
				return 0f;
			}
			return 0.7f + 0.3f * (float)userCountIncludingInStruckAction / (float)this.MaxUserCount;
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x000C753F File Offset: 0x000C573F
		protected virtual float GetDistanceMultiplierOfWeapon(Vec3 weaponPos)
		{
			if (this.GetMinimumDistanceBetweenPositions(weaponPos) > 20f)
			{
				return 0.4f;
			}
			Debug.FailedAssert("Invalid weapon type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\SiegeWeapon.cs", "GetDistanceMultiplierOfWeapon", 549);
			return 1f;
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x000C7574 File Offset: 0x000C5774
		protected virtual float GetMinimumDistanceBetweenPositions(Vec3 position)
		{
			return base.GameEntity.GlobalPosition.DistanceSquared(position);
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x000C7598 File Offset: 0x000C5798
		protected float GetHitPointMultiplierOfWeapon()
		{
			if (base.DestructionComponent != null)
			{
				return MathF.Max(1f, 2f - MathF.Log10(base.DestructionComponent.HitPoint / base.DestructionComponent.MaxHitPoint * 10f + 1f));
			}
			return 1f;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x000C75EB File Offset: 0x000C57EB
		public WeakGameEntity GetTargetEntity()
		{
			return base.GameEntity;
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x000C75F3 File Offset: 0x000C57F3
		public Vec3 GetTargetingOffset()
		{
			if (this._targetingPositionOffset != null)
			{
				return this._targetingPositionOffset.Value;
			}
			return Vec3.Zero;
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x000C7613 File Offset: 0x000C5813
		public BattleSideEnum GetSide()
		{
			return this.Side;
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x000C761C File Offset: 0x000C581C
		public Vec3 GetTargetGlobalVelocity()
		{
			IMoveableSiegeWeapon moveableSiegeWeapon = this as IMoveableSiegeWeapon;
			if (moveableSiegeWeapon != null)
			{
				return moveableSiegeWeapon.MovementComponent.Velocity;
			}
			return Vec3.Zero;
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x000C7644 File Offset: 0x000C5844
		public bool IsDestructable()
		{
			return base.GameEntity.HasScriptOfType<DestructableComponent>();
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x000C765F File Offset: 0x000C585F
		public WeakGameEntity Entity()
		{
			return base.GameEntity;
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000C7668 File Offset: 0x000C5868
		public ValueTuple<Vec3, Vec3> ComputeGlobalPhysicsBoundingBoxMinMax()
		{
			return base.GameEntity.ComputeGlobalPhysicsBoundingBoxMinMax();
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x000C7683 File Offset: 0x000C5883
		public virtual void OnShipCaptured(BattleSideEnum newDefaultSide)
		{
		}

		// Token: 0x0600312A RID: 12586
		public abstract TargetFlags GetTargetFlags();

		// Token: 0x0600312B RID: 12587
		public abstract float GetTargetValue(List<Vec3> weaponPos);

		// Token: 0x0400148D RID: 5261
		private const string TargetingEntityTag = "targeting_entity";

		// Token: 0x0400148E RID: 5262
		[EditableScriptComponentVariable(true, "")]
		internal string RemoveOnDeployTag = "";

		// Token: 0x0400148F RID: 5263
		[EditableScriptComponentVariable(true, "")]
		internal string AddOnDeployTag = "";

		// Token: 0x04001490 RID: 5264
		private List<GameEntity> _addOnDeployEntities;

		// Token: 0x04001492 RID: 5266
		protected bool _spawnedFromSpawner;

		// Token: 0x04001493 RID: 5267
		private List<GameEntity> _removeOnDeployEntities;

		// Token: 0x04001494 RID: 5268
		private List<Formation> _potentialUsingFormations;

		// Token: 0x04001495 RID: 5269
		private List<Formation> _forcedUseFormations;

		// Token: 0x04001496 RID: 5270
		private bool _needsSingleThreadTickOnce;

		// Token: 0x04001497 RID: 5271
		private bool _areMovingAgentsProcessed;

		// Token: 0x04001498 RID: 5272
		private bool _isValidated;

		// Token: 0x04001499 RID: 5273
		private Vec3? _targetingPositionOffset;
	}
}
