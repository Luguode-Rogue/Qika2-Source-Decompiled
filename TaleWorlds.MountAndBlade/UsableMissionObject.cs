using System;
using System.Collections.Generic;
using NetworkMessages.FromServer;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000381 RID: 897
	public abstract class UsableMissionObject : SynchedMissionObject, IFocusable, IUsable, IVisible
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060033AC RID: 13228 RVA: 0x000D52FA File Offset: 0x000D34FA
		public virtual FocusableObjectType FocusableObjectType
		{
			get
			{
				return FocusableObjectType.Item;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060033AD RID: 13229 RVA: 0x000D52FD File Offset: 0x000D34FD
		public virtual bool IsFocusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060033AE RID: 13230 RVA: 0x000D5300 File Offset: 0x000D3500
		// (set) Token: 0x060033AF RID: 13231 RVA: 0x000D5308 File Offset: 0x000D3508
		public Agent UserAgent
		{
			get
			{
				return this._userAgent;
			}
			private set
			{
				if (this._userAgent != value)
				{
					this.PreviousUserAgent = this._userAgent;
					this._userAgent = value;
					base.SetScriptComponentToTickMT(this.GetTickRequirement());
				}
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060033B0 RID: 13232 RVA: 0x000D5332 File Offset: 0x000D3532
		// (set) Token: 0x060033B1 RID: 13233 RVA: 0x000D533A File Offset: 0x000D353A
		public Agent PreviousUserAgent { get; private set; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060033B2 RID: 13234 RVA: 0x000D5343 File Offset: 0x000D3543
		// (set) Token: 0x060033B3 RID: 13235 RVA: 0x000D534B File Offset: 0x000D354B
		public GameEntityWithWorldPosition GameEntityWithWorldPosition { get; private set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x000D5354 File Offset: 0x000D3554
		// (set) Token: 0x060033B5 RID: 13237 RVA: 0x000D535C File Offset: 0x000D355C
		public virtual Agent MovingAgent { get; private set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060033B6 RID: 13238 RVA: 0x000D5365 File Offset: 0x000D3565
		// (set) Token: 0x060033B7 RID: 13239 RVA: 0x000D536D File Offset: 0x000D356D
		public List<Agent> DefendingAgents { get; private set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060033B8 RID: 13240 RVA: 0x000D5376 File Offset: 0x000D3576
		public bool HasDefendingAgent
		{
			get
			{
				return this.DefendingAgents != null && this.GetDefendingAgentCount() > 0;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060033B9 RID: 13241 RVA: 0x000D538B File Offset: 0x000D358B
		public virtual bool DisableCombatActionsOnUse
		{
			get
			{
				return !this.IsInstantUse;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060033BA RID: 13242 RVA: 0x000D5396 File Offset: 0x000D3596
		// (set) Token: 0x060033BB RID: 13243 RVA: 0x000D539E File Offset: 0x000D359E
		public virtual bool LockUserFrames { get; set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x000D53A7 File Offset: 0x000D35A7
		// (set) Token: 0x060033BD RID: 13245 RVA: 0x000D53AF File Offset: 0x000D35AF
		public virtual bool LockUserPositions { get; set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060033BE RID: 13246 RVA: 0x000D53B8 File Offset: 0x000D35B8
		// (set) Token: 0x060033BF RID: 13247 RVA: 0x000D53C0 File Offset: 0x000D35C0
		public bool IsInstantUse { get; protected set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x000D53C9 File Offset: 0x000D35C9
		// (set) Token: 0x060033C1 RID: 13249 RVA: 0x000D53D4 File Offset: 0x000D35D4
		public bool IsDeactivated
		{
			get
			{
				return this._isDeactivated;
			}
			set
			{
				if (value != this._isDeactivated)
				{
					this._isDeactivated = value;
					if (this._isDeactivated && !GameNetwork.IsClientOrReplay)
					{
						Agent userAgent = this.UserAgent;
						if (userAgent != null)
						{
							userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						bool flag = false;
						while (this.HasAIMovingTo)
						{
							this.MovingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							flag = true;
						}
						while (this.HasDefendingAgent)
						{
							this.DefendingAgents[0].StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							flag = true;
						}
						if (flag)
						{
							base.SetScriptComponentToTick(this.GetTickRequirement());
						}
					}
				}
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x000D545C File Offset: 0x000D365C
		// (set) Token: 0x060033C3 RID: 13251 RVA: 0x000D5464 File Offset: 0x000D3664
		public bool IsDisabledForPlayers
		{
			get
			{
				return this._isDisabledForPlayers;
			}
			set
			{
				if (value != this._isDisabledForPlayers)
				{
					this._isDisabledForPlayers = value;
					if (this._isDisabledForPlayers && !GameNetwork.IsClientOrReplay && this.UserAgent != null && !this.UserAgent.IsAIControlled)
					{
						this.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x000D54B2 File Offset: 0x000D36B2
		public virtual WeakGameEntity InteractionEntity
		{
			get
			{
				return base.GameEntity;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x000D54BA File Offset: 0x000D36BA
		public bool HasAIUser
		{
			get
			{
				return this.HasUser && this.UserAgent.IsAIControlled;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x000D54D1 File Offset: 0x000D36D1
		public bool HasUser
		{
			get
			{
				return this.UserAgent != null;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x000D54DC File Offset: 0x000D36DC
		public virtual bool HasAIMovingTo
		{
			get
			{
				return this.MovingAgent != null;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060033C8 RID: 13256 RVA: 0x000D54E8 File Offset: 0x000D36E8
		// (set) Token: 0x060033C9 RID: 13257 RVA: 0x000D5504 File Offset: 0x000D3704
		public bool IsVisible
		{
			get
			{
				return base.GameEntity.IsVisibleIncludeParents();
			}
			set
			{
				base.GameEntity.SetVisibilityExcludeParents(value);
			}
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000D5520 File Offset: 0x000D3720
		protected UsableMissionObject(bool isInstantUse = false)
		{
			this._components = new List<UsableMissionObjectComponent>();
			this.IsInstantUse = isInstantUse;
			this.GameEntityWithWorldPosition = null;
			this._needsSingleThreadTickOnce = false;
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x000D555E File Offset: 0x000D375E
		public virtual void OnUserConversationStart()
		{
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x000D5560 File Offset: 0x000D3760
		public virtual void OnUserConversationEnd()
		{
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x000D5562 File Offset: 0x000D3762
		public void SetAreUserPositionsUpdatedInTheMachineTick(bool value)
		{
			this._areUserPositionsUpdatedInTheMachineTick = value;
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x000D556B File Offset: 0x000D376B
		public bool GetIsUserPositionsUpdatedInTheMachineTick()
		{
			return this._areUserPositionsUpdatedInTheMachineTick;
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x000D5573 File Offset: 0x000D3773
		public void SetIsDeactivatedSynched(bool value)
		{
			if (this.IsDeactivated != value)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetUsableMissionObjectIsDeactivated(base.Id, value));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
				this.IsDeactivated = value;
			}
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x000D55A9 File Offset: 0x000D37A9
		public void SetIsDisabledForPlayersSynched(bool value)
		{
			if (this.IsDisabledForPlayers != value)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetUsableMissionObjectIsDisabledForPlayers(base.Id, value));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
				this.IsDisabledForPlayers = value;
			}
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x000D55DF File Offset: 0x000D37DF
		public virtual bool IsDisabledForAgent(Agent agent)
		{
			return this.IsDeactivated || agent.MountAgent != null || (this.IsDisabledForPlayers && !agent.IsAIControlled) || !agent.IsAbleToUseMachine();
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x000D560C File Offset: 0x000D380C
		public void AddComponent(UsableMissionObjectComponent component)
		{
			this._components.Add(component);
			component.OnAdded(base.Scene);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x000D5632 File Offset: 0x000D3832
		public void RemoveComponent(UsableMissionObjectComponent component)
		{
			component.OnRemoved();
			this._components.Remove(component);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x000D5653 File Offset: 0x000D3853
		public T GetComponent<T>() where T : UsableMissionObjectComponent
		{
			return this._components.Find((UsableMissionObjectComponent c) => c is T) as T;
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x000D5689 File Offset: 0x000D3889
		private void CollectChildEntities()
		{
			this.CollectChildEntitiesAux(base.GameEntity);
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x000D5698 File Offset: 0x000D3898
		private void CollectChildEntitiesAux(WeakGameEntity entity)
		{
			foreach (WeakGameEntity weakGameEntity in entity.GetChildren())
			{
				this.CollectChildEntity(weakGameEntity);
				if (weakGameEntity.GetScriptCount() == 0)
				{
					this.CollectChildEntitiesAux(weakGameEntity);
				}
			}
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x000D56F8 File Offset: 0x000D38F8
		public void RefreshGameEntityWithWorldPosition()
		{
			this.GameEntityWithWorldPosition = new GameEntityWithWorldPosition(base.GameEntity);
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x000D570B File Offset: 0x000D390B
		protected virtual void CollectChildEntity(WeakGameEntity childEntity)
		{
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x000D570D File Offset: 0x000D390D
		protected virtual bool VerifyChildEntities(ref string errorMessage)
		{
			return true;
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x000D5710 File Offset: 0x000D3910
		protected internal override void OnInit()
		{
			base.OnInit();
			this.CollectChildEntities();
			this.LockUserFrames = !this.IsInstantUse;
			this.RefreshGameEntityWithWorldPosition();
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x000D5733 File Offset: 0x000D3933
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.CollectChildEntities();
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000D5744 File Offset: 0x000D3944
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnMissionReset();
			}
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x000D579C File Offset: 0x000D399C
		public virtual void OnFocusGain(Agent userAgent)
		{
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnFocusGain(userAgent);
			}
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x000D57F0 File Offset: 0x000D39F0
		public virtual void OnFocusLose(Agent userAgent)
		{
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnFocusLose(userAgent);
			}
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x000D5844 File Offset: 0x000D3A44
		public virtual TextObject GetInfoTextForBeingNotInteractable(Agent userAgent)
		{
			return TextObject.GetEmpty();
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x000D584B File Offset: 0x000D3A4B
		public virtual void SetUserForClient(Agent userAgent)
		{
			Agent userAgent2 = this.UserAgent;
			if (userAgent2 != null)
			{
				userAgent2.SetUsedGameObjectForClient(null);
			}
			this.UserAgent = userAgent;
			if (userAgent != null)
			{
				userAgent.SetUsedGameObjectForClient(this);
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000D5870 File Offset: 0x000D3A70
		public virtual void OnUse(Agent userAgent, sbyte agentBoneIndex)
		{
			if (!GameNetwork.IsClientOrReplay)
			{
				if (!userAgent.IsAIControlled && this.HasAIUser)
				{
					this.UserAgent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				if (this.IsAIMovingTo(userAgent))
				{
					Formation formation = userAgent.Formation;
					if (formation != null)
					{
						formation.Team.DetachmentManager.RemoveAgentAsMovingToDetachment(userAgent);
					}
					this.RemoveMovingAgent(userAgent);
					base.SetScriptComponentToTick(this.GetTickRequirement());
				}
				while (this.HasAIMovingTo && !this.IsInstantUse)
				{
					this.MovingAgent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
				{
					usableMissionObjectComponent.OnUse(userAgent);
				}
				this.UserAgent = userAgent;
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new UseObject(userAgent.Index, base.Id));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					return;
				}
			}
			else
			{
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
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000D59C8 File Offset: 0x000D3BC8
		public virtual void OnAIMoveToUse(Agent userAgent, IDetachment detachment)
		{
			this.AddMovingAgent(userAgent);
			Formation formation = userAgent.Formation;
			if (formation != null)
			{
				formation.Team.DetachmentManager.AddAgentAsMovingToDetachment(userAgent, detachment);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000D59FC File Offset: 0x000D3BFC
		public virtual void OnUseStopped(Agent userAgent, bool isSuccessful, int preferenceIndex)
		{
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnUseStopped(userAgent, isSuccessful);
			}
			this.UserAgent = null;
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000D5A58 File Offset: 0x000D3C58
		public virtual void OnMoveToStopped(Agent movingAgent)
		{
			Formation formation = movingAgent.Formation;
			if (formation != null)
			{
				formation.Team.DetachmentManager.RemoveAgentAsMovingToDetachment(movingAgent);
			}
			this.RemoveMovingAgent(movingAgent);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000D5A89 File Offset: 0x000D3C89
		public virtual int GetMovingAgentCount()
		{
			if (this.MovingAgent == null)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000D5A96 File Offset: 0x000D3C96
		public virtual Agent GetMovingAgentWithIndex(int index)
		{
			return this.MovingAgent;
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000D5A9E File Offset: 0x000D3C9E
		public virtual void RemoveMovingAgent(Agent movingAgent)
		{
			this.MovingAgent = null;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x000D5AA7 File Offset: 0x000D3CA7
		public virtual void AddMovingAgent(Agent movingAgent)
		{
			this.MovingAgent = movingAgent;
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000D5AB0 File Offset: 0x000D3CB0
		public void OnAIDefendBegin(Agent agent, IDetachment detachment)
		{
			this.AddDefendingAgent(agent);
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.Team.DetachmentManager.AddAgentAsDefendingToDetachment(agent, detachment);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000D5AE2 File Offset: 0x000D3CE2
		public void OnAIDefendEnd(Agent agent)
		{
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.Team.DetachmentManager.RemoveAgentAsDefendingToDetachment(agent);
			}
			this.RemoveDefendingAgent(agent);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000D5B13 File Offset: 0x000D3D13
		public void InitializeDefendingAgents()
		{
			if (this.DefendingAgents == null)
			{
				this.DefendingAgents = new List<Agent>();
			}
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x000D5B28 File Offset: 0x000D3D28
		public int GetDefendingAgentCount()
		{
			return this.DefendingAgents.Count;
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x000D5B35 File Offset: 0x000D3D35
		public void AddDefendingAgent(Agent agent)
		{
			this.DefendingAgents.Add(agent);
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x000D5B43 File Offset: 0x000D3D43
		public void RemoveDefendingAgent(Agent agent)
		{
			this.DefendingAgents.Remove(agent);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000D5B52 File Offset: 0x000D3D52
		public bool IsAgentDefending(Agent agent)
		{
			return this.DefendingAgents.Contains(agent);
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000D5B60 File Offset: 0x000D3D60
		public virtual void SimulateTick(float dt)
		{
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000D5B64 File Offset: 0x000D3D64
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (this.HasUser || this.HasAIMovingTo)
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel2;
			}
			if (this.HasDefendingAgent)
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick;
			}
			using (List<UsableMissionObjectComponent>.Enumerator enumerator = this._components.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsOnTickRequired())
					{
						return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick;
					}
				}
			}
			return base.GetTickRequirement();
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000D5BF8 File Offset: 0x000D3DF8
		protected internal override void OnTickParallel2(float dt)
		{
			for (int i = this.GetMovingAgentCount() - 1; i >= 0; i--)
			{
				if (!this.GetMovingAgentWithIndex(i).IsActive())
				{
					this._needsSingleThreadTickOnce = true;
				}
			}
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x000D5C30 File Offset: 0x000D3E30
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnTick(dt);
			}
			if (!this._areUserPositionsUpdatedInTheMachineTick && this.HasUser && this.HasUserPositionsChanged(this.UserAgent))
			{
				if (this.LockUserFrames)
				{
					WorldFrame userFrameForAgent = this.GetUserFrameForAgent(this.UserAgent);
					Agent userAgent = this.UserAgent;
					Vec2 asVec = userFrameForAgent.Origin.AsVec2;
					userAgent.SetTargetPositionAndDirection(asVec, userFrameForAgent.Rotation.f);
				}
				else if (this.LockUserPositions)
				{
					this.UserAgent.SetTargetPosition(this.GetUserFrameForAgent(this.UserAgent).Origin.AsVec2);
				}
			}
			if (this._needsSingleThreadTickOnce)
			{
				this._needsSingleThreadTickOnce = false;
				for (int i = this.GetMovingAgentCount() - 1; i >= 0; i--)
				{
					Agent movingAgentWithIndex = this.GetMovingAgentWithIndex(i);
					if (!movingAgentWithIndex.IsActive())
					{
						Formation formation = movingAgentWithIndex.Formation;
						if (formation != null)
						{
							formation.Team.DetachmentManager.RemoveAgentAsMovingToDetachment(movingAgentWithIndex);
						}
						this.RemoveMovingAgent(movingAgentWithIndex);
						base.SetScriptComponentToTick(this.GetTickRequirement());
					}
				}
			}
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000D5D7C File Offset: 0x000D3F7C
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnEditorTick(dt);
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000D5DD4 File Offset: 0x000D3FD4
		protected internal override void OnEditorValidate()
		{
			base.OnEditorValidate();
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnEditorValidate();
			}
			string message = null;
			if (!this.VerifyChildEntities(ref message))
			{
				MBDebug.ShowWarning(message);
			}
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x000D5E3C File Offset: 0x000D403C
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnRemoved();
			}
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x000D5E94 File Offset: 0x000D4094
		public virtual WorldFrame GetUserFrameForAgent(Agent agent)
		{
			return this.GameEntityWithWorldPosition.WorldFrame;
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000D5EA4 File Offset: 0x000D40A4
		public override string ToString()
		{
			string text = base.GetType() + " with Components:";
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				text = string.Concat(new object[]
				{
					text,
					"[",
					usableMissionObjectComponent,
					"]"
				});
			}
			return text;
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000D5F28 File Offset: 0x000D4128
		public virtual bool IsAIMovingTo(Agent agent)
		{
			return this.MovingAgent == agent;
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000D5F34 File Offset: 0x000D4134
		public virtual bool HasUserPositionsChanged(Agent agent)
		{
			return base.GameEntity.GetHasFrameChanged();
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000D5F50 File Offset: 0x000D4150
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteBoolToPacket(this.IsDeactivated);
			GameNetworkMessage.WriteBoolToPacket(this.IsDisabledForPlayers);
			GameNetworkMessage.WriteBoolToPacket(this.UserAgent != null);
			if (this.UserAgent != null)
			{
				GameNetworkMessage.WriteAgentIndexToPacket(this.UserAgent.Index);
			}
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000D5F9F File Offset: 0x000D419F
		public virtual bool IsUsableByAgent(Agent userAgent)
		{
			return true;
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000D5FA2 File Offset: 0x000D41A2
		public void SetCustomLocalFrame(in MatrixFrame customLocalFrame)
		{
			this.GameEntityWithWorldPosition.SetCustomLocalFrame(customLocalFrame);
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000D5FB0 File Offset: 0x000D41B0
		public override void OnEndMission()
		{
			this.UserAgent = null;
			for (int i = this.GetMovingAgentCount() - 1; i >= 0; i--)
			{
				this.RemoveMovingAgent(this.GetMovingAgentWithIndex(i));
			}
			if (this.HasDefendingAgent)
			{
				for (int j = this.GetDefendingAgentCount() - 1; j >= 0; j--)
				{
					this.DefendingAgents.RemoveAt(j);
				}
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000D6018 File Offset: 0x000D4218
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			UsableMissionObject.UsableMissionObjectRecord usableMissionObjectRecord = (UsableMissionObject.UsableMissionObjectRecord)synchedMissionObjectReadableRecord.Item2;
			this.IsDeactivated = usableMissionObjectRecord.IsDeactivated;
			this.IsDisabledForPlayers = usableMissionObjectRecord.IsDisabledForPlayers;
			if (usableMissionObjectRecord.IsUserAgentExists)
			{
				Agent agentFromIndex = Mission.MissionNetworkHelper.GetAgentFromIndex(usableMissionObjectRecord.AgentIndex, false);
				if (agentFromIndex != null)
				{
					this.SetUserForClient(agentFromIndex);
				}
			}
		}

		// Token: 0x06003400 RID: 13312
		public abstract TextObject GetDescriptionText(WeakGameEntity gameEntity);

		// Token: 0x040015D4 RID: 5588
		private Agent _userAgent;

		// Token: 0x040015D9 RID: 5593
		private bool _areUserPositionsUpdatedInTheMachineTick;

		// Token: 0x040015DA RID: 5594
		private readonly List<UsableMissionObjectComponent> _components;

		// Token: 0x040015DB RID: 5595
		[EditableScriptComponentVariable(false, "")]
		public TextObject DescriptionMessage = TextObject.GetEmpty();

		// Token: 0x040015DC RID: 5596
		[EditableScriptComponentVariable(false, "")]
		public TextObject ActionMessage = TextObject.GetEmpty();

		// Token: 0x040015DD RID: 5597
		private bool _needsSingleThreadTickOnce;

		// Token: 0x040015E1 RID: 5601
		private bool _isDeactivated;

		// Token: 0x040015E2 RID: 5602
		private bool _isDisabledForPlayers;

		// Token: 0x0200065D RID: 1629
		[DefineSynchedMissionObjectType(typeof(UsableMissionObject))]
		public struct UsableMissionObjectRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000AD8 RID: 2776
			// (get) Token: 0x060040D9 RID: 16601 RVA: 0x000FB24F File Offset: 0x000F944F
			// (set) Token: 0x060040DA RID: 16602 RVA: 0x000FB257 File Offset: 0x000F9457
			public bool IsDeactivated { get; private set; }

			// Token: 0x17000AD9 RID: 2777
			// (get) Token: 0x060040DB RID: 16603 RVA: 0x000FB260 File Offset: 0x000F9460
			// (set) Token: 0x060040DC RID: 16604 RVA: 0x000FB268 File Offset: 0x000F9468
			public bool IsDisabledForPlayers { get; private set; }

			// Token: 0x17000ADA RID: 2778
			// (get) Token: 0x060040DD RID: 16605 RVA: 0x000FB271 File Offset: 0x000F9471
			// (set) Token: 0x060040DE RID: 16606 RVA: 0x000FB279 File Offset: 0x000F9479
			public bool IsUserAgentExists { get; private set; }

			// Token: 0x17000ADB RID: 2779
			// (get) Token: 0x060040DF RID: 16607 RVA: 0x000FB282 File Offset: 0x000F9482
			// (set) Token: 0x060040E0 RID: 16608 RVA: 0x000FB28A File Offset: 0x000F948A
			public int AgentIndex { get; private set; }

			// Token: 0x060040E1 RID: 16609 RVA: 0x000FB293 File Offset: 0x000F9493
			public UsableMissionObjectRecord(bool isDeactivated, bool isDisabledForPlayers, bool isUserAgentExists, int agentIndex)
			{
				this.IsDeactivated = isDeactivated;
				this.IsDisabledForPlayers = isDisabledForPlayers;
				this.IsUserAgentExists = isUserAgentExists;
				this.AgentIndex = agentIndex;
			}

			// Token: 0x060040E2 RID: 16610 RVA: 0x000FB2B2 File Offset: 0x000F94B2
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.IsDeactivated = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				this.IsDisabledForPlayers = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				this.IsUserAgentExists = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				if (this.IsUserAgentExists)
				{
					this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref bufferReadValid);
				}
				return bufferReadValid;
			}
		}
	}
}
