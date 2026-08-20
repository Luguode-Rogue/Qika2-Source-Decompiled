using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.EndOfRound
{
	// Token: 0x020000A0 RID: 160
	public class MultiplayerEndOfRoundVM : ViewModel
	{
		// Token: 0x06000F53 RID: 3923 RVA: 0x0002F200 File Offset: 0x0002D400
		public MultiplayerEndOfRoundVM(MissionScoreboardComponent scoreboardComponent, MissionLobbyComponent missionLobbyComponent, IRoundComponent multiplayerRoundComponent)
		{
			this._scoreboardComponent = scoreboardComponent;
			this._multiplayerRoundComponent = multiplayerRoundComponent;
			this._missionLobbyComponent = missionLobbyComponent;
			this._victoryText = new TextObject("{=RCuCoVgd}ROUND WON", null).ToString();
			this._defeatText = new TextObject("{=Dbkx4v90}ROUND LOST", null).ToString();
			this._roundEndReasonAllyTeamSideDepletedTextObject = new TextObject("{=9M4G8DDd}Your team was wiped out", null);
			this._roundEndReasonEnemyTeamSideDepletedTextObject = new TextObject("{=jPXglGWT}Enemy team was wiped out", null);
			this._roundEndReasonAllyTeamRoundTimeEndedTextObject = new TextObject("{=x1HZy70i}Your team had the upper hand at timeout", null);
			this._roundEndReasonEnemyTeamRoundTimeEndedTextObject = new TextObject("{=Dc3fFblo}Enemy team had the upper hand at timeout", null);
			this._roundEndReasonRoundTimeEndedWithDrawTextObject = new TextObject("{=i3dJSlD0}No team had the upper hand at timeout", null);
			if (this._missionLobbyComponent.MissionType == MultiplayerGameType.Battle || this._missionLobbyComponent.MissionType == MultiplayerGameType.Captain || this._missionLobbyComponent.MissionType == MultiplayerGameType.Skirmish)
			{
				this._roundEndReasonAllyTeamGameModeSpecificEndedTextObject = new TextObject("{=xxuzZJ3G}Your team ran out of morale", null);
				this._roundEndReasonEnemyTeamGameModeSpecificEndedTextObject = new TextObject("{=c6c9eYrD}Enemy team ran out of morale", null);
			}
			else
			{
				this._roundEndReasonAllyTeamGameModeSpecificEndedTextObject = TextObject.GetEmpty();
				this._roundEndReasonEnemyTeamGameModeSpecificEndedTextObject = TextObject.GetEmpty();
			}
			this.AttackerSide = new MultiplayerEndOfRoundSideVM();
			this.DefenderSide = new MultiplayerEndOfRoundSideVM();
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0002F323 File Offset: 0x0002D523
		public override void RefreshValues()
		{
			base.RefreshValues();
			if (this._multiplayerRoundComponent != null)
			{
				this.Refresh();
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0002F33C File Offset: 0x0002D53C
		public void Refresh()
		{
			BattleSideEnum allyBattleSideEnum = BattleSideEnum.None;
			BattleSideEnum battleSideEnum = BattleSideEnum.None;
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			if (missionPeer != null && missionPeer.Team != null)
			{
				allyBattleSideEnum = missionPeer.Team.Side;
				battleSideEnum = ((allyBattleSideEnum == BattleSideEnum.Attacker) ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
			}
			bool flag = allyBattleSideEnum == BattleSideEnum.Attacker;
			MissionScoreboardComponent.MissionScoreboardSide missionScoreboardSide = this._scoreboardComponent.Sides.FirstOrDefault((MissionScoreboardComponent.MissionScoreboardSide s) => s != null && s.Side == BattleSideEnum.Attacker);
			MissionScoreboardComponent.MissionScoreboardSide missionScoreboardSide2 = this._scoreboardComponent.Sides.FirstOrDefault((MissionScoreboardComponent.MissionScoreboardSide s) => s != null && s.Side == BattleSideEnum.Defender);
			MissionScoreboardComponent.MissionScoreboardSide missionScoreboardSide3 = flag ? missionScoreboardSide : missionScoreboardSide2;
			MissionScoreboardComponent.MissionScoreboardSide missionScoreboardSide4 = flag ? missionScoreboardSide2 : missionScoreboardSide;
			BasicCultureObject culture = missionScoreboardSide3.GetCulture();
			BasicCultureObject culture2 = missionScoreboardSide4.GetCulture();
			bool isWinner = this._multiplayerRoundComponent.RoundWinner == allyBattleSideEnum;
			bool isWinner2 = this._multiplayerRoundComponent.RoundWinner == battleSideEnum;
			this.AttackerMVPTitleText = this.GetMVPTitleText(culture);
			this.DefenderMVPTitleText = this.GetMVPTitleText(culture2);
			MultiplayerBattleColors multiplayerBattleColors = MultiplayerBattleColors.CreateWith(culture, culture2);
			this.AttackerSide.SetData(culture, missionScoreboardSide3.SideScore, isWinner, multiplayerBattleColors.AttackerColors);
			this.DefenderSide.SetData(culture2, missionScoreboardSide4.SideScore, isWinner2, multiplayerBattleColors.DefenderColors);
			if (this._scoreboardComponent.Sides.FirstOrDefault((MissionScoreboardComponent.MissionScoreboardSide s) => s != null && s.Side == allyBattleSideEnum) != null && this._multiplayerRoundComponent != null)
			{
				bool flag2 = false;
				if (this._multiplayerRoundComponent.RoundWinner == allyBattleSideEnum)
				{
					this.IsRoundWinner = true;
					this.Title = this._victoryText;
				}
				else if (this._multiplayerRoundComponent.RoundWinner == battleSideEnum)
				{
					this.IsRoundWinner = false;
					this.Title = this._defeatText;
				}
				else
				{
					flag2 = true;
				}
				RoundEndReason roundEndReason = this._multiplayerRoundComponent.RoundEndReason;
				if (roundEndReason == RoundEndReason.SideDepleted)
				{
					this.Description = (this.IsRoundWinner ? this._roundEndReasonEnemyTeamSideDepletedTextObject.ToString() : this._roundEndReasonAllyTeamSideDepletedTextObject.ToString());
					return;
				}
				if (roundEndReason == RoundEndReason.GameModeSpecificEnded)
				{
					this.Description = (this.IsRoundWinner ? this._roundEndReasonEnemyTeamGameModeSpecificEndedTextObject.ToString() : this._roundEndReasonAllyTeamGameModeSpecificEndedTextObject.ToString());
					return;
				}
				if (roundEndReason == RoundEndReason.RoundTimeEnded)
				{
					this.Description = (this.IsRoundWinner ? this._roundEndReasonAllyTeamRoundTimeEndedTextObject.ToString() : (flag2 ? this._roundEndReasonRoundTimeEndedWithDrawTextObject.ToString() : this._roundEndReasonEnemyTeamRoundTimeEndedTextObject.ToString()));
				}
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0002F5C8 File Offset: 0x0002D7C8
		public void OnMVPSelected(MissionPeer mvpPeer)
		{
			BasicCharacterObject @object = MBObjectManager.Instance.GetObject<BasicCharacterObject>("mp_character");
			@object.UpdatePlayerCharacterBodyProperties(mvpPeer.Peer.BodyProperties, mvpPeer.Peer.Race, mvpPeer.Peer.IsFemale);
			@object.Age = mvpPeer.Peer.BodyProperties.Age;
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			Team team = mvpPeer.Team;
			BattleSideEnum? battleSideEnum = (team != null) ? new BattleSideEnum?(team.Side) : null;
			Team team2 = missionPeer.Team;
			BattleSideEnum? battleSideEnum2 = (team2 != null) ? new BattleSideEnum?(team2.Side) : null;
			if (battleSideEnum.GetValueOrDefault() == battleSideEnum2.GetValueOrDefault() & battleSideEnum != null == (battleSideEnum2 != null))
			{
				this.AttackerMVP = new MPPlayerVM(mvpPeer);
				this.AttackerMVP.RefreshDivision(false);
				this.AttackerMVP.RefreshPreview(@object, mvpPeer.Peer.BodyProperties.DynamicProperties, mvpPeer.Peer.IsFemale);
				this.HasAttackerMVP = true;
				return;
			}
			this.DefenderMVP = new MPPlayerVM(mvpPeer);
			this.DefenderMVP.RefreshDivision(false);
			this.DefenderMVP.RefreshPreview(@object, mvpPeer.Peer.BodyProperties.DynamicProperties, mvpPeer.Peer.IsFemale);
			this.HasDefenderMVP = true;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x0002F730 File Offset: 0x0002D930
		private string GetMVPTitleText(BasicCultureObject culture)
		{
			if (culture.StringId == "vlandia")
			{
				return new TextObject("{=3VosbFR0}Vlandian Champion", null).ToString();
			}
			if (culture.StringId == "sturgia")
			{
				return new TextObject("{=AGUXiN8u}Voivode", null).ToString();
			}
			if (culture.StringId == "khuzait")
			{
				return new TextObject("{=F2h2cT4q}Khan's Chosen", null).ToString();
			}
			if (culture.StringId == "battania")
			{
				return new TextObject("{=eWPN3HmE}Hero of Battania", null).ToString();
			}
			if (culture.StringId == "aserai")
			{
				return new TextObject("{=5zNfxZ7B}War Prince", null).ToString();
			}
			if (culture.StringId == "empire")
			{
				return new TextObject("{=wwbIcqsq}Conqueror", null).ToString();
			}
			Debug.FailedAssert("Invalid Culture ID for MVP Title", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\EndOfRound\\MultiplayerEndOfRoundVM.cs", "GetMVPTitleText", 205);
			return string.Empty;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0002F82D File Offset: 0x0002DA2D
		private void OnIsShownChanged()
		{
			if (!this.IsShown)
			{
				this.HasAttackerMVP = false;
				this.HasDefenderMVP = false;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x0002F845 File Offset: 0x0002DA45
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x0002F84D File Offset: 0x0002DA4D
		[DataSourceProperty]
		public bool IsShown
		{
			get
			{
				return this._isShown;
			}
			set
			{
				if (value != this._isShown)
				{
					this._isShown = value;
					base.OnPropertyChangedWithValue(value, "IsShown");
					this.OnIsShownChanged();
				}
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0002F871 File Offset: 0x0002DA71
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x0002F879 File Offset: 0x0002DA79
		[DataSourceProperty]
		public bool HasAttackerMVP
		{
			get
			{
				return this._hasAttackerMVP;
			}
			set
			{
				if (value != this._hasAttackerMVP)
				{
					this._hasAttackerMVP = value;
					base.OnPropertyChangedWithValue(value, "HasAttackerMVP");
				}
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x0002F897 File Offset: 0x0002DA97
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x0002F89F File Offset: 0x0002DA9F
		[DataSourceProperty]
		public bool HasDefenderMVP
		{
			get
			{
				return this._hasDefenderMVP;
			}
			set
			{
				if (value != this._hasDefenderMVP)
				{
					this._hasDefenderMVP = value;
					base.OnPropertyChangedWithValue(value, "HasDefenderMVP");
				}
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0002F8BD File Offset: 0x0002DABD
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0002F8C5 File Offset: 0x0002DAC5
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0002F8E8 File Offset: 0x0002DAE8
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0002F8F0 File Offset: 0x0002DAF0
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0002F913 File Offset: 0x0002DB13
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0002F91B File Offset: 0x0002DB1B
		[DataSourceProperty]
		public string CultureId
		{
			get
			{
				return this._cultureId;
			}
			set
			{
				if (value != this._cultureId)
				{
					this._cultureId = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureId");
				}
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0002F93E File Offset: 0x0002DB3E
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0002F946 File Offset: 0x0002DB46
		[DataSourceProperty]
		public bool IsRoundWinner
		{
			get
			{
				return this._isRoundWinner;
			}
			set
			{
				if (value != this._isRoundWinner)
				{
					this._isRoundWinner = value;
					base.OnPropertyChangedWithValue(value, "IsRoundWinner");
				}
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0002F964 File Offset: 0x0002DB64
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x0002F96C File Offset: 0x0002DB6C
		[DataSourceProperty]
		public MultiplayerEndOfRoundSideVM AttackerSide
		{
			get
			{
				return this._attackerSide;
			}
			set
			{
				if (value != this._attackerSide)
				{
					this._attackerSide = value;
					base.OnPropertyChangedWithValue<MultiplayerEndOfRoundSideVM>(value, "AttackerSide");
				}
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0002F98A File Offset: 0x0002DB8A
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x0002F992 File Offset: 0x0002DB92
		[DataSourceProperty]
		public MultiplayerEndOfRoundSideVM DefenderSide
		{
			get
			{
				return this._defenderSide;
			}
			set
			{
				if (value != this._defenderSide)
				{
					this._defenderSide = value;
					base.OnPropertyChangedWithValue<MultiplayerEndOfRoundSideVM>(value, "DefenderSide");
				}
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0002F9B0 File Offset: 0x0002DBB0
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x0002F9B8 File Offset: 0x0002DBB8
		[DataSourceProperty]
		public MPPlayerVM AttackerMVP
		{
			get
			{
				return this._attackerMVP;
			}
			set
			{
				if (value != this._attackerMVP)
				{
					this._attackerMVP = value;
					base.OnPropertyChangedWithValue<MPPlayerVM>(value, "AttackerMVP");
				}
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x0002F9D6 File Offset: 0x0002DBD6
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x0002F9DE File Offset: 0x0002DBDE
		[DataSourceProperty]
		public MPPlayerVM DefenderMVP
		{
			get
			{
				return this._defenderMVP;
			}
			set
			{
				if (value != this._defenderMVP)
				{
					this._defenderMVP = value;
					base.OnPropertyChangedWithValue<MPPlayerVM>(value, "DefenderMVP");
				}
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x0002F9FC File Offset: 0x0002DBFC
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x0002FA04 File Offset: 0x0002DC04
		[DataSourceProperty]
		public string AttackerMVPTitleText
		{
			get
			{
				return this._attackerMVPTitleText;
			}
			set
			{
				if (value != this._attackerMVPTitleText)
				{
					this._attackerMVPTitleText = value;
					base.OnPropertyChangedWithValue<string>(value, "AttackerMVPTitleText");
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x0002FA27 File Offset: 0x0002DC27
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x0002FA2F File Offset: 0x0002DC2F
		[DataSourceProperty]
		public string DefenderMVPTitleText
		{
			get
			{
				return this._defenderMVPTitleText;
			}
			set
			{
				if (value != this._defenderMVPTitleText)
				{
					this._defenderMVPTitleText = value;
					base.OnPropertyChangedWithValue<string>(value, "DefenderMVPTitleText");
				}
			}
		}

		// Token: 0x04000711 RID: 1809
		private readonly MissionScoreboardComponent _scoreboardComponent;

		// Token: 0x04000712 RID: 1810
		private readonly MissionLobbyComponent _missionLobbyComponent;

		// Token: 0x04000713 RID: 1811
		private readonly IRoundComponent _multiplayerRoundComponent;

		// Token: 0x04000714 RID: 1812
		private readonly string _victoryText;

		// Token: 0x04000715 RID: 1813
		private readonly string _defeatText;

		// Token: 0x04000716 RID: 1814
		private readonly TextObject _roundEndReasonAllyTeamSideDepletedTextObject;

		// Token: 0x04000717 RID: 1815
		private readonly TextObject _roundEndReasonEnemyTeamSideDepletedTextObject;

		// Token: 0x04000718 RID: 1816
		private readonly TextObject _roundEndReasonAllyTeamRoundTimeEndedTextObject;

		// Token: 0x04000719 RID: 1817
		private readonly TextObject _roundEndReasonEnemyTeamRoundTimeEndedTextObject;

		// Token: 0x0400071A RID: 1818
		private readonly TextObject _roundEndReasonAllyTeamGameModeSpecificEndedTextObject;

		// Token: 0x0400071B RID: 1819
		private readonly TextObject _roundEndReasonEnemyTeamGameModeSpecificEndedTextObject;

		// Token: 0x0400071C RID: 1820
		private readonly TextObject _roundEndReasonRoundTimeEndedWithDrawTextObject;

		// Token: 0x0400071D RID: 1821
		private bool _isShown;

		// Token: 0x0400071E RID: 1822
		private bool _hasAttackerMVP;

		// Token: 0x0400071F RID: 1823
		private bool _hasDefenderMVP;

		// Token: 0x04000720 RID: 1824
		private string _title;

		// Token: 0x04000721 RID: 1825
		private string _description;

		// Token: 0x04000722 RID: 1826
		private string _cultureId;

		// Token: 0x04000723 RID: 1827
		private bool _isRoundWinner;

		// Token: 0x04000724 RID: 1828
		private MultiplayerEndOfRoundSideVM _attackerSide;

		// Token: 0x04000725 RID: 1829
		private MultiplayerEndOfRoundSideVM _defenderSide;

		// Token: 0x04000726 RID: 1830
		private MPPlayerVM _attackerMVP;

		// Token: 0x04000727 RID: 1831
		private MPPlayerVM _defenderMVP;

		// Token: 0x04000728 RID: 1832
		private string _attackerMVPTitleText;

		// Token: 0x04000729 RID: 1833
		private string _defenderMVPTitleText;
	}
}
