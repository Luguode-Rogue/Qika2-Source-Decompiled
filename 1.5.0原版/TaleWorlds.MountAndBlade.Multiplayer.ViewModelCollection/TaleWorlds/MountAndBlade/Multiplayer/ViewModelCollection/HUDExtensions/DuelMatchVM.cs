using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.HUDExtensions
{
	// Token: 0x02000093 RID: 147
	public class DuelMatchVM : ViewModel
	{
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0002C070 File Offset: 0x0002A270
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x0002C078 File Offset: 0x0002A278
		public MissionPeer FirstPlayerPeer { get; private set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0002C081 File Offset: 0x0002A281
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x0002C089 File Offset: 0x0002A289
		public MissionPeer SecondPlayerPeer { get; private set; }

		// Token: 0x06000E4F RID: 3663 RVA: 0x0002C092 File Offset: 0x0002A292
		public DuelMatchVM()
		{
			this.IsEnabled = false;
			this._duelCountdownText = new TextObject("{=cO2FDHCa}Duel with {OPPONENT_NAME} is starting in {DUEL_REMAINING_TIME} seconds.", null);
			this.RefreshValues();
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0002C0B8 File Offset: 0x0002A2B8
		public void OnDuelPrepStarted(MissionPeer opponentPeer, int prepDuration)
		{
			this._prepTimeRemaining = (float)prepDuration;
			GameTexts.SetVariable("OPPONENT_NAME", opponentPeer.DisplayedName);
			this.IsPreparing = true;
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0002C0DC File Offset: 0x0002A2DC
		public void Tick(float dt)
		{
			if (this._prepTimeRemaining > 0f)
			{
				GameTexts.SetVariable("DUEL_REMAINING_TIME", (float)MathF.Ceiling(this._prepTimeRemaining));
				this.CountdownMessage = this._duelCountdownText.ToString();
				this._prepTimeRemaining -= dt;
				return;
			}
			this.IsPreparing = false;
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0002C134 File Offset: 0x0002A334
		public void OnDuelStarted(MissionPeer firstPeer, MissionPeer secondPeer, int arenaType)
		{
			this.FirstPlayerPeer = firstPeer;
			this.SecondPlayerPeer = secondPeer;
			this.FirstPlayerScore = 0;
			this.SecondPlayerScore = 0;
			this.FirstPlayer = new MPPlayerVM(firstPeer);
			this.SecondPlayer = new MPPlayerVM(secondPeer);
			this.FirstPlayer.RefreshDivision(true);
			this.SecondPlayer.RefreshDivision(true);
			this.ArenaType = arenaType;
			this.UpdateScore();
			this.IsEnabled = true;
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0002C1A1 File Offset: 0x0002A3A1
		public void OnDuelEnded()
		{
			this.FirstPlayerPeer = null;
			this.SecondPlayerPeer = null;
			this.IsEnabled = false;
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0002C1B8 File Offset: 0x0002A3B8
		public void OnPeerScored(MissionPeer peer)
		{
			if (peer == this.FirstPlayerPeer)
			{
				int num = this.FirstPlayerScore;
				this.FirstPlayerScore = num + 1;
			}
			else if (peer == this.SecondPlayerPeer)
			{
				int num = this.SecondPlayerScore;
				this.SecondPlayerScore = num + 1;
			}
			this.UpdateScore();
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0002C1FF File Offset: 0x0002A3FF
		public void RefreshNames(bool changeGenericNames = false)
		{
			if (changeGenericNames)
			{
				this.FirstPlayer.Name = this.FirstPlayerPeer.DisplayedName;
				this.SecondPlayer.Name = this.SecondPlayerPeer.DisplayedName;
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0002C230 File Offset: 0x0002A430
		private void UpdateScore()
		{
			GameTexts.SetVariable("LEFT", this.FirstPlayerScore);
			GameTexts.SetVariable("RIGHT", this.SecondPlayerScore);
			this.Score = GameTexts.FindText("str_LEFT_dash_RIGHT", null).ToString();
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0002C268 File Offset: 0x0002A468
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x0002C270 File Offset: 0x0002A470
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

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0002C28E File Offset: 0x0002A48E
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x0002C296 File Offset: 0x0002A496
		[DataSourceProperty]
		public bool IsPreparing
		{
			get
			{
				return this._isPreparing;
			}
			set
			{
				if (value != this._isPreparing)
				{
					this._isPreparing = value;
					base.OnPropertyChangedWithValue(value, "IsPreparing");
				}
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0002C2B4 File Offset: 0x0002A4B4
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0002C2BC File Offset: 0x0002A4BC
		[DataSourceProperty]
		public string CountdownMessage
		{
			get
			{
				return this._countdownMessage;
			}
			set
			{
				if (value != this._countdownMessage)
				{
					this._countdownMessage = value;
					base.OnPropertyChangedWithValue<string>(value, "CountdownMessage");
				}
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0002C2DF File Offset: 0x0002A4DF
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0002C2E7 File Offset: 0x0002A4E7
		[DataSourceProperty]
		public string Score
		{
			get
			{
				return this._score;
			}
			set
			{
				if (value != this._score)
				{
					this._score = value;
					base.OnPropertyChangedWithValue<string>(value, "Score");
				}
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x0002C30A File Offset: 0x0002A50A
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x0002C312 File Offset: 0x0002A512
		[DataSourceProperty]
		public int ArenaType
		{
			get
			{
				return this._arenaType;
			}
			set
			{
				if (value != this._arenaType)
				{
					this._arenaType = value;
					base.OnPropertyChangedWithValue(value, "ArenaType");
				}
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0002C330 File Offset: 0x0002A530
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x0002C338 File Offset: 0x0002A538
		[DataSourceProperty]
		public int FirstPlayerScore
		{
			get
			{
				return this._firstPlayerScore;
			}
			set
			{
				if (value != this._firstPlayerScore)
				{
					this._firstPlayerScore = value;
					base.OnPropertyChangedWithValue(value, "FirstPlayerScore");
				}
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x0002C356 File Offset: 0x0002A556
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x0002C35E File Offset: 0x0002A55E
		[DataSourceProperty]
		public int SecondPlayerScore
		{
			get
			{
				return this._secondPlayerScore;
			}
			set
			{
				if (value != this._secondPlayerScore)
				{
					this._secondPlayerScore = value;
					base.OnPropertyChangedWithValue(value, "SecondPlayerScore");
				}
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0002C37C File Offset: 0x0002A57C
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x0002C384 File Offset: 0x0002A584
		[DataSourceProperty]
		public MPPlayerVM FirstPlayer
		{
			get
			{
				return this._firstPlayer;
			}
			set
			{
				if (value != this._firstPlayer)
				{
					this._firstPlayer = value;
					base.OnPropertyChangedWithValue<MPPlayerVM>(value, "FirstPlayer");
				}
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0002C3A2 File Offset: 0x0002A5A2
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x0002C3AA File Offset: 0x0002A5AA
		[DataSourceProperty]
		public MPPlayerVM SecondPlayer
		{
			get
			{
				return this._secondPlayer;
			}
			set
			{
				if (value != this._secondPlayer)
				{
					this._secondPlayer = value;
					base.OnPropertyChangedWithValue<MPPlayerVM>(value, "SecondPlayer");
				}
			}
		}

		// Token: 0x04000690 RID: 1680
		private float _prepTimeRemaining;

		// Token: 0x04000691 RID: 1681
		private TextObject _duelCountdownText;

		// Token: 0x04000692 RID: 1682
		private bool _isEnabled;

		// Token: 0x04000693 RID: 1683
		private bool _isPreparing;

		// Token: 0x04000694 RID: 1684
		private string _countdownMessage;

		// Token: 0x04000695 RID: 1685
		private string _score;

		// Token: 0x04000696 RID: 1686
		private int _arenaType;

		// Token: 0x04000697 RID: 1687
		private int _firstPlayerScore;

		// Token: 0x04000698 RID: 1688
		private int _secondPlayerScore;

		// Token: 0x04000699 RID: 1689
		private MPPlayerVM _firstPlayer;

		// Token: 0x0400069A RID: 1690
		private MPPlayerVM _secondPlayer;
	}
}
