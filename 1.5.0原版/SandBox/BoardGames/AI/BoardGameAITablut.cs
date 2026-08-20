using System;
using Helpers;
using SandBox.BoardGames.MissionLogics;

namespace SandBox.BoardGames.AI
{
	// Token: 0x0200010C RID: 268
	public class BoardGameAITablut : BoardGameAIBase
	{
		// Token: 0x06000D6A RID: 3434 RVA: 0x000615C6 File Offset: 0x0005F7C6
		public BoardGameAITablut(BoardGameHelper.AIDifficulty difficulty, MissionBoardGameLogic boardGameHandler) : base(difficulty, boardGameHandler)
		{
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x000615D0 File Offset: 0x0005F7D0
		public override void Initialize()
		{
			base.Initialize();
			BoardGameAITablut.Board = (base.BoardGameHandler.Board as BoardGameTablut);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x000615ED File Offset: 0x0005F7ED
		public override void OnSetGameOver()
		{
			base.OnSetGameOver();
			BoardGameAITablut.Board = null;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x000615FC File Offset: 0x0005F7FC
		public override Move CalculateMovementStageMove()
		{
			Move openingMove;
			openingMove.GoalTile = null;
			openingMove.Unit = null;
			if (BoardGameAITablut.Board.IsReady)
			{
				BoardGameTablut.BoardInformation initialBoardState = BoardGameAITablut.Board.TakeBoardSnapshot();
				TreeNodeTablut treeNodeTablut = TreeNodeTablut.CreateTreeAndReturnRootNode(initialBoardState, this.MaxDepth);
				int num = 0;
				while (num < this._sampleCount && !base.AbortRequested)
				{
					treeNodeTablut.SelectAction();
					num++;
				}
				if (!base.AbortRequested)
				{
					BoardGameAITablut.Board.UndoMove(ref initialBoardState);
					TreeNodeTablut childWithBestScore = treeNodeTablut.GetChildWithBestScore();
					if (childWithBestScore != null)
					{
						openingMove = childWithBestScore.OpeningMove;
					}
				}
			}
			if (!base.AbortRequested)
			{
				bool isValid = openingMove.IsValid;
			}
			return openingMove;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00061698 File Offset: 0x0005F898
		protected override void InitializeDifficulty()
		{
			switch (base.Difficulty)
			{
			case BoardGameHelper.AIDifficulty.Easy:
				this.MaxDepth = 3;
				this._sampleCount = 30000;
				return;
			case BoardGameHelper.AIDifficulty.Normal:
				this.MaxDepth = 4;
				this._sampleCount = 47000;
				return;
			case BoardGameHelper.AIDifficulty.Hard:
				this.MaxDepth = 5;
				this._sampleCount = 64000;
				return;
			default:
				return;
			}
		}

		// Token: 0x040005BD RID: 1469
		public static BoardGameTablut Board;

		// Token: 0x040005BE RID: 1470
		private int _sampleCount;
	}
}
