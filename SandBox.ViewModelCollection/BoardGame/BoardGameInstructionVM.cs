using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.BoardGame
{
	// Token: 0x02000064 RID: 100
	public class BoardGameInstructionVM : ViewModel
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x00016A62 File Offset: 0x00014C62
		public BoardGameInstructionVM(CultureObject.BoardGameType game, int instructionIndex)
		{
			this._game = game;
			this._instructionIndex = instructionIndex;
			this.GameType = this._game.ToString();
			this.RefreshValues();
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00016A98 File Offset: 0x00014C98
		public override void RefreshValues()
		{
			base.RefreshValues();
			GameTexts.SetVariable("newline", "\n");
			this.TitleText = GameTexts.FindText("str_board_game_title", this._game.ToString() + "_" + this._instructionIndex).ToString();
			this.DescriptionText = GameTexts.FindText("str_board_game_instruction", this._game.ToString() + "_" + this._instructionIndex).ToString();
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00016B30 File Offset: 0x00014D30
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x00016B38 File Offset: 0x00014D38
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00016B56 File Offset: 0x00014D56
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00016B5E File Offset: 0x00014D5E
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00016B81 File Offset: 0x00014D81
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00016B89 File Offset: 0x00014D89
		[DataSourceProperty]
		public string DescriptionText
		{
			get
			{
				return this._descriptionText;
			}
			set
			{
				if (value != this._descriptionText)
				{
					this._descriptionText = value;
					base.OnPropertyChangedWithValue<string>(value, "DescriptionText");
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00016BAC File Offset: 0x00014DAC
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00016BB4 File Offset: 0x00014DB4
		[DataSourceProperty]
		public string GameType
		{
			get
			{
				return this._gameType;
			}
			set
			{
				if (value != this._gameType)
				{
					this._gameType = value;
					base.OnPropertyChangedWithValue<string>(value, "GameType");
				}
			}
		}

		// Token: 0x04000312 RID: 786
		private readonly CultureObject.BoardGameType _game;

		// Token: 0x04000313 RID: 787
		private readonly int _instructionIndex;

		// Token: 0x04000314 RID: 788
		private bool _isEnabled;

		// Token: 0x04000315 RID: 789
		private string _titleText;

		// Token: 0x04000316 RID: 790
		private string _descriptionText;

		// Token: 0x04000317 RID: 791
		private string _gameType;
	}
}
