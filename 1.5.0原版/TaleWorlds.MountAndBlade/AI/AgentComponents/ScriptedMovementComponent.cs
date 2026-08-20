using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.AI.AgentComponents
{
	// Token: 0x02000409 RID: 1033
	public class ScriptedMovementComponent : AgentComponent
	{
		// Token: 0x06003852 RID: 14418 RVA: 0x000E8180 File Offset: 0x000E6380
		public ScriptedMovementComponent(Agent agent, bool isCharacterToTalkTo = false, float dialogueProximityOffset = 0f) : base(agent)
		{
			this._isCharacterToTalkTo = isCharacterToTalkTo;
			this._agentSpeedLimit = this.Agent.GetMaximumSpeedLimit();
			if (!this._isCharacterToTalkTo)
			{
				this.Agent.SetMaximumSpeedLimit(MBRandom.RandomFloatRanged(0.2f, 0.3f), true);
				this._dialogueTriggerProximity += dialogueProximityOffset;
			}
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x000E81E8 File Offset: 0x000E63E8
		public void SetTargetAgent(Agent targetAgent)
		{
			this._targetAgent = targetAgent;
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x000E81F4 File Offset: 0x000E63F4
		public override void OnTick(float dt)
		{
			if (this.Agent.Mission.AllowAiTicking && this.Agent.IsAIControlled && this._targetAgent != null)
			{
				bool flag = this._targetAgent.State != AgentState.Routed && this._targetAgent.State != AgentState.Deleted;
				if (!this._isInDialogueRange)
				{
					float num = this._targetAgent.Position.DistanceSquared(this.Agent.Position);
					this._isInDialogueRange = (num <= this._dialogueTriggerProximity * this._dialogueTriggerProximity);
					if (this._isInDialogueRange)
					{
						this.Agent.SetScriptedFlags(this.Agent.GetScriptedFlags() & ~Agent.AIScriptedFrameFlags.DoNotRun);
						this.Agent.DisableScriptedMovement();
						if (flag)
						{
							this.Agent.SetLookAgent(this._targetAgent);
						}
						this.Agent.SetMaximumSpeedLimit(this._agentSpeedLimit, false);
						return;
					}
					WorldPosition worldPosition = this._targetAgent.Position.ToWorldPosition();
					this.Agent.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.DoNotRun);
					return;
				}
				else if (!flag)
				{
					this.Agent.SetLookAgent(null);
				}
			}
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x000E831B File Offset: 0x000E651B
		public bool ShouldConversationStartWithAgent()
		{
			return this._targetAgent != null && this._isInDialogueRange && this._isCharacterToTalkTo;
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x000E8335 File Offset: 0x000E6535
		public void Reset()
		{
			this._targetAgent = null;
			this._isInDialogueRange = false;
		}

		// Token: 0x04001820 RID: 6176
		private bool _isInDialogueRange;

		// Token: 0x04001821 RID: 6177
		private readonly bool _isCharacterToTalkTo;

		// Token: 0x04001822 RID: 6178
		private readonly float _dialogueTriggerProximity = 10f;

		// Token: 0x04001823 RID: 6179
		private readonly float _agentSpeedLimit;

		// Token: 0x04001824 RID: 6180
		private Agent _targetAgent;
	}
}
