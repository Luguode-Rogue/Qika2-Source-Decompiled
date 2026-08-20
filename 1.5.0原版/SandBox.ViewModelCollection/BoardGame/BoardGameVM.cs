using System;
using SandBox.BoardGames;
using SandBox.BoardGames.MissionLogics;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.BoardGame
{
	// Token: 0x02000065 RID: 101
	public class BoardGameVM : ViewModel
	{
		// Token: 0x0600063C RID: 1596 RVA: 0x00016BD8 File Offset: 0x00014DD8
		public BoardGameVM()
		{
			this._missionBoardGameHandler = Mission.Current.GetMissionBehavior<MissionBoardGameLogic>();
			this.BoardGameType = this._missionBoardGameHandler.CurrentBoardGame.ToString();
			this.IsGameUsingDice = this._missionBoardGameHandler.RequiresDiceRolling();
			this.DiceResult = "-";
			this.Instructions = new BoardGameInstructionsVM(this._missionBoardGameHandler.CurrentBoardGame);
			this.RefreshValues();
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00016C54 File Offset: 0x00014E54
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.RollDiceText = GameTexts.FindText("str_roll_dice", null).ToString();
			this.CloseText = GameTexts.FindText("str_close", null).ToString();
			this.ForfeitText = GameTexts.FindText("str_forfeit", null).ToString();
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00016CA9 File Offset: 0x00014EA9
		public void Activate()
		{
			this.SwitchTurns();
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00016CB1 File Offset: 0x00014EB1
		public void DiceRoll(int roll)
		{
			this.DiceResult = roll.ToString();
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00016CC0 File Offset: 0x00014EC0
		public void SwitchTurns()
		{
			this.IsPlayersTurn = (this._missionBoardGameHandler.Board.PlayerTurn == PlayerTurn.PlayerOne || this._missionBoardGameHandler.Board.PlayerTurn == PlayerTurn.PlayerOneWaiting);
			this.TurnOwnerText = (this.IsPlayersTurn ? GameTexts.FindText("str_your_turn", null).ToString() : GameTexts.FindText("str_opponents_turn", null).ToString());
			this.DiceResult = "-";
			this.CanRoll = (this.IsPlayersTurn && this.IsGameUsingDice);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00016D4D File Offset: 0x00014F4D
		public void ExecuteRoll()
		{
			if (this.CanRoll)
			{
				this._missionBoardGameHandler.RollDice();
				this.CanRoll = false;
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00016D6C File Offset: 0x00014F6C
		public void ExecuteForfeit()
		{
			if (this._missionBoardGameHandler.Board.IsReady && this._missionBoardGameHandler.IsGameInProgress)
			{
				TextObject textObject = new TextObject("{=azJulvrp}{?IS_BETTING}You are going to lose {BET_AMOUNT}{GOLD_ICON} if you forfeit.{newline}{?}{\\?}Do you really want to forfeit?", null);
				textObject.SetTextVariable("IS_BETTING", (this._missionBoardGameHandler.BetAmount > 0) ? 1 : 0);
				textObject.SetTextVariable("BET_AMOUNT", this._missionBoardGameHandler.BetAmount);
				textObject.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">");
				textObject.SetTextVariable("newline", "{=!}\n");
				InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_forfeit", null).ToString(), textObject.ToString(), true, true, new TextObject("{=aeouhelq}Yes", null).ToString(), new TextObject("{=8OkPHu4f}No", null).ToString(), new Action(this._missionBoardGameHandler.ForfeitGame), null, "", 0f, null, null, null), true, false);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00016E64 File Offset: 0x00015064
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM rollDiceKey = this.RollDiceKey;
			if (rollDiceKey == null)
			{
				return;
			}
			rollDiceKey.OnFinalize();
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00016E7C File Offset: 0x0001507C
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00016E84 File Offset: 0x00015084
		[DataSourceProperty]
		public BoardGameInstructionsVM Instructions
		{
			get
			{
				return this._instructions;
			}
			set
			{
				if (value != this._instructions)
				{
					this._instructions = value;
					base.OnPropertyChangedWithValue<BoardGameInstructionsVM>(value, "Instructions");
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00016EA2 File Offset: 0x000150A2
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00016EAA File Offset: 0x000150AA
		[DataSourceProperty]
		public bool CanRoll
		{
			get
			{
				return this._canRoll;
			}
			set
			{
				if (value != this._canRoll)
				{
					this._canRoll = value;
					base.OnPropertyChangedWithValue(value, "CanRoll");
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00016EC8 File Offset: 0x000150C8
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00016ED0 File Offset: 0x000150D0
		[DataSourceProperty]
		public bool IsPlayersTurn
		{
			get
			{
				return this._isPlayersTurn;
			}
			set
			{
				if (value != this._isPlayersTurn)
				{
					this._isPlayersTurn = value;
					base.OnPropertyChangedWithValue(value, "IsPlayersTurn");
				}
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00016EEE File Offset: 0x000150EE
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x00016EF6 File Offset: 0x000150F6
		[DataSourceProperty]
		public bool IsGameUsingDice
		{
			get
			{
				return this._isGameUsingDice;
			}
			set
			{
				if (value != this._isGameUsingDice)
				{
					this._isGameUsingDice = value;
					base.OnPropertyChangedWithValue(value, "IsGameUsingDice");
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00016F14 File Offset: 0x00015114
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x00016F1C File Offset: 0x0001511C
		[DataSourceProperty]
		public string DiceResult
		{
			get
			{
				return this._diceResult;
			}
			set
			{
				if (value != this._diceResult)
				{
					this._diceResult = value;
					base.OnPropertyChangedWithValue<string>(value, "DiceResult");
				}
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00016F3F File Offset: 0x0001513F
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00016F47 File Offset: 0x00015147
		[DataSourceProperty]
		public string RollDiceText
		{
			get
			{
				return this._rollDiceText;
			}
			set
			{
				if (value != this._rollDiceText)
				{
					this._rollDiceText = value;
					base.OnPropertyChangedWithValue<string>(value, "RollDiceText");
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00016F6A File Offset: 0x0001516A
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x00016F72 File Offset: 0x00015172
		[DataSourceProperty]
		public string TurnOwnerText
		{
			get
			{
				return this._turnOwnerText;
			}
			set
			{
				if (value != this._turnOwnerText)
				{
					this._turnOwnerText = value;
					base.OnPropertyChangedWithValue<string>(value, "TurnOwnerText");
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00016F95 File Offset: 0x00015195
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00016F9D File Offset: 0x0001519D
		[DataSourceProperty]
		public string BoardGameType
		{
			get
			{
				return this._boardGameType;
			}
			set
			{
				if (value != this._boardGameType)
				{
					this._boardGameType = value;
					base.OnPropertyChangedWithValue<string>(value, "BoardGameType");
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00016FC0 File Offset: 0x000151C0
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00016FC8 File Offset: 0x000151C8
		[DataSourceProperty]
		public string CloseText
		{
			get
			{
				return this._closeText;
			}
			set
			{
				if (value != this._closeText)
				{
					this._closeText = value;
					base.OnPropertyChangedWithValue<string>(value, "CloseText");
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00016FEB File Offset: 0x000151EB
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00016FF3 File Offset: 0x000151F3
		[DataSourceProperty]
		public string ForfeitText
		{
			get
			{
				return this._forfeitText;
			}
			set
			{
				if (value != this._forfeitText)
				{
					this._forfeitText = value;
					base.OnPropertyChangedWithValue<string>(value, "ForfeitText");
				}
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00017016 File Offset: 0x00015216
		public void SetRollDiceKey(HotKey key)
		{
			this.RollDiceKey = InputKeyItemVM.CreateFromHotKey(key, false);
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00017025 File Offset: 0x00015225
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0001702D File Offset: 0x0001522D
		[DataSourceProperty]
		public InputKeyItemVM RollDiceKey
		{
			get
			{
				return this._rollDiceKey;
			}
			set
			{
				if (value != this._rollDiceKey)
				{
					this._rollDiceKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "RollDiceKey");
				}
			}
		}

		// Token: 0x04000318 RID: 792
		private readonly MissionBoardGameLogic _missionBoardGameHandler;

		// Token: 0x04000319 RID: 793
		private BoardGameInstructionsVM _instructions;

		// Token: 0x0400031A RID: 794
		private string _turnOwnerText;

		// Token: 0x0400031B RID: 795
		private string _boardGameType;

		// Token: 0x0400031C RID: 796
		private bool _isGameUsingDice;

		// Token: 0x0400031D RID: 797
		private bool _isPlayersTurn;

		// Token: 0x0400031E RID: 798
		private bool _canRoll;

		// Token: 0x0400031F RID: 799
		private string _diceResult;

		// Token: 0x04000320 RID: 800
		private string _rollDiceText;

		// Token: 0x04000321 RID: 801
		private string _closeText;

		// Token: 0x04000322 RID: 802
		private string _forfeitText;

		// Token: 0x04000323 RID: 803
		private InputKeyItemVM _rollDiceKey;
	}
}
