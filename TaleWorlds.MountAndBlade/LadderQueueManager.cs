using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200034D RID: 845
	public class LadderQueueManager : MissionObject
	{
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002FCE RID: 12238 RVA: 0x000BB4D4 File Offset: 0x000B96D4
		// (set) Token: 0x06002FCF RID: 12239 RVA: 0x000BB4DC File Offset: 0x000B96DC
		public bool IsDeactivated { get; private set; }

		// Token: 0x06002FD0 RID: 12240 RVA: 0x000BB4E5 File Offset: 0x000B96E5
		protected internal override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000BB4F9 File Offset: 0x000B96F9
		public void DeactivateImmediate()
		{
			this.IsDeactivated = true;
			this._deactivationDelayTimerElapsed = true;
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000BB50C File Offset: 0x000B970C
		public void Deactivate()
		{
			this.IsDeactivated = true;
			this._deactivateTimer.Reset(Mission.Current.CurrentTime, 10f);
			int num = Math.Min(2, this._queuedAgentCount);
			int num2 = 0;
			int num3 = 0;
			while (num3 < this._queuedAgents.Count && num > 0)
			{
				if (this._queuedAgents[num3] != null)
				{
					num2++;
					if (num2 == num)
					{
						this.RemoveAgentFromQueueAtIndex(num3);
						num--;
						num3 = -1;
						num2 = 0;
					}
				}
				num3++;
			}
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x000BB588 File Offset: 0x000B9788
		public void Activate()
		{
			this.IsDeactivated = false;
			this._deactivationDelayTimerElapsed = false;
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x000BB598 File Offset: 0x000B9798
		public void Initialize(int managedNavigationFaceId, MatrixFrame managedFrame, Vec3 managedDirection, BattleSideEnum managedSide, int maxUserCount, float arcAngle, float queueBeginDistance, float queueRowSize, float costPerRow, float baseCost, bool blockUsage, float agentSpacing, float zDifferenceToStopUsing, float distanceToStopUsing2d, bool doesManageMultipleIDs, int managedNavigationFaceAlternateID1, int managedNavigationFaceAlternateID2, int maxClimberCount, int maxRunnerCount)
		{
			this.ManagedNavigationFaceId = managedNavigationFaceId;
			this._managedEntitialFrame = managedFrame;
			this._managedEntitialDirection = managedDirection.AsVec2.Normalized();
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			this._managedGlobalFrame = globalFrame.TransformToParent(managedFrame);
			this._managedGlobalWorldPosition = new WorldPosition(base.GameEntity.GetScenePointer(), UIntPtr.Zero, this._managedGlobalFrame.origin, false);
			this._managedGlobalWorldPosition.GetGroundVec3();
			globalFrame = base.GameEntity.GetGlobalFrame();
			this._managedGlobalDirection = globalFrame.rotation.TransformToParent(managedDirection).AsVec2.Normalized();
			this._lastCachedGameEntityGlobalPosition = base.GameEntity.GetGlobalFrame().origin;
			this._managedSide = managedSide;
			this._maxUserCount = maxUserCount;
			this._arcAngle = arcAngle;
			this._queueBeginDistance = queueBeginDistance;
			this._queueRowSize = queueRowSize;
			this._costPerRow = costPerRow;
			this._baseCost = baseCost;
			this._blockUsage = blockUsage;
			this._agentSpacing = agentSpacing;
			this._zDifferenceToStopUsing = zDifferenceToStopUsing;
			this._distanceToStopUsing2d = distanceToStopUsing2d;
			this._doesManageMultipleIDs = doesManageMultipleIDs;
			this.ManagedNavigationFaceAlternateID1 = managedNavigationFaceAlternateID1;
			this.ManagedNavigationFaceAlternateID2 = managedNavigationFaceAlternateID2;
			this._maxClimberCount = maxClimberCount;
			this._maxRunnerCount = maxRunnerCount;
			this._lastUserCostPenaltyPerLadder = new ValueTuple<float, bool>[3];
			this._deactivateTimer = new Timer(0f, 0f, true);
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x000BB70A File Offset: 0x000B990A
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (!GameNetwork.IsClientOrReplay)
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x000BB724 File Offset: 0x000B9924
		private void UpdateGlobalFrameCache()
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			if (this._lastCachedGameEntityGlobalPosition != globalFrame.origin)
			{
				this._lastCachedGameEntityGlobalPosition = globalFrame.origin;
				this._managedGlobalFrame = globalFrame.TransformToParent(this._managedEntitialFrame);
				this._managedGlobalWorldPosition = new WorldPosition(base.GameEntity.GetScenePointer(), UIntPtr.Zero, this._managedGlobalFrame.origin, false);
				this._managedGlobalWorldPosition.GetGroundVec3MT();
				Vec3 vec = new Vec3(this._managedEntitialDirection, 0f, -1f);
				this._managedGlobalDirection = globalFrame.rotation.TransformToParent(vec).AsVec2.Normalized();
			}
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x000BB7E8 File Offset: 0x000B99E8
		private void OnTickParallelAux(float dt)
		{
			if (this.IsDeactivated && !this._deactivationDelayTimerElapsed && this._deactivateTimer.Check(Mission.Current.CurrentTime))
			{
				this._deactivationDelayTimerElapsed = true;
			}
			if (this._deactivationDelayTimerElapsed)
			{
				this._userAgents.Clear();
				for (int i = 0; i < this._queuedAgents.Count; i++)
				{
					if (this._queuedAgents[i] != null && this._queuedAgents[i].IsActive())
					{
						this.RemoveAgentFromQueueAtIndex(i);
					}
				}
				this._queuedAgents.Clear();
				return;
			}
			this.UpdateGlobalFrameCache();
			Vec3 groundVec = this._managedGlobalWorldPosition.GetGroundVec3();
			this._timeSinceLastUpdate += dt;
			if (this._timeSinceLastUpdate < this._updatePeriod)
			{
				return;
			}
			if (this._neighborLadderQueueManager != null && (float)this._neighborLadderQueueManager._queuedAgentCount < (float)this._queuedAgentCount * 0.4f && this._neighborLadderQueueManager.CostAddition < this.CostAddition * 0.6667f)
			{
				this.FlushQueueManager();
			}
			this._usingAgentResetTime -= this._timeSinceLastUpdate;
			this._timeSinceLastUpdate = 0f;
			this._updatePeriod = 0.2f + MBRandom.RandomFloat * 0.1f;
			StackArray.StackArray3Float stackArray3Float = default(StackArray.StackArray3Float);
			int num = 0;
			for (int j = this._userAgents.Count - 1; j >= 0; j--)
			{
				Agent agent = this._userAgents[j];
				bool flag = false;
				int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
				float num2 = (this._zDifferenceToStopUsing > 0.01f) ? ((agent.Position.z - groundVec.z) / this._zDifferenceToStopUsing) : 1.01f;
				if (!agent.IsActive())
				{
					flag = true;
				}
				else if (this._usingAgentResetTime < 0f && (num2 > 1f || (agent.Position.AsVec2 - groundVec.AsVec2).LengthSquared > this._distanceToStopUsing2d * this._distanceToStopUsing2d))
				{
					if (currentNavigationFaceId == this.ManagedNavigationFaceId || (this._doesManageMultipleIDs && (currentNavigationFaceId == this.ManagedNavigationFaceAlternateID1 || currentNavigationFaceId == this.ManagedNavigationFaceAlternateID2)))
					{
						flag = true;
					}
					else if (!this.ShouldAgentUseTheLadder(agent))
					{
						flag = true;
					}
				}
				if (flag)
				{
					HumanAIComponent humanAIComponent = this._userAgents[j].HumanAIComponent;
					if (humanAIComponent != null)
					{
						humanAIComponent.AdjustSpeedLimit(this._userAgents[j], -1f, false);
					}
					this._userAgents[j].SetIsLadderQueueUsing(false);
					this._userAgents.RemoveAt(j);
				}
				else
				{
					bool flag2 = false;
					if (currentNavigationFaceId == this.ManagedNavigationFaceId)
					{
						ref StackArray.StackArray3Float ptr = ref stackArray3Float;
						ptr[0] = ptr[0] + ((num2 < 1f) ? (1f - num2 * num2 * num2) : 0f);
						num++;
						flag2 = true;
					}
					else if (this._doesManageMultipleIDs)
					{
						if (currentNavigationFaceId == this.ManagedNavigationFaceAlternateID1)
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[1] = ptr[1] + ((num2 < 1f) ? (1f - num2 * num2 * num2) : 0f);
							num++;
							flag2 = true;
						}
						else if (currentNavigationFaceId == this.ManagedNavigationFaceAlternateID2)
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[2] = ptr[2] + ((num2 < 1f) ? (1f - num2 * num2 * num2) : 0f);
							num++;
							flag2 = true;
						}
					}
					if (!flag2)
					{
						if (this._userAgents[j].HasPathThroughNavigationFaceIdFromDirectionMT(this.ManagedNavigationFaceId, this._managedGlobalDirection))
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[0] = ptr[0] + 0.3f;
						}
						else if (this._userAgents[j].HasPathThroughNavigationFaceIdFromDirectionMT(this.ManagedNavigationFaceAlternateID1, this._managedGlobalDirection))
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[1] = ptr[1] + 0.3f;
						}
						else if (this._userAgents[j].HasPathThroughNavigationFaceIdFromDirectionMT(this.ManagedNavigationFaceAlternateID2, this._managedGlobalDirection))
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[2] = ptr[2] + 0.3f;
						}
					}
				}
			}
			if (this._neighborLadderQueueManager != null)
			{
				for (int k = this._neighborLadderQueueManager._userAgents.Count - 1; k >= 0; k--)
				{
					int currentNavigationFaceId2 = this._neighborLadderQueueManager._userAgents[k].GetCurrentNavigationFaceId();
					if (currentNavigationFaceId2 == this.ManagedNavigationFaceId)
					{
						ref StackArray.StackArray3Float ptr = ref stackArray3Float;
						ptr[0] = ptr[0] + 0.3f;
						num++;
					}
					else if (this._doesManageMultipleIDs)
					{
						if (currentNavigationFaceId2 == this.ManagedNavigationFaceAlternateID1)
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[1] = ptr[1] + 0.3f;
							num++;
						}
						else if (currentNavigationFaceId2 == this.ManagedNavigationFaceAlternateID2)
						{
							ref StackArray.StackArray3Float ptr = ref stackArray3Float;
							ptr[2] = ptr[2] + 0.3f;
							num++;
						}
					}
				}
			}
			for (int l = 0; l < 3; l++)
			{
				if (!this._lastUserCostPenaltyPerLadder[l].Item1.ApproximatelyEqualsTo(stackArray3Float[l], 1E-05f))
				{
					this._lastUserCostPenaltyPerLadder[l].Item1 = stackArray3Float[l];
					this._lastUserCostPenaltyPerLadder[l].Item2 = true;
				}
			}
			for (int m = this._queuedAgents.Count - 1; m >= 0; m--)
			{
				if (this._queuedAgents[m] != null)
				{
					if (!this.ConditionsAreMet(this._queuedAgents[m], Agent.AIScriptedFrameFlags.GoToPosition))
					{
						this.RemoveAgentFromQueueAtIndex(m);
					}
					else
					{
						float num3 = MBRandom.RandomFloat * (float)this._maxUserCount;
						if (num3 > 0.7f)
						{
							int num4;
							int num5;
							this.GetParentIndicesForQueueIndex(m, out num4, out num5);
							if (num4 >= 0 && this._queuedAgents[num4] == null && num3 > ((num5 >= 0) ? 0.85f : 0.7f))
							{
								this.MoveAgentFromQueueIndexToQueueIndex(m, num4);
							}
							else if (num5 >= 0 && this._queuedAgents[num5] == null)
							{
								this.MoveAgentFromQueueIndexToQueueIndex(m, num5);
							}
						}
					}
				}
			}
			int num6 = this._queuedAgents.Count - 1;
			while (num6 >= 0 && this._queuedAgents[num6] == null)
			{
				this._queuedAgents.RemoveAt(num6--);
			}
			AgentProximityMap.ProximityMapSearchStruct proximityMapSearchStruct = AgentProximityMap.BeginSearch(Mission.Current, groundVec.AsVec2, 30f, false);
			while (proximityMapSearchStruct.LastFoundAgent != null)
			{
				Agent lastFoundAgent = proximityMapSearchStruct.LastFoundAgent;
				if (this.ConditionsAreMet(lastFoundAgent, Agent.AIScriptedFrameFlags.None) && lastFoundAgent.Position.DistanceSquared(groundVec) < 900f && !this._queuedAgents.Contains(lastFoundAgent) && lastFoundAgent.HasPathThroughNavigationFacesIDFromDirectionMT(this.ManagedNavigationFaceId, this.ManagedNavigationFaceAlternateID1, this.ManagedNavigationFaceAlternateID2, Vec2.Zero))
				{
					if (this._neighborLadderQueueManager == null)
					{
						this.AddAgentToQueue(lastFoundAgent);
					}
					else if (!this._neighborLadderQueueManager._userAgents.Contains(lastFoundAgent))
					{
						this.AddAgentToQueue(lastFoundAgent);
					}
					else
					{
						lastFoundAgent.SetIsLadderQueueUsing(true);
						this._userAgents.Add(lastFoundAgent);
					}
				}
				AgentProximityMap.FindNext(Mission.Current, ref proximityMapSearchStruct);
			}
			int num7 = this._userAgents.Count - num;
			int num8 = Math.Min(this._maxClimberCount - num, this._maxRunnerCount - num7);
			if (!this._blockUsage && num8 > 0)
			{
				float num9 = float.MaxValue;
				int num10 = -1;
				for (int n = 0; n < this._queuedAgents.Count; n++)
				{
					if (this._queuedAgents[n] != null)
					{
						float lengthSquared = (this._queuedAgents[n].Position - groundVec).LengthSquared;
						if (lengthSquared < num9)
						{
							num9 = lengthSquared;
							num10 = n;
						}
					}
				}
				if (num10 >= 0)
				{
					this._queuedAgents[num10].SetIsLadderQueueUsing(true);
					this._userAgents.Add(this._queuedAgents[num10]);
					this._queuedAgents[num10].HumanAIComponent.AdjustSpeedLimit(this._queuedAgents[num10], 0.2f, true);
					this._usingAgentResetTime = 2f;
					this.RemoveAgentFromQueueAtIndex(num10);
				}
			}
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x000BC040 File Offset: 0x000BA240
		protected internal override void OnTickParallel(float dt)
		{
			if (this._neighborLadderQueueManager == null)
			{
				this.OnTickParallelAux(dt);
				return;
			}
			LadderQueueManager obj = (base.Id.Id < this._neighborLadderQueueManager.Id.Id) ? this : this._neighborLadderQueueManager;
			lock (obj)
			{
				this.OnTickParallelAux(dt);
			}
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x000BC0B4 File Offset: 0x000BA2B4
		protected internal override void OnTick(float dt)
		{
			if (!GameNetwork.IsClientOrReplay && !this.IsDeactivated && !this._blockUsage)
			{
				if (this.ManagedNavigationFaceId > 1 && this._lastUserCostPenaltyPerLadder[0].Item2)
				{
					this._lastUserCostPenaltyPerLadder[0].Item2 = false;
					this.CostAddition = this.GetNavigationFaceCostPerClimber(this._lastUserCostPenaltyPerLadder[0].Item1);
					Mission.Current.SetNavigationFaceCostWithIdAroundPosition(this.ManagedNavigationFaceId, this._managedGlobalWorldPosition.GetGroundVec3(), this.CostAddition);
				}
				if (this.ManagedNavigationFaceAlternateID1 > 1 && this._lastUserCostPenaltyPerLadder[1].Item2)
				{
					this._lastUserCostPenaltyPerLadder[1].Item2 = false;
					Mission.Current.SetNavigationFaceCostWithIdAroundPosition(this.ManagedNavigationFaceAlternateID1, this._managedGlobalWorldPosition.GetGroundVec3(), this.GetNavigationFaceCostPerClimber(this._lastUserCostPenaltyPerLadder[1].Item1));
				}
				if (this.ManagedNavigationFaceAlternateID2 > 1 && this._lastUserCostPenaltyPerLadder[2].Item2)
				{
					this._lastUserCostPenaltyPerLadder[2].Item2 = false;
					Mission.Current.SetNavigationFaceCostWithIdAroundPosition(this.ManagedNavigationFaceAlternateID2, this._managedGlobalWorldPosition.GetGroundVec3(), this.GetNavigationFaceCostPerClimber(this._lastUserCostPenaltyPerLadder[2].Item1));
				}
			}
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x000BC210 File Offset: 0x000BA410
		private bool ConditionsAreMet(Agent agent, Agent.AIScriptedFrameFlags flags)
		{
			return agent.IsAIControlled && agent.IsActive() && agent.Team != null && agent.Team.Side == this._managedSide && agent.MovementLockedState == AgentMovementLockedState.None && !agent.IsUsingGameObject && !agent.InteractingWithAnyGameObject() && !agent.IsDetachedFromFormation && agent.Position.z - this._managedGlobalWorldPosition.GetGroundZ() < this._zDifferenceToStopUsing && !this._userAgents.Contains(agent) && agent.GetScriptedFlags() == flags && agent.GetCurrentNavigationFaceId() != this.ManagedNavigationFaceId && (!this._doesManageMultipleIDs || (agent.GetCurrentNavigationFaceId() != this.ManagedNavigationFaceAlternateID1 && agent.GetCurrentNavigationFaceId() != this.ManagedNavigationFaceAlternateID2));
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x000BC2EB File Offset: 0x000BA4EB
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			this._userAgents.Clear();
			this.IsDeactivated = true;
			this._deactivationDelayTimerElapsed = true;
			this._queuedAgents.Clear();
			this._queuedAgentCount = 0;
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000BC320 File Offset: 0x000BA520
		private void GetParentIndicesForQueueIndex(int queueIndex, out int parentIndex1, out int parentIndex2)
		{
			parentIndex1 = -1;
			parentIndex2 = -1;
			Vec2i coordinatesForQueueIndex = this.GetCoordinatesForQueueIndex(queueIndex);
			int num = coordinatesForQueueIndex.Y - 1;
			if (num >= 0)
			{
				int num2 = MathF.Max(this.GetRowSize(num) - 1, 1);
				int num3 = MathF.Max(this.GetRowSize(coordinatesForQueueIndex.Y) - 1, 1);
				float num4 = (float)coordinatesForQueueIndex.X * (float)num2 / (float)num3;
				parentIndex1 = (int)num4;
				float num5 = MathF.Abs(num4 - (float)parentIndex1);
				if (num5 > 0.2f)
				{
					if (num5 > 0.8f)
					{
						parentIndex1++;
					}
					else
					{
						parentIndex2 = parentIndex1 + 1;
					}
				}
				parentIndex1 = this.GetQueueIndexForCoordinates(new Vec2i(parentIndex1, num));
				if (parentIndex2 >= 0)
				{
					parentIndex2 = this.GetQueueIndexForCoordinates(new Vec2i(parentIndex2, num));
				}
			}
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x000BC3D8 File Offset: 0x000BA5D8
		private float GetScoreForAddingAgentToQueueIndex(Vec3 agentPosition, int queueIndex, out int scoreOfQueueIndex)
		{
			scoreOfQueueIndex = queueIndex;
			float num = float.MinValue;
			if (this._queuedAgents.Count <= queueIndex || this._queuedAgents[queueIndex] == null)
			{
				int num2;
				int num3;
				this.GetParentIndicesForQueueIndex(queueIndex, out num2, out num3);
				if (num2 < 0 || (this._queuedAgents.Count > num2 && this._queuedAgents[num2] != null) || (num3 >= 0 && this._queuedAgents.Count > num3 && this._queuedAgents[num3] != null))
				{
					Vec2i coordinatesForQueueIndex = this.GetCoordinatesForQueueIndex(queueIndex);
					num = (float)coordinatesForQueueIndex.Y * this._queueRowSize * -3f;
					num -= (agentPosition.AsVec2 - this.GetQueuePositionForCoordinates(coordinatesForQueueIndex, -1).AsVec2).Length;
				}
				if (num2 >= 0 && (this._queuedAgents.Count <= num2 || this._queuedAgents[num2] == null))
				{
					int num4;
					float scoreForAddingAgentToQueueIndex = this.GetScoreForAddingAgentToQueueIndex(agentPosition, num2, out num4);
					if (num < scoreForAddingAgentToQueueIndex)
					{
						scoreOfQueueIndex = num4;
						num = scoreForAddingAgentToQueueIndex;
					}
				}
				if (num3 >= 0 && (this._queuedAgents.Count <= num3 || this._queuedAgents[num3] == null))
				{
					int num5;
					float scoreForAddingAgentToQueueIndex2 = this.GetScoreForAddingAgentToQueueIndex(agentPosition, num3, out num5);
					if (num < scoreForAddingAgentToQueueIndex2)
					{
						scoreOfQueueIndex = num5;
						num = scoreForAddingAgentToQueueIndex2;
					}
				}
			}
			return num;
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000BC510 File Offset: 0x000BA710
		private void AddAgentToQueue(Agent agent)
		{
			int y = this.GetCoordinatesForQueueIndex(this._queuedAgents.Count).Y;
			int rowSize = this.GetRowSize(y);
			Vec3 position = agent.Position;
			int num = -1;
			float num2 = float.MinValue;
			for (int i = 0; i < rowSize; i++)
			{
				int num3;
				float scoreForAddingAgentToQueueIndex = this.GetScoreForAddingAgentToQueueIndex(position, this.GetQueueIndexForCoordinates(new Vec2i(i, y)), out num3);
				if (scoreForAddingAgentToQueueIndex > num2)
				{
					num2 = scoreForAddingAgentToQueueIndex;
					num = num3;
				}
			}
			while (this._queuedAgents.Count <= num)
			{
				this._queuedAgents.Add(null);
			}
			this._queuedAgents[num] = agent;
			WorldPosition queuePositionForIndex = this.GetQueuePositionForIndex(num, agent.Index);
			agent.SetScriptedPosition(ref queuePositionForIndex, false, Agent.AIScriptedFrameFlags.None);
			agent.SetIsInLadderQueue(true);
			this._queuedAgentCount++;
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x000BC5DC File Offset: 0x000BA7DC
		private void RemoveAgentFromQueueAtIndex(int queueIndex)
		{
			this._queuedAgentCount--;
			if (!this._queuedAgents[queueIndex].IsUsingGameObject && (!this._queuedAgents[queueIndex].IsAIControlled || !this._queuedAgents[queueIndex].AIMoveToGameObjectIsEnabled()))
			{
				this._queuedAgents[queueIndex].DisableScriptedMovement();
				this._queuedAgents[queueIndex].SetIsInLadderQueue(false);
			}
			this._queuedAgents[queueIndex] = null;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000BC660 File Offset: 0x000BA860
		private float GetNavigationFaceCost(int rowIndex)
		{
			return this._baseCost + (float)MathF.Max(rowIndex - 1, 0) * this._costPerRow;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000BC67A File Offset: 0x000BA87A
		private float GetNavigationFaceCostPerClimber(float costPenalty)
		{
			return this._baseCost + costPenalty * this._costPerRow;
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x000BC68C File Offset: 0x000BA88C
		private void MoveAgentFromQueueIndexToQueueIndex(int fromQueueIndex, int toQueueIndex)
		{
			this._queuedAgents[toQueueIndex] = this._queuedAgents[fromQueueIndex];
			this._queuedAgents[fromQueueIndex] = null;
			WorldPosition queuePositionForIndex = this.GetQueuePositionForIndex(toQueueIndex, this._queuedAgents[toQueueIndex].Index);
			this._queuedAgents[toQueueIndex].SetScriptedPosition(ref queuePositionForIndex, false, Agent.AIScriptedFrameFlags.None);
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x000BC6EC File Offset: 0x000BA8EC
		private int GetRowSize(int rowIndex)
		{
			float num = this._arcAngle * (this._queueBeginDistance + this._queueRowSize * (float)rowIndex);
			return 1 + (int)(num / this._agentSpacing);
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x000BC71C File Offset: 0x000BA91C
		private int GetQueueIndexForCoordinates(Vec2i coordinates)
		{
			int num = coordinates.X;
			for (int i = 0; i < coordinates.Y; i++)
			{
				num += this.GetRowSize(i);
			}
			return num;
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000BC74C File Offset: 0x000BA94C
		private Vec2i GetCoordinatesForQueueIndex(int queueIndex)
		{
			Vec2i vec2i = default(Vec2i);
			for (;;)
			{
				int rowSize = this.GetRowSize(vec2i.Y);
				if (rowSize > queueIndex)
				{
					break;
				}
				queueIndex -= rowSize;
				vec2i.Y++;
			}
			vec2i.X = queueIndex;
			return vec2i;
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x000BC790 File Offset: 0x000BA990
		private WorldPosition GetQueuePositionForCoordinates(Vec2i coordinates, int randomSeed)
		{
			MatrixFrame managedGlobalFrame = this._managedGlobalFrame;
			WorldPosition managedGlobalWorldPosition = this._managedGlobalWorldPosition;
			float a = 0f;
			int rowSize = this.GetRowSize(coordinates.Y);
			if (rowSize > 1)
			{
				a = this._arcAngle * ((float)coordinates.X / (float)(rowSize - 1) - 0.5f);
			}
			managedGlobalFrame.rotation.RotateAboutForward(a);
			managedGlobalFrame.origin += managedGlobalFrame.rotation.u * (this._queueBeginDistance + this._queueRowSize * (float)coordinates.Y);
			if (randomSeed >= 0)
			{
				Random random = new Random(coordinates.X * 100000 + coordinates.Y * 10000000 + randomSeed);
				managedGlobalFrame.rotation.RotateAboutForward(random.NextFloat() * 3.1415927f * 2f);
				managedGlobalFrame.origin += managedGlobalFrame.rotation.u * random.NextFloat() * 0.3f;
			}
			managedGlobalWorldPosition.SetVec2(managedGlobalFrame.origin.AsVec2);
			return managedGlobalWorldPosition;
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000BC8B6 File Offset: 0x000BAAB6
		private WorldPosition GetQueuePositionForIndex(int queueIndex, int randomSeed)
		{
			return this.GetQueuePositionForCoordinates(this.GetCoordinatesForQueueIndex(queueIndex), randomSeed);
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000BC8C8 File Offset: 0x000BAAC8
		public void FlushQueueManager()
		{
			int num = this._queuedAgentCount / 2;
			for (int i = this._queuedAgents.Count - 1; i >= num; i--)
			{
				if (this._queuedAgents[i] != null)
				{
					this.RemoveAgentFromQueueAtIndex(i);
				}
			}
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x000BC90B File Offset: 0x000BAB0B
		public void AssignNeighborQueueManager(LadderQueueManager neighborLadderQueueManager)
		{
			this._neighborLadderQueueManager = neighborLadderQueueManager;
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x000BC914 File Offset: 0x000BAB14
		private bool IsFormationPositionOtherSideOfTheCastle(Agent agent)
		{
			UIntPtr navMesh = agent.Formation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.NavMeshVec3).GetNavMesh();
			UIntPtr navMesh2 = agent.GetWorldPosition().GetNavMesh();
			ref PathFaceRecord pathFaceRecordFromNavMeshFacePointer = base.Scene.GetPathFaceRecordFromNavMeshFacePointer(navMesh);
			PathFaceRecord pathFaceRecordFromNavMeshFacePointer2 = base.Scene.GetPathFaceRecordFromNavMeshFacePointer(navMesh2);
			return pathFaceRecordFromNavMeshFacePointer.FaceGroupIndex % 10 != pathFaceRecordFromNavMeshFacePointer2.FaceGroupIndex % 10;
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x000BC974 File Offset: 0x000BAB74
		private bool ShouldAgentUseTheLadder(Agent agent)
		{
			if (!agent.IsFormationFrameEnabled)
			{
				return agent.HasPathThroughNavigationFacesIDFromDirectionMT(this.ManagedNavigationFaceId, this.ManagedNavigationFaceAlternateID1, this.ManagedNavigationFaceAlternateID2, Vec2.Zero);
			}
			return this.IsFormationPositionOtherSideOfTheCastle(agent);
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x000BC9A3 File Offset: 0x000BABA3
		public void OnFormationFrameChanged(Agent agent, bool hasFrame, WorldPosition frame)
		{
			if (agent.IsInLadderQueue && this._queuedAgents.Contains(agent) && (!this.ConditionsAreMet(agent, Agent.AIScriptedFrameFlags.GoToPosition) || !this.ShouldAgentUseTheLadder(agent)))
			{
				this.RemoveAgentFromQueueAtIndex(this._queuedAgents.IndexOf(agent));
			}
		}

		// Token: 0x0400135A RID: 4954
		public int ManagedNavigationFaceId;

		// Token: 0x0400135B RID: 4955
		public int ManagedNavigationFaceAlternateID1;

		// Token: 0x0400135C RID: 4956
		public int ManagedNavigationFaceAlternateID2;

		// Token: 0x0400135D RID: 4957
		public float CostAddition;

		// Token: 0x0400135E RID: 4958
		private readonly List<Agent> _userAgents = new List<Agent>();

		// Token: 0x0400135F RID: 4959
		private readonly List<Agent> _queuedAgents = new List<Agent>();

		// Token: 0x04001360 RID: 4960
		private MatrixFrame _managedEntitialFrame;

		// Token: 0x04001361 RID: 4961
		private Vec2 _managedEntitialDirection;

		// Token: 0x04001362 RID: 4962
		private Vec3 _lastCachedGameEntityGlobalPosition;

		// Token: 0x04001363 RID: 4963
		private MatrixFrame _managedGlobalFrame;

		// Token: 0x04001364 RID: 4964
		private WorldPosition _managedGlobalWorldPosition;

		// Token: 0x04001365 RID: 4965
		private Vec2 _managedGlobalDirection;

		// Token: 0x04001366 RID: 4966
		private BattleSideEnum _managedSide;

		// Token: 0x04001367 RID: 4967
		private bool _blockUsage;

		// Token: 0x04001368 RID: 4968
		private int _maxUserCount;

		// Token: 0x04001369 RID: 4969
		private int _queuedAgentCount;

		// Token: 0x0400136A RID: 4970
		private float _arcAngle = 2.3561945f;

		// Token: 0x0400136B RID: 4971
		private float _queueBeginDistance = 1f;

		// Token: 0x0400136C RID: 4972
		private float _queueRowSize = 0.8f;

		// Token: 0x0400136D RID: 4973
		private float _agentSpacing = 1f;

		// Token: 0x0400136E RID: 4974
		private float _timeSinceLastUpdate;

		// Token: 0x0400136F RID: 4975
		private float _updatePeriod;

		// Token: 0x04001370 RID: 4976
		private float _usingAgentResetTime;

		// Token: 0x04001371 RID: 4977
		private float _costPerRow;

		// Token: 0x04001372 RID: 4978
		private float _baseCost;

		// Token: 0x04001373 RID: 4979
		private float _zDifferenceToStopUsing = 2f;

		// Token: 0x04001374 RID: 4980
		private float _distanceToStopUsing2d = 5f;

		// Token: 0x04001375 RID: 4981
		private bool _doesManageMultipleIDs;

		// Token: 0x04001376 RID: 4982
		private int _maxClimberCount = 18;

		// Token: 0x04001377 RID: 4983
		private int _maxRunnerCount = 6;

		// Token: 0x04001378 RID: 4984
		private Timer _deactivateTimer;

		// Token: 0x04001379 RID: 4985
		private bool _deactivationDelayTimerElapsed = true;

		// Token: 0x0400137A RID: 4986
		private LadderQueueManager _neighborLadderQueueManager;

		// Token: 0x0400137B RID: 4987
		private ValueTuple<float, bool>[] _lastUserCostPenaltyPerLadder;
	}
}
