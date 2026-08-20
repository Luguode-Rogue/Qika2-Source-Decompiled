using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000157 RID: 343
	public struct MovementOrder
	{
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x00037695 File Offset: 0x00035895
		// (set) Token: 0x06001201 RID: 4609 RVA: 0x0003769D File Offset: 0x0003589D
		public Formation TargetFormation { get; private set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x000376A6 File Offset: 0x000358A6
		public Agent _targetAgent { get; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x000376B0 File Offset: 0x000358B0
		public OrderType OrderType
		{
			get
			{
				switch (this.OrderEnum)
				{
				case MovementOrder.MovementOrderEnum.AttackEntity:
					return OrderType.AttackEntity;
				case MovementOrder.MovementOrderEnum.Charge:
					return OrderType.Charge;
				case MovementOrder.MovementOrderEnum.ChargeToTarget:
					return OrderType.ChargeWithTarget;
				case MovementOrder.MovementOrderEnum.Follow:
					return OrderType.FollowMe;
				case MovementOrder.MovementOrderEnum.FollowEntity:
					return OrderType.FollowEntity;
				case MovementOrder.MovementOrderEnum.Move:
					return OrderType.Move;
				case MovementOrder.MovementOrderEnum.Retreat:
					return OrderType.Retreat;
				case MovementOrder.MovementOrderEnum.Stop:
					return OrderType.StandYourGround;
				case MovementOrder.MovementOrderEnum.Advance:
					return OrderType.Advance;
				case MovementOrder.MovementOrderEnum.FallBack:
					return OrderType.FallBack;
				}
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Orders\\MovementOrder.cs", "OrderType", 114);
				return OrderType.Move;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0003772C File Offset: 0x0003592C
		public MovementOrder.MovementStateEnum MovementState
		{
			get
			{
				MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
				if (orderEnum - MovementOrder.MovementOrderEnum.Charge > 1)
				{
					if (orderEnum == MovementOrder.MovementOrderEnum.Retreat)
					{
						return MovementOrder.MovementStateEnum.Retreat;
					}
					if (orderEnum != MovementOrder.MovementOrderEnum.Stop)
					{
						return MovementOrder.MovementStateEnum.Hold;
					}
					return MovementOrder.MovementStateEnum.StandGround;
				}
				else
				{
					if (this._position.IsValid)
					{
						return MovementOrder.MovementStateEnum.Hold;
					}
					return MovementOrder.MovementStateEnum.Charge;
				}
			}
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00037768 File Offset: 0x00035968
		private MovementOrder(MovementOrder.MovementOrderEnum orderEnum)
		{
			this.OrderEnum = orderEnum;
			if (orderEnum != MovementOrder.MovementOrderEnum.Charge)
			{
				switch (orderEnum)
				{
				case MovementOrder.MovementOrderEnum.Retreat:
					this._positionLambda = null;
					goto IL_50;
				case MovementOrder.MovementOrderEnum.Advance:
					this._positionLambda = null;
					goto IL_50;
				case MovementOrder.MovementOrderEnum.FallBack:
					this._positionLambda = null;
					goto IL_50;
				}
				this._positionLambda = null;
			}
			else
			{
				this._positionLambda = null;
			}
			IL_50:
			this.TargetFormation = null;
			this.TargetEntity = null;
			this._targetAgent = null;
			this._tickTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this._lastPosition = WorldPosition.Invalid;
			this._isFacingDirection = false;
			this._position = WorldPosition.Invalid;
			this._getPositionResultCache = WorldPosition.Invalid;
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionIsNavmeshlessCache = false;
			this._engageTargetPositionCache = WorldPosition.Invalid;
			this._engageTargetPositionOffset = 0f;
			this._followState = MovementOrder.FollowState.Stop;
			this._departStartTime = -1f;
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00037858 File Offset: 0x00035A58
		private MovementOrder(MovementOrder.MovementOrderEnum orderEnum, Formation targetFormation)
		{
			this.OrderEnum = orderEnum;
			this._positionLambda = null;
			this.TargetFormation = targetFormation;
			this.TargetEntity = null;
			this._targetAgent = null;
			this._tickTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this._lastPosition = WorldPosition.Invalid;
			this._isFacingDirection = false;
			this._position = WorldPosition.Invalid;
			this._getPositionResultCache = WorldPosition.Invalid;
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionIsNavmeshlessCache = false;
			this._engageTargetPositionCache = WorldPosition.Invalid;
			this._engageTargetPositionOffset = 0f;
			this._followState = MovementOrder.FollowState.Stop;
			this._departStartTime = -1f;
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00037908 File Offset: 0x00035B08
		private WorldPosition ComputeAttackEntityWaitPosition(Formation formation, WeakGameEntity targetEntity)
		{
			Scene scene = formation.Team.Mission.Scene;
			WorldPosition worldPosition = new WorldPosition(scene, UIntPtr.Zero, targetEntity.GlobalPosition, false);
			Vec2 vec = formation.CachedAveragePosition - worldPosition.AsVec2;
			MatrixFrame globalFrame = targetEntity.GetGlobalFrame();
			Vec2 vec2 = globalFrame.rotation.f.AsVec2.Normalized();
			Vec2 v = (vec.DotProduct(vec2) >= 0f) ? vec2 : (-vec2);
			WorldPosition worldPosition2 = worldPosition;
			worldPosition2.SetVec2(worldPosition.AsVec2 + v * 3f);
			if (scene.DoesPathExistBetweenPositions(worldPosition2, formation.CachedMedianPosition))
			{
				return worldPosition2;
			}
			WorldPosition worldPosition3 = worldPosition;
			worldPosition3.SetVec2(worldPosition.AsVec2 - v * 3f);
			if (scene.DoesPathExistBetweenPositions(worldPosition3, formation.CachedMedianPosition))
			{
				return worldPosition3;
			}
			worldPosition3 = worldPosition;
			Vec2 asVec = worldPosition.AsVec2;
			globalFrame = targetEntity.GetGlobalFrame();
			worldPosition3.SetVec2(asVec + globalFrame.rotation.s.AsVec2.Normalized() * 3f);
			if (scene.DoesPathExistBetweenPositions(worldPosition3, formation.CachedMedianPosition))
			{
				return worldPosition3;
			}
			worldPosition3 = worldPosition;
			Vec2 asVec2 = worldPosition.AsVec2;
			globalFrame = targetEntity.GetGlobalFrame();
			worldPosition3.SetVec2(asVec2 - globalFrame.rotation.s.AsVec2.Normalized() * 3f);
			if (!scene.DoesPathExistBetweenPositions(worldPosition3, formation.CachedMedianPosition))
			{
				return worldPosition2;
			}
			return worldPosition3;
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00037AA4 File Offset: 0x00035CA4
		private MovementOrder(MovementOrder.MovementOrderEnum orderEnum, GameEntity targetEntity, bool surroundEntity)
		{
			targetEntity.GetFirstScriptOfType<UsableMachine>();
			this.OrderEnum = orderEnum;
			this._positionLambda = delegate(Formation f)
			{
				WorldPosition worldPosition = new WorldPosition(Mission.Current.Scene, UIntPtr.Zero, targetEntity.GlobalPosition, false);
				Vec2 vec = f.CachedAveragePosition - worldPosition.AsVec2;
				MatrixFrame globalFrame = targetEntity.GetGlobalFrame();
				Vec2 vec2 = globalFrame.rotation.f.AsVec2.Normalized();
				Vec2 v = (vec.DotProduct(vec2) >= 0f) ? vec2 : (-vec2);
				WorldPosition worldPosition2 = worldPosition;
				worldPosition2.SetVec2MT(worldPosition.AsVec2 + v * 3f);
				if (Mission.Current.Scene.DoesPathExistBetweenPositions(worldPosition2, f.CachedMedianPosition))
				{
					return worldPosition2;
				}
				WorldPosition worldPosition3 = worldPosition;
				worldPosition3.SetVec2MT(worldPosition.AsVec2 - v * 3f);
				if (Mission.Current.Scene.DoesPathExistBetweenPositions(worldPosition3, f.CachedMedianPosition))
				{
					return worldPosition3;
				}
				worldPosition3 = worldPosition;
				Vec2 asVec = worldPosition.AsVec2;
				globalFrame = targetEntity.GetGlobalFrame();
				worldPosition3.SetVec2MT(asVec + globalFrame.rotation.s.AsVec2.Normalized() * 3f);
				if (Mission.Current.Scene.DoesPathExistBetweenPositions(worldPosition3, f.CachedMedianPosition))
				{
					return worldPosition3;
				}
				worldPosition3 = worldPosition;
				Vec2 asVec2 = worldPosition.AsVec2;
				globalFrame = targetEntity.GetGlobalFrame();
				worldPosition3.SetVec2MT(asVec2 - globalFrame.rotation.s.AsVec2.Normalized() * 3f);
				if (Mission.Current.Scene.DoesPathExistBetweenPositions(worldPosition3, f.CachedMedianPosition))
				{
					return worldPosition3;
				}
				return worldPosition2;
			};
			this.TargetEntity = targetEntity;
			this._tickTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this.TargetFormation = null;
			this._targetAgent = null;
			this._lastPosition = WorldPosition.Invalid;
			this._isFacingDirection = false;
			this._position = WorldPosition.Invalid;
			this._getPositionResultCache = WorldPosition.Invalid;
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionIsNavmeshlessCache = false;
			this._engageTargetPositionCache = WorldPosition.Invalid;
			this._engageTargetPositionOffset = 0f;
			this._followState = MovementOrder.FollowState.Stop;
			this._departStartTime = -1f;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00037B7C File Offset: 0x00035D7C
		private MovementOrder(MovementOrder.MovementOrderEnum orderEnum, Agent targetAgent)
		{
			this.OrderEnum = orderEnum;
			WorldPosition targetAgentPos = targetAgent.GetWorldPosition();
			if (orderEnum == MovementOrder.MovementOrderEnum.Follow)
			{
				this._positionLambda = delegate(Formation f)
				{
					WorldPosition targetAgentPos = targetAgentPos;
					targetAgentPos.SetVec2(targetAgentPos.AsVec2 - f.GetMiddleFrontUnitPositionOffset());
					return targetAgentPos;
				};
			}
			else
			{
				this._positionLambda = delegate(Formation f)
				{
					WorldPosition targetAgentPos = targetAgentPos;
					targetAgentPos.SetVec2(targetAgentPos.AsVec2 - 4f * (f.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - targetAgentPos.AsVec2).Normalized());
					Vec2 asVec = targetAgentPos.AsVec2;
					WorldPosition lastPosition = f.GetReadonlyMovementOrderReference()._lastPosition;
					if (asVec.DistanceSquared(lastPosition.AsVec2) > 6.25f)
					{
						return targetAgentPos;
					}
					return f.GetReadonlyMovementOrderReference()._lastPosition;
				};
			}
			this._targetAgent = targetAgent;
			this.TargetFormation = null;
			this.TargetEntity = null;
			this._tickTimer = new Timer(targetAgent.Mission.CurrentTime, 0.5f, true);
			this._lastPosition = targetAgentPos;
			this._isFacingDirection = false;
			this._position = WorldPosition.Invalid;
			this._getPositionResultCache = WorldPosition.Invalid;
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionIsNavmeshlessCache = false;
			this._engageTargetPositionCache = WorldPosition.Invalid;
			this._engageTargetPositionOffset = 0f;
			this._followState = MovementOrder.FollowState.Stop;
			this._departStartTime = -1f;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00037C60 File Offset: 0x00035E60
		private MovementOrder(MovementOrder.MovementOrderEnum orderEnum, GameEntity targetEntity)
		{
			this.OrderEnum = orderEnum;
			this._positionLambda = delegate(Formation f)
			{
				WorldPosition result = new WorldPosition(Mission.Current.Scene, UIntPtr.Zero, targetEntity.GlobalPosition, false);
				result.SetVec2(result.AsVec2);
				return result;
			};
			this.TargetEntity = targetEntity;
			this.TargetFormation = null;
			this._targetAgent = null;
			this._tickTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this._lastPosition = WorldPosition.Invalid;
			this._isFacingDirection = false;
			this._position = WorldPosition.Invalid;
			this._getPositionResultCache = WorldPosition.Invalid;
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionIsNavmeshlessCache = false;
			this._engageTargetPositionCache = WorldPosition.Invalid;
			this._engageTargetPositionOffset = 0f;
			this._followState = MovementOrder.FollowState.Stop;
			this._departStartTime = -1f;
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00037D2C File Offset: 0x00035F2C
		private MovementOrder(MovementOrder.MovementOrderEnum orderEnum, WorldPosition position)
		{
			this.OrderEnum = orderEnum;
			this._positionLambda = null;
			this._isFacingDirection = false;
			this.TargetFormation = null;
			this.TargetEntity = null;
			this._targetAgent = null;
			this._tickTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
			this._lastPosition = WorldPosition.Invalid;
			this._position = position;
			this._getPositionResultCache = WorldPosition.Invalid;
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionIsNavmeshlessCache = false;
			this._engageTargetPositionCache = WorldPosition.Invalid;
			this._engageTargetPositionOffset = 0f;
			this._followState = MovementOrder.FollowState.Stop;
			this._departStartTime = -1f;
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x00037DD8 File Offset: 0x00035FD8
		public override bool Equals(object obj)
		{
			if (obj is MovementOrder)
			{
				MovementOrder movementOrder = (MovementOrder)obj;
				return movementOrder == this;
			}
			return false;
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00037E03 File Offset: 0x00036003
		public override int GetHashCode()
		{
			return (int)this.OrderEnum;
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x00037E0B File Offset: 0x0003600B
		public static bool operator !=(in MovementOrder m, MovementOrder obj)
		{
			return m.OrderEnum != obj.OrderEnum;
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x00037E1E File Offset: 0x0003601E
		public static bool operator ==(in MovementOrder m, MovementOrder obj)
		{
			return m.OrderEnum == obj.OrderEnum;
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x00037E2E File Offset: 0x0003602E
		public static MovementOrder MovementOrderChargeToTarget(Formation targetFormation)
		{
			return new MovementOrder(MovementOrder.MovementOrderEnum.ChargeToTarget, targetFormation);
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00037E37 File Offset: 0x00036037
		public static MovementOrder MovementOrderFollow(Agent targetAgent)
		{
			return new MovementOrder(MovementOrder.MovementOrderEnum.Follow, targetAgent);
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00037E40 File Offset: 0x00036040
		public static MovementOrder MovementOrderFollowEntity(GameEntity targetEntity)
		{
			return new MovementOrder(MovementOrder.MovementOrderEnum.FollowEntity, targetEntity);
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x00037E49 File Offset: 0x00036049
		public static MovementOrder MovementOrderMove(WorldPosition position)
		{
			return new MovementOrder(MovementOrder.MovementOrderEnum.Move, position);
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x00037E52 File Offset: 0x00036052
		public static MovementOrder MovementOrderAttackEntity(GameEntity targetEntity, bool surroundEntity)
		{
			return new MovementOrder(MovementOrder.MovementOrderEnum.AttackEntity, targetEntity, surroundEntity);
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x00037E5C File Offset: 0x0003605C
		public static int GetMovementOrderDefensiveness(MovementOrder.MovementOrderEnum orderEnum)
		{
			if (orderEnum == MovementOrder.MovementOrderEnum.Charge || orderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x00037E69 File Offset: 0x00036069
		public static int GetMovementOrderDefensivenessChange(MovementOrder.MovementOrderEnum previousOrderEnum, MovementOrder.MovementOrderEnum nextOrderEnum)
		{
			if (previousOrderEnum == MovementOrder.MovementOrderEnum.Charge || previousOrderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget)
			{
				if (nextOrderEnum != MovementOrder.MovementOrderEnum.Charge && nextOrderEnum != MovementOrder.MovementOrderEnum.ChargeToTarget)
				{
					return 1;
				}
				return 0;
			}
			else
			{
				if (nextOrderEnum == MovementOrder.MovementOrderEnum.Charge || nextOrderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x00037E8C File Offset: 0x0003608C
		private static void RetreatAux(Formation formation)
		{
			for (int i = formation.Detachments.Count - 1; i >= 0; i--)
			{
				formation.LeaveDetachment(formation.Detachments[i]);
			}
			formation.ApplyActionOnEachUnitViaBackupList(delegate(Agent agent)
			{
				if (agent.IsAIControlled)
				{
					agent.Retreat(true);
				}
			});
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x00037EE8 File Offset: 0x000360E8
		private static WorldPosition GetAlternatePositionForNavmeshlessOrOutOfBoundsPosition(Formation f, WorldPosition originalPosition)
		{
			float navmeshlessTargetPositionPenalty = 1f;
			WorldPosition alternatePositionForNavmeshlessOrOutOfBoundsPosition = Mission.Current.GetAlternatePositionForNavmeshlessOrOutOfBoundsPosition(originalPosition.AsVec2 - f.CachedAveragePosition, originalPosition, ref navmeshlessTargetPositionPenalty);
			FormationAI ai = f.AI;
			if (((ai != null) ? ai.ActiveBehavior : null) != null)
			{
				f.AI.ActiveBehavior.NavmeshlessTargetPositionPenalty = navmeshlessTargetPositionPenalty;
			}
			return alternatePositionForNavmeshlessOrOutOfBoundsPosition;
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x00037F40 File Offset: 0x00036140
		private void GetPositionAuxFollow(Formation f)
		{
			Vec2 vec = Vec2.Zero;
			if (this._followState != MovementOrder.FollowState.Move && this._targetAgent.MountAgent != null)
			{
				vec += f.Direction * -2f;
			}
			if (this._followState == MovementOrder.FollowState.Move && f.PhysicalClass.IsMounted())
			{
				vec += 2f * this._targetAgent.Velocity.AsVec2;
			}
			else if (this._followState == MovementOrder.FollowState.Move)
			{
				f.PhysicalClass.IsMounted();
			}
			WorldPosition worldPosition = this._targetAgent.GetWorldPosition();
			worldPosition.SetVec2(worldPosition.AsVec2 - f.GetMiddleFrontUnitPositionOffset() + vec);
			if (this._followState == MovementOrder.FollowState.Stop || this._followState == MovementOrder.FollowState.Depart)
			{
				float num = f.PhysicalClass.IsMounted() ? 4f : 2.5f;
				if (Mission.Current.IsTeleportingAgents || worldPosition.AsVec2.DistanceSquared(this._lastPosition.AsVec2) > num * num)
				{
					this._lastPosition = worldPosition;
					return;
				}
			}
			else
			{
				this._lastPosition = worldPosition;
			}
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x00038064 File Offset: 0x00036264
		public Vec2 GetPosition(Formation f)
		{
			return this.CreateNewOrderWorldPositionMT(f, WorldPosition.WorldPositionEnforcedCache.None).AsVec2;
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x00038084 File Offset: 0x00036284
		public Vec2 GetTargetVelocity()
		{
			switch (this.OrderEnum)
			{
			case MovementOrder.MovementOrderEnum.AttackEntity:
			case MovementOrder.MovementOrderEnum.Charge:
			case MovementOrder.MovementOrderEnum.ChargeToTarget:
			case MovementOrder.MovementOrderEnum.FollowEntity:
			case MovementOrder.MovementOrderEnum.Move:
			case MovementOrder.MovementOrderEnum.Retreat:
			case MovementOrder.MovementOrderEnum.Stop:
			case MovementOrder.MovementOrderEnum.Advance:
			case MovementOrder.MovementOrderEnum.FallBack:
				return Vec2.Zero;
			case MovementOrder.MovementOrderEnum.Follow:
				return this._targetAgent.AverageVelocity.AsVec2;
			}
			Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Orders\\MovementOrder.cs", "GetTargetVelocity", 842);
			return Vec2.Zero;
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00038108 File Offset: 0x00036308
		public WorldPosition CreateNewOrderWorldPositionMT(Formation f, WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			object movementOrderPositionLock = f.MovementOrderPositionLock;
			WorldPosition result;
			lock (movementOrderPositionLock)
			{
				if (!this.IsApplicable(f))
				{
					result = f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
				}
				else
				{
					MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
					WorldPosition worldPosition;
					if (orderEnum != MovementOrder.MovementOrderEnum.Follow)
					{
						if (orderEnum - MovementOrder.MovementOrderEnum.Advance > 1)
						{
							Func<Formation, WorldPosition> positionLambda = this._positionLambda;
							worldPosition = ((positionLambda != null) ? positionLambda(f) : this._position);
						}
						else
						{
							worldPosition = this.GetPositionAux(f, worldPositionEnforcedCache);
						}
					}
					else
					{
						this.GetPositionAuxFollow(f);
						worldPosition = this._lastPosition;
					}
					if (Mission.Current.Mode == MissionMode.Deployment)
					{
						if (!Mission.Current.IsOrderPositionAvailable(worldPosition, f.Team))
						{
							worldPosition = f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
						}
						else
						{
							if (Mission.Current.DeploymentPlan.SupportsNavmesh(f.Team))
							{
								Mission.Current.DeploymentPlan.ProjectPositionToDeploymentBoundaries(f.Team, ref worldPosition);
							}
							if (!Mission.Current.IsOrderPositionAvailable(worldPosition, f.Team))
							{
								worldPosition = f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
							}
						}
					}
					bool flag2 = false;
					if (this._getPositionFirstSectionCache.AsVec2 != worldPosition.AsVec2)
					{
						this._getPositionIsNavmeshlessCache = false;
						if (worldPosition.IsValid)
						{
							if (worldPositionEnforcedCache != WorldPosition.WorldPositionEnforcedCache.NavMeshVec3)
							{
								if (worldPositionEnforcedCache == WorldPosition.WorldPositionEnforcedCache.GroundVec3)
								{
									worldPosition.GetGroundVec3MT();
								}
							}
							else
							{
								worldPosition.GetNavMeshVec3MT();
							}
							this._getPositionFirstSectionCache = worldPosition;
							if (this.OrderEnum != MovementOrder.MovementOrderEnum.Follow && (worldPosition.GetNavMeshMT() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(worldPosition.AsVec2)))
							{
								worldPosition = MovementOrder.GetAlternatePositionForNavmeshlessOrOutOfBoundsPosition(f, worldPosition);
								if (worldPositionEnforcedCache != WorldPosition.WorldPositionEnforcedCache.NavMeshVec3)
								{
									if (worldPositionEnforcedCache == WorldPosition.WorldPositionEnforcedCache.GroundVec3)
									{
										worldPosition.GetGroundVec3MT();
									}
								}
								else
								{
									worldPosition.GetNavMeshVec3MT();
								}
							}
							else
							{
								flag2 = true;
								this._getPositionIsNavmeshlessCache = true;
							}
							this._getPositionResultCache = worldPosition;
						}
					}
					else
					{
						if (this._getPositionResultCache.IsValid)
						{
							if (worldPositionEnforcedCache != WorldPosition.WorldPositionEnforcedCache.NavMeshVec3)
							{
								if (worldPositionEnforcedCache == WorldPosition.WorldPositionEnforcedCache.GroundVec3)
								{
									this._getPositionResultCache.GetGroundVec3MT();
								}
							}
							else
							{
								this._getPositionResultCache.GetNavMeshVec3MT();
							}
						}
						worldPosition = this._getPositionResultCache;
					}
					if (this._getPositionIsNavmeshlessCache || flag2)
					{
						FormationAI ai = f.AI;
						if (((ai != null) ? ai.ActiveBehavior : null) != null)
						{
							f.AI.ActiveBehavior.NavmeshlessTargetPositionPenalty = 1f;
						}
					}
					result = worldPosition;
				}
			}
			return result;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00038350 File Offset: 0x00036550
		public void ResetPositionCache()
		{
			this._getPositionFirstSectionCache = WorldPosition.Invalid;
			this._getPositionResultCache = WorldPosition.Invalid;
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00038368 File Offset: 0x00036568
		public bool AreOrdersPracticallySame(MovementOrder m1, MovementOrder m2, bool isAIControlled)
		{
			if (m1.OrderEnum != m2.OrderEnum)
			{
				return false;
			}
			switch (m1.OrderEnum)
			{
			case MovementOrder.MovementOrderEnum.AttackEntity:
				return m1.TargetEntity == m2.TargetEntity;
			case MovementOrder.MovementOrderEnum.Charge:
				return true;
			case MovementOrder.MovementOrderEnum.ChargeToTarget:
				return m1.TargetFormation == m2.TargetFormation;
			case MovementOrder.MovementOrderEnum.Follow:
				return m1._targetAgent == m2._targetAgent;
			case MovementOrder.MovementOrderEnum.FollowEntity:
				return m1.TargetEntity == m2.TargetEntity;
			case MovementOrder.MovementOrderEnum.Move:
				return isAIControlled && m1._position.AsVec2.DistanceSquared(m2._position.AsVec2) < 1f;
			case MovementOrder.MovementOrderEnum.Retreat:
				return true;
			case MovementOrder.MovementOrderEnum.Stop:
				return true;
			case MovementOrder.MovementOrderEnum.Advance:
				return true;
			case MovementOrder.MovementOrderEnum.FallBack:
				return true;
			}
			return true;
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00038440 File Offset: 0x00036640
		public void OnApply(Formation formation)
		{
			switch (this.OrderEnum)
			{
			case MovementOrder.MovementOrderEnum.AttackEntity:
				formation.FormAttackEntityDetachment(this.TargetEntity);
				break;
			case MovementOrder.MovementOrderEnum.ChargeToTarget:
				formation.SetTargetFormation(this.TargetFormation);
				break;
			case MovementOrder.MovementOrderEnum.Follow:
				formation.Arrangement.ReserveMiddleFrontUnitPosition(this._targetAgent);
				break;
			case MovementOrder.MovementOrderEnum.Move:
				formation.SetPositioning(new WorldPosition?(this.CreateNewOrderWorldPositionMT(formation, WorldPosition.WorldPositionEnforcedCache.None)), null, null);
				break;
			case MovementOrder.MovementOrderEnum.Retreat:
				MovementOrder.RetreatAux(formation);
				break;
			}
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if ((orderEnum == MovementOrder.MovementOrderEnum.Charge || orderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget) && this.GetPosition(formation).IsValid)
			{
				orderEnum = MovementOrder.MovementOrderEnum.Move;
			}
			formation.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.RefreshBehaviorValues(orderEnum, formation.ArrangementOrder.OrderEnum);
			}, null);
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x0003855C File Offset: 0x0003675C
		public void OnCancel(Formation formation)
		{
			switch (this.OrderEnum)
			{
			case MovementOrder.MovementOrderEnum.AttackEntity:
				formation.DisbandAttackEntityDetachment();
				return;
			case MovementOrder.MovementOrderEnum.Charge:
				this.CancelChargeOrder(formation);
				return;
			case MovementOrder.MovementOrderEnum.ChargeToTarget:
				formation.SetTargetFormation(null);
				this.CancelChargeOrder(formation);
				return;
			case MovementOrder.MovementOrderEnum.Follow:
				formation.Arrangement.ReleaseMiddleFrontUnitPosition();
				return;
			case MovementOrder.MovementOrderEnum.FollowEntity:
			case (MovementOrder.MovementOrderEnum)6:
			case MovementOrder.MovementOrderEnum.Move:
			case MovementOrder.MovementOrderEnum.Stop:
			case MovementOrder.MovementOrderEnum.Advance:
				break;
			case MovementOrder.MovementOrderEnum.Retreat:
				formation.ApplyActionOnEachUnitViaBackupList(delegate(Agent agent)
				{
					if (agent.IsAIControlled)
					{
						agent.StopRetreatingMoraleComponent();
					}
				});
				return;
			case MovementOrder.MovementOrderEnum.FallBack:
				if (!Mission.Current.IsPositionInsideBoundaries(this.GetPosition(formation)))
				{
					formation.ApplyActionOnEachUnitViaBackupList(delegate(Agent agent)
					{
						if (agent.IsAIControlled)
						{
							agent.StopRetreatingMoraleComponent();
						}
					});
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00038630 File Offset: 0x00036830
		public void OnUnitJoinOrLeave(Formation formation, Agent unit, bool isJoining)
		{
			if (!this.IsApplicable(formation))
			{
				return;
			}
			if (isJoining)
			{
				if (this.OrderEnum == MovementOrder.MovementOrderEnum.Retreat)
				{
					if (unit.IsAIControlled)
					{
						unit.Retreat(false);
						return;
					}
				}
				else
				{
					if ((this.OrderEnum == MovementOrder.MovementOrderEnum.Charge || this.OrderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget) && this.GetPosition(formation).IsValid)
					{
						unit.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Move, formation.ArrangementOrder.OrderEnum);
						return;
					}
					unit.RefreshBehaviorValues(this.OrderEnum, formation.ArrangementOrder.OrderEnum);
					return;
				}
			}
			else if (this.OrderEnum == MovementOrder.MovementOrderEnum.Retreat && unit.IsAIControlled && unit.IsActive())
			{
				unit.StopRetreatingMoraleComponent();
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000386D0 File Offset: 0x000368D0
		public bool IsApplicable(Formation formation)
		{
			switch (this.OrderEnum)
			{
			case MovementOrder.MovementOrderEnum.AttackEntity:
			{
				UsableMachine firstScriptOfType = this.TargetEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType != null)
				{
					return !firstScriptOfType.IsDestroyed;
				}
				DestructableComponent firstScriptOfType2 = this.TargetEntity.GetFirstScriptOfType<DestructableComponent>();
				return firstScriptOfType2 != null && !firstScriptOfType2.IsDestroyed;
			}
			case MovementOrder.MovementOrderEnum.Charge:
				for (int i = 0; i < Mission.Current.Teams.Count; i++)
				{
					Team team = Mission.Current.Teams[i];
					if (team.IsEnemyOf(formation.Team) && team.ActiveAgents.Count > 0)
					{
						return true;
					}
				}
				return false;
			case MovementOrder.MovementOrderEnum.ChargeToTarget:
				return this.TargetFormation.CountOfUnits > 0;
			case MovementOrder.MovementOrderEnum.Follow:
				return this._targetAgent.IsActive();
			case MovementOrder.MovementOrderEnum.FollowEntity:
			{
				UsableMachine firstScriptOfType3 = this.TargetEntity.GetFirstScriptOfType<UsableMachine>();
				return firstScriptOfType3 == null || !firstScriptOfType3.IsDestroyed;
			}
			default:
				return true;
			}
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x000387C1 File Offset: 0x000369C1
		private bool IsInstance()
		{
			return this.OrderEnum != MovementOrder.MovementOrderEnum.Invalid && this.OrderEnum != MovementOrder.MovementOrderEnum.Charge && this.OrderEnum != MovementOrder.MovementOrderEnum.Retreat && this.OrderEnum != MovementOrder.MovementOrderEnum.Stop && this.OrderEnum != MovementOrder.MovementOrderEnum.Advance && this.OrderEnum != MovementOrder.MovementOrderEnum.FallBack;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00038800 File Offset: 0x00036A00
		public bool Tick(Formation formation)
		{
			object obj = !this.IsInstance() || this._tickTimer.Check(Mission.Current.CurrentTime);
			this.TickAux();
			object obj2 = obj;
			if (obj2 != null)
			{
				this.TickOccasionally(formation, this._tickTimer.PreviousDeltaTime);
			}
			return obj2 != null;
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00038840 File Offset: 0x00036A40
		private void TickOccasionally(Formation formation, float dt)
		{
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if (orderEnum != MovementOrder.MovementOrderEnum.AttackEntity)
			{
				if (orderEnum - MovementOrder.MovementOrderEnum.Charge > 1)
				{
					if (orderEnum == MovementOrder.MovementOrderEnum.FallBack && !Mission.Current.IsPositionInsideBoundaries(this.GetPosition(formation)))
					{
						MovementOrder.RetreatAux(formation);
						return;
					}
				}
				else
				{
					Team team = formation.Team;
					TeamAISiegeComponent teamAISiegeComponent = ((team != null) ? team.TeamAI : null) as TeamAISiegeComponent;
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					if (!Mission.Current.IsTeleportingAgents && teamAISiegeComponent != null)
					{
						flag4 = TeamAISiegeComponent.IsFormationInsideCastle(formation, false, 0.4f);
						bool flag5 = false;
						foreach (Team team2 in formation.Team.Mission.Teams)
						{
							if (team2.IsEnemyOf(formation.Team))
							{
								foreach (Formation formation2 in team2.FormationsIncludingEmpty)
								{
									if (formation2.CountOfUnits > 0 && flag4 == TeamAISiegeComponent.IsFormationInsideCastle(formation2, false, 0.4f))
									{
										flag5 = true;
										break;
									}
								}
								if (flag5)
								{
									break;
								}
							}
						}
						if (!flag5)
						{
							if (flag4 && !teamAISiegeComponent.CalculateIsAnyLaneOpenToGoOutside())
							{
								CastleGate gateToGetThrough = (!teamAISiegeComponent.InnerGate.IsGateOpen) ? teamAISiegeComponent.InnerGate : teamAISiegeComponent.OuterGate;
								if (gateToGetThrough != null)
								{
									if (!gateToGetThrough.IsUsedByFormation(formation))
									{
										formation.StartUsingMachine(gateToGetThrough, true);
										SiegeLane siegeLane;
										if ((siegeLane = TeamAISiegeComponent.SiegeLanes.FirstOrDefault((SiegeLane sl) => sl.LaneSide == gateToGetThrough.DefenseSide)) == null)
										{
											siegeLane = TeamAISiegeComponent.SiegeLanes.FirstOrDefault((SiegeLane sl) => sl.LaneSide == FormationAI.BehaviorSide.Middle);
										}
										SiegeLane siegeLane2 = siegeLane;
										TacticalPosition tacticalPosition;
										if (siegeLane2 == null)
										{
											tacticalPosition = null;
										}
										else
										{
											ICastleKeyPosition castleKeyPosition = siegeLane2.DefensePoints.FirstOrDefault(delegate(ICastleKeyPosition dp)
											{
												UsableMachine usableMachine;
												return (usableMachine = (dp.AttackerSiegeWeapon as UsableMachine)) != null && !usableMachine.IsDisabled;
											});
											tacticalPosition = ((castleKeyPosition != null) ? castleKeyPosition.WaitPosition : null);
										}
										TacticalPosition tacticalPosition2 = tacticalPosition;
										if (tacticalPosition2 != null)
										{
											this._position = tacticalPosition2.Position;
										}
										else
										{
											WorldFrame? worldFrame;
											if (siegeLane2 == null)
											{
												worldFrame = null;
											}
											else
											{
												ICastleKeyPosition castleKeyPosition2 = siegeLane2.DefensePoints.FirstOrDefault(delegate(ICastleKeyPosition dp)
												{
													UsableMachine usableMachine;
													return (usableMachine = (dp.AttackerSiegeWeapon as UsableMachine)) != null && !usableMachine.IsDisabled;
												});
												worldFrame = ((castleKeyPosition2 != null) ? new WorldFrame?(castleKeyPosition2.DefenseWaitFrame) : null);
											}
											WorldFrame? worldFrame2 = worldFrame;
											WorldFrame worldFrame4;
											if (worldFrame2 == null)
											{
												WorldFrame? worldFrame3;
												if (siegeLane2 == null)
												{
													worldFrame3 = null;
												}
												else
												{
													ICastleKeyPosition castleKeyPosition3 = siegeLane2.DefensePoints.FirstOrDefault<ICastleKeyPosition>();
													worldFrame3 = ((castleKeyPosition3 != null) ? new WorldFrame?(castleKeyPosition3.DefenseWaitFrame) : null);
												}
												worldFrame4 = (worldFrame3 ?? WorldFrame.Invalid);
											}
											else
											{
												worldFrame4 = worldFrame2.GetValueOrDefault();
											}
											WorldFrame worldFrame5 = worldFrame4;
											this._position = (worldFrame5.Origin.IsValid ? worldFrame5.Origin : formation.CachedMedianPosition);
										}
									}
									flag = true;
								}
							}
							else if (!teamAISiegeComponent.CalculateIsAnyLaneOpenToGetInside())
							{
								SiegeLadder siegeLadder = null;
								float num = float.MaxValue;
								foreach (SiegeLadder siegeLadder2 in teamAISiegeComponent.Ladders)
								{
									if (!siegeLadder2.IsDeactivated && !siegeLadder2.IsDisabled)
									{
										float num2 = siegeLadder2.WaitFrame.origin.DistanceSquared(formation.CachedMedianPosition.GetNavMeshVec3());
										if (num2 < num)
										{
											num = num2;
											siegeLadder = siegeLadder2;
										}
									}
								}
								if (siegeLadder != null)
								{
									if (!siegeLadder.IsUsedByFormation(formation))
									{
										formation.StartUsingMachine(siegeLadder, true);
										this._position = siegeLadder.WaitFrame.origin.ToWorldPosition();
									}
									else if (!this._position.IsValid)
									{
										this._position = siegeLadder.WaitFrame.origin.ToWorldPosition();
									}
									flag2 = true;
								}
								else
								{
									CastleGate castleGate = (!teamAISiegeComponent.OuterGate.IsGateOpen) ? teamAISiegeComponent.OuterGate : teamAISiegeComponent.InnerGate;
									if (castleGate != null)
									{
										flag3 = true;
										if (formation.AttackEntityOrderSecondaryDetachment == null)
										{
											GameEntity targetEntity = GameEntity.CreateFromWeakEntity(castleGate.GameEntity);
											formation.FormAttackEntityDetachment(targetEntity);
											this.TargetEntity = targetEntity;
											this._position = this.ComputeAttackEntityWaitPosition(formation, castleGate.GameEntity);
										}
										else if (this.TargetEntity != castleGate.GameEntity)
										{
											GameEntity targetEntity2 = GameEntity.CreateFromWeakEntity(castleGate.GameEntity);
											formation.DisbandAttackEntityDetachment();
											formation.FormAttackEntityDetachment(targetEntity2);
											this.TargetEntity = targetEntity2;
											this._position = this.ComputeAttackEntityWaitPosition(formation, castleGate.GameEntity);
										}
										formation.AttackEntityOrderSecondaryDetachment.TickOccasionally(formation);
									}
								}
							}
						}
					}
					if (teamAISiegeComponent != null && flag4 && this._position.IsValid && !flag)
					{
						this._position = WorldPosition.Invalid;
						formation.SetPositioning(new WorldPosition?(this._position), null, null);
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							agent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Charge, formation.ArrangementOrder.OrderEnum);
						}, null);
					}
					if (teamAISiegeComponent != null && !flag4 && this._position.IsValid && !flag2 && !flag3)
					{
						this._position = WorldPosition.Invalid;
						formation.SetPositioning(new WorldPosition?(this._position), null, null);
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							agent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Charge, formation.ArrangementOrder.OrderEnum);
						}, null);
					}
					if (teamAISiegeComponent != null && formation.AttackEntityOrderSecondaryDetachment != null && !flag3)
					{
						formation.DisbandAttackEntityDetachment();
						this.TargetEntity = null;
						this._position = WorldPosition.Invalid;
						formation.SetPositioning(new WorldPosition?(this._position), null, null);
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							agent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Charge, formation.ArrangementOrder.OrderEnum);
						}, null);
					}
					if (this._position.IsValid)
					{
						formation.SetPositioning(new WorldPosition?(this._position), null, null);
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							agent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Move, formation.ArrangementOrder.OrderEnum);
						}, null);
					}
				}
				return;
			}
			formation.AttackEntityOrderSecondaryDetachment.TickOccasionally(formation);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00038F40 File Offset: 0x00037140
		private void TickAux()
		{
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if (orderEnum == MovementOrder.MovementOrderEnum.Follow)
			{
				float length = this._targetAgent.GetCurrentVelocity().Length;
				if (length < 0.01f)
				{
					this._followState = MovementOrder.FollowState.Stop;
					return;
				}
				if (length < this._targetAgent.Monster.WalkingSpeedLimit * 0.7f)
				{
					if (this._followState == MovementOrder.FollowState.Stop)
					{
						this._followState = MovementOrder.FollowState.Depart;
						this._departStartTime = Mission.Current.CurrentTime;
						return;
					}
					if (this._followState == MovementOrder.FollowState.Move)
					{
						this._followState = MovementOrder.FollowState.Arrive;
						return;
					}
				}
				else if (this._followState == MovementOrder.FollowState.Depart)
				{
					if (Mission.Current.CurrentTime - this._departStartTime > 1f)
					{
						this._followState = MovementOrder.FollowState.Move;
						return;
					}
				}
				else
				{
					this._followState = MovementOrder.FollowState.Move;
				}
			}
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00038FFC File Offset: 0x000371FC
		public void OnArrangementChanged(Formation formation)
		{
			if (!this.IsApplicable(formation))
			{
				return;
			}
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if (orderEnum == MovementOrder.MovementOrderEnum.Follow)
			{
				formation.Arrangement.ReserveMiddleFrontUnitPosition(this._targetAgent);
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00039030 File Offset: 0x00037230
		public void Advance(Formation formation, float distance)
		{
			WorldPosition currentPosition = this.CreateNewOrderWorldPositionMT(formation, WorldPosition.WorldPositionEnforcedCache.None);
			Vec2 direction = formation.Direction;
			currentPosition.SetVec2(currentPosition.AsVec2 + direction * distance);
			this._positionLambda = ((Formation f) => currentPosition);
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x0003908C File Offset: 0x0003728C
		public void FallBack(Formation formation, float distance)
		{
			this.Advance(formation, -distance);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00039098 File Offset: 0x00037298
		private ValueTuple<Agent, float> GetBestAgent(List<Agent> candidateAgents)
		{
			if (candidateAgents.IsEmpty<Agent>())
			{
				return new ValueTuple<Agent, float>(null, float.MaxValue);
			}
			GameEntity targetEntity = this.TargetEntity;
			Vec3 targetEntityPos = targetEntity.GlobalPosition;
			Agent agent = candidateAgents.MinBy((Agent ca) => ca.Position.DistanceSquared(targetEntityPos));
			return new ValueTuple<Agent, float>(agent, agent.Position.DistanceSquared(targetEntityPos));
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00039100 File Offset: 0x00037300
		private ValueTuple<Agent, float> GetWorstAgent(List<Agent> currentAgents, int requiredAgentCount)
		{
			if (requiredAgentCount <= 0 || currentAgents.Count < requiredAgentCount)
			{
				return new ValueTuple<Agent, float>(null, float.MaxValue);
			}
			GameEntity targetEntity = this.TargetEntity;
			Vec3 targetEntityPos = targetEntity.GlobalPosition;
			Agent agent = currentAgents.MaxBy((Agent ca) => ca.Position.DistanceSquared(targetEntityPos));
			return new ValueTuple<Agent, float>(agent, agent.Position.DistanceSquared(targetEntityPos));
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0003916C File Offset: 0x0003736C
		public MovementOrder GetSubstituteOrder(Formation formation)
		{
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if (orderEnum == MovementOrder.MovementOrderEnum.Charge)
			{
				return MovementOrder.MovementOrderStop;
			}
			return MovementOrder.MovementOrderCharge;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00039190 File Offset: 0x00037390
		private Vec2 GetDirectionAux(Formation f)
		{
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if (orderEnum - MovementOrder.MovementOrderEnum.Advance > 1)
			{
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Orders\\MovementOrder.cs", "GetDirectionAux", 1742);
				return Vec2.One;
			}
			Formation targetFormation = f.TargetFormation;
			FormationQuerySystem formationQuerySystem = ((targetFormation != null) ? targetFormation.QuerySystem : null) ?? f.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
			if (formationQuerySystem != null)
			{
				return (formationQuerySystem.Formation.CachedMedianPosition.AsVec2 - f.CachedAveragePosition).Normalized();
			}
			return Vec2.One;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0003921C File Offset: 0x0003741C
		private WorldPosition GetPositionAux(Formation f, WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			MovementOrder.MovementOrderEnum orderEnum = this.OrderEnum;
			if (orderEnum != MovementOrder.MovementOrderEnum.Advance)
			{
				if (orderEnum != MovementOrder.MovementOrderEnum.FallBack)
				{
					Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Orders\\MovementOrder.cs", "GetPositionAux", 1852);
					return WorldPosition.Invalid;
				}
				if (Mission.Current.Mode == MissionMode.Deployment)
				{
					return f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
				}
				Vec2 directionAux = this.GetDirectionAux(f);
				WorldPosition cachedMedianPosition = f.CachedMedianPosition;
				cachedMedianPosition.SetVec2(f.CachedAveragePosition - directionAux * 7f);
				return cachedMedianPosition;
			}
			else
			{
				if (Mission.Current.Mode == MissionMode.Deployment)
				{
					return f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
				}
				Vec2 v = f.Direction;
				FormationQuerySystem querySystem = f.QuerySystem;
				Formation targetFormation = f.TargetFormation;
				FormationQuerySystem formationQuerySystem = ((targetFormation != null) ? targetFormation.QuerySystem : null) ?? f.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
				WorldPosition worldPosition;
				if (formationQuerySystem == null)
				{
					Agent closestEnemyAgent = querySystem.ClosestEnemyAgent;
					if (closestEnemyAgent == null)
					{
						return f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
					}
					worldPosition = closestEnemyAgent.GetWorldPosition();
				}
				else
				{
					worldPosition = formationQuerySystem.Formation.CachedMedianPosition;
				}
				if (querySystem.IsRangedFormation || querySystem.IsRangedCavalryFormation)
				{
					v = this.GetDirectionAux(f);
					worldPosition.SetVec2(worldPosition.AsVec2 - v * querySystem.MaximumMissileRange);
					if (v.DotProduct(worldPosition.AsVec2 - f.CurrentPosition) < 0f)
					{
						float f2 = MathF.Min(4f / querySystem.MovementSpeedMaximum * f.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMovementSpeed, 4f);
						worldPosition.SetVec2(f.CurrentPosition - v * f2);
					}
				}
				else if (formationQuerySystem != null)
				{
					v = (formationQuerySystem.Formation.CachedAveragePosition - f.CachedAveragePosition).Normalized();
					float f3 = 2f;
					if (formationQuerySystem.FormationPower < f.QuerySystem.FormationPower * 0.2f)
					{
						f3 = 0.1f;
					}
					worldPosition.SetVec2(worldPosition.AsVec2 - v * f3);
				}
				if (!this._engageTargetPositionCache.IsValid)
				{
					this._engageTargetPositionCache = worldPosition;
				}
				float num = f.QuerySystem.MovementSpeedMaximum * f.QuerySystem.MovementSpeedMaximum * 9f * f.Depth;
				if (this._engageTargetPositionCache.AsVec2.DistanceSquared(worldPosition.AsVec2) > f.CurrentPosition.DistanceSquared(this._engageTargetPositionCache.AsVec2) * 0.1f && worldPosition.AsVec2.DistanceSquared(f.CurrentPosition) <= num)
				{
					this._engageTargetPositionCache = worldPosition;
					this._engageTargetPositionOffset = 0f;
				}
				worldPosition = this._engageTargetPositionCache;
				LineFormation lineFormation;
				if (worldPosition.AsVec2.DistanceSquared(f.CurrentPosition) > num && v.DotProduct(worldPosition.AsVec2 - f.CurrentPosition) > 0f && (lineFormation = (f.Arrangement as LineFormation)) != null && (double)lineFormation.GetUnavailableUnitPositions().Count<Vec2>() > (double)lineFormation.UnitCount * 0.03)
				{
					worldPosition.SetVec2(worldPosition.AsVec2 - v * 10f);
					this._engageTargetPositionOffset += 10f;
				}
				this._engageTargetPositionCache = worldPosition;
				return worldPosition;
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x0003957C File Offset: 0x0003777C
		private void CancelChargeOrder(Formation formation)
		{
			Team team = formation.Team;
			TeamAISiegeComponent teamAISiegeComponent;
			if ((teamAISiegeComponent = (((team != null) ? team.TeamAI : null) as TeamAISiegeComponent)) != null)
			{
				if (teamAISiegeComponent.InnerGate != null && teamAISiegeComponent.InnerGate.IsUsedByFormation(formation))
				{
					formation.StopUsingMachine(teamAISiegeComponent.InnerGate, true);
				}
				if (teamAISiegeComponent.OuterGate != null && teamAISiegeComponent.OuterGate.IsUsedByFormation(formation))
				{
					formation.StopUsingMachine(teamAISiegeComponent.OuterGate, true);
				}
				foreach (SiegeLadder siegeLadder in teamAISiegeComponent.Ladders)
				{
					if (siegeLadder.IsUsedByFormation(formation))
					{
						formation.StopUsingMachine(siegeLadder, true);
					}
				}
				if (formation.AttackEntityOrderSecondaryDetachment != null)
				{
					formation.DisbandAttackEntityDetachment();
					this.TargetEntity = null;
				}
				this._position = WorldPosition.Invalid;
			}
		}

		// Token: 0x0400045C RID: 1116
		public static readonly MovementOrder MovementOrderNull = new MovementOrder(MovementOrder.MovementOrderEnum.Invalid);

		// Token: 0x0400045D RID: 1117
		public static readonly MovementOrder MovementOrderCharge = new MovementOrder(MovementOrder.MovementOrderEnum.Charge);

		// Token: 0x0400045E RID: 1118
		public static readonly MovementOrder MovementOrderRetreat = new MovementOrder(MovementOrder.MovementOrderEnum.Retreat);

		// Token: 0x0400045F RID: 1119
		public static readonly MovementOrder MovementOrderStop = new MovementOrder(MovementOrder.MovementOrderEnum.Stop);

		// Token: 0x04000460 RID: 1120
		public static readonly MovementOrder MovementOrderAdvance = new MovementOrder(MovementOrder.MovementOrderEnum.Advance);

		// Token: 0x04000461 RID: 1121
		public static readonly MovementOrder MovementOrderFallBack = new MovementOrder(MovementOrder.MovementOrderEnum.FallBack);

		// Token: 0x04000462 RID: 1122
		private MovementOrder.FollowState _followState;

		// Token: 0x04000463 RID: 1123
		private float _departStartTime;

		// Token: 0x04000464 RID: 1124
		public readonly MovementOrder.MovementOrderEnum OrderEnum;

		// Token: 0x04000465 RID: 1125
		private Func<Formation, WorldPosition> _positionLambda;

		// Token: 0x04000466 RID: 1126
		private WorldPosition _position;

		// Token: 0x04000467 RID: 1127
		private WorldPosition _getPositionResultCache;

		// Token: 0x04000468 RID: 1128
		private WorldPosition _engageTargetPositionCache;

		// Token: 0x04000469 RID: 1129
		private float _engageTargetPositionOffset;

		// Token: 0x0400046A RID: 1130
		private bool _getPositionIsNavmeshlessCache;

		// Token: 0x0400046B RID: 1131
		private WorldPosition _getPositionFirstSectionCache;

		// Token: 0x0400046D RID: 1133
		public GameEntity TargetEntity;

		// Token: 0x0400046F RID: 1135
		private readonly Timer _tickTimer;

		// Token: 0x04000470 RID: 1136
		private WorldPosition _lastPosition;

		// Token: 0x04000471 RID: 1137
		public readonly bool _isFacingDirection;

		// Token: 0x0200047B RID: 1147
		public enum MovementOrderEnum
		{
			// Token: 0x04001AB3 RID: 6835
			Invalid,
			// Token: 0x04001AB4 RID: 6836
			AttackEntity,
			// Token: 0x04001AB5 RID: 6837
			Charge,
			// Token: 0x04001AB6 RID: 6838
			ChargeToTarget,
			// Token: 0x04001AB7 RID: 6839
			Follow,
			// Token: 0x04001AB8 RID: 6840
			FollowEntity,
			// Token: 0x04001AB9 RID: 6841
			Move = 7,
			// Token: 0x04001ABA RID: 6842
			Retreat,
			// Token: 0x04001ABB RID: 6843
			Stop,
			// Token: 0x04001ABC RID: 6844
			Advance,
			// Token: 0x04001ABD RID: 6845
			FallBack
		}

		// Token: 0x0200047C RID: 1148
		public enum MovementStateEnum
		{
			// Token: 0x04001ABF RID: 6847
			Charge,
			// Token: 0x04001AC0 RID: 6848
			Hold,
			// Token: 0x04001AC1 RID: 6849
			Retreat,
			// Token: 0x04001AC2 RID: 6850
			StandGround
		}

		// Token: 0x0200047D RID: 1149
		public enum Side
		{
			// Token: 0x04001AC4 RID: 6852
			Front,
			// Token: 0x04001AC5 RID: 6853
			Rear,
			// Token: 0x04001AC6 RID: 6854
			Left,
			// Token: 0x04001AC7 RID: 6855
			Right
		}

		// Token: 0x0200047E RID: 1150
		private enum FollowState
		{
			// Token: 0x04001AC9 RID: 6857
			Stop,
			// Token: 0x04001ACA RID: 6858
			Depart,
			// Token: 0x04001ACB RID: 6859
			Move,
			// Token: 0x04001ACC RID: 6860
			Arrive
		}
	}
}
