using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.BoardGame
{
	// Token: 0x02000063 RID: 99
	public class BoardGameInstructionsVM : ViewModel
	{
		// Token: 0x0600061F RID: 1567 RVA: 0x000166A0 File Offset: 0x000148A0
		public BoardGameInstructionsVM(CultureObject.BoardGameType boardGameType)
		{
			this._boardGameType = boardGameType;
			this.InstructionList = new MBBindingList<BoardGameInstructionVM>();
			for (int i = 0; i < this.GetNumberOfInstructions(this._boardGameType); i++)
			{
				this.InstructionList.Add(new BoardGameInstructionVM(this._boardGameType, i));
			}
			this._currentInstructionIndex = 0;
			if (this.InstructionList.Count > 0)
			{
				this.InstructionList[0].IsEnabled = true;
			}
			this.RefreshValues();
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00016720 File Offset: 0x00014920
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.InstructionsText = GameTexts.FindText("str_how_to_play", null).ToString();
			this.PreviousText = GameTexts.FindText("str_previous", null).ToString();
			this.NextText = GameTexts.FindText("str_next", null).ToString();
			this.InstructionList.ApplyActionOnAllItems(delegate(BoardGameInstructionVM x)
			{
				x.RefreshValues();
			});
			if (this._currentInstructionIndex >= 0 && this._currentInstructionIndex < this.InstructionList.Count)
			{
				TextObject textObject = new TextObject("{=hUSmlhNh}{CURRENT_PAGE}/{TOTAL_PAGES}", null);
				textObject.SetTextVariable("CURRENT_PAGE", (this._currentInstructionIndex + 1).ToString());
				textObject.SetTextVariable("TOTAL_PAGES", this.InstructionList.Count.ToString());
				this.CurrentPageText = textObject.ToString();
				this.IsPreviousButtonEnabled = (this._currentInstructionIndex != 0);
				this.IsNextButtonEnabled = (this._currentInstructionIndex < this.InstructionList.Count - 1);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001683C File Offset: 0x00014A3C
		public void ExecuteShowPrevious()
		{
			if (this._currentInstructionIndex > 0 && this._currentInstructionIndex < this.InstructionList.Count)
			{
				this.InstructionList[this._currentInstructionIndex].IsEnabled = false;
				this._currentInstructionIndex--;
				this.InstructionList[this._currentInstructionIndex].IsEnabled = true;
				this.RefreshValues();
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000168A8 File Offset: 0x00014AA8
		public void ExecuteShowNext()
		{
			if (this._currentInstructionIndex >= 0 && this._currentInstructionIndex < this.InstructionList.Count - 1)
			{
				this.InstructionList[this._currentInstructionIndex].IsEnabled = false;
				this._currentInstructionIndex++;
				this.InstructionList[this._currentInstructionIndex].IsEnabled = true;
				this.RefreshValues();
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00016915 File Offset: 0x00014B15
		private int GetNumberOfInstructions(CultureObject.BoardGameType game)
		{
			switch (game)
			{
			case CultureObject.BoardGameType.Seega:
				return 4;
			case CultureObject.BoardGameType.Puluc:
				return 5;
			case CultureObject.BoardGameType.Konane:
				return 3;
			case CultureObject.BoardGameType.MuTorere:
				return 2;
			case CultureObject.BoardGameType.Tablut:
				return 4;
			case CultureObject.BoardGameType.BaghChal:
				return 4;
			default:
				return 0;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00016944 File Offset: 0x00014B44
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0001694C File Offset: 0x00014B4C
		[DataSourceProperty]
		public bool IsPreviousButtonEnabled
		{
			get
			{
				return this._isPreviousButtonEnabled;
			}
			set
			{
				if (value != this._isPreviousButtonEnabled)
				{
					this._isPreviousButtonEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsPreviousButtonEnabled");
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001696A File Offset: 0x00014B6A
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00016972 File Offset: 0x00014B72
		[DataSourceProperty]
		public bool IsNextButtonEnabled
		{
			get
			{
				return this._isNextButtonEnabled;
			}
			set
			{
				if (value != this._isNextButtonEnabled)
				{
					this._isNextButtonEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsNextButtonEnabled");
				}
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00016990 File Offset: 0x00014B90
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00016998 File Offset: 0x00014B98
		[DataSourceProperty]
		public string InstructionsText
		{
			get
			{
				return this._instructionsText;
			}
			set
			{
				if (value != this._instructionsText)
				{
					this._instructionsText = value;
					base.OnPropertyChangedWithValue<string>(value, "InstructionsText");
				}
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x000169BB File Offset: 0x00014BBB
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x000169C3 File Offset: 0x00014BC3
		[DataSourceProperty]
		public string PreviousText
		{
			get
			{
				return this._previousText;
			}
			set
			{
				if (value != this._previousText)
				{
					this._previousText = value;
					base.OnPropertyChangedWithValue<string>(value, "PreviousText");
				}
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x000169E6 File Offset: 0x00014BE6
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x000169EE File Offset: 0x00014BEE
		[DataSourceProperty]
		public string NextText
		{
			get
			{
				return this._nextText;
			}
			set
			{
				if (value != this._nextText)
				{
					this._nextText = value;
					base.OnPropertyChangedWithValue<string>(value, "NextText");
				}
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00016A11 File Offset: 0x00014C11
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x00016A19 File Offset: 0x00014C19
		[DataSourceProperty]
		public string CurrentPageText
		{
			get
			{
				return this._currentPageText;
			}
			set
			{
				if (value != this._currentPageText)
				{
					this._currentPageText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentPageText");
				}
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00016A3C File Offset: 0x00014C3C
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00016A44 File Offset: 0x00014C44
		[DataSourceProperty]
		public MBBindingList<BoardGameInstructionVM> InstructionList
		{
			get
			{
				return this._instructionList;
			}
			set
			{
				if (value != this._instructionList)
				{
					this._instructionList = value;
					base.OnPropertyChangedWithValue<MBBindingList<BoardGameInstructionVM>>(value, "InstructionList");
				}
			}
		}

		// Token: 0x04000309 RID: 777
		private readonly CultureObject.BoardGameType _boardGameType;

		// Token: 0x0400030A RID: 778
		private int _currentInstructionIndex;

		// Token: 0x0400030B RID: 779
		private bool _isPreviousButtonEnabled;

		// Token: 0x0400030C RID: 780
		private bool _isNextButtonEnabled;

		// Token: 0x0400030D RID: 781
		private string _instructionsText;

		// Token: 0x0400030E RID: 782
		private string _previousText;

		// Token: 0x0400030F RID: 783
		private string _nextText;

		// Token: 0x04000310 RID: 784
		private string _currentPageText;

		// Token: 0x04000311 RID: 785
		private MBBindingList<BoardGameInstructionVM> _instructionList;
	}
}
