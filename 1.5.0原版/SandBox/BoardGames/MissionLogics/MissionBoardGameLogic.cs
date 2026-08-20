using System;
using System.Linq;
using Helpers;
using SandBox.BoardGames.AI;
using SandBox.Conversation;
using SandBox.Conversation.MissionLogics;
using SandBox.Objects.Usables;
using SandBox.Source.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;

namespace SandBox.BoardGames.MissionLogics
{
	// Token: 0x02000105 RID: 261
	public class MissionBoardGameLogic : MissionLogic
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000CFA RID: 3322 RVA: 0x0005F03C File Offset: 0x0005D23C
		// (remove) Token: 0x06000CFB RID: 3323 RVA: 0x0005F074 File Offset: 0x0005D274
		public event Action GameStarted;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000CFC RID: 3324 RVA: 0x0005F0AC File Offset: 0x0005D2AC
		// (remove) Token: 0x06000CFD RID: 3325 RVA: 0x0005F0E4 File Offset: 0x0005D2E4
		public event Action GameEnded;

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0005F119 File Offset: 0x0005D319
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0005F121 File Offset: 0x0005D321
		public BoardGameBase Board { get; private set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0005F12A File Offset: 0x0005D32A
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0005F132 File Offset: 0x0005D332
		public BoardGameAIBase AIOpponent { get; private set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0005F13B File Offset: 0x0005D33B
		public bool IsOpposingAgentMovingToPlayingChair
		{
			get
			{
				return BoardGameAgentBehavior.IsAgentMovingToChair(this.OpposingAgent);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x0005F148 File Offset: 0x0005D348
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x0005F150 File Offset: 0x0005D350
		public bool IsGameInProgress { get; private set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x0005F159 File Offset: 0x0005D359
		public BoardGameHelper.BoardGameState BoardGameFinalState
		{
			get
			{
				return this._boardGameState;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0005F161 File Offset: 0x0005D361
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x0005F169 File Offset: 0x0005D369
		public CultureObject.BoardGameType CurrentBoardGame { get; private set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0005F172 File Offset: 0x0005D372
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x0005F17A File Offset: 0x0005D37A
		public BoardGameHelper.AIDifficulty Difficulty { get; private set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0005F183 File Offset: 0x0005D383
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x0005F18B File Offset: 0x0005D38B
		public int BetAmount { get; private set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0005F194 File Offset: 0x0005D394
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x0005F19C File Offset: 0x0005D39C
		public Agent OpposingAgent { get; private set; }

		// Token: 0x06000D0E RID: 3342 RVA: 0x0005F1A8 File Offset: 0x0005D3A8
		public override void AfterStart()
		{
			base.AfterStart();
			this._opposingChair = base.Mission.Scene.FindEntityWithTag("gambler_npc").CollectScriptComponentsIncludingChildrenRecursive<Chair>().FirstOrDefault<Chair>();
			this._playerChair = base.Mission.Scene.FindEntityWithTag("gambler_player").CollectScriptComponentsIncludingChildrenRecursive<Chair>().FirstOrDefault<Chair>();
			foreach (StandingPoint standingPoint in this._opposingChair.StandingPoints)
			{
				standingPoint.IsDisabledForPlayers = true;
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0005F250 File Offset: 0x0005D450
		public void SetStartingPlayer(bool playerOneStarts)
		{
			this._startingPlayer = (playerOneStarts ? PlayerTurn.PlayerOne : PlayerTurn.PlayerTwo);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0005F25F File Offset: 0x0005D45F
		public void StartBoardGame()
		{
			this._startingBoardGame = true;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0005F268 File Offset: 0x0005D468
		private void BoardGameInit(CultureObject.BoardGameType game)
		{
			if (this.Board == null)
			{
				switch (game)
				{
				case CultureObject.BoardGameType.Seega:
					this.Board = new BoardGameSeega(this, this._startingPlayer);
					this.AIOpponent = new BoardGameAISeega(this.Difficulty, this);
					break;
				case CultureObject.BoardGameType.Puluc:
					this.Board = new BoardGamePuluc(this, this._startingPlayer);
					this.AIOpponent = new BoardGameAIPuluc(this.Difficulty, this);
					break;
				case CultureObject.BoardGameType.Konane:
					this.Board = new BoardGameKonane(this, this._startingPlayer);
					this.AIOpponent = new BoardGameAIKonane(this.Difficulty, this);
					break;
				case CultureObject.BoardGameType.MuTorere:
					this.Board = new BoardGameMuTorere(this, this._startingPlayer);
					this.AIOpponent = new BoardGameAIMuTorere(this.Difficulty, this);
					break;
				case CultureObject.BoardGameType.Tablut:
					this.Board = new BoardGameTablut(this, this._startingPlayer);
					this.AIOpponent = new BoardGameAITablut(this.Difficulty, this);
					break;
				case CultureObject.BoardGameType.BaghChal:
					this.Board = new BoardGameBaghChal(this, this._startingPlayer);
					this.AIOpponent = new BoardGameAIBaghChal(this.Difficulty, this);
					break;
				default:
					Debug.FailedAssert("[DEBUG]No board with this name was found.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\BoardGames\\MissionLogics\\MissionBoardGameLogic.cs", "BoardGameInit", 119);
					break;
				}
				this.Board.Initialize();
				if (this.AIOpponent != null)
				{
					this.AIOpponent.Initialize();
				}
			}
			else
			{
				this.Board.SetStartingPlayer(this._startingPlayer);
				this.Board.InitializeUnits();
				this.Board.InitializeCapturedUnitsZones();
				this.Board.Reset();
				if (this.AIOpponent != null)
				{
					this.AIOpponent.SetDifficulty(this.Difficulty);
					this.AIOpponent.Initialize();
				}
			}
			if (this.Handler != null)
			{
				this.Handler.Install();
			}
			this._boardGameState = BoardGameHelper.BoardGameState.None;
			this.IsGameInProgress = true;
			this._isTavernGame = (CampaignMission.Current.Location == Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("tavern"));
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0005F464 File Offset: 0x0005D664
		public override void OnMissionTick(float dt)
		{
			if (base.Mission.IsInPhotoMode)
			{
				return;
			}
			if (this._startingBoardGame)
			{
				this._startingBoardGame = false;
				this.BoardGameInit(this.CurrentBoardGame);
				Action gameStarted = this.GameStarted;
				if (gameStarted == null)
				{
					return;
				}
				gameStarted();
				return;
			}
			else
			{
				if (this.IsGameInProgress)
				{
					this.Board.Tick(dt);
					return;
				}
				if (this.OpposingAgent != null && this.OpposingAgent.IsHero && Hero.OneToOneConversationHero == null && this.CheckIfBothSidesAreSitting())
				{
					this.StartBoardGame();
				}
				return;
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0005F4EC File Offset: 0x0005D6EC
		public void DetectOpposingAgent()
		{
			foreach (Agent agent in Mission.Current.Agents)
			{
				if (agent == ConversationMission.OneToOneConversationAgent)
				{
					this.OpposingAgent = agent;
					if (agent.IsHero)
					{
						BoardGameAgentBehavior.AddTargetChair(this.OpposingAgent, this._opposingChair);
					}
					AgentNavigator agentNavigator = this.OpposingAgent.GetComponent<CampaignAgentComponent>().AgentNavigator;
					this._specialTagCacheOfOpposingHero = agentNavigator.SpecialTargetTag;
					agentNavigator.SpecialTargetTag = "gambler_npc";
					break;
				}
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0005F590 File Offset: 0x0005D790
		public bool CheckIfBothSidesAreSitting()
		{
			return Agent.Main != null && this.OpposingAgent != null && this._playerChair.IsAgentFullySitting(Agent.Main) && this._opposingChair.IsAgentFullySitting(this.OpposingAgent);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0005F5C8 File Offset: 0x0005D7C8
		public void PlayerOneWon(string message = "str_boardgame_victory_message")
		{
			Agent opposingAgent = this.OpposingAgent;
			this.SetGameOver(GameOverEnum.PlayerOneWon);
			this.ShowInquiry(message, opposingAgent);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0005F5EC File Offset: 0x0005D7EC
		public void PlayerTwoWon(string message = "str_boardgame_defeat_message")
		{
			Agent opposingAgent = this.OpposingAgent;
			this.SetGameOver(GameOverEnum.PlayerTwoWon);
			this.ShowInquiry(message, opposingAgent);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0005F610 File Offset: 0x0005D810
		public void GameWasDraw(string message = "str_boardgame_draw_message")
		{
			Agent opposingAgent = this.OpposingAgent;
			this.SetGameOver(GameOverEnum.Draw);
			this.ShowInquiry(message, opposingAgent);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0005F634 File Offset: 0x0005D834
		private void ShowInquiry(string message, Agent conversationAgent)
		{
			InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_boardgame", null).ToString(), GameTexts.FindText(message, null).ToString(), true, false, GameTexts.FindText("str_ok", null).ToString(), "", delegate()
			{
				this.StartConversationWithOpponentAfterGameEnd(conversationAgent);
			}, null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0005F6AE File Offset: 0x0005D8AE
		private void StartConversationWithOpponentAfterGameEnd(Agent conversationAgent)
		{
			MissionConversationLogic.Current.StartConversation(conversationAgent, false, false);
			this._boardGameState = BoardGameHelper.BoardGameState.None;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0005F6C4 File Offset: 0x0005D8C4
		public void SetGameOver(GameOverEnum gameOverInfo)
		{
			base.Mission.MainAgent.ClearTargetFrame();
			if (this.Handler != null && gameOverInfo != GameOverEnum.PlayerCanceledTheGame)
			{
				this.Handler.Uninstall();
			}
			Hero opposingHero = this.OpposingAgent.IsHero ? ((CharacterObject)this.OpposingAgent.Character).HeroObject : null;
			switch (gameOverInfo)
			{
			case GameOverEnum.PlayerOneWon:
				this._boardGameState = BoardGameHelper.BoardGameState.Win;
				break;
			case GameOverEnum.PlayerTwoWon:
				this._boardGameState = BoardGameHelper.BoardGameState.Loss;
				break;
			case GameOverEnum.Draw:
				this._boardGameState = BoardGameHelper.BoardGameState.Draw;
				break;
			case GameOverEnum.PlayerCanceledTheGame:
				this._boardGameState = BoardGameHelper.BoardGameState.None;
				break;
			}
			if (gameOverInfo != GameOverEnum.PlayerCanceledTheGame)
			{
				CampaignEventDispatcher.Instance.OnPlayerBoardGameOver(opposingHero, this._boardGameState);
			}
			Action gameEnded = this.GameEnded;
			if (gameEnded != null)
			{
				gameEnded();
			}
			BoardGameAgentBehavior.RemoveBoardGameBehaviorOfAgent(this.OpposingAgent);
			this.OpposingAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.SpecialTargetTag = this._specialTagCacheOfOpposingHero;
			this.OpposingAgent = null;
			this.IsGameInProgress = false;
			BoardGameAIBase aiopponent = this.AIOpponent;
			if (aiopponent == null)
			{
				return;
			}
			aiopponent.OnSetGameOver();
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0005F7C8 File Offset: 0x0005D9C8
		public void ForfeitGame()
		{
			this.Board.SetGameOverInfo(GameOverEnum.PlayerTwoWon);
			Agent opposingAgent = this.OpposingAgent;
			this.SetGameOver(this.Board.GameOverInfo);
			this.StartConversationWithOpponentAfterGameEnd(opposingAgent);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0005F800 File Offset: 0x0005DA00
		public void AIForfeitGame()
		{
			this.Board.SetGameOverInfo(GameOverEnum.PlayerOneWon);
			this.SetGameOver(this.Board.GameOverInfo);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0005F81F File Offset: 0x0005DA1F
		public void RollDice()
		{
			this.Board.RollDice();
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0005F82C File Offset: 0x0005DA2C
		public bool RequiresDiceRolling()
		{
			switch (this.CurrentBoardGame)
			{
			case CultureObject.BoardGameType.Seega:
				return false;
			case CultureObject.BoardGameType.Puluc:
				return true;
			case CultureObject.BoardGameType.Konane:
				return false;
			case CultureObject.BoardGameType.MuTorere:
				return false;
			case CultureObject.BoardGameType.Tablut:
				return false;
			case CultureObject.BoardGameType.BaghChal:
				return false;
			default:
				return false;
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0005F86D File Offset: 0x0005DA6D
		public void SetBetAmount(int bet)
		{
			this.BetAmount = bet;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0005F876 File Offset: 0x0005DA76
		public void SetCurrentDifficulty(BoardGameHelper.AIDifficulty difficulty)
		{
			this.Difficulty = difficulty;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0005F87F File Offset: 0x0005DA7F
		public void SetBoardGame(CultureObject.BoardGameType game)
		{
			this.CurrentBoardGame = game;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0005F888 File Offset: 0x0005DA88
		protected override void OnEndMission()
		{
			base.OnEndMission();
			if (this.IsGameInProgress)
			{
				this.SetGameOver(GameOverEnum.PlayerCanceledTheGame);
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0005F89F File Offset: 0x0005DA9F
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = true;
			return null;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0005F8A8 File Offset: 0x0005DAA8
		public static bool IsBoardGameAvailable()
		{
			Mission mission = Mission.Current;
			MissionBoardGameLogic missionBoardGameLogic = (mission != null) ? mission.GetMissionBehavior<MissionBoardGameLogic>() : null;
			Mission mission2 = Mission.Current;
			return ((mission2 != null) ? mission2.Scene : null) != null && missionBoardGameLogic != null && Mission.Current.Scene.FindEntityWithTag("boardgame") != null && missionBoardGameLogic.OpposingAgent == null;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0005F90C File Offset: 0x0005DB0C
		public static bool IsThereActiveBoardGameWithHero(Hero hero)
		{
			Mission mission = Mission.Current;
			MissionBoardGameLogic missionBoardGameLogic = (mission != null) ? mission.GetMissionBehavior<MissionBoardGameLogic>() : null;
			Mission mission2 = Mission.Current;
			if (((mission2 != null) ? mission2.Scene : null) != null && Mission.Current.Scene.FindEntityWithTag("boardgame") != null && missionBoardGameLogic != null)
			{
				Agent opposingAgent = missionBoardGameLogic.OpposingAgent;
				return ((opposingAgent != null) ? opposingAgent.Character : null) == hero.CharacterObject;
			}
			return false;
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0005F97F File Offset: 0x0005DB7F
		public override void OnAgentInteraction(Agent userAgent, Agent agent, sbyte agentBoneIndex)
		{
			if (Campaign.Current.GameMode == CampaignGameMode.Campaign && !Campaign.Current.ConversationManager.IsConversationInProgress && this.IsThereAgentAction(userAgent, agent))
			{
				Mission.Current.GetMissionBehavior<MissionConversationLogic>().StartConversation(agent, false, false);
			}
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0005F9BB File Offset: 0x0005DBBB
		public override bool IsThereAgentAction(Agent userAgent, Agent otherAgent)
		{
			return userAgent.IsMainAgent && this._playerChair.IsAgentFullySitting(Agent.Main) && this._opposingChair.IsAgentFullySitting(otherAgent);
		}

		// Token: 0x04000599 RID: 1433
		private const string BoardGameEntityTag = "boardgame";

		// Token: 0x0400059A RID: 1434
		private const string SpecialTargetGamblerNpcTag = "gambler_npc";

		// Token: 0x0400059D RID: 1437
		public IBoardGameHandler Handler;

		// Token: 0x0400059E RID: 1438
		private PlayerTurn _startingPlayer = PlayerTurn.PlayerTwo;

		// Token: 0x0400059F RID: 1439
		private Chair _playerChair;

		// Token: 0x040005A0 RID: 1440
		private Chair _opposingChair;

		// Token: 0x040005A1 RID: 1441
		private string _specialTagCacheOfOpposingHero;

		// Token: 0x040005A2 RID: 1442
		private bool _isTavernGame;

		// Token: 0x040005A3 RID: 1443
		private bool _startingBoardGame;

		// Token: 0x040005A4 RID: 1444
		private BoardGameHelper.BoardGameState _boardGameState;
	}
}
