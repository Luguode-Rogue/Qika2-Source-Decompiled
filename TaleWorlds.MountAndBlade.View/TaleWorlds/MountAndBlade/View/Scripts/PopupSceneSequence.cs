using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.Scripts
{
	// Token: 0x0200005F RID: 95
	public class PopupSceneSequence : ScriptComponentBehavior
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x0001B691 File Offset: 0x00019891
		public void InitializeWithAgentVisuals(AgentVisuals visuals)
		{
			this._agentVisuals = visuals;
			this._time = 0f;
			this._triggered = false;
			this._state = 0;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001B6BB File Offset: 0x000198BB
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001B6CF File Offset: 0x000198CF
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001B6DC File Offset: 0x000198DC
		protected override void OnTick(float dt)
		{
			this._time += dt;
			if (!this._triggered)
			{
				if (this._state == 0 && this._time >= this.InitialActivationTime)
				{
					this._triggered = true;
					this.OnInitialState();
				}
				if (this._state == 1 && this._time >= this.PositiveActivationTime)
				{
					this._triggered = true;
					this.OnPositiveState();
				}
				if (this._state == 2 && this._time >= this.NegativeActivationTime)
				{
					this._triggered = true;
					this.OnNegativeState();
				}
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001B76A File Offset: 0x0001996A
		public virtual void OnInitialState()
		{
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001B76C File Offset: 0x0001996C
		public virtual void OnPositiveState()
		{
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001B76E File Offset: 0x0001996E
		public virtual void OnNegativeState()
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0001B770 File Offset: 0x00019970
		public void SetInitialState()
		{
			this._triggered = false;
			this._state = 0;
			this._time = 0f;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001B78B File Offset: 0x0001998B
		public void SetPositiveState()
		{
			this._triggered = false;
			this._state = 1;
			this._time = 0f;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001B7A6 File Offset: 0x000199A6
		public void SetNegativeState()
		{
			this._triggered = false;
			this._state = 2;
			this._time = 0f;
		}

		// Token: 0x0400020A RID: 522
		public float InitialActivationTime;

		// Token: 0x0400020B RID: 523
		public float PositiveActivationTime;

		// Token: 0x0400020C RID: 524
		public float NegativeActivationTime;

		// Token: 0x0400020D RID: 525
		protected AgentVisuals _agentVisuals;

		// Token: 0x0400020E RID: 526
		protected float _time;

		// Token: 0x0400020F RID: 527
		protected bool _triggered;

		// Token: 0x04000210 RID: 528
		protected int _state;
	}
}
