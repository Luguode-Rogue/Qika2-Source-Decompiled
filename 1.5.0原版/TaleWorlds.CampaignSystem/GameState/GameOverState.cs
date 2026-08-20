using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003A9 RID: 937
	public class GameOverState : GameState
	{
		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x060036C1 RID: 14017 RVA: 0x000DF063 File Offset: 0x000DD263
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x060036C2 RID: 14018 RVA: 0x000DF066 File Offset: 0x000DD266
		// (set) Token: 0x060036C3 RID: 14019 RVA: 0x000DF06E File Offset: 0x000DD26E
		public IGameOverStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x060036C4 RID: 14020 RVA: 0x000DF077 File Offset: 0x000DD277
		// (set) Token: 0x060036C5 RID: 14021 RVA: 0x000DF07F File Offset: 0x000DD27F
		public GameOverState.GameOverReason Reason { get; private set; }

		// Token: 0x060036C6 RID: 14022 RVA: 0x000DF088 File Offset: 0x000DD288
		public GameOverState()
		{
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000DF090 File Offset: 0x000DD290
		public GameOverState(GameOverState.GameOverReason reason)
		{
			this.Reason = reason;
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x000DF09F File Offset: 0x000DD29F
		public static GameOverState CreateForVictory()
		{
			Game game = Game.Current;
			if (game == null)
			{
				return null;
			}
			return game.GameStateManager.CreateState<GameOverState>(new object[]
			{
				GameOverState.GameOverReason.Victory
			});
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000DF0C5 File Offset: 0x000DD2C5
		public static GameOverState CreateForRetirement()
		{
			Game game = Game.Current;
			if (game == null)
			{
				return null;
			}
			return game.GameStateManager.CreateState<GameOverState>(new object[]
			{
				GameOverState.GameOverReason.Retirement
			});
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000DF0EB File Offset: 0x000DD2EB
		public static GameOverState CreateForClanDestroyed()
		{
			Game game = Game.Current;
			if (game == null)
			{
				return null;
			}
			return game.GameStateManager.CreateState<GameOverState>(new object[]
			{
				GameOverState.GameOverReason.ClanDestroyed
			});
		}

		// Token: 0x04000F5C RID: 3932
		private IGameOverStateHandler _handler;

		// Token: 0x020007A0 RID: 1952
		public enum GameOverReason
		{
			// Token: 0x04001FC9 RID: 8137
			Retirement,
			// Token: 0x04001FCA RID: 8138
			ClanDestroyed,
			// Token: 0x04001FCB RID: 8139
			Victory
		}
	}
}
