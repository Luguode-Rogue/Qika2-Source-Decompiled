using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout
{
	// Token: 0x020000A8 RID: 168
	public class MultiplayerClassLoadoutVM : ViewModel
	{
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00030F46 File Offset: 0x0002F146
		private MissionRepresentativeBase missionRep
		{
			get
			{
				NetworkCommunicator myPeer = GameNetwork.MyPeer;
				if (myPeer == null)
				{
					return null;
				}
				VirtualPlayer virtualPlayer = myPeer.VirtualPlayer;
				if (virtualPlayer == null)
				{
					return null;
				}
				return virtualPlayer.GetComponent<MissionRepresentativeBase>();
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x00030F64 File Offset: 0x0002F164
		private Team _playerTeam
		{
			get
			{
				if (!GameNetwork.IsMyPeerReady)
				{
					return null;
				}
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				if (component.Team == null || component.Team.Side == BattleSideEnum.None)
				{
					return null;
				}
				return component.Team;
			}
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00030FA4 File Offset: 0x0002F1A4
		public MultiplayerClassLoadoutVM(MissionMultiplayerGameModeBaseClient gameMode, Action<MultiplayerClassDivisions.MPHeroClass> onRefreshSelection, MultiplayerClassDivisions.MPHeroClass initialHeroSelection)
		{
			MBTextManager.SetTextVariable("newline", "\n", false);
			this._isInitializing = true;
			this._onRefreshSelection = onRefreshSelection;
			this._missionMultiplayerGameMode = gameMode;
			this._mission = gameMode.Mission;
			Team team = GameNetwork.MyPeer.GetComponent<MissionPeer>().Team;
			this.Classes = new MBBindingList<HeroClassGroupVM>();
			this.HeroInformation = new HeroInformationVM();
			this._enemyDictionary = new Dictionary<MissionPeer, MPPlayerVM>();
			this._missionLobbyEquipmentNetworkComponent = Mission.Current.GetMissionBehavior<MissionLobbyEquipmentNetworkComponent>();
			this.IsGoldEnabled = this._missionMultiplayerGameMode.IsGameModeUsingGold;
			if (this.IsGoldEnabled)
			{
				this.Gold = this._missionMultiplayerGameMode.GetGoldAmount();
			}
			MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			BasicCultureObject object2 = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			MultiplayerBattleColors.MultiplayerCultureColorInfo peerColors = MultiplayerBattleColors.CreateWith(@object, object2).GetPeerColors(component);
			HeroClassVM heroClassVM = null;
			foreach (MultiplayerClassDivisions.MPHeroClassGroup heroClassGroup in MultiplayerClassDivisions.MultiplayerHeroClassGroups)
			{
				HeroClassGroupVM heroClassGroupVM = new HeroClassGroupVM(new Action<HeroClassVM>(this.RefreshCharacter), new Action<HeroPerkVM, MPPerkVM>(this.OnSelectPerk), heroClassGroup, peerColors);
				if (heroClassGroupVM.IsValid)
				{
					this.Classes.Add(heroClassGroupVM);
				}
			}
			int num = (initialHeroSelection != null) ? ((!gameMode.IsGameModeUsingCasualGold) ? ((gameMode.GameType == MultiplayerGameType.Battle) ? initialHeroSelection.TroopBattleCost : initialHeroSelection.TroopCost) : initialHeroSelection.TroopCasualCost) : 0;
			if (initialHeroSelection == null || (this.IsGoldEnabled && num > this.Gold))
			{
				HeroClassGroupVM heroClassGroupVM2 = this.Classes.FirstOrDefault<HeroClassGroupVM>();
				heroClassVM = ((heroClassGroupVM2 != null) ? heroClassGroupVM2.SubClasses.FirstOrDefault<HeroClassVM>() : null);
			}
			else
			{
				foreach (HeroClassGroupVM heroClassGroupVM3 in this.Classes)
				{
					foreach (HeroClassVM heroClassVM2 in heroClassGroupVM3.SubClasses)
					{
						if (heroClassVM2.HeroClass == initialHeroSelection)
						{
							heroClassVM = heroClassVM2;
							break;
						}
					}
					if (heroClassVM != null)
					{
						break;
					}
				}
				if (heroClassVM == null)
				{
					HeroClassGroupVM heroClassGroupVM4 = this.Classes.FirstOrDefault<HeroClassGroupVM>();
					heroClassVM = ((heroClassGroupVM4 != null) ? heroClassGroupVM4.SubClasses.FirstOrDefault<HeroClassVM>() : null);
				}
			}
			this._isInitializing = false;
			this.RefreshCharacter(heroClassVM);
			this._teammateDictionary = new Dictionary<MissionPeer, MPPlayerVM>();
			this.Teammates = new MBBindingList<MPPlayerVM>();
			this.Enemies = new MBBindingList<MPPlayerVM>();
			MissionPeer.OnEquipmentIndexRefreshed += this.RefreshPeerDivision;
			MissionPeer.OnPerkSelectionUpdated += this.RefreshPeerPerkSelection;
			NetworkCommunicator.OnPeerComponentAdded += this.OnPeerComponentAdded;
			BasicCultureObject culture = component.Culture;
			this.CultureId = culture.StringId;
			this.CultureColor1 = peerColors.Color1;
			this.CultureColor2 = peerColors.Color2;
			if (Mission.Current.HasMissionBehavior<MissionMultiplayerSiegeClient>())
			{
				this.ShowAttackerOrDefenderIcons = true;
				this.IsAttacker = (team.Side == BattleSideEnum.Attacker);
			}
			this.RefreshValues();
			this._isTeammateAndEnemiesRelevant = (Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>().IsGameModeTactical && !Mission.Current.HasMissionBehavior<MissionMultiplayerSiegeClient>() && Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>().GameType != MultiplayerGameType.Battle);
			if (this._isTeammateAndEnemiesRelevant)
			{
				this.OnRefreshTeamMembers();
				this.OnRefreshEnemyMembers();
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0003132C File Offset: 0x0002F52C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.UpdateSpawnAndTimerLabels();
			string strValue = MultiplayerOptions.OptionType.GameType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			TextObject textObject = new TextObject("{=XJTX8w8M}Warmup Phase - {GAME_MODE}{newline}Waiting for players to join", null);
			textObject.SetTextVariable("GAME_MODE", GameTexts.FindText("str_multiplayer_official_game_type_name", strValue));
			this.WarmupInfoText = textObject.ToString();
			BasicCultureObject culture = GameNetwork.MyPeer.GetComponent<MissionPeer>().Culture;
			this.Culture = culture.Name.ToString();
			this.Classes.ApplyActionOnAllItems(delegate(HeroClassGroupVM x)
			{
				x.RefreshValues();
			});
			this.CurrentSelectedClass.RefreshValues();
			this.HeroInformation.RefreshValues();
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x000313E0 File Offset: 0x0002F5E0
		private void UpdateSpawnAndTimerLabels()
		{
			string keyHyperlinkText = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f);
			GameTexts.SetVariable("USE_KEY", keyHyperlinkText);
			this.SpawnLabelText = GameTexts.FindText("str_skirmish_battle_press_action_to_spawn", null).ToString();
			if (this._missionMultiplayerGameMode.RoundComponent != null)
			{
				if (!this._missionMultiplayerGameMode.IsInWarmup && !this._missionMultiplayerGameMode.IsRoundInProgress)
				{
					this.IsSpawnTimerVisible = true;
					return;
				}
				this.IsSpawnTimerVisible = false;
				this.IsSpawnLabelVisible = true;
				if (this._missionMultiplayerGameMode.IsRoundInProgress && (this._missionMultiplayerGameMode is MissionMultiplayerGameModeFlagDominationClient && this._missionMultiplayerGameMode.GameType == MultiplayerGameType.Skirmish) && GameNetwork.MyPeer.GetComponent<MissionPeer>() != null)
				{
					this.IsSpawnForfeitLabelVisible = true;
					string keyHyperlinkText2 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", "ForfeitSpawn"), 1f);
					GameTexts.SetVariable("ALT_WEAP_KEY", keyHyperlinkText2);
					this.SpawnForfeitLabelText = GameTexts.FindText("str_skirmish_battle_press_alternative_to_forfeit_spawning", null).ToString();
					return;
				}
			}
			else
			{
				this.IsSpawnTimerVisible = false;
				this.IsSpawnLabelVisible = true;
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x000314F5 File Offset: 0x0002F6F5
		public override void OnFinalize()
		{
			base.OnFinalize();
			MissionPeer.OnEquipmentIndexRefreshed -= this.RefreshPeerDivision;
			MissionPeer.OnPerkSelectionUpdated -= this.RefreshPeerPerkSelection;
			NetworkCommunicator.OnPeerComponentAdded -= this.OnPeerComponentAdded;
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00031530 File Offset: 0x0002F730
		private void RefreshCharacter(HeroClassVM heroClass)
		{
			if (this._isInitializing)
			{
				return;
			}
			foreach (HeroClassGroupVM heroClassGroupVM in this.Classes)
			{
				foreach (HeroClassVM heroClassVM in heroClassGroupVM.SubClasses)
				{
					heroClassVM.IsSelected = false;
				}
			}
			heroClass.IsSelected = true;
			this.CurrentSelectedClass = heroClass;
			if (GameNetwork.IsMyPeerReady)
			{
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				int nextSelectedTroopIndex = MultiplayerClassDivisions.GetMPHeroClasses(heroClass.HeroClass.Culture).ToList<MultiplayerClassDivisions.MPHeroClass>().IndexOf(heroClass.HeroClass);
				component.NextSelectedTroopIndex = nextSelectedTroopIndex;
			}
			this.HeroInformation.RefreshWith(heroClass.HeroClass, heroClass.SelectedPerks);
			this._missionLobbyEquipmentNetworkComponent.EquipmentUpdated();
			if (this._missionMultiplayerGameMode.IsGameModeUsingGold)
			{
				this.Gold = this._missionMultiplayerGameMode.GetGoldAmount();
			}
			List<IReadOnlyPerkObject> perks = (from x in heroClass.Perks
			select x.SelectedPerk).ToList<IReadOnlyPerkObject>();
			this.HeroInformation.RefreshWith(this.HeroInformation.HeroClass, perks);
			List<Tuple<HeroPerkVM, MPPerkVM>> list = new List<Tuple<HeroPerkVM, MPPerkVM>>();
			foreach (HeroPerkVM heroPerkVM in heroClass.Perks)
			{
				list.Add(new Tuple<HeroPerkVM, MPPerkVM>(heroPerkVM, heroPerkVM.SelectedPerkItem));
			}
			list.ForEach(delegate(Tuple<HeroPerkVM, MPPerkVM> p)
			{
				this.OnSelectPerk(p.Item1, p.Item2);
			});
			Action<MultiplayerClassDivisions.MPHeroClass> onRefreshSelection = this._onRefreshSelection;
			if (onRefreshSelection == null)
			{
				return;
			}
			onRefreshSelection(heroClass.HeroClass);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00031704 File Offset: 0x0002F904
		private void OnSelectPerk(HeroPerkVM heroPerk, MPPerkVM candidate)
		{
			if (GameNetwork.IsMyPeerReady && this.HeroInformation.HeroClass != null && this.CurrentSelectedClass != null)
			{
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				if (!GameNetwork.IsServer || component.SelectPerk(heroPerk.PerkIndex, candidate.PerkIndex, -1))
				{
					this._missionLobbyEquipmentNetworkComponent.PerkUpdated(heroPerk.PerkIndex, candidate.PerkIndex);
				}
				List<IReadOnlyPerkObject> list = (from x in this.CurrentSelectedClass.Perks
				select x.SelectedPerk).ToList<IReadOnlyPerkObject>();
				if (list.Count > 0)
				{
					this.HeroInformation.RefreshWith(this.HeroInformation.HeroClass, list);
				}
			}
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x000317CC File Offset: 0x0002F9CC
		public void RefreshPeerDivision(MissionPeer peer, int divisionType)
		{
			MPPlayerVM mpplayerVM = this.Teammates.FirstOrDefault((MPPlayerVM t) => t.Peer == peer);
			if (mpplayerVM != null)
			{
				mpplayerVM.RefreshDivision(false);
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00031808 File Offset: 0x0002FA08
		private void RefreshPeerPerkSelection(MissionPeer peer)
		{
			MPPlayerVM mpplayerVM = this.Teammates.FirstOrDefault((MPPlayerVM t) => t.Peer == peer);
			if (mpplayerVM != null)
			{
				mpplayerVM.RefreshActivePerks();
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00031844 File Offset: 0x0002FA44
		public void Tick(float dt)
		{
			if (this._missionMultiplayerGameMode != null)
			{
				this.IsInWarmup = this._missionMultiplayerGameMode.IsInWarmup;
				this.IsGoldEnabled = (!this.IsInWarmup && this._missionMultiplayerGameMode.IsGameModeUsingGold);
				if (this.IsGoldEnabled)
				{
					this.Gold = this._missionMultiplayerGameMode.GetGoldAmount();
				}
				foreach (HeroClassGroupVM heroClassGroupVM in this.Classes)
				{
					foreach (HeroClassVM heroClassVM in heroClassGroupVM.SubClasses)
					{
						heroClassVM.IsGoldEnabled = this.IsGoldEnabled;
					}
				}
			}
			this.RefreshRemainingTime();
			this._updateTimeElapsed += dt;
			if (this._updateTimeElapsed < 1f)
			{
				return;
			}
			this._updateTimeElapsed = 0f;
			if (this._isTeammateAndEnemiesRelevant)
			{
				this.OnRefreshTeamMembers();
				this.OnRefreshEnemyMembers();
			}
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0003195C File Offset: 0x0002FB5C
		private void OnPeerComponentAdded(PeerComponent component)
		{
			if (component.IsMine && component is MissionRepresentativeBase)
			{
				this._isTeammateAndEnemiesRelevant = (Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>().IsGameModeTactical && !Mission.Current.HasMissionBehavior<MissionMultiplayerSiegeClient>());
				if (this._isTeammateAndEnemiesRelevant)
				{
					this.OnRefreshTeamMembers();
					this.OnRefreshEnemyMembers();
				}
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x000319B4 File Offset: 0x0002FBB4
		private void OnRefreshTeamMembers()
		{
			List<MPPlayerVM> list = this.Teammates.ToList<MPPlayerVM>();
			foreach (MissionPeer missionPeer in VirtualPlayer.Peers<MissionPeer>())
			{
				if (missionPeer.GetNetworkPeer().GetComponent<MissionPeer>() != null && this._playerTeam != null && missionPeer.Team == this._playerTeam)
				{
					if (!this._teammateDictionary.ContainsKey(missionPeer))
					{
						MPPlayerVM mpplayerVM = new MPPlayerVM(missionPeer);
						this.Teammates.Add(mpplayerVM);
						this._teammateDictionary.Add(missionPeer, mpplayerVM);
					}
					else
					{
						list.Remove(this._teammateDictionary[missionPeer]);
					}
				}
			}
			foreach (MPPlayerVM mpplayerVM2 in list)
			{
				this.Teammates.Remove(mpplayerVM2);
				this._teammateDictionary.Remove(mpplayerVM2.Peer);
			}
			foreach (MPPlayerVM mpplayerVM3 in this.Teammates)
			{
				if (mpplayerVM3.CompassElement == null)
				{
					mpplayerVM3.RefreshDivision(false);
				}
			}
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00031B18 File Offset: 0x0002FD18
		private void OnRefreshEnemyMembers()
		{
			List<MPPlayerVM> list = this.Enemies.ToList<MPPlayerVM>();
			foreach (MissionPeer missionPeer in VirtualPlayer.Peers<MissionPeer>())
			{
				if (missionPeer.GetNetworkPeer().GetComponent<MissionPeer>() != null && this._playerTeam != null && missionPeer.Team != null && missionPeer.Team != this._playerTeam && missionPeer.Team != Mission.Current.SpectatorTeam)
				{
					if (!this._enemyDictionary.ContainsKey(missionPeer))
					{
						MPPlayerVM mpplayerVM = new MPPlayerVM(missionPeer);
						this.Enemies.Add(mpplayerVM);
						this._enemyDictionary.Add(missionPeer, mpplayerVM);
					}
					else
					{
						list.Remove(this._enemyDictionary[missionPeer]);
					}
				}
			}
			foreach (MPPlayerVM mpplayerVM2 in list)
			{
				this.Enemies.Remove(mpplayerVM2);
				this._enemyDictionary.Remove(mpplayerVM2.Peer);
			}
			foreach (MPPlayerVM mpplayerVM3 in this.Enemies)
			{
				mpplayerVM3.RefreshDivision(false);
				mpplayerVM3.UpdateDisabled();
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00031C94 File Offset: 0x0002FE94
		public void OnPeerEquipmentRefreshed(MissionPeer peer)
		{
			if (this._teammateDictionary.ContainsKey(peer))
			{
				this._teammateDictionary[peer].RefreshActivePerks();
				return;
			}
			if (this._enemyDictionary.ContainsKey(peer))
			{
				this._enemyDictionary[peer].RefreshActivePerks();
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00031CE0 File Offset: 0x0002FEE0
		public void OnGoldUpdated()
		{
			foreach (HeroClassGroupVM heroClassGroupVM in this.Classes)
			{
				heroClassGroupVM.SubClasses.ApplyActionOnAllItems(delegate(HeroClassVM sc)
				{
					sc.UpdateEnabled();
				});
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00031D50 File Offset: 0x0002FF50
		public void RefreshRemainingTime()
		{
			int num = MathF.Ceiling(this._missionMultiplayerGameMode.RemainingTime);
			this.RemainingTimeText = TimeSpan.FromSeconds((double)num).ToString("mm':'ss");
			this.WarnRemainingTime = ((float)num < 5f);
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00031D97 File Offset: 0x0002FF97
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x00031D9F File Offset: 0x0002FF9F
		[DataSourceProperty]
		public string Culture
		{
			get
			{
				return this._culture;
			}
			set
			{
				if (value != this._culture)
				{
					this._culture = value;
					base.OnPropertyChangedWithValue<string>(value, "Culture");
				}
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x00031DC2 File Offset: 0x0002FFC2
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x00031DCA File Offset: 0x0002FFCA
		[DataSourceProperty]
		public Color CultureColor1
		{
			get
			{
				return this._cultureColor1;
			}
			set
			{
				if (value != this._cultureColor1)
				{
					this._cultureColor1 = value;
					base.OnPropertyChangedWithValue(value, "CultureColor1");
				}
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00031DED File Offset: 0x0002FFED
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x00031DF5 File Offset: 0x0002FFF5
		[DataSourceProperty]
		public Color CultureColor2
		{
			get
			{
				return this._cultureColor2;
			}
			set
			{
				if (value != this._cultureColor2)
				{
					this._cultureColor2 = value;
					base.OnPropertyChangedWithValue(value, "CultureColor2");
				}
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x00031E18 File Offset: 0x00030018
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x00031E20 File Offset: 0x00030020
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

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00031E43 File Offset: 0x00030043
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x00031E4B File Offset: 0x0003004B
		[DataSourceProperty]
		public bool IsSpawnTimerVisible
		{
			get
			{
				return this._isSpawnTimerVisible;
			}
			set
			{
				if (value != this._isSpawnTimerVisible)
				{
					this._isSpawnTimerVisible = value;
					base.OnPropertyChangedWithValue(value, "IsSpawnTimerVisible");
				}
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x00031E69 File Offset: 0x00030069
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00031E71 File Offset: 0x00030071
		[DataSourceProperty]
		public string SpawnLabelText
		{
			get
			{
				return this._spawnLabelText;
			}
			set
			{
				if (value != this._spawnLabelText)
				{
					this._spawnLabelText = value;
					base.OnPropertyChangedWithValue<string>(value, "SpawnLabelText");
				}
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x00031E94 File Offset: 0x00030094
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x00031E9C File Offset: 0x0003009C
		[DataSourceProperty]
		public bool IsSpawnLabelVisible
		{
			get
			{
				return this._isSpawnLabelVisible;
			}
			set
			{
				if (value != this._isSpawnLabelVisible)
				{
					this._isSpawnLabelVisible = value;
					base.OnPropertyChangedWithValue(value, "IsSpawnLabelVisible");
				}
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x00031EBA File Offset: 0x000300BA
		// (set) Token: 0x06001013 RID: 4115 RVA: 0x00031EC2 File Offset: 0x000300C2
		[DataSourceProperty]
		public bool ShowAttackerOrDefenderIcons
		{
			get
			{
				return this._showAttackerOrDefenderIcons;
			}
			set
			{
				if (value != this._showAttackerOrDefenderIcons)
				{
					this._showAttackerOrDefenderIcons = value;
					base.OnPropertyChangedWithValue(value, "ShowAttackerOrDefenderIcons");
				}
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x00031EE0 File Offset: 0x000300E0
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x00031EE8 File Offset: 0x000300E8
		[DataSourceProperty]
		public bool IsAttacker
		{
			get
			{
				return this._isAttacker;
			}
			set
			{
				if (value != this._isAttacker)
				{
					this._isAttacker = value;
					base.OnPropertyChangedWithValue(value, "IsAttacker");
				}
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x00031F06 File Offset: 0x00030106
		// (set) Token: 0x06001017 RID: 4119 RVA: 0x00031F0E File Offset: 0x0003010E
		[DataSourceProperty]
		public string SpawnForfeitLabelText
		{
			get
			{
				return this._spawnForfeitLabelText;
			}
			set
			{
				if (value != this._spawnForfeitLabelText)
				{
					this._spawnForfeitLabelText = value;
					base.OnPropertyChangedWithValue<string>(value, "SpawnForfeitLabelText");
				}
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00031F31 File Offset: 0x00030131
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00031F39 File Offset: 0x00030139
		[DataSourceProperty]
		public bool IsSpawnForfeitLabelVisible
		{
			get
			{
				return this._isSpawnForfeitLabelVisible;
			}
			set
			{
				if (value != this._isSpawnForfeitLabelVisible)
				{
					this._isSpawnForfeitLabelVisible = value;
					base.OnPropertyChangedWithValue(value, "IsSpawnForfeitLabelVisible");
				}
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00031F57 File Offset: 0x00030157
		// (set) Token: 0x0600101B RID: 4123 RVA: 0x00031F5F File Offset: 0x0003015F
		[DataSourceProperty]
		public int Gold
		{
			get
			{
				return this._gold;
			}
			set
			{
				if (value != this._gold)
				{
					this._gold = value;
					base.OnPropertyChangedWithValue(value, "Gold");
				}
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x00031F7D File Offset: 0x0003017D
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x00031F85 File Offset: 0x00030185
		[DataSourceProperty]
		public MBBindingList<MPPlayerVM> Teammates
		{
			get
			{
				return this._teammates;
			}
			set
			{
				if (value != this._teammates)
				{
					this._teammates = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPPlayerVM>>(value, "Teammates");
				}
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x00031FA3 File Offset: 0x000301A3
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x00031FAB File Offset: 0x000301AB
		[DataSourceProperty]
		public MBBindingList<MPPlayerVM> Enemies
		{
			get
			{
				return this._enemies;
			}
			set
			{
				if (value != this._enemies)
				{
					this._enemies = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPPlayerVM>>(value, "Enemies");
				}
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x00031FC9 File Offset: 0x000301C9
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x00031FD1 File Offset: 0x000301D1
		[DataSourceProperty]
		public HeroInformationVM HeroInformation
		{
			get
			{
				return this._heroInformation;
			}
			set
			{
				if (value != this._heroInformation)
				{
					this._heroInformation = value;
					base.OnPropertyChangedWithValue<HeroInformationVM>(value, "HeroInformation");
				}
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x00031FEF File Offset: 0x000301EF
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x00031FF7 File Offset: 0x000301F7
		[DataSourceProperty]
		public HeroClassVM CurrentSelectedClass
		{
			get
			{
				return this._currentSelectedClass;
			}
			set
			{
				if (value != this._currentSelectedClass)
				{
					this._currentSelectedClass = value;
					base.OnPropertyChangedWithValue<HeroClassVM>(value, "CurrentSelectedClass");
				}
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x00032015 File Offset: 0x00030215
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x0003201D File Offset: 0x0003021D
		[DataSourceProperty]
		public string RemainingTimeText
		{
			get
			{
				return this._remainingTimeText;
			}
			set
			{
				if (value != this._remainingTimeText)
				{
					this._remainingTimeText = value;
					base.OnPropertyChangedWithValue<string>(value, "RemainingTimeText");
				}
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x00032040 File Offset: 0x00030240
		// (set) Token: 0x06001027 RID: 4135 RVA: 0x00032048 File Offset: 0x00030248
		[DataSourceProperty]
		public bool WarnRemainingTime
		{
			get
			{
				return this._warnRemainingTime;
			}
			set
			{
				if (value != this._warnRemainingTime)
				{
					this._warnRemainingTime = value;
					base.OnPropertyChangedWithValue(value, "WarnRemainingTime");
				}
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00032066 File Offset: 0x00030266
		// (set) Token: 0x06001029 RID: 4137 RVA: 0x0003206E File Offset: 0x0003026E
		[DataSourceProperty]
		public MBBindingList<HeroClassGroupVM> Classes
		{
			get
			{
				return this._classes;
			}
			set
			{
				if (value != this._classes)
				{
					this._classes = value;
					base.OnPropertyChangedWithValue<MBBindingList<HeroClassGroupVM>>(value, "Classes");
				}
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0003208C File Offset: 0x0003028C
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x00032094 File Offset: 0x00030294
		[DataSourceProperty]
		public bool IsGoldEnabled
		{
			get
			{
				return this._isGoldEnabled;
			}
			set
			{
				if (value != this._isGoldEnabled)
				{
					this._isGoldEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsGoldEnabled");
				}
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x000320B2 File Offset: 0x000302B2
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x000320BA File Offset: 0x000302BA
		[DataSourceProperty]
		public bool IsInWarmup
		{
			get
			{
				return this._isInWarmup;
			}
			set
			{
				if (value != this._isInWarmup)
				{
					this._isInWarmup = value;
					base.OnPropertyChangedWithValue(value, "IsInWarmup");
				}
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x000320D8 File Offset: 0x000302D8
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x000320E0 File Offset: 0x000302E0
		[DataSourceProperty]
		public string WarmupInfoText
		{
			get
			{
				return this._warmupInfoText;
			}
			set
			{
				if (value != this._warmupInfoText)
				{
					this._warmupInfoText = value;
					base.OnPropertyChangedWithValue<string>(value, "WarmupInfoText");
				}
			}
		}

		// Token: 0x0400076A RID: 1898
		public const float UPDATE_INTERVAL = 1f;

		// Token: 0x0400076B RID: 1899
		private float _updateTimeElapsed;

		// Token: 0x0400076C RID: 1900
		private readonly Action<MultiplayerClassDivisions.MPHeroClass> _onRefreshSelection;

		// Token: 0x0400076D RID: 1901
		private readonly MissionMultiplayerGameModeBaseClient _missionMultiplayerGameMode;

		// Token: 0x0400076E RID: 1902
		private Dictionary<MissionPeer, MPPlayerVM> _enemyDictionary;

		// Token: 0x0400076F RID: 1903
		private readonly Mission _mission;

		// Token: 0x04000770 RID: 1904
		private bool _isTeammateAndEnemiesRelevant;

		// Token: 0x04000771 RID: 1905
		private const float REMAINING_TIME_WARNING_THRESHOLD = 5f;

		// Token: 0x04000772 RID: 1906
		private MissionLobbyEquipmentNetworkComponent _missionLobbyEquipmentNetworkComponent;

		// Token: 0x04000773 RID: 1907
		private bool _isInitializing;

		// Token: 0x04000774 RID: 1908
		private Dictionary<MissionPeer, MPPlayerVM> _teammateDictionary;

		// Token: 0x04000775 RID: 1909
		private int _gold;

		// Token: 0x04000776 RID: 1910
		private string _culture;

		// Token: 0x04000777 RID: 1911
		private string _cultureId;

		// Token: 0x04000778 RID: 1912
		private string _spawnLabelText;

		// Token: 0x04000779 RID: 1913
		private string _spawnForfeitLabelText;

		// Token: 0x0400077A RID: 1914
		private string _remainingTimeText;

		// Token: 0x0400077B RID: 1915
		private bool _warnRemainingTime;

		// Token: 0x0400077C RID: 1916
		private bool _isSpawnTimerVisible;

		// Token: 0x0400077D RID: 1917
		private bool _isSpawnLabelVisible;

		// Token: 0x0400077E RID: 1918
		private bool _isSpawnForfeitLabelVisible;

		// Token: 0x0400077F RID: 1919
		private bool _isGoldEnabled;

		// Token: 0x04000780 RID: 1920
		private bool _isInWarmup;

		// Token: 0x04000781 RID: 1921
		private bool _showAttackerOrDefenderIcons;

		// Token: 0x04000782 RID: 1922
		private bool _isAttacker;

		// Token: 0x04000783 RID: 1923
		private string _warmupInfoText;

		// Token: 0x04000784 RID: 1924
		private Color _cultureColor1;

		// Token: 0x04000785 RID: 1925
		private Color _cultureColor2;

		// Token: 0x04000786 RID: 1926
		private MBBindingList<HeroClassGroupVM> _classes;

		// Token: 0x04000787 RID: 1927
		private HeroInformationVM _heroInformation;

		// Token: 0x04000788 RID: 1928
		private HeroClassVM _currentSelectedClass;

		// Token: 0x04000789 RID: 1929
		private MBBindingList<MPPlayerVM> _teammates;

		// Token: 0x0400078A RID: 1930
		private MBBindingList<MPPlayerVM> _enemies;
	}
}
