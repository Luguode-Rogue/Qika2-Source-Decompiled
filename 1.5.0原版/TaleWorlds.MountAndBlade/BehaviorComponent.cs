using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000110 RID: 272
	public abstract class BehaviorComponent
	{
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0001CCF5 File Offset: 0x0001AEF5
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x0001CCFD File Offset: 0x0001AEFD
		public Formation Formation { get; private set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0001CD06 File Offset: 0x0001AF06
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x0001CD0E File Offset: 0x0001AF0E
		public float BehaviorCoherence { get; set; }

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0001CD18 File Offset: 0x0001AF18
		protected BehaviorComponent(Formation formation)
		{
			this.Formation = formation;
			this.PreserveExpireTime = 0f;
			this._navmeshlessTargetPenaltyTime = new Timer(Mission.Current.CurrentTime, 50f, true);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0001CD6E File Offset: 0x0001AF6E
		protected BehaviorComponent()
		{
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0001CD8C File Offset: 0x0001AF8C
		private void InformSergeantPlayer()
		{
			if (Mission.Current.MainAgent != null && this.Formation.Team.GeneralAgent != null && !this.Formation.Team.IsPlayerGeneral && this.Formation.Team.IsPlayerSergeant && this.Formation.PlayerOwner == Agent.Main)
			{
				TextObject behaviorString = this.GetBehaviorString();
				MBTextManager.SetTextVariable("BEHAVIOR", behaviorString, false);
				MBTextManager.SetTextVariable("PLAYER_NAME", Mission.Current.MainAgent.NameTextObject, false);
				MBTextManager.SetTextVariable("TEAM_LEADER", this.Formation.Team.GeneralAgent.NameTextObject, false);
				MBInformationManager.AddQuickInformation(new TextObject("{=L91XKoMD}{TEAM_LEADER}: {PLAYER_NAME}, {BEHAVIOR}", null), 4000, this.Formation.Team.GeneralAgent.Character, null, "");
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0001CE76 File Offset: 0x0001B076
		protected virtual void OnBehaviorActivatedAux()
		{
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0001CE78 File Offset: 0x0001B078
		internal void OnBehaviorActivated()
		{
			if (!this.Formation.Team.IsPlayerGeneral && !this.Formation.Team.IsPlayerSergeant && this.Formation.IsPlayerTroopInFormation && Mission.Current.MainAgent != null)
			{
				TextObject textObject = new TextObject(this.ToString().Replace("MBModule.Behavior", ""), null);
				MBTextManager.SetTextVariable("BEHAVIOUR_NAME_BEGIN", textObject, false);
				textObject = GameTexts.FindText("str_formation_ai_soldier_instruction_text", null);
				MBInformationManager.AddQuickInformation(textObject, 2000, Mission.Current.MainAgent.Character, null, "");
			}
			if (!GameNetwork.IsMultiplayer)
			{
				this.InformSergeantPlayer();
				this._lastPlayerInformTime = Mission.Current.CurrentTime;
			}
			if (this.Formation.IsAIControlled)
			{
				this.OnBehaviorActivatedAux();
			}
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0001CF46 File Offset: 0x0001B146
		public virtual void OnBehaviorCanceled()
		{
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0001CF48 File Offset: 0x0001B148
		public virtual void OnLostAIControl()
		{
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0001CF4A File Offset: 0x0001B14A
		public virtual void OnAgentRemoved(Agent agent)
		{
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0001CF4C File Offset: 0x0001B14C
		public void RemindSergeantPlayer()
		{
			float currentTime = Mission.Current.CurrentTime;
			if (this == this.Formation.AI.ActiveBehavior && this._lastPlayerInformTime + 60f < currentTime)
			{
				this.InformSergeantPlayer();
				this._lastPlayerInformTime = currentTime;
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0001CF93 File Offset: 0x0001B193
		public virtual void TickOccasionally()
		{
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0001CF98 File Offset: 0x0001B198
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x0001D024 File Offset: 0x0001B224
		public virtual float NavmeshlessTargetPositionPenalty
		{
			get
			{
				if (this._navmeshlessTargetPositionPenalty == 1f)
				{
					return 1f;
				}
				this._navmeshlessTargetPenaltyTime.Check(Mission.Current.CurrentTime);
				float num = this._navmeshlessTargetPenaltyTime.ElapsedTime();
				if (num >= 10f)
				{
					this._navmeshlessTargetPositionPenalty = 1f;
					return 1f;
				}
				if (num <= 5f)
				{
					return this._navmeshlessTargetPositionPenalty;
				}
				return MBMath.Lerp(this._navmeshlessTargetPositionPenalty, 1f, (num - 5f) / 5f, 1E-05f);
			}
			set
			{
				this._navmeshlessTargetPenaltyTime.Reset(Mission.Current.CurrentTime);
				this._navmeshlessTargetPositionPenalty = value;
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0001D042 File Offset: 0x0001B242
		public float GetAIWeight()
		{
			return this.GetAiWeight() * this.NavmeshlessTargetPositionPenalty;
		}

		// Token: 0x06000DDF RID: 3551
		protected abstract float GetAiWeight();

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0001D051 File Offset: 0x0001B251
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0001D059 File Offset: 0x0001B259
		public MovementOrder CurrentOrder
		{
			get
			{
				return this._currentOrder;
			}
			protected set
			{
				this._currentOrder = value;
				this.IsCurrentOrderChanged = true;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0001D069 File Offset: 0x0001B269
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x0001D071 File Offset: 0x0001B271
		public float PreserveExpireTime { get; set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0001D07A File Offset: 0x0001B27A
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0001D082 File Offset: 0x0001B282
		public float WeightFactor { get; set; }

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0001D08B File Offset: 0x0001B28B
		public virtual void ResetBehavior()
		{
			this.WeightFactor = 0f;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0001D098 File Offset: 0x0001B298
		public virtual TextObject GetBehaviorString()
		{
			string name = base.GetType().Name;
			return GameTexts.FindText("str_formation_ai_sergeant_instruction_behavior_text", name);
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0001D0BC File Offset: 0x0001B2BC
		public virtual void OnValidBehaviorSideChanged()
		{
			this._behaviorSide = this.Formation.AI.Side;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		protected virtual void CalculateCurrentOrder()
		{
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		public void PrecalculateMovementOrder()
		{
			this.CalculateCurrentOrder();
			this.CurrentOrder.GetPosition(this.Formation);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0001D100 File Offset: 0x0001B300
		public override bool Equals(object obj)
		{
			return base.GetType() == obj.GetType();
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0001D113 File Offset: 0x0001B313
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0001D11B File Offset: 0x0001B31B
		public virtual void OnDeploymentFinished()
		{
		}

		// Token: 0x04000339 RID: 825
		protected FormationAI.BehaviorSide _behaviorSide;

		// Token: 0x0400033A RID: 826
		protected const float FormArrangementDistanceToOrderPosition = 10f;

		// Token: 0x0400033B RID: 827
		private const float _playerInformCooldown = 60f;

		// Token: 0x0400033C RID: 828
		protected float _lastPlayerInformTime;

		// Token: 0x0400033D RID: 829
		private Timer _navmeshlessTargetPenaltyTime;

		// Token: 0x0400033E RID: 830
		private float _navmeshlessTargetPositionPenalty = 1f;

		// Token: 0x0400033F RID: 831
		public bool IsCurrentOrderChanged;

		// Token: 0x04000340 RID: 832
		private MovementOrder _currentOrder;

		// Token: 0x04000341 RID: 833
		protected FacingOrder CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
	}
}
