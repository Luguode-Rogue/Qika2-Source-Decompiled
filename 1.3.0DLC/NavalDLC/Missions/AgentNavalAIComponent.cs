using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x02000080 RID: 128
	public class AgentNavalAIComponent : AgentComponent
	{
		// Token: 0x06000917 RID: 2327 RVA: 0x0003F764 File Offset: 0x0003D964
		public AgentNavalAIComponent(Agent agent) : base(agent)
		{
			this._tauntTimer = 0f;
			this._barkTimer = 0f;
			this._checkBridgesAndTargetingAgentTimer = 0f;
			this._tauntDelay = 0f;
			this._barkDelay = 0f;
			this._tauntDelayTimer = 0f;
			this._barkDelayTimer = 0f;
			this._tauntFired = false;
			this._barkFired = false;
			this._isConnectedToEnemyWithoutBridges = false;
			this._currentActionIndexCache = ActionIndexCache.act_none;
			this._agentNavalComponent = this.Agent.GetComponent<AgentNavalComponent>();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0003F81D File Offset: 0x0003DA1D
		public bool UnderMeleeAttack(float timeLimit = 1f)
		{
			return Mission.Current.CurrentTime - this.Agent.LastRecievedMeleeHitTime < timeLimit;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0003F838 File Offset: 0x0003DA38
		public bool UnderRangedAttack(float timeLimit = 1f)
		{
			return Mission.Current.CurrentTime - this.Agent.LastRecievedMeleeHitTime < timeLimit;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0003F853 File Offset: 0x0003DA53
		public bool RangeAttacking(float timeLimit = 1f)
		{
			return Mission.Current.CurrentTime - this.Agent.LastRangedHitTime < timeLimit;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0003F86E File Offset: 0x0003DA6E
		public bool MeleeAttacking(float timeLimit = 1f)
		{
			return Mission.Current.CurrentTime - this.Agent.LastMeleeHitTime < timeLimit;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0003F88C File Offset: 0x0003DA8C
		private bool DecideBoardingTaunts()
		{
			bool result = false;
			float morale = this.Agent.GetMorale();
			if (!this.Agent.IsUsingGameObject && morale > 70f && this._agentNavalComponent.SteppedShip != null)
			{
				float randomFloat = MBRandom.RandomFloat;
				if (this._isConnectedToEnemyWithoutBridges)
				{
					if (randomFloat < 0.33f)
					{
						this.TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts.Invite, 0.1f + MBRandom.RandomFloat * 1.5f, 0.1f, false);
					}
					else if (randomFloat < 0.66f)
					{
						this.TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts.Invite2, 0.1f + MBRandom.RandomFloat * 1.5f, 0.1f, false);
					}
					else
					{
						this.TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts.Point, 0.1f + MBRandom.RandomFloat * 1.5f, 0.1f, false);
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0003F950 File Offset: 0x0003DB50
		private bool DecideTaunt()
		{
			bool result = false;
			if (this.Agent.IsAIControlled)
			{
				result = this.DecideBoardingTaunts();
			}
			return result;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0003F974 File Offset: 0x0003DB74
		public override void OnTickParallel(float dt)
		{
			this._tauntTimer += dt;
			this._tauntDelayTimer += dt;
			if (this._tauntTimer >= this._tauntCooldown)
			{
				this.DecideTaunt();
				this._tauntTimer = 0f;
			}
			this.ExecuteTaunt();
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0003F9C4 File Offset: 0x0003DBC4
		public override void OnTick(float dt)
		{
			if (this._jumpOffDecisionType != AgentNavalAIComponent.AgentJumpOffDecisionType.None && this._agentNavalComponent.SteppedShip == null && (this.Agent.IsOnLand() || this.Agent.IsInWater()))
			{
				if (this.Agent.HumanAIComponent.GetCurrentlyMovingGameObject() != null)
				{
					AgentNavalAIComponent.AgentJumpOffDecisionType jumpOffDecisionType = this._jumpOffDecisionType;
					if (jumpOffDecisionType != AgentNavalAIComponent.AgentJumpOffDecisionType.MovingWithoutDetachment)
					{
						if (jumpOffDecisionType != AgentNavalAIComponent.AgentJumpOffDecisionType.MovingWithDetachment)
						{
							Debug.FailedAssert("Invalid AgentJumpOffDecisionType state while moving to the machine.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\AgentNavalAIComponent.cs", "OnTick", 182);
						}
						else if (this.Agent.Detachment != null)
						{
							this.Agent.TryAttachToFormation();
						}
					}
					else
					{
						this.Agent.AIMoveToGameObjectDisable();
					}
				}
				this._jumpOffDecisionType = AgentNavalAIComponent.AgentJumpOffDecisionType.None;
			}
			if (this.Agent.IsAIControlled && !this._agentNavalComponent.IsJumpingOffOnCooldown && this._agentNavalComponent.SteppedShip != null && this._agentNavalComponent.SteppedShip.BeingAbandoned && !this.Agent.IsUsingGameObject && this.Agent.HumanAIComponent.GetCurrentlyMovingGameObject() == null && this.Agent.IsOnLand())
			{
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._agentNavalComponent.SteppedShip.AttachmentPointMachines)
				{
					if (!shipAttachmentPointMachine.IsDisabledForAI && !shipAttachmentPointMachine.PilotStandingPoint.HasAIMovingTo && shipAttachmentPointMachine.PilotAgent == null && shipAttachmentPointMachine.CurrentAttachment == null)
					{
						if (this.Agent.Formation == null)
						{
							this.Agent.AIMoveToGameObjectEnable(shipAttachmentPointMachine.PilotStandingPoint, shipAttachmentPointMachine, Agent.AIScriptedFrameFlags.NoAttack);
							this._jumpOffDecisionType = AgentNavalAIComponent.AgentJumpOffDecisionType.MovingWithoutDetachment;
							break;
						}
						if (this.Agent.Formation == this._agentNavalComponent.SteppedShip.Formation)
						{
							if (this.Agent.Detachment != null)
							{
								this.Agent.TryAttachToFormation();
							}
							shipAttachmentPointMachine.AddAgentAtSlotIndex(this.Agent, 0);
							this._jumpOffDecisionType = AgentNavalAIComponent.AgentJumpOffDecisionType.MovingWithDetachment;
							break;
						}
						break;
					}
				}
			}
			if (this._shouldTrySwimmingToShore && this._agentNavalComponent.SteppedShip == null)
			{
				if (!this.Agent.GetScriptedFlags().HasAnyFlag(Agent.AIScriptedFrameFlags.GoToPosition) && this.Agent.IsInWater())
				{
					WorldPosition worldPosition = (this._targetFrameForSwimmingToShore.origin + this._targetFrameForSwimmingToShore.rotation.f * 1f).ToWorldPosition();
					this.Agent.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.None);
				}
				else if (this.Agent.GetScriptedFlags().HasAnyFlag(Agent.AIScriptedFrameFlags.GoToPosition) && this.Agent.IsOnLand())
				{
					this.Agent.DisableScriptedMovement();
				}
			}
			this._barkTimer += dt;
			this._barkDelayTimer += dt;
			this._checkBridgesAndTargetingAgentTimer += dt;
			this.ExecuteBark();
			if (this._checkBridgesAndTargetingAgentTimer >= 3f)
			{
				this._isConnectedToEnemyWithoutBridges = (this._agentNavalComponent.SteppedShip != null && this._agentNavalComponent.SteppedShip.GetIsConnectedToEnemyWithoutBridges());
				this._checkBridgesAndTargetingAgentTimer = 0f;
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0003FCF0 File Offset: 0x0003DEF0
		private void ExecuteTaunt()
		{
			if (this._tauntFired && this._tauntDelayTimer >= this._tauntDelay)
			{
				this.Agent.SetActionChannel(1, this._currentActionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				this._tauntDelayTimer = 0f;
				this._tauntFired = false;
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0003FD5C File Offset: 0x0003DF5C
		private void ExecuteBark()
		{
			if (this._barkFired && this._barkDelayTimer >= this._barkDelay)
			{
				this.Agent.MakeVoice(this._currentVoiceType, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				this._barkDelayTimer = 0f;
				this._barkFired = false;
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0003FD98 File Offset: 0x0003DF98
		public void TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts navalTaunt, float delay, float chanceToTrigger = 1f, bool makeTimerZeroIfSuccessful = false)
		{
			if (chanceToTrigger >= MBRandom.RandomFloat && !this.Agent.IsInBeingStruckAction && this.Agent.IsOnLand() && (makeTimerZeroIfSuccessful || (this._tauntTimer >= this._tauntCooldown && !this._tauntFired)) && !this.UnderMeleeAttack(1f) && !this.UnderRangedAttack(1f) && !this.RangeAttacking(1f) && !this.MeleeAttacking(1f))
			{
				this._currentActionIndexCache = this.SelectActionForTaunt(navalTaunt);
				this._tauntDelay = delay;
				if (makeTimerZeroIfSuccessful)
				{
					this.Agent.SetActionChannel(1, this._currentActionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					this._tauntFired = false;
					return;
				}
				this._tauntDelayTimer = 0f;
				this._tauntFired = true;
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0003FE98 File Offset: 0x0003E098
		public void TryToTriggerBark(SkinVoiceManager.SkinVoiceType voiceType, float delay, float chanceToTrigger = 1f, bool makeTimerZeroIfSuccessful = false)
		{
			if (this._barkTimer >= 1.5f && chanceToTrigger >= MBRandom.RandomFloat && (Mission.Current.MainAgent == null || Mission.Current.MainAgent.Position.DistanceSquared(this.Agent.Position) < 625f))
			{
				this._barkTimer = 0f;
				this._barkDelay = delay;
				this._barkDelayTimer = 0f;
				this._currentVoiceType = voiceType;
				if (makeTimerZeroIfSuccessful)
				{
					this.Agent.MakeVoice(this._currentVoiceType, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					this._barkFired = false;
					return;
				}
				this._barkFired = true;
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0003FF40 File Offset: 0x0003E140
		private ActionIndexCache SelectActionForTaunt(AgentNavalAIComponent.AgentNavalTaunts navalTaunt)
		{
			ActionIndexCache result = ActionIndexCache.act_none;
			EquipmentIndex primaryWieldedItemIndex = this.Agent.GetPrimaryWieldedItemIndex();
			EquipmentIndex offhandWieldedItemIndex = this.Agent.GetOffhandWieldedItemIndex();
			WeaponComponentData mainHandWeapon = (primaryWieldedItemIndex != EquipmentIndex.None) ? this.Agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem : null;
			WeaponComponentData weaponComponentData = (offhandWieldedItemIndex != EquipmentIndex.None) ? this.Agent.Equipment[offhandWieldedItemIndex].CurrentUsageItem : null;
			bool hasMount = this.Agent.HasMount;
			bool isLeftStance = this.Agent.GetIsLeftStance();
			int num = -1;
			switch (navalTaunt)
			{
			case AgentNavalAIComponent.AgentNavalTaunts.Invite:
				if (weaponComponentData != null && weaponComponentData.IsShield)
				{
					num = TauntUsageManager.Instance.GetIndexOfAction("taunt_13");
				}
				else
				{
					num = TauntUsageManager.Instance.GetIndexOfAction("taunt_10");
				}
				break;
			case AgentNavalAIComponent.AgentNavalTaunts.Invite2:
				num = TauntUsageManager.Instance.GetIndexOfAction("taunt_11");
				break;
			case AgentNavalAIComponent.AgentNavalTaunts.Point:
				num = TauntUsageManager.Instance.GetIndexOfAction("taunt_17");
				break;
			}
			if (num != -1)
			{
				result = ActionIndexCache.Create(TauntUsageManager.Instance.GetAction(num, isLeftStance, !hasMount, mainHandWeapon, weaponComponentData));
			}
			return result;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0004005A File Offset: 0x0003E25A
		public void ActivateSwimToShore(MatrixFrame targetFrame)
		{
			this._targetFrameForSwimmingToShore = targetFrame;
			this._shouldTrySwimmingToShore = true;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0004006A File Offset: 0x0003E26A
		public void DeactivateSwimToShore()
		{
			this._shouldTrySwimmingToShore = false;
		}

		// Token: 0x0400053E RID: 1342
		private const float CheckBridgeAndTargetingAgentCooldown = 3f;

		// Token: 0x0400053F RID: 1343
		private const float BarkCooldown = 1.5f;

		// Token: 0x04000540 RID: 1344
		private const float MediumMoraleThreshold = 70f;

		// Token: 0x04000541 RID: 1345
		private float _tauntTimer;

		// Token: 0x04000542 RID: 1346
		private float _barkTimer;

		// Token: 0x04000543 RID: 1347
		private float _checkBridgesAndTargetingAgentTimer;

		// Token: 0x04000544 RID: 1348
		private float _tauntCooldown = 12f + MBRandom.RandomFloat * 2f;

		// Token: 0x04000545 RID: 1349
		private float _tauntDelayTimer;

		// Token: 0x04000546 RID: 1350
		private float _barkDelayTimer;

		// Token: 0x04000547 RID: 1351
		private float _tauntDelay;

		// Token: 0x04000548 RID: 1352
		private float _barkDelay;

		// Token: 0x04000549 RID: 1353
		private bool _tauntFired;

		// Token: 0x0400054A RID: 1354
		private bool _barkFired;

		// Token: 0x0400054B RID: 1355
		private AgentNavalComponent _agentNavalComponent;

		// Token: 0x0400054C RID: 1356
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400054D RID: 1357
		private ActionIndexCache _currentActionIndexCache;

		// Token: 0x0400054E RID: 1358
		private SkinVoiceManager.SkinVoiceType _currentVoiceType;

		// Token: 0x0400054F RID: 1359
		private bool _isConnectedToEnemyWithoutBridges;

		// Token: 0x04000550 RID: 1360
		private AgentNavalAIComponent.AgentJumpOffDecisionType _jumpOffDecisionType;

		// Token: 0x04000551 RID: 1361
		private bool _shouldTrySwimmingToShore;

		// Token: 0x04000552 RID: 1362
		private MatrixFrame _targetFrameForSwimmingToShore;

		// Token: 0x02000206 RID: 518
		public enum AgentNavalTaunts
		{
			// Token: 0x04000EDA RID: 3802
			Invite,
			// Token: 0x04000EDB RID: 3803
			Invite2,
			// Token: 0x04000EDC RID: 3804
			Point
		}

		// Token: 0x02000207 RID: 519
		private enum AgentJumpOffDecisionType
		{
			// Token: 0x04000EDE RID: 3806
			None,
			// Token: 0x04000EDF RID: 3807
			MovingWithoutDetachment,
			// Token: 0x04000EE0 RID: 3808
			MovingWithDetachment
		}
	}
}
