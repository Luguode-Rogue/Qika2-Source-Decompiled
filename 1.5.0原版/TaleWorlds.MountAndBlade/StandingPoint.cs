using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200035B RID: 859
	public class StandingPoint : UsableMissionObject
	{
		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06003182 RID: 12674 RVA: 0x000C9C60 File Offset: 0x000C7E60
		public virtual Agent.AIScriptedFrameFlags DisableScriptedFrameFlags
		{
			get
			{
				return Agent.AIScriptedFrameFlags.None;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06003183 RID: 12675 RVA: 0x000C9C63 File Offset: 0x000C7E63
		public override bool DisableCombatActionsOnUse
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06003184 RID: 12676 RVA: 0x000C9C66 File Offset: 0x000C7E66
		// (set) Token: 0x06003185 RID: 12677 RVA: 0x000C9C6E File Offset: 0x000C7E6E
		[EditableScriptComponentVariable(false, "")]
		public Agent FavoredUser { get; set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x000C9C77 File Offset: 0x000C7E77
		public virtual bool PlayerStopsUsingWhenInteractsWithOther
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06003187 RID: 12679 RVA: 0x000C9C7A File Offset: 0x000C7E7A
		public bool UseOwnPositionInsteadOfWorldPosition
		{
			get
			{
				return this._useOwnPositionInsteadOfWorldPosition;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x000C9C82 File Offset: 0x000C7E82
		public float CustomPlayerInteractionDistance
		{
			get
			{
				return this._customPlayerInteractionDistance;
			}
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x000C9C8C File Offset: 0x000C7E8C
		protected internal override void OnInit()
		{
			base.OnInit();
			this._cachedAgentDistances = new Dictionary<Agent, StandingPoint.AgentDistanceCache>();
			bool flag = base.GameEntity.HasTag("attacker");
			bool flag2 = base.GameEntity.HasTag("defender");
			if (flag && !flag2)
			{
				this.StandingPointSide = BattleSideEnum.Attacker;
			}
			else if (!flag && flag2)
			{
				this.StandingPointSide = BattleSideEnum.Defender;
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600318A RID: 12682 RVA: 0x000C9CFC File Offset: 0x000C7EFC
		public void OnParentMachinePhysicsStateChanged()
		{
			base.GameEntityWithWorldPosition.InvalidateWorldPosition();
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x000C9D09 File Offset: 0x000C7F09
		public override bool IsDisabledForAgent(Agent agent)
		{
			return base.IsDisabledForAgent(agent) || (this.StandingPointSide != BattleSideEnum.None && agent.IsAIControlled && agent.Team != null && agent.Team.Side != this.StandingPointSide);
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x000C9D47 File Offset: 0x000C7F47
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (!GameNetwork.IsClientOrReplay && base.HasUser)
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel3;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x000C9D6C File Offset: 0x000C7F6C
		private void TickAux(bool isParallel)
		{
			if (!GameNetwork.IsClientOrReplay && base.HasUser)
			{
				if (!base.UserAgent.IsActive() || this.DoesActionTypeStopUsingGameObject(MBAnimation.GetActionType(base.UserAgent.GetCurrentAction(0))))
				{
					if (isParallel)
					{
						this._needsSingleThreadTickOnce = true;
						return;
					}
					Agent userAgent = base.UserAgent;
					Agent.StopUsingGameObjectFlags stopUsingGameObjectFlags = Agent.StopUsingGameObjectFlags.None;
					if (this._autoAttachOnUsingStopped)
					{
						stopUsingGameObjectFlags |= Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject;
					}
					userAgent.StopUsingGameObject(false, stopUsingGameObjectFlags);
					Action<Agent, bool> onUsingStoppedAction = this._onUsingStoppedAction;
					if (onUsingStoppedAction == null)
					{
						return;
					}
					onUsingStoppedAction(userAgent, true);
					return;
				}
				else if (this.AutoSheathWeapons)
				{
					if (base.UserAgent.GetPrimaryWieldedItemIndex() != EquipmentIndex.None)
					{
						if (isParallel)
						{
							this._needsSingleThreadTickOnce = true;
						}
						else
						{
							base.UserAgent.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.Instant);
						}
					}
					if (base.UserAgent.GetOffhandWieldedItemIndex() != EquipmentIndex.None)
					{
						if (isParallel)
						{
							this._needsSingleThreadTickOnce = true;
							return;
						}
						base.UserAgent.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.Instant);
						return;
					}
				}
				else if (this.AutoWieldWeapons && base.UserAgent.Equipment.HasAnyWeapon() && base.UserAgent.GetPrimaryWieldedItemIndex() == EquipmentIndex.None && base.UserAgent.GetOffhandWieldedItemIndex() == EquipmentIndex.None)
				{
					if (isParallel)
					{
						this._needsSingleThreadTickOnce = true;
						return;
					}
					base.UserAgent.WieldInitialWeapons(Agent.WeaponWieldActionType.Instant, Equipment.InitialWeaponEquipPreference.Any);
				}
			}
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x000C9E93 File Offset: 0x000C8093
		protected internal override void OnTickParallel3(float dt)
		{
			this.TickAux(true);
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x000C9E9C File Offset: 0x000C809C
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._needsSingleThreadTickOnce)
			{
				this._needsSingleThreadTickOnce = false;
				this.TickAux(false);
			}
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x000C9EBB File Offset: 0x000C80BB
		protected virtual bool DoesActionTypeStopUsingGameObject(Agent.ActionCodeType actionType)
		{
			return actionType == Agent.ActionCodeType.Jump || actionType == Agent.ActionCodeType.Kick || actionType == Agent.ActionCodeType.WeaponBash;
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x000C9ED0 File Offset: 0x000C80D0
		public override void OnUse(Agent userAgent, sbyte agentBoneIndex)
		{
			if (!this._autoAttachOnUsingStopped && this.MovingAgent != null)
			{
				Agent movingAgent = this.MovingAgent;
				movingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
				Action<Agent, bool> onUsingStoppedAction = this._onUsingStoppedAction;
				if (onUsingStoppedAction != null)
				{
					onUsingStoppedAction(movingAgent, false);
				}
			}
			base.OnUse(userAgent, agentBoneIndex);
			if (this.LockUserFrames)
			{
				WorldFrame userFrameForAgent = this.GetUserFrameForAgent(userAgent);
				Vec2 asVec = userFrameForAgent.Origin.AsVec2;
				userAgent.SetTargetPositionAndDirection(asVec, userFrameForAgent.Rotation.f);
				return;
			}
			if (this.LockUserPositions)
			{
				userAgent.SetTargetPosition(this.GetUserFrameForAgent(userAgent).Origin.AsVec2);
			}
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x000C9F6B File Offset: 0x000C816B
		public override void OnUseStopped(Agent userAgent, bool isSuccessful, int preferenceIndex)
		{
			base.OnUseStopped(userAgent, isSuccessful, preferenceIndex);
			if (this.LockUserFrames || this.LockUserPositions)
			{
				userAgent.ClearTargetFrame();
			}
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x000C9F8C File Offset: 0x000C818C
		public override WorldFrame GetUserFrameForAgent(Agent agent)
		{
			if (!Mission.Current.IsTeleportingAgents && !this.TranslateUser)
			{
				return agent.GetWorldFrame();
			}
			if (!Mission.Current.IsTeleportingAgents && (this.LockUserFrames || this.LockUserPositions))
			{
				return base.GetUserFrameForAgent(agent);
			}
			WorldFrame userFrameForAgent = base.GetUserFrameForAgent(agent);
			MatrixFrame lookFrame = agent.LookFrame;
			Vec2 v = (lookFrame.origin.AsVec2 - userFrameForAgent.Origin.AsVec2).Normalized();
			Vec2 vec = userFrameForAgent.Origin.AsVec2 + agent.GetInteractionDistanceToUsable(this) * 0.5f * v;
			Mat3 rotation = lookFrame.rotation;
			userFrameForAgent.Origin.SetVec2(vec);
			userFrameForAgent.Rotation = rotation;
			return userFrameForAgent;
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x000CA052 File Offset: 0x000C8252
		public virtual bool HasAlternative()
		{
			return false;
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x000CA058 File Offset: 0x000C8258
		public virtual float GetUsageScoreForAgent(Agent agent)
		{
			WorldPosition origin = this.GetUserFrameForAgent(agent).Origin;
			WorldPosition worldPosition = agent.GetWorldPosition();
			float pathDistance = this.GetPathDistance(agent, ref origin, ref worldPosition);
			float num = (pathDistance < 0f) ? float.MinValue : (-pathDistance);
			if (agent == this.FavoredUser)
			{
				num *= 0.5f;
			}
			return num;
		}

		// Token: 0x06003196 RID: 12694 RVA: 0x000CA0AC File Offset: 0x000C82AC
		public virtual float GetUsageScoreForAgent(ValueTuple<Agent, float> agentPair)
		{
			float item = agentPair.Item2;
			float num = (item < 0f) ? float.MinValue : (-item);
			if (agentPair.Item1 == this.FavoredUser)
			{
				num *= 0.5f;
			}
			return num;
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000CA0E9 File Offset: 0x000C82E9
		public void SetupOnUsingStoppedBehavior(bool autoAttach, Action<Agent, bool> action)
		{
			this._autoAttachOnUsingStopped = autoAttach;
			this._onUsingStoppedAction = action;
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x000CA0FC File Offset: 0x000C82FC
		private float GetPathDistance(Agent agent, ref WorldPosition userPosition, ref WorldPosition agentPosition)
		{
			StandingPoint.AgentDistanceCache agentDistanceCache;
			float num;
			if (this._cachedAgentDistances.TryGetValue(agent, out agentDistanceCache))
			{
				if (agentDistanceCache.AgentPosition.DistanceSquared(agentPosition.AsVec2) < 1f && agentDistanceCache.StandingPointPosition.DistanceSquared(userPosition.AsVec2) < 1f)
				{
					num = agentDistanceCache.PathDistance;
				}
				else
				{
					if (!Mission.Current.Scene.GetPathDistanceBetweenPositions(ref userPosition, ref agentPosition, agent.Monster.BodyCapsuleRadius, out num))
					{
						num = float.MaxValue;
					}
					agentDistanceCache = new StandingPoint.AgentDistanceCache
					{
						AgentPosition = agentPosition.AsVec2,
						StandingPointPosition = userPosition.AsVec2,
						PathDistance = num
					};
					this._cachedAgentDistances[agent] = agentDistanceCache;
				}
			}
			else
			{
				if (!Mission.Current.Scene.GetPathDistanceBetweenPositions(ref userPosition, ref agentPosition, agent.Monster.BodyCapsuleRadius, out num))
				{
					num = float.MaxValue;
				}
				agentDistanceCache = new StandingPoint.AgentDistanceCache
				{
					AgentPosition = agentPosition.AsVec2,
					StandingPointPosition = userPosition.AsVec2,
					PathDistance = num
				};
				this._cachedAgentDistances[agent] = agentDistanceCache;
			}
			return num;
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x000CA21B File Offset: 0x000C841B
		public override void OnEndMission()
		{
			base.OnEndMission();
			this.FavoredUser = null;
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000CA22A File Offset: 0x000C842A
		protected internal virtual bool IsUsableBySide(BattleSideEnum side)
		{
			return !base.IsDeactivated && (base.IsInstantUse || !base.HasUser) && (this.StandingPointSide == BattleSideEnum.None || side == this.StandingPointSide);
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000CA25A File Offset: 0x000C845A
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return null;
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x000CA260 File Offset: 0x000C8460
		public override bool IsUsableByAgent(Agent userAgent)
		{
			switch (this._validControllerType)
			{
			case StandingPoint.ValidControllerType.None:
				return false;
			case StandingPoint.ValidControllerType.PlayerOnly:
				return userAgent.IsPlayerControlled;
			case StandingPoint.ValidControllerType.AIOnly:
				return userAgent.IsAIControlled;
			case StandingPoint.ValidControllerType.PlayerOrAI:
				return true;
			default:
				return true;
			}
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x000CA29F File Offset: 0x000C849F
		public void SetUsableByAIOnly()
		{
			this._validControllerType = StandingPoint.ValidControllerType.AIOnly;
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x000CA2A8 File Offset: 0x000C84A8
		public void SetUsableByPlayerOnly()
		{
			this._validControllerType = StandingPoint.ValidControllerType.PlayerOnly;
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x000CA2B1 File Offset: 0x000C84B1
		public void SetUsableByPlayerOrAI()
		{
			this._validControllerType = StandingPoint.ValidControllerType.PlayerOrAI;
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000CA2BA File Offset: 0x000C84BA
		public StandingPoint() : base(false)
		{
		}

		// Token: 0x040014C6 RID: 5318
		public bool AutoSheathWeapons = true;

		// Token: 0x040014C7 RID: 5319
		public bool AutoEquipWeaponsOnUseStopped;

		// Token: 0x040014C8 RID: 5320
		private bool _autoAttachOnUsingStopped = true;

		// Token: 0x040014C9 RID: 5321
		private Action<Agent, bool> _onUsingStoppedAction;

		// Token: 0x040014CA RID: 5322
		public bool AutoWieldWeapons;

		// Token: 0x040014CB RID: 5323
		public readonly bool TranslateUser = true;

		// Token: 0x040014CC RID: 5324
		public bool HasRecentlyBeenRechecked;

		// Token: 0x040014CE RID: 5326
		private Dictionary<Agent, StandingPoint.AgentDistanceCache> _cachedAgentDistances;

		// Token: 0x040014CF RID: 5327
		[EditableScriptComponentVariable(true, "")]
		private bool _useOwnPositionInsteadOfWorldPosition;

		// Token: 0x040014D0 RID: 5328
		[EditableScriptComponentVariable(true, "")]
		private float _customPlayerInteractionDistance;

		// Token: 0x040014D1 RID: 5329
		private bool _needsSingleThreadTickOnce;

		// Token: 0x040014D2 RID: 5330
		private StandingPoint.ValidControllerType _validControllerType = StandingPoint.ValidControllerType.PlayerOrAI;

		// Token: 0x040014D3 RID: 5331
		protected BattleSideEnum StandingPointSide = BattleSideEnum.None;

		// Token: 0x02000642 RID: 1602
		public struct StackArray8StandingPoint
		{
			// Token: 0x17000AD6 RID: 2774
			public StandingPoint this[int index]
			{
				get
				{
					switch (index)
					{
					case 0:
						return this._element0;
					case 1:
						return this._element1;
					case 2:
						return this._element2;
					case 3:
						return this._element3;
					case 4:
						return this._element4;
					case 5:
						return this._element5;
					case 6:
						return this._element6;
					case 7:
						return this._element7;
					default:
						return null;
					}
				}
				set
				{
					switch (index)
					{
					case 0:
						this._element0 = value;
						return;
					case 1:
						this._element1 = value;
						return;
					case 2:
						this._element2 = value;
						return;
					case 3:
						this._element3 = value;
						return;
					case 4:
						this._element4 = value;
						return;
					case 5:
						this._element5 = value;
						return;
					case 6:
						this._element6 = value;
						return;
					case 7:
						this._element7 = value;
						return;
					default:
						return;
					}
				}
			}

			// Token: 0x0400212D RID: 8493
			private StandingPoint _element0;

			// Token: 0x0400212E RID: 8494
			private StandingPoint _element1;

			// Token: 0x0400212F RID: 8495
			private StandingPoint _element2;

			// Token: 0x04002130 RID: 8496
			private StandingPoint _element3;

			// Token: 0x04002131 RID: 8497
			private StandingPoint _element4;

			// Token: 0x04002132 RID: 8498
			private StandingPoint _element5;

			// Token: 0x04002133 RID: 8499
			private StandingPoint _element6;

			// Token: 0x04002134 RID: 8500
			private StandingPoint _element7;

			// Token: 0x04002135 RID: 8501
			public const int Length = 8;
		}

		// Token: 0x02000643 RID: 1603
		private struct AgentDistanceCache
		{
			// Token: 0x04002136 RID: 8502
			public Vec2 AgentPosition;

			// Token: 0x04002137 RID: 8503
			public Vec2 StandingPointPosition;

			// Token: 0x04002138 RID: 8504
			public float PathDistance;
		}

		// Token: 0x02000644 RID: 1604
		private enum ValidControllerType
		{
			// Token: 0x0400213A RID: 8506
			None,
			// Token: 0x0400213B RID: 8507
			PlayerOnly,
			// Token: 0x0400213C RID: 8508
			AIOnly,
			// Token: 0x0400213D RID: 8509
			PlayerOrAI
		}
	}
}
