using System;
using SandBox.Missions.MissionLogics.Arena;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions
{
	// Token: 0x0200002D RID: 45
	public class MissionArenaPracticeFightVM : ViewModel
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0001005D File Offset: 0x0000E25D
		public MissionArenaPracticeFightVM(ArenaPracticeFightMissionController practiceMissionController)
		{
			this._practiceMissionController = practiceMissionController;
			this._mission = practiceMissionController.Mission;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00010078 File Offset: 0x0000E278
		public void Tick()
		{
			this.IsPlayerPracticing = this._practiceMissionController.IsPlayerPracticing;
			Agent mainAgent = this._mission.MainAgent;
			if (mainAgent != null && mainAgent.IsActive())
			{
				int killCount = this._mission.MainAgent.KillCount;
				GameTexts.SetVariable("BEATEN_OPPONENT_COUNT", killCount);
				this.OpponentsBeatenText = GameTexts.FindText("str_beaten_opponent", null).ToString();
			}
			int remainingOpponentCount = this._practiceMissionController.RemainingOpponentCount;
			GameTexts.SetVariable("REMAINING_OPPONENT_COUNT", remainingOpponentCount);
			this.OpponentsRemainingText = GameTexts.FindText("str_remaining_opponent", null).ToString();
			this.UpdatePrizeText();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00010114 File Offset: 0x0000E314
		public void UpdatePrizeText()
		{
			bool remainingOpponentCount = this._practiceMissionController.RemainingOpponentCount != 0;
			int opponentCountBeatenByPlayer = this._practiceMissionController.OpponentCountBeatenByPlayer;
			int content = 0;
			if (!remainingOpponentCount)
			{
				content = 250;
			}
			else if (opponentCountBeatenByPlayer >= 3)
			{
				if (opponentCountBeatenByPlayer < 6)
				{
					content = 5;
				}
				else if (opponentCountBeatenByPlayer < 10)
				{
					content = 10;
				}
				else if (opponentCountBeatenByPlayer < 20)
				{
					content = 25;
				}
				else
				{
					content = 60;
				}
			}
			GameTexts.SetVariable("DENAR_AMOUNT", content);
			GameTexts.SetVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">");
			this.PrizeText = GameTexts.FindText("str_earned_denar", null).ToString();
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00010197 File Offset: 0x0000E397
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0001019F File Offset: 0x0000E39F
		[DataSourceProperty]
		public string OpponentsBeatenText
		{
			get
			{
				return this._opponentsBeatenText;
			}
			set
			{
				if (this._opponentsBeatenText != value)
				{
					this._opponentsBeatenText = value;
					base.OnPropertyChangedWithValue<string>(value, "OpponentsBeatenText");
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000101C2 File Offset: 0x0000E3C2
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x000101CA File Offset: 0x0000E3CA
		[DataSourceProperty]
		public string PrizeText
		{
			get
			{
				return this._prizeText;
			}
			set
			{
				if (this._prizeText != value)
				{
					this._prizeText = value;
					base.OnPropertyChangedWithValue<string>(value, "PrizeText");
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x000101ED File Offset: 0x0000E3ED
		// (set) Token: 0x060003BA RID: 954 RVA: 0x000101F5 File Offset: 0x0000E3F5
		[DataSourceProperty]
		public string OpponentsRemainingText
		{
			get
			{
				return this._opponentsRemainingText;
			}
			set
			{
				if (this._opponentsRemainingText != value)
				{
					this._opponentsRemainingText = value;
					base.OnPropertyChangedWithValue<string>(value, "OpponentsRemainingText");
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00010218 File Offset: 0x0000E418
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00010220 File Offset: 0x0000E420
		public bool IsPlayerPracticing
		{
			get
			{
				return this._isPlayerPracticing;
			}
			set
			{
				if (this._isPlayerPracticing != value)
				{
					this._isPlayerPracticing = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerPracticing");
				}
			}
		}

		// Token: 0x040001E5 RID: 485
		private readonly Mission _mission;

		// Token: 0x040001E6 RID: 486
		private readonly ArenaPracticeFightMissionController _practiceMissionController;

		// Token: 0x040001E7 RID: 487
		private string _opponentsBeatenText;

		// Token: 0x040001E8 RID: 488
		private string _opponentsRemainingText;

		// Token: 0x040001E9 RID: 489
		private bool _isPlayerPracticing;

		// Token: 0x040001EA RID: 490
		private string _prizeText;
	}
}
