using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000185 RID: 389
	public abstract class TeamAIComponent
	{
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x0004D460 File Offset: 0x0004B660
		public MBReadOnlyList<StrategicArea> StrategicAreas
		{
			get
			{
				return this._strategicAreas;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x0004D468 File Offset: 0x0004B668
		public bool HasStrategicAreas
		{
			get
			{
				return !this._strategicAreas.IsEmpty<StrategicArea>();
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x0004D478 File Offset: 0x0004B678
		// (set) Token: 0x060014F4 RID: 5364 RVA: 0x0004D480 File Offset: 0x0004B680
		public bool IsDefenseApplicable { get; private set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x0004D489 File Offset: 0x0004B689
		// (set) Token: 0x060014F6 RID: 5366 RVA: 0x0004D491 File Offset: 0x0004B691
		public bool GetIsFirstTacticChosen { get; private set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x0004D49A File Offset: 0x0004B69A
		// (set) Token: 0x060014F8 RID: 5368 RVA: 0x0004D4A2 File Offset: 0x0004B6A2
		private protected TacticComponent CurrentTactic
		{
			protected get
			{
				return this._currentTactic;
			}
			private set
			{
				TacticComponent currentTactic = this._currentTactic;
				if (currentTactic != null)
				{
					currentTactic.OnCancel();
				}
				this._currentTactic = value;
				if (this._currentTactic != null)
				{
					this._currentTactic.OnApply();
					this._currentTactic.TickOccasionally();
				}
			}
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0004D4DC File Offset: 0x0004B6DC
		protected TeamAIComponent(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime)
		{
			this.Mission = currentMission;
			this.Team = currentTeam;
			this._thinkTimer = new Timer(this.Mission.CurrentTime, thinkTimerTime, true);
			this._applyTimer = new Timer(this.Mission.CurrentTime, applyTimerTime, true);
			this._occasionalTickTime = applyTimerTime;
			this._availableTactics = new List<TacticComponent>();
			this.TacticalPositions = currentMission.ActiveMissionObjects.FindAllWithType<TacticalPosition>().ToList<TacticalPosition>();
			this.TacticalRegions = currentMission.ActiveMissionObjects.FindAllWithType<TacticalRegion>().ToList<TacticalRegion>();
			this._strategicAreas = (from amo in currentMission.ActiveMissionObjects.Where(delegate(MissionObject amo)
			{
				StrategicArea strategicArea;
				return (strategicArea = (amo as StrategicArea)) != null && strategicArea.IsActive && strategicArea.IsUsableBy(this.Team.Side);
			})
			select amo as StrategicArea).ToMBList<StrategicArea>();
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x0004D5B3 File Offset: 0x0004B7B3
		public void AddStrategicArea(StrategicArea strategicArea)
		{
			this._strategicAreas.Add(strategicArea);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0004D5C1 File Offset: 0x0004B7C1
		public void RemoveStrategicArea(StrategicArea strategicArea)
		{
			if (this.Team.DetachmentManager.ContainsDetachment(strategicArea))
			{
				this.Team.DetachmentManager.DestroyDetachment(strategicArea);
			}
			this._strategicAreas.Remove(strategicArea);
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x0004D5F4 File Offset: 0x0004B7F4
		public void RemoveAllStrategicAreas()
		{
			foreach (StrategicArea strategicArea in this._strategicAreas)
			{
				if (this.Team.DetachmentManager.ContainsDetachment(strategicArea))
				{
					this.Team.DetachmentManager.DestroyDetachment(strategicArea);
				}
			}
			this._strategicAreas.Clear();
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0004D670 File Offset: 0x0004B870
		public void AddTacticOption(TacticComponent tacticOption)
		{
			this._availableTactics.Add(tacticOption);
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0004D680 File Offset: 0x0004B880
		public void RemoveTacticOption(Type tacticType)
		{
			this._availableTactics.RemoveAll((TacticComponent at) => tacticType == at.GetType());
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0004D6B2 File Offset: 0x0004B8B2
		public void ClearTacticOptions()
		{
			this._availableTactics.Clear();
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0004D6BF File Offset: 0x0004B8BF
		[Conditional("DEBUG")]
		public void AssertTeam(Team team)
		{
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0004D6C1 File Offset: 0x0004B8C1
		public void NotifyTacticalDecision(in TacticalDecision decision)
		{
			TeamAIComponent.TacticalDecisionDelegate onNotifyTacticalDecision = this.OnNotifyTacticalDecision;
			if (onNotifyTacticalDecision == null)
			{
				return;
			}
			onNotifyTacticalDecision(decision);
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x0004D6D4 File Offset: 0x0004B8D4
		public virtual void OnDeploymentFinished()
		{
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0004D6D6 File Offset: 0x0004B8D6
		public virtual void OnFormationFrameChanged(Agent agent, bool isFrameEnabled, WorldPosition frame)
		{
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0004D6D8 File Offset: 0x0004B8D8
		public virtual void OnMissionEnded()
		{
			MBDebug.Print("Mission end received by teamAI", 0, Debug.DebugColor.White, 17592186044416UL);
			foreach (Formation formation in this.Team.FormationsIncludingSpecialAndEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					foreach (UsableMachine usable in formation.GetUsedMachines().ToList<UsableMachine>())
					{
						formation.StopUsingMachine(usable, false);
					}
				}
			}
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x0004D790 File Offset: 0x0004B990
		public void ResetTacticalPositions()
		{
			this.TacticalPositions = this.Mission.ActiveMissionObjects.FindAllWithType<TacticalPosition>().ToList<TacticalPosition>();
			this.TacticalRegions = this.Mission.ActiveMissionObjects.FindAllWithType<TacticalRegion>().ToList<TacticalRegion>();
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x0004D7C8 File Offset: 0x0004B9C8
		public void ResetTactic(bool keepCurrentTactic = true)
		{
			if (!keepCurrentTactic)
			{
				this.CurrentTactic = null;
			}
			this._thinkTimer.Reset(this.Mission.CurrentTime);
			this._applyTimer.Reset(this.Mission.CurrentTime);
			this.MakeDecision();
			this.TickOccasionally();
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x0004D818 File Offset: 0x0004BA18
		protected internal virtual void Tick(float dt)
		{
			if (this.Team.BodyGuardFormation != null && this.Team.BodyGuardFormation.CountOfUnits > 0 && (this.Team.GeneralsFormation == null || this.Team.GeneralsFormation.CountOfUnits == 0))
			{
				this.Team.BodyGuardFormation.AI.ResetBehaviorWeights();
				this.Team.BodyGuardFormation.AI.SetBehaviorWeight<BehaviorCharge>(1f);
			}
			if (this._nextTacticChooseTime.IsPast)
			{
				this.MakeDecision();
				this._nextTacticChooseTime = MissionTime.SecondsFromNow(5f);
			}
			if (this._nextOccasionalTickTime.IsPast)
			{
				this.TickOccasionally();
				this._nextOccasionalTickTime = MissionTime.SecondsFromNow(this._occasionalTickTime);
			}
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0004D8DC File Offset: 0x0004BADC
		public void CheckIsDefenseApplicable()
		{
			if (this.Team.Side != BattleSideEnum.Defender)
			{
				this.IsDefenseApplicable = false;
				return;
			}
			int memberCount = this.Team.QuerySystem.MemberCount;
			float maxUnderRangedAttackRatio = this.Team.QuerySystem.MaxUnderRangedAttackRatio;
			float num = (float)memberCount * maxUnderRangedAttackRatio;
			int deathByRangedCount = this.Team.QuerySystem.DeathByRangedCount;
			int deathCount = this.Team.QuerySystem.DeathCount;
			float num2 = MBMath.ClampFloat((num + (float)deathByRangedCount) / (float)(memberCount + deathCount), 0.05f, 1f);
			int enemyUnitCount = this.Team.QuerySystem.EnemyUnitCount;
			float num3 = 0f;
			int num4 = 0;
			int num5 = 0;
			foreach (Team team in this.Mission.Teams)
			{
				if (this.Team.IsEnemyOf(team))
				{
					TeamQuerySystem querySystem = team.QuerySystem;
					num4 += querySystem.DeathByRangedCount;
					num5 += querySystem.DeathCount;
					num3 += ((enemyUnitCount == 0) ? 0f : (querySystem.MaxUnderRangedAttackRatio * ((float)querySystem.MemberCount / (float)((enemyUnitCount > 0) ? enemyUnitCount : 1))));
				}
			}
			float num6 = (float)enemyUnitCount * num3;
			int num7 = enemyUnitCount + num5;
			float num8 = MBMath.ClampFloat((num6 + (float)num4) / (float)((num7 > 0) ? num7 : 1), 0.05f, 1f);
			float num9 = MathF.Pow(num2 / num8, 3f * (this.Team.QuerySystem.EnemyRangedRatio + this.Team.QuerySystem.EnemyRangedCavalryRatio));
			this.IsDefenseApplicable = (num9 <= 1.5f);
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x0004DA94 File Offset: 0x0004BC94
		public void OnTacticAppliedForFirstTime()
		{
			this.GetIsFirstTacticChosen = false;
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x0004DAA0 File Offset: 0x0004BCA0
		private void MakeDecision()
		{
			List<TacticComponent> availableTactics = this._availableTactics;
			if ((this.Mission.CurrentState != Mission.State.Continuing && availableTactics.Count == 0) || !this.Team.HasAnyFormationsIncludingSpecialThatIsNotEmpty())
			{
				return;
			}
			bool flag = true;
			foreach (Team team in this.Mission.Teams)
			{
				if (team.IsEnemyOf(this.Team) && team.HasAnyFormationsIncludingSpecialThatIsNotEmpty())
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				if (this.Mission.MissionEnded)
				{
					return;
				}
				if (!(this.CurrentTactic is TacticCharge))
				{
					foreach (TacticComponent tacticComponent in availableTactics)
					{
						if (tacticComponent is TacticCharge)
						{
							if (this.CurrentTactic == null)
							{
								this.GetIsFirstTacticChosen = true;
							}
							this.CurrentTactic = tacticComponent;
							break;
						}
					}
					if (!(this.CurrentTactic is TacticCharge))
					{
						if (this.CurrentTactic == null)
						{
							this.GetIsFirstTacticChosen = true;
						}
						this.CurrentTactic = availableTactics.FirstOrDefault<TacticComponent>();
					}
				}
			}
			this.CheckIsDefenseApplicable();
			TacticComponent tacticComponent2 = availableTactics.MaxBy((TacticComponent to) => to.GetTacticWeight() * ((to == this._currentTactic) ? 1.5f : 1f));
			bool flag2 = false;
			if (this.CurrentTactic == null)
			{
				flag2 = true;
			}
			else if (this.CurrentTactic != tacticComponent2)
			{
				if (!this.CurrentTactic.ResetTacticalPositions())
				{
					flag2 = true;
				}
				else
				{
					float tacticWeight = tacticComponent2.GetTacticWeight();
					float num = this.CurrentTactic.GetTacticWeight() * 1.5f;
					if (tacticWeight > num)
					{
						flag2 = true;
					}
				}
			}
			if (flag2)
			{
				if (this.CurrentTactic == null)
				{
					this.GetIsFirstTacticChosen = true;
				}
				this.CurrentTactic = tacticComponent2;
				if (Mission.Current.MainAgent != null && this.Team.GeneralAgent != null && this.Team.IsPlayerTeam && this.Team.IsPlayerSergeant)
				{
					string name = tacticComponent2.GetType().Name;
					MBInformationManager.AddQuickInformation(GameTexts.FindText("str_team_ai_tactic_text", name), 4000, this.Team.GeneralAgent.Character, null, "");
				}
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0004DCC8 File Offset: 0x0004BEC8
		public virtual void TickOccasionally()
		{
			if (Mission.Current.AllowAiTicking && this.Team.HasBots)
			{
				TacticComponent currentTactic = this.CurrentTactic;
				if (currentTactic == null)
				{
					return;
				}
				currentTactic.TickOccasionally();
			}
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0004DCF3 File Offset: 0x0004BEF3
		public bool IsCurrentTactic(TacticComponent tactic)
		{
			return tactic == this.CurrentTactic;
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0004DD00 File Offset: 0x0004BF00
		[Conditional("DEBUG")]
		protected virtual void DebugTick(float dt)
		{
			if (!MBDebug.IsDisplayingHighLevelAI)
			{
				return;
			}
			TacticComponent currentTactic = this.CurrentTactic;
			if (Input.DebugInput.IsHotKeyPressed("UsableMachineAiBaseHotkeyRetreatScriptActive"))
			{
				TeamAIComponent._retreatScriptActive = true;
			}
			else if (Input.DebugInput.IsHotKeyPressed("UsableMachineAiBaseHotkeyRetreatScriptPassive"))
			{
				TeamAIComponent._retreatScriptActive = false;
			}
			bool retreatScriptActive = TeamAIComponent._retreatScriptActive;
		}

		// Token: 0x0600150E RID: 5390
		public abstract void OnUnitAddedToFormationForTheFirstTime(Formation formation);

		// Token: 0x0600150F RID: 5391 RVA: 0x0004DD52 File Offset: 0x0004BF52
		protected internal virtual void CreateMissionSpecificBehaviors()
		{
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0004DD54 File Offset: 0x0004BF54
		protected internal virtual void InitializeDetachments(Mission mission)
		{
			DeploymentHandler missionBehavior = this.Mission.GetMissionBehavior<DeploymentHandler>();
			if (missionBehavior == null)
			{
				return;
			}
			missionBehavior.InitializeDeploymentPoints();
		}

		// Token: 0x040005A0 RID: 1440
		public TeamAIComponent.TacticalDecisionDelegate OnNotifyTacticalDecision;

		// Token: 0x040005A1 RID: 1441
		public const int BattleTokenForceSize = 10;

		// Token: 0x040005A2 RID: 1442
		private readonly List<TacticComponent> _availableTactics;

		// Token: 0x040005A3 RID: 1443
		private static bool _retreatScriptActive;

		// Token: 0x040005A4 RID: 1444
		protected readonly Mission Mission;

		// Token: 0x040005A5 RID: 1445
		protected readonly Team Team;

		// Token: 0x040005A6 RID: 1446
		private readonly Timer _thinkTimer;

		// Token: 0x040005A7 RID: 1447
		private readonly Timer _applyTimer;

		// Token: 0x040005A8 RID: 1448
		private TacticComponent _currentTactic;

		// Token: 0x040005A9 RID: 1449
		public List<TacticalPosition> TacticalPositions;

		// Token: 0x040005AA RID: 1450
		public List<TacticalRegion> TacticalRegions;

		// Token: 0x040005AB RID: 1451
		private readonly MBList<StrategicArea> _strategicAreas;

		// Token: 0x040005AC RID: 1452
		private readonly float _occasionalTickTime;

		// Token: 0x040005AD RID: 1453
		private MissionTime _nextTacticChooseTime;

		// Token: 0x040005AE RID: 1454
		private MissionTime _nextOccasionalTickTime;

		// Token: 0x020004DA RID: 1242
		protected class TacticOption
		{
			// Token: 0x17000A43 RID: 2627
			// (get) Token: 0x06003B6F RID: 15215 RVA: 0x000EFCC5 File Offset: 0x000EDEC5
			// (set) Token: 0x06003B70 RID: 15216 RVA: 0x000EFCCD File Offset: 0x000EDECD
			public string Id { get; private set; }

			// Token: 0x17000A44 RID: 2628
			// (get) Token: 0x06003B71 RID: 15217 RVA: 0x000EFCD6 File Offset: 0x000EDED6
			// (set) Token: 0x06003B72 RID: 15218 RVA: 0x000EFCDE File Offset: 0x000EDEDE
			public Lazy<TacticComponent> Tactic { get; private set; }

			// Token: 0x17000A45 RID: 2629
			// (get) Token: 0x06003B73 RID: 15219 RVA: 0x000EFCE7 File Offset: 0x000EDEE7
			// (set) Token: 0x06003B74 RID: 15220 RVA: 0x000EFCEF File Offset: 0x000EDEEF
			public float Weight { get; set; }

			// Token: 0x06003B75 RID: 15221 RVA: 0x000EFCF8 File Offset: 0x000EDEF8
			public TacticOption(string id, Lazy<TacticComponent> tactic, float weight)
			{
				this.Id = id;
				this.Tactic = tactic;
				this.Weight = weight;
			}
		}

		// Token: 0x020004DB RID: 1243
		// (Invoke) Token: 0x06003B77 RID: 15223
		public delegate void TacticalDecisionDelegate(in TacticalDecision decision);
	}
}
