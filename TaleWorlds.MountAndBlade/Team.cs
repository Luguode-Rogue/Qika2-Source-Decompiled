using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000390 RID: 912
	public class Team : IMissionTeam
	{
		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x0600347F RID: 13439 RVA: 0x000D8B20 File Offset: 0x000D6D20
		// (remove) Token: 0x06003480 RID: 13440 RVA: 0x000D8B58 File Offset: 0x000D6D58
		public event Action<Team, Formation> OnFormationsChanged;

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x06003481 RID: 13441 RVA: 0x000D8B90 File Offset: 0x000D6D90
		// (remove) Token: 0x06003482 RID: 13442 RVA: 0x000D8BC8 File Offset: 0x000D6DC8
		public event OnOrderIssuedDelegate OnOrderIssued;

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x06003483 RID: 13443 RVA: 0x000D8C00 File Offset: 0x000D6E00
		// (remove) Token: 0x06003484 RID: 13444 RVA: 0x000D8C38 File Offset: 0x000D6E38
		public event Action<Formation> OnFormationAIActiveBehaviorChanged;

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x06003485 RID: 13445 RVA: 0x000D8C70 File Offset: 0x000D6E70
		// (remove) Token: 0x06003486 RID: 13446 RVA: 0x000D8CA8 File Offset: 0x000D6EA8
		public event Action<Team> OnFormationsChangedInDeployment;

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06003487 RID: 13447 RVA: 0x000D8CDD File Offset: 0x000D6EDD
		public BattleSideEnum Side { get; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06003488 RID: 13448 RVA: 0x000D8CE5 File Offset: 0x000D6EE5
		public Mission Mission { get; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06003489 RID: 13449 RVA: 0x000D8CED File Offset: 0x000D6EED
		// (set) Token: 0x0600348A RID: 13450 RVA: 0x000D8CF5 File Offset: 0x000D6EF5
		public MBList<Formation> FormationsIncludingEmpty { get; private set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600348B RID: 13451 RVA: 0x000D8CFE File Offset: 0x000D6EFE
		// (set) Token: 0x0600348C RID: 13452 RVA: 0x000D8D06 File Offset: 0x000D6F06
		public MBList<Formation> FormationsIncludingSpecialAndEmpty { get; private set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600348D RID: 13453 RVA: 0x000D8D0F File Offset: 0x000D6F0F
		// (set) Token: 0x0600348E RID: 13454 RVA: 0x000D8D17 File Offset: 0x000D6F17
		public TeamAIComponent TeamAI { get; private set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600348F RID: 13455 RVA: 0x000D8D20 File Offset: 0x000D6F20
		public bool IsPlayerTeam
		{
			get
			{
				return this.Mission != null && this.Mission.PlayerTeam == this;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06003490 RID: 13456 RVA: 0x000D8D3A File Offset: 0x000D6F3A
		public bool IsPlayerAlly
		{
			get
			{
				return this.Mission != null && this.Mission.PlayerTeam != null && this.Mission.PlayerTeam.Side == this.Side;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x000D8D6B File Offset: 0x000D6F6B
		public bool IsPlayerEnemy
		{
			get
			{
				return this.Mission != null && this.Mission.PlayerTeam != null && this.Mission.PlayerTeam.Side != this.Side;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x000D8D9F File Offset: 0x000D6F9F
		public TeamSideEnum TeamSide
		{
			get
			{
				if (this.IsPlayerTeam)
				{
					return TeamSideEnum.PlayerTeam;
				}
				if (!this.IsPlayerAlly)
				{
					return TeamSideEnum.EnemyTeam;
				}
				return TeamSideEnum.PlayerAllyTeam;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x000D8DB6 File Offset: 0x000D6FB6
		public bool IsDefender
		{
			get
			{
				return this.Side == BattleSideEnum.Defender;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x000D8DC1 File Offset: 0x000D6FC1
		public bool IsAttacker
		{
			get
			{
				return this.Side == BattleSideEnum.Attacker;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x000D8DCC File Offset: 0x000D6FCC
		// (set) Token: 0x06003496 RID: 13462 RVA: 0x000D8DD4 File Offset: 0x000D6FD4
		public uint Color { get; private set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x000D8DDD File Offset: 0x000D6FDD
		// (set) Token: 0x06003498 RID: 13464 RVA: 0x000D8DE5 File Offset: 0x000D6FE5
		public uint Color2 { get; private set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x000D8DEE File Offset: 0x000D6FEE
		public Banner Banner { get; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x0600349A RID: 13466 RVA: 0x000D8DF6 File Offset: 0x000D6FF6
		public OrderController MasterOrderController
		{
			get
			{
				return this._orderControllers[0];
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x000D8E04 File Offset: 0x000D7004
		public OrderController PlayerOrderController
		{
			get
			{
				return this._orderControllers[1];
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x000D8E12 File Offset: 0x000D7012
		// (set) Token: 0x0600349D RID: 13469 RVA: 0x000D8E1A File Offset: 0x000D701A
		public TeamQuerySystem QuerySystem { get; private set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600349E RID: 13470 RVA: 0x000D8E23 File Offset: 0x000D7023
		// (set) Token: 0x0600349F RID: 13471 RVA: 0x000D8E2B File Offset: 0x000D702B
		public DetachmentManager DetachmentManager { get; private set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x000D8E34 File Offset: 0x000D7034
		// (set) Token: 0x060034A1 RID: 13473 RVA: 0x000D8E3C File Offset: 0x000D703C
		public bool IsPlayerGeneral { get; private set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060034A2 RID: 13474 RVA: 0x000D8E45 File Offset: 0x000D7045
		// (set) Token: 0x060034A3 RID: 13475 RVA: 0x000D8E4D File Offset: 0x000D704D
		public bool IsPlayerSergeant { get; private set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060034A4 RID: 13476 RVA: 0x000D8E56 File Offset: 0x000D7056
		public MBReadOnlyList<Agent> ActiveAgents
		{
			get
			{
				return this._activeAgents;
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060034A5 RID: 13477 RVA: 0x000D8E5E File Offset: 0x000D705E
		public MBReadOnlyList<Agent> TeamAgents
		{
			get
			{
				return this._teamAgents;
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060034A6 RID: 13478 RVA: 0x000D8E66 File Offset: 0x000D7066
		public MBReadOnlyList<ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>> CachedEnemyDataForFleeing
		{
			get
			{
				return this._cachedEnemyDataForFleeing;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x000D8E6E File Offset: 0x000D706E
		public int TeamIndex
		{
			get
			{
				return this.MBTeam.Index;
			}
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x000D8E7C File Offset: 0x000D707C
		public Team(MBTeam mbTeam, BattleSideEnum side, Mission mission, uint color = 4294967295U, uint color2 = 4294967295U, Banner banner = null)
		{
			this.MBTeam = mbTeam;
			this.Side = side;
			this.Mission = mission;
			this.Color = color;
			this.Color2 = color2;
			this.Banner = banner;
			this.IsPlayerGeneral = true;
			this.IsPlayerSergeant = false;
			if (this != Team._invalid)
			{
				this.Initialize();
			}
			this.MoraleChangeFactor = 1f;
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x000D8EEC File Offset: 0x000D70EC
		public void SetCustomOrderController(OrderController customMasterOrderController, OrderController customPlayerOrderController)
		{
			this._alreadyHasCustomOrderController = true;
			OrderController orderController = (this._orderControllers.Count > 0) ? this._orderControllers[0] : null;
			object obj = (this._orderControllers.Count > 1) ? this._orderControllers[1] : null;
			this._orderControllers.Clear();
			this._orderControllers.Add(customMasterOrderController);
			this._orderControllers.Add(customPlayerOrderController);
			if (orderController != null)
			{
				orderController.AssignDelegatesToController(customMasterOrderController);
			}
			object obj2 = obj;
			if (obj2 == null)
			{
				return;
			}
			obj2.AssignDelegatesToController(customPlayerOrderController);
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x000D8F74 File Offset: 0x000D7174
		public void UpdateCachedEnemyDataForFleeing()
		{
			if (this._cachedEnemyDataForFleeing.IsEmpty<ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>>())
			{
				foreach (Team team in this.Mission.Teams)
				{
					if (team.IsEnemyOf(this))
					{
						foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
						{
							int countOfUnits = formation.CountOfUnits;
							if (countOfUnits > 0)
							{
								WorldPosition cachedMedianPosition = formation.CachedMedianPosition;
								float movementSpeedMaximum = formation.QuerySystem.MovementSpeedMaximum;
								bool item = (formation.QuerySystem.IsCavalryFormation || formation.QuerySystem.IsRangedCavalryFormation) && formation.HasAnyMountedUnit;
								if (countOfUnits == 1)
								{
									Vec2 asVec = cachedMedianPosition.AsVec2;
									this._cachedEnemyDataForFleeing.Add(new ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>(movementSpeedMaximum, cachedMedianPosition, countOfUnits, asVec, asVec, item));
								}
								else
								{
									Vec2 v = formation.QuerySystem.EstimatedDirection.LeftVec();
									float f = formation.Width / 2f;
									Vec2 item2 = cachedMedianPosition.AsVec2 - v * f;
									Vec2 item3 = cachedMedianPosition.AsVec2 + v * f;
									this._cachedEnemyDataForFleeing.Add(new ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>(movementSpeedMaximum, cachedMedianPosition, countOfUnits, item2, item3, item));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060034AB RID: 13483 RVA: 0x000D9124 File Offset: 0x000D7324
		// (set) Token: 0x060034AC RID: 13484 RVA: 0x000D912C File Offset: 0x000D732C
		public float MoraleChangeFactor { get; private set; }

		// Token: 0x060034AD RID: 13485 RVA: 0x000D9138 File Offset: 0x000D7338
		private void Initialize()
		{
			this._activeAgents = new MBList<Agent>();
			this._teamAgents = new MBList<Agent>();
			this._cachedEnemyDataForFleeing = new MBList<ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>>();
			if (!GameNetwork.IsReplay)
			{
				this.FormationsIncludingSpecialAndEmpty = new MBList<Formation>(10);
				this.FormationsIncludingEmpty = new MBList<Formation>(8);
				for (int i = 0; i < 10; i++)
				{
					Formation formation = new Formation(this, i);
					this.FormationsIncludingSpecialAndEmpty.Add(formation);
					if (i < 8)
					{
						this.FormationsIncludingEmpty.Add(formation);
					}
					formation.AI.OnActiveBehaviorChanged += this.FormationAI_OnActiveBehaviorChanged;
				}
				if (this.Mission != null)
				{
					this._orderControllers = new List<OrderController>();
					OrderController orderController = new OrderController(this.Mission, this, null);
					this._orderControllers.Add(orderController);
					orderController.OnOrderIssued += this.OrderController_OnOrderIssued;
					OrderController orderController2 = new OrderController(this.Mission, this, null);
					this._orderControllers.Add(orderController2);
					orderController2.OnOrderIssued += this.OrderController_OnOrderIssued;
				}
				this.QuerySystem = new TeamQuerySystem(this);
				this.DetachmentManager = new DetachmentManager(this);
			}
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x000D9254 File Offset: 0x000D7454
		public void Reset()
		{
			if (!GameNetwork.IsReplay)
			{
				foreach (Formation formation in this.FormationsIncludingSpecialAndEmpty)
				{
					formation.Reset();
				}
				List<OrderController> orderControllers = this._orderControllers;
				if (orderControllers != null && orderControllers.Count > 2)
				{
					for (int i = this._orderControllers.Count - 1; i >= 2; i--)
					{
						this._orderControllers[i].OnOrderIssued -= this.OrderController_OnOrderIssued;
						this._orderControllers.RemoveAt(i);
					}
				}
				this.QuerySystem = new TeamQuerySystem(this);
			}
			this._teamAgents.Clear();
			this._activeAgents.Clear();
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x000D9328 File Offset: 0x000D7528
		public void Clear()
		{
			if (!GameNetwork.IsReplay)
			{
				foreach (Formation formation in this.FormationsIncludingSpecialAndEmpty)
				{
					formation.AI.OnActiveBehaviorChanged -= this.FormationAI_OnActiveBehaviorChanged;
				}
			}
			this.Reset();
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x000D9398 File Offset: 0x000D7598
		private void OrderController_OnOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, params object[] delegateParams)
		{
			OnOrderIssuedDelegate onOrderIssued = this.OnOrderIssued;
			if (onOrderIssued == null)
			{
				return;
			}
			onOrderIssued(orderType, appliedFormations, orderController, delegateParams);
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000D93AF File Offset: 0x000D75AF
		public static bool DoesFirstFormationClassContainSecond(FormationClass f1, FormationClass f2)
		{
			return (f1 & f2) == f2;
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x000D93B7 File Offset: 0x000D75B7
		public static FormationClass GetFormationFormationClass(Formation f)
		{
			if (f.QuerySystem.IsRangedCavalryFormation)
			{
				return FormationClass.HorseArcher;
			}
			if (f.QuerySystem.IsCavalryFormation)
			{
				return FormationClass.Cavalry;
			}
			if (!f.QuerySystem.IsRangedFormation)
			{
				return FormationClass.Infantry;
			}
			return FormationClass.Ranged;
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000D93E7 File Offset: 0x000D75E7
		public static FormationClass GetPlayerTeamFormationClass(Agent mainAgent)
		{
			if (mainAgent.IsRangedCached && mainAgent.HasMount)
			{
				return FormationClass.HorseArcher;
			}
			if (mainAgent.IsRangedCached)
			{
				return FormationClass.Ranged;
			}
			if (!mainAgent.HasMount)
			{
				return FormationClass.Infantry;
			}
			return FormationClass.Cavalry;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000D9410 File Offset: 0x000D7610
		public void AssignPlayerAsSergeantOfFormation(MissionPeer peer, FormationClass formationClass)
		{
			Formation formation = this.GetFormation(formationClass);
			formation.PlayerOwner = peer.ControlledAgent;
			formation.BannerCode = peer.Peer.BannerCode;
			if (peer.IsMine)
			{
				this.PlayerOrderController.Owner = peer.ControlledAgent;
			}
			else
			{
				this.GetOrderControllerOf(peer.ControlledAgent).Owner = peer.ControlledAgent;
			}
			formation.SetControlledByAI(false, false);
			foreach (MissionBehavior missionBehavior in this.Mission.MissionBehaviors)
			{
				missionBehavior.OnAssignPlayerAsSergeantOfFormation(peer.ControlledAgent);
			}
			if (peer.IsMine)
			{
				this.PlayerOrderController.SelectAllFormations(false);
			}
			peer.ControlledFormation = formation;
			if (GameNetwork.IsServer)
			{
				peer.ControlledAgent.ForceUpdateCachedAndFormationValues(false, false);
				if (!peer.IsMine)
				{
					GameNetwork.BeginModuleEventAsServer(peer.GetNetworkPeer());
					GameNetwork.WriteMessage(new AssignFormationToPlayer(peer.GetNetworkPeer(), formationClass));
					GameNetwork.EndModuleEventAsServer();
				}
			}
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x000D9524 File Offset: 0x000D7724
		private void FormationAI_OnActiveBehaviorChanged(Formation formation)
		{
			if (formation.CountOfUnits > 0)
			{
				Action<Formation> onFormationAIActiveBehaviorChanged = this.OnFormationAIActiveBehaviorChanged;
				if (onFormationAIActiveBehaviorChanged == null)
				{
					return;
				}
				onFormationAIActiveBehaviorChanged(formation);
			}
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x000D9540 File Offset: 0x000D7740
		public void AddTacticOption(TacticComponent tacticOption)
		{
			if (this.HasTeamAi)
			{
				this.TeamAI.AddTacticOption(tacticOption);
			}
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x000D9556 File Offset: 0x000D7756
		public void RemoveTacticOption(Type tacticType)
		{
			if (this.HasTeamAi)
			{
				this.TeamAI.RemoveTacticOption(tacticType);
			}
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000D956C File Offset: 0x000D776C
		public void ClearTacticOptions()
		{
			if (this.HasTeamAi)
			{
				this.TeamAI.ClearTacticOptions();
			}
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x000D9581 File Offset: 0x000D7781
		public void ResetTactic()
		{
			if (this.HasTeamAi)
			{
				this.TeamAI.ResetTactic(true);
			}
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x000D9598 File Offset: 0x000D7798
		public void AddTeamAI(TeamAIComponent teamAI, bool forceNotAIControlled = false)
		{
			this.TeamAI = teamAI;
			foreach (Formation formation in this.FormationsIncludingSpecialAndEmpty)
			{
				formation.SetControlledByAI(!forceNotAIControlled && (this != this.Mission.PlayerTeam || !this.IsPlayerGeneral), false);
			}
			this.TeamAI.InitializeDetachments(this.Mission);
			this.TeamAI.CreateMissionSpecificBehaviors();
			this.TeamAI.ResetTactic(true);
			foreach (Formation formation2 in this.FormationsIncludingSpecialAndEmpty)
			{
				if (formation2.CountOfUnits > 0)
				{
					formation2.AI.Tick();
				}
			}
			this.TeamAI.TickOccasionally();
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x000D9694 File Offset: 0x000D7894
		public void DelegateCommandToAI()
		{
			foreach (Formation formation in this.FormationsIncludingEmpty)
			{
				formation.SetControlledByAI(true, false);
			}
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x000D96E8 File Offset: 0x000D78E8
		public void RearrangeFormationsAccordingToFilter([TupleElementNames(new string[]
		{
			"formation",
			"troopCount",
			"troopFilter",
			"excludedAgents"
		})] List<ValueTuple<Formation, int, TroopTraitsMask, List<Agent>>> MassTransferData)
		{
			List<Formation> list = new List<Formation>();
			foreach (ValueTuple<Formation, int, TroopTraitsMask, List<Agent>> valueTuple in MassTransferData)
			{
				valueTuple.Item1.OnMassUnitTransferStart();
				if (valueTuple.Item1.GetReadonlyMovementOrderReference() == MovementOrder.MovementOrderStop && (valueTuple.Item1.CountOfUnits > 0 || valueTuple.Item2 > 0))
				{
					list.Add(valueTuple.Item1);
					valueTuple.Item1.SetMovementOrder(MovementOrder.MovementOrderMove(valueTuple.Item1.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None)));
				}
			}
			List<Agent>[] array = new List<Agent>[MassTransferData.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new List<Agent>();
			}
			List<FormationPocket> list2 = new List<FormationPocket>();
			for (int j = 0; j < MassTransferData.Count; j++)
			{
				TroopTraitsMask item = MassTransferData[j].Item3;
				Func<Agent, int> priorityFunction;
				TroopFilteringUtilities.GetPriorityFunction(item, out priorityFunction);
				int maxPriority = TroopFilteringUtilities.GetMaxPriority(item);
				list2.Add(new FormationPocket(priorityFunction, maxPriority, MassTransferData[j].Item2, j));
			}
			list2.RemoveAll((FormationPocket pfamv) => pfamv.TroopCount <= 0);
			list2 = (from pfamv in list2
			orderby pfamv.TroopCount
			select pfamv).ToList<FormationPocket>();
			list2 = (from pfamv in list2
			orderby pfamv.ScoreToSeek descending
			select pfamv).ToList<FormationPocket>();
			List<IFormationUnit> list3 = new List<IFormationUnit>();
			list3 = MassTransferData.SelectMany(([TupleElementNames(new string[]
			{
				"formation",
				"troopCount",
				"troopFilter",
				"excludedAgents"
			})] ValueTuple<Formation, int, TroopTraitsMask, List<Agent>> mtd) => mtd.Item1.DetachedUnits.Concat(mtd.Item1.Arrangement.GetAllUnits()).Except(mtd.Item4)).ToList<IFormationUnit>();
			int num = MassTransferData.Sum(([TupleElementNames(new string[]
			{
				"formation",
				"troopCount",
				"troopFilter",
				"excludedAgents"
			})] ValueTuple<Formation, int, TroopTraitsMask, List<Agent>> mtd) => mtd.Item4.Count);
			int k = MassTransferData.Sum(([TupleElementNames(new string[]
			{
				"formation",
				"troopCount",
				"troopFilter",
				"excludedAgents"
			})] ValueTuple<Formation, int, TroopTraitsMask, List<Agent>> mtd) => mtd.Item1.CountOfUnits) - num;
			int scoreToSeek = list2[0].ScoreToSeek;
			while (k > 0)
			{
				for (int l = 0; l < k; l++)
				{
					Agent agent = list3[l] as Agent;
					for (int m = 0; m < list2.Count; m++)
					{
						FormationPocket formationPocket = list2[m];
						int num2 = formationPocket.PriorityFunction(agent);
						if (scoreToSeek <= formationPocket.ScoreToSeek && num2 >= scoreToSeek)
						{
							array[formationPocket.Index].Add(agent);
							formationPocket.AddTroop();
							if (formationPocket.IsFormationPocketFilled())
							{
								list2.RemoveAt(m);
							}
							k--;
							list3[l] = list3[k];
							l--;
							break;
						}
						if (num2 > formationPocket.BestScoreSoFar)
						{
							formationPocket.SetBestScoreSoFar(num2);
						}
					}
				}
				if (list2.Count == 0)
				{
					break;
				}
				for (int n = 0; n < list2.Count; n++)
				{
					list2[n].UpdateScoreToSeek();
				}
				from pfamv in list2
				orderby pfamv.ScoreToSeek descending
				select pfamv;
				scoreToSeek = list2[0].ScoreToSeek;
			}
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				foreach (Agent agent2 in array[num3])
				{
					agent2.Formation = MassTransferData[num3].Item1;
				}
			}
			foreach (ValueTuple<Formation, int, TroopTraitsMask, List<Agent>> valueTuple2 in MassTransferData)
			{
				this.TriggerOnFormationsChanged(valueTuple2.Item1);
				valueTuple2.Item1.OnMassUnitTransferEnd();
				if (valueTuple2.Item1.CountOfUnits > 0 && !valueTuple2.Item1.OrderPositionIsValid)
				{
					Vec2 averagePositionOfUnits = valueTuple2.Item1.GetAveragePositionOfUnits(false, false);
					float terrainHeight = this.Mission.Scene.GetTerrainHeight(averagePositionOfUnits, true);
					this.Mission.Scene.GetHeightAtPoint(averagePositionOfUnits, BodyFlags.None, ref terrainHeight);
					Vec3 position = new Vec3(averagePositionOfUnits, terrainHeight, -1f);
					WorldPosition value = new WorldPosition(this.Mission.Scene, UIntPtr.Zero, position, false);
					valueTuple2.Item1.SetPositioning(new WorldPosition?(value), null, null);
				}
			}
			foreach (Formation formation in list)
			{
				formation.SetMovementOrder(MovementOrder.MovementOrderStop);
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060034BD RID: 13501 RVA: 0x000D9BFC File Offset: 0x000D7DFC
		// (set) Token: 0x060034BE RID: 13502 RVA: 0x000D9C04 File Offset: 0x000D7E04
		public Formation GeneralsFormation { get; set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060034BF RID: 13503 RVA: 0x000D9C0D File Offset: 0x000D7E0D
		// (set) Token: 0x060034C0 RID: 13504 RVA: 0x000D9C15 File Offset: 0x000D7E15
		public Formation BodyGuardFormation { get; set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060034C1 RID: 13505 RVA: 0x000D9C1E File Offset: 0x000D7E1E
		// (set) Token: 0x060034C2 RID: 13506 RVA: 0x000D9C26 File Offset: 0x000D7E26
		public Agent GeneralAgent { get; set; }

		// Token: 0x060034C3 RID: 13507 RVA: 0x000D9C30 File Offset: 0x000D7E30
		public void Tick(float dt)
		{
			if (!this._cachedEnemyDataForFleeing.IsEmpty<ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>>())
			{
				this._cachedEnemyDataForFleeing.Clear();
			}
			if (this.Mission.AllowAiTicking)
			{
				if (this.Mission.RetreatSide != BattleSideEnum.None && this.Side == this.Mission.RetreatSide)
				{
					using (List<Formation>.Enumerator enumerator = this.FormationsIncludingSpecialAndEmpty.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Formation formation = enumerator.Current;
							if (formation.CountOfUnits > 0)
							{
								formation.SetMovementOrder(MovementOrder.MovementOrderRetreat);
							}
						}
						goto IL_A8;
					}
				}
				if (this.TeamAI != null && this.HasBots)
				{
					this.TeamAI.Tick(dt);
				}
			}
			IL_A8:
			if (!GameNetwork.IsReplay)
			{
				if (this._tickDetachments)
				{
					this.DetachmentManager.TickDetachments();
				}
				foreach (Formation formation2 in this.FormationsIncludingSpecialAndEmpty)
				{
					if (formation2.CountOfUnits > 0)
					{
						formation2.Tick(dt);
					}
				}
			}
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000D9D5C File Offset: 0x000D7F5C
		public Formation GetFormation(FormationClass formationIndex)
		{
			return this.FormationsIncludingSpecialAndEmpty[(int)formationIndex];
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000D9D6C File Offset: 0x000D7F6C
		public void SetIsEnemyOf(Team otherTeam, bool isEnemyOf)
		{
			this.MBTeam.SetIsEnemyOf(otherTeam.MBTeam, isEnemyOf);
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new TeamSetIsEnemyOf(this.TeamIndex, otherTeam.TeamIndex, isEnemyOf));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000D9DBC File Offset: 0x000D7FBC
		public bool IsEnemyOf(Team otherTeam)
		{
			return this.MBTeam.IsEnemyOf(otherTeam.MBTeam);
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000D9DE0 File Offset: 0x000D7FE0
		public bool IsFriendOf(Team otherTeam)
		{
			return this == otherTeam || !this.MBTeam.IsEnemyOf(otherTeam.MBTeam);
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060034C8 RID: 13512 RVA: 0x000D9E0A File Offset: 0x000D800A
		public IEnumerable<Agent> Heroes
		{
			get
			{
				Agent main = Agent.Main;
				if (main != null && main.Team == this)
				{
					yield return main;
				}
				yield break;
			}
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000D9E1A File Offset: 0x000D801A
		public void AddAgentToTeam(Agent unit)
		{
			this._teamAgents.Add(unit);
			this._activeAgents.Add(unit);
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000D9E34 File Offset: 0x000D8034
		public void RemoveAgentFromTeam(Agent unit)
		{
			this._teamAgents.Remove(unit);
			this._activeAgents.Remove(unit);
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000D9E50 File Offset: 0x000D8050
		public void DeactivateAgent(Agent agent)
		{
			this._activeAgents.Remove(agent);
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000D9E60 File Offset: 0x000D8060
		public void OnAgentRemoved(Agent agent)
		{
			if (!GameNetwork.IsClientOrReplay)
			{
				foreach (Formation formation in this.FormationsIncludingSpecialAndEmpty)
				{
					formation.AI.OnAgentRemoved(agent);
				}
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060034CD RID: 13517 RVA: 0x000D9EC0 File Offset: 0x000D80C0
		public bool HasBots
		{
			get
			{
				foreach (Agent agent in this.ActiveAgents)
				{
					if (!agent.IsMount && !agent.IsPlayerControlled)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x060034CE RID: 13518 RVA: 0x000D9F24 File Offset: 0x000D8124
		public Agent Leader
		{
			get
			{
				if (Agent.Main != null && Agent.Main.Team == this)
				{
					return Agent.Main;
				}
				Agent agent = null;
				foreach (Agent agent2 in this.ActiveAgents)
				{
					if (agent == null || agent2.IsHero)
					{
						agent = agent2;
						if (agent.IsHero)
						{
							break;
						}
					}
				}
				return agent;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x060034CF RID: 13519 RVA: 0x000D9FA4 File Offset: 0x000D81A4
		// (set) Token: 0x060034D0 RID: 13520 RVA: 0x000D9FC4 File Offset: 0x000D81C4
		public static Team Invalid
		{
			get
			{
				Team result;
				if ((result = Team._invalid) == null)
				{
					result = (Team._invalid = new Team(MBTeam.InvalidTeam, BattleSideEnum.None, null, uint.MaxValue, uint.MaxValue, null));
				}
				return result;
			}
			internal set
			{
				Team._invalid = value;
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x060034D1 RID: 13521 RVA: 0x000D9FCC File Offset: 0x000D81CC
		public bool IsValid
		{
			get
			{
				return this.MBTeam.IsValid;
			}
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000D9FE8 File Offset: 0x000D81E8
		public override string ToString()
		{
			return this.MBTeam.ToString();
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x060034D3 RID: 13523 RVA: 0x000DA009 File Offset: 0x000D8209
		public bool HasTeamAi
		{
			get
			{
				return this.TeamAI != null;
			}
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000DA014 File Offset: 0x000D8214
		public void OnMissionEnded()
		{
			if (this.HasTeamAi)
			{
				this.TeamAI.OnMissionEnded();
			}
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000DA029 File Offset: 0x000D8229
		public void TriggerOnFormationsChanged(Formation formation)
		{
			Action<Team, Formation> onFormationsChanged = this.OnFormationsChanged;
			if (onFormationsChanged == null)
			{
				return;
			}
			onFormationsChanged(this, formation);
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x000DA03D File Offset: 0x000D823D
		public void TriggerOnFormationsChangedInDeployment()
		{
			Action<Team> onFormationsChangedInDeployment = this.OnFormationsChangedInDeployment;
			if (onFormationsChangedInDeployment == null)
			{
				return;
			}
			onFormationsChangedInDeployment(this);
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x000DA050 File Offset: 0x000D8250
		public OrderController GetOrderControllerOf(Agent agent)
		{
			OrderController orderController = this._orderControllers.FirstOrDefault((OrderController oc) => oc.Owner == agent);
			if (orderController == null)
			{
				orderController = new OrderController(this.Mission, this, agent);
				this._orderControllers.Add(orderController);
				orderController.OnOrderIssued += this.OrderController_OnOrderIssued;
			}
			return orderController;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x000DA0B8 File Offset: 0x000D82B8
		public void SetPlayerRole(bool isPlayerGeneral, bool isPlayerSergeant)
		{
			this.IsPlayerGeneral = isPlayerGeneral;
			this.IsPlayerSergeant = isPlayerSergeant;
			foreach (Formation formation in this.FormationsIncludingSpecialAndEmpty)
			{
				formation.SetControlledByAI(this != this.Mission.PlayerTeam || !this.IsPlayerGeneral, false);
			}
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x000DA134 File Offset: 0x000D8334
		public bool HasAnyEnemyTeamsWithAgents(bool ignoreMountedAgents)
		{
			foreach (Team team in this.Mission.Teams)
			{
				if (team != this && team.IsEnemyOf(this) && team.ActiveAgents.Count > 0)
				{
					if (ignoreMountedAgents)
					{
						using (List<Agent>.Enumerator enumerator2 = team.ActiveAgents.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (!enumerator2.Current.HasMount)
								{
									return true;
								}
							}
							continue;
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x000DA1F0 File Offset: 0x000D83F0
		public bool HasAnyFormationsIncludingSpecialThatIsNotEmpty()
		{
			using (List<Formation>.Enumerator enumerator = this.FormationsIncludingSpecialAndEmpty.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.CountOfUnits > 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x000DA24C File Offset: 0x000D844C
		public int GetFormationCount()
		{
			int num = 0;
			using (List<Formation>.Enumerator enumerator = this.FormationsIncludingEmpty.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.CountOfUnits > 0)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x000DA2A8 File Offset: 0x000D84A8
		public int GetAIControlledFormationCount()
		{
			int num = 0;
			foreach (Formation formation in this.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0 && formation.IsAIControlled)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060034DD RID: 13533 RVA: 0x000DA30C File Offset: 0x000D850C
		public Vec2 GetAveragePositionOfEnemies()
		{
			Vec2 vec = Vec2.Zero;
			int num = 0;
			foreach (Team team in this.Mission.Teams)
			{
				if (team.MBTeam.IsValid && this.IsEnemyOf(team))
				{
					foreach (Agent agent in team.ActiveAgents)
					{
						vec += agent.Position.AsVec2;
						num++;
					}
				}
			}
			if (num > 0)
			{
				vec *= 1f / (float)num;
				return vec;
			}
			return Vec2.Invalid;
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x000DA3F4 File Offset: 0x000D85F4
		public Vec2 GetAveragePosition()
		{
			Vec2 vec = Vec2.Zero;
			List<Agent> activeAgents = this.ActiveAgents;
			int num = 0;
			foreach (Agent agent in activeAgents)
			{
				vec += agent.Position.AsVec2;
				num++;
			}
			if (num > 0)
			{
				vec *= 1f / (float)num;
			}
			else
			{
				vec = Vec2.Invalid;
			}
			return vec;
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x000DA480 File Offset: 0x000D8680
		public WorldPosition GetMedianPosition(Vec2 averagePosition)
		{
			float num = float.MaxValue;
			Agent agent = null;
			foreach (Agent agent2 in this.ActiveAgents)
			{
				float num2 = agent2.Position.AsVec2.DistanceSquared(averagePosition);
				if (num2 <= num)
				{
					agent = agent2;
					num = num2;
				}
			}
			if (agent == null)
			{
				return WorldPosition.Invalid;
			}
			return agent.GetWorldPosition();
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x000DA508 File Offset: 0x000D8708
		public Vec2 GetWeightedAverageOfEnemies(Vec2 basePoint)
		{
			Vec2 vec = Vec2.Zero;
			float num = 0f;
			foreach (Team team in this.Mission.Teams)
			{
				if (team.MBTeam.IsValid && this.IsEnemyOf(team))
				{
					foreach (Agent agent in team.ActiveAgents)
					{
						Vec2 asVec = agent.Position.AsVec2;
						float lengthSquared = (basePoint - asVec).LengthSquared;
						float num2 = 1f / lengthSquared;
						vec += asVec * num2;
						num += num2;
					}
				}
			}
			if (num > 0f)
			{
				vec *= 1f / num;
				return vec;
			}
			return Vec2.Invalid;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x000DA620 File Offset: 0x000D8820
		public void DisableDetachmentTicking()
		{
			this._tickDetachments = false;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x000DA629 File Offset: 0x000D8829
		[Conditional("DEBUG")]
		private void TickTaskForceDebug()
		{
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x000DA62B File Offset: 0x000D882B
		[Conditional("DEBUG")]
		private void TickStandingPointDebug()
		{
		}

		// Token: 0x04001627 RID: 5671
		public readonly MBTeam MBTeam;

		// Token: 0x04001630 RID: 5680
		private List<OrderController> _orderControllers;

		// Token: 0x04001635 RID: 5685
		private MBList<Agent> _activeAgents;

		// Token: 0x04001636 RID: 5686
		private MBList<Agent> _teamAgents;

		// Token: 0x04001637 RID: 5687
		private bool _tickDetachments = true;

		// Token: 0x04001638 RID: 5688
		private MBList<ValueTuple<float, WorldPosition, int, Vec2, Vec2, bool>> _cachedEnemyDataForFleeing;

		// Token: 0x04001639 RID: 5689
		private bool _alreadyHasCustomOrderController;

		// Token: 0x0400163E RID: 5694
		private static Team _invalid;
	}
}
