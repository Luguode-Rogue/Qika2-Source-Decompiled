using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200030C RID: 780
	public class MultiplayerOptions
	{
		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06002CCF RID: 11471 RVA: 0x000AC78D File Offset: 0x000AA98D
		public static MultiplayerOptions Instance
		{
			get
			{
				MultiplayerOptions result;
				if ((result = MultiplayerOptions._instance) == null)
				{
					result = (MultiplayerOptions._instance = new MultiplayerOptions());
				}
				return result;
			}
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000AC7A4 File Offset: 0x000AA9A4
		public MultiplayerOptions()
		{
			this._default = new MultiplayerOptions.MultiplayerOptionsContainer();
			this._current = new MultiplayerOptions.MultiplayerOptionsContainer();
			this._next = new MultiplayerOptions.MultiplayerOptionsContainer();
			for (MultiplayerOptions.OptionType optionType = MultiplayerOptions.OptionType.ServerName; optionType < MultiplayerOptions.OptionType.NumOfSlots; optionType++)
			{
				this._current.CreateOption(optionType);
				this._default.CreateOption(optionType);
			}
			MBReadOnlyList<MultiplayerGameTypeInfo> multiplayerGameTypes = Module.CurrentModule.GetMultiplayerGameTypes();
			if (multiplayerGameTypes.Count > 0)
			{
				MultiplayerGameTypeInfo multiplayerGameTypeInfo = multiplayerGameTypes[0];
				this._current.UpdateOptionValue(MultiplayerOptions.OptionType.GameType, multiplayerGameTypeInfo.GameType);
				this._current.UpdateOptionValue(MultiplayerOptions.OptionType.PremadeMatchGameMode, multiplayerGameTypes.First((MultiplayerGameTypeInfo info) => info.GameType == "Skirmish").GameType);
				this._current.UpdateOptionValue(MultiplayerOptions.OptionType.Map, multiplayerGameTypeInfo.Scenes.FirstOrDefault<string>());
			}
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.CultureTeam1, MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()[0].StringId);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.CultureTeam2, MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()[2].StringId);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.MaxNumberOfPlayers, 120);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.MinNumberOfPlayersForMatchStart, 1);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.WarmupTimeLimitInSeconds, 300);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.MapTimeLimit, 30);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.RoundTimeLimit, 120);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.RoundPreparationTimeLimit, 10);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.RoundTotal, 1);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.RespawnPeriodTeam1, 3);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.RespawnPeriodTeam2, 3);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.MinScoreToWinMatch, 120000);
			this._current.UpdateOptionValue(MultiplayerOptions.OptionType.AutoTeamBalanceThreshold, 0);
			this._current.CopyAllValuesTo(this._next);
			this._current.CopyAllValuesTo(this._default);
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000AC987 File Offset: 0x000AAB87
		public static void Release()
		{
			MultiplayerOptions._instance = null;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000AC98F File Offset: 0x000AAB8F
		public MultiplayerOptions.MultiplayerOption GetOptionFromOptionType(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOptionsAccessMode mode = MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)
		{
			return this.GetContainer(mode).GetOptionFromOptionType(optionType);
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000AC9A0 File Offset: 0x000AABA0
		public void OnGameTypeChanged(MultiplayerOptions.MultiplayerOptionsAccessMode mode = MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)
		{
			string a = "";
			if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.Default)
			{
				a = MultiplayerOptions.OptionType.GameType.GetStrValue(mode);
			}
			else if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
			{
				a = MultiplayerOptions.OptionType.PremadeMatchGameMode.GetStrValue(mode);
			}
			MultiplayerOptions.OptionType.DisableInactivityKick.SetValue(false, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			if (!(a == "TeamDeathmatch"))
			{
				if (!(a == "Duel"))
				{
					if (!(a == "Siege"))
					{
						if (!(a == "Captain"))
						{
							if (!(a == "Skirmish"))
							{
								if (a == "Battle")
								{
									this.InitializeForBattle(mode);
								}
							}
							else
							{
								this.InitializeForSkirmish(mode);
							}
						}
						else
						{
							this.InitializeForCaptain(mode);
						}
					}
					else
					{
						this.InitializeForSiege(mode);
					}
				}
				else
				{
					this.InitializeForDuel(mode);
				}
			}
			else
			{
				this.InitializeForTeamDeathmatch(mode);
			}
			MBList<string> mapList = this.GetMapList();
			if (mapList.Count > 0)
			{
				MultiplayerOptions.OptionType.Map.SetValue(mapList[0], MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			}
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000ACA84 File Offset: 0x000AAC84
		public void InitializeNextAndDefaultOptionContainers()
		{
			this._current.CopyAllValuesTo(this._next);
			this._current.CopyAllValuesTo(this._default);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000ACAA8 File Offset: 0x000AACA8
		private void InitializeForTeamDeathmatch(MultiplayerOptions.MultiplayerOptionsAccessMode mode)
		{
			string gameModeID = "TeamDeathmatch";
			MultiplayerOptions.OptionType.MaxNumberOfPlayers.SetValue(this.GetNumberOfPlayersForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.NumberOfBotsPerFormation.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeFriendPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedFriendPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.SpectatorCamera.SetValue(0, mode);
			MultiplayerOptions.OptionType.MapTimeLimit.SetValue(this.GetRoundTimeLimitInMinutesForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam1.SetValue(3, mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam2.SetValue(3, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam1.SetValue(0, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam2.SetValue(0, mode);
			MultiplayerOptions.OptionType.MinScoreToWinMatch.SetValue(120000, mode);
			MultiplayerOptions.OptionType.AutoTeamBalanceThreshold.SetValue(2, mode);
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000ACB4C File Offset: 0x000AAD4C
		private void InitializeForDuel(MultiplayerOptions.MultiplayerOptionsAccessMode mode)
		{
			string gameModeID = "Duel";
			MultiplayerOptions.OptionType.MaxNumberOfPlayers.SetValue(this.GetNumberOfPlayersForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.NumberOfBotsPerFormation.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeFriendPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedFriendPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.SpectatorCamera.SetValue(0, mode);
			MultiplayerOptions.OptionType.MapTimeLimit.SetValue(MultiplayerOptions.OptionType.MapTimeLimit.GetMaximumValue(), mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam1.SetValue(3, mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam2.SetValue(3, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam1.SetValue(0, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam2.SetValue(0, mode);
			MultiplayerOptions.OptionType.AutoTeamBalanceThreshold.SetValue(0, mode);
			MultiplayerOptions.OptionType.MinScoreToWinDuel.SetValue(3, mode);
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000ACBEC File Offset: 0x000AADEC
		private void InitializeForSiege(MultiplayerOptions.MultiplayerOptionsAccessMode mode)
		{
			string gameModeID = "Siege";
			MultiplayerOptions.OptionType.MaxNumberOfPlayers.SetValue(this.GetNumberOfPlayersForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.NumberOfBotsPerFormation.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeSelfPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeFriendPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedSelfPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedFriendPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.SpectatorCamera.SetValue(0, mode);
			MultiplayerOptions.OptionType.WarmupTimeLimitInSeconds.SetValue(180, mode);
			MultiplayerOptions.OptionType.MapTimeLimit.SetValue(this.GetRoundTimeLimitInMinutesForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam1.SetValue(3, mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam2.SetValue(12, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam1.SetValue(30, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam2.SetValue(0, mode);
			MultiplayerOptions.OptionType.AutoTeamBalanceThreshold.SetValue(2, mode);
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000ACC94 File Offset: 0x000AAE94
		private void InitializeForCaptain(MultiplayerOptions.MultiplayerOptionsAccessMode mode)
		{
			string gameModeID = "Captain";
			MultiplayerOptions.OptionType.MaxNumberOfPlayers.SetValue(this.GetNumberOfPlayersForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.NumberOfBotsPerFormation.SetValue(25, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeFriendPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedFriendPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.SpectatorCamera.SetValue(6, mode);
			MultiplayerOptions.OptionType.WarmupTimeLimitInSeconds.SetValue(300, mode);
			MultiplayerOptions.OptionType.MapTimeLimit.SetValue(5, mode);
			MultiplayerOptions.OptionType.RoundTimeLimit.SetValue(this.GetRoundTimeLimitInMinutesForGameMode(gameModeID) * 60, mode);
			MultiplayerOptions.OptionType.RoundPreparationTimeLimit.SetValue(20, mode);
			MultiplayerOptions.OptionType.RoundTotal.SetValue(this.GetRoundCountForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam1.SetValue(3, mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam2.SetValue(3, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam1.SetValue(0, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam2.SetValue(0, mode);
			MultiplayerOptions.OptionType.AutoTeamBalanceThreshold.SetValue(2, mode);
			MultiplayerOptions.OptionType.AllowPollsToKickPlayers.SetValue(true, mode);
			MultiplayerOptions.OptionType.SingleSpawn.SetValue(true, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000ACD70 File Offset: 0x000AAF70
		private void InitializeForSkirmish(MultiplayerOptions.MultiplayerOptionsAccessMode mode)
		{
			string gameModeID = "Skirmish";
			MultiplayerOptions.OptionType.MaxNumberOfPlayers.SetValue(this.GetNumberOfPlayersForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.NumberOfBotsPerFormation.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeFriendPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedSelfPercent.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedFriendPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.SpectatorCamera.SetValue(6, mode);
			MultiplayerOptions.OptionType.WarmupTimeLimitInSeconds.SetValue(300, mode);
			MultiplayerOptions.OptionType.MapTimeLimit.SetValue(5, mode);
			MultiplayerOptions.OptionType.RoundTimeLimit.SetValue(this.GetRoundTimeLimitInMinutesForGameMode(gameModeID) * 60, mode);
			MultiplayerOptions.OptionType.RoundPreparationTimeLimit.SetValue(20, mode);
			MultiplayerOptions.OptionType.RoundTotal.SetValue(this.GetRoundCountForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam1.SetValue(3, mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam2.SetValue(3, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam1.SetValue(0, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam2.SetValue(0, mode);
			MultiplayerOptions.OptionType.AutoTeamBalanceThreshold.SetValue(2, mode);
			MultiplayerOptions.OptionType.AllowPollsToKickPlayers.SetValue(true, mode);
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000ACE40 File Offset: 0x000AB040
		private void InitializeForBattle(MultiplayerOptions.MultiplayerOptionsAccessMode mode)
		{
			string gameModeID = "Battle";
			MultiplayerOptions.OptionType.MaxNumberOfPlayers.SetValue(this.GetNumberOfPlayersForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.NumberOfBotsPerFormation.SetValue(0, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeSelfPercent.SetValue(25, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageMeleeFriendPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedSelfPercent.SetValue(25, mode);
			MultiplayerOptions.OptionType.FriendlyFireDamageRangedFriendPercent.SetValue(50, mode);
			MultiplayerOptions.OptionType.SpectatorCamera.SetValue(6, mode);
			MultiplayerOptions.OptionType.WarmupTimeLimitInSeconds.SetValue(300, mode);
			MultiplayerOptions.OptionType.MapTimeLimit.SetValue(90, mode);
			MultiplayerOptions.OptionType.RoundTimeLimit.SetValue(this.GetRoundTimeLimitInMinutesForGameMode(gameModeID) * 60, mode);
			MultiplayerOptions.OptionType.RoundPreparationTimeLimit.SetValue(20, mode);
			MultiplayerOptions.OptionType.RoundTotal.SetValue(this.GetRoundCountForGameMode(gameModeID), mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam1.SetValue(3, mode);
			MultiplayerOptions.OptionType.RespawnPeriodTeam2.SetValue(3, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam1.SetValue(0, mode);
			MultiplayerOptions.OptionType.GoldGainChangePercentageTeam2.SetValue(0, mode);
			MultiplayerOptions.OptionType.AutoTeamBalanceThreshold.SetValue(2, mode);
			MultiplayerOptions.OptionType.SingleSpawn.SetValue(true, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000ACF14 File Offset: 0x000AB114
		public int GetNumberOfPlayersForGameMode(string gameModeID)
		{
			if (gameModeID == "TeamDeathmatch" || gameModeID == "Siege" || gameModeID == "Battle")
			{
				return 120;
			}
			if (gameModeID == "Captain" || gameModeID == "Skirmish")
			{
				return 12;
			}
			if (!(gameModeID == "Duel"))
			{
				return 0;
			}
			return 32;
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000ACF7C File Offset: 0x000AB17C
		public int GetRoundCountForGameMode(string gameModeID)
		{
			if (gameModeID == "TeamDeathmatch" || gameModeID == "Siege" || gameModeID == "Duel")
			{
				return 1;
			}
			if (gameModeID == "Battle")
			{
				return 9;
			}
			if (!(gameModeID == "Captain") && !(gameModeID == "Skirmish"))
			{
				return 0;
			}
			return 5;
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000ACFE4 File Offset: 0x000AB1E4
		public int GetRoundTimeLimitInMinutesForGameMode(string gameModeID)
		{
			if (gameModeID == "TeamDeathmatch" || gameModeID == "Siege" || gameModeID == "Duel")
			{
				return 30;
			}
			if (gameModeID == "Battle")
			{
				return 20;
			}
			if (gameModeID == "Captain")
			{
				return 10;
			}
			if (!(gameModeID == "Skirmish"))
			{
				return 0;
			}
			return 7;
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000AD050 File Offset: 0x000AB250
		public void InitializeFromCommandList(List<string> arguments)
		{
			foreach (string command in arguments)
			{
				GameNetwork.HandleConsoleCommand(command);
			}
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000AD09C File Offset: 0x000AB29C
		public void ResetDefaultsToCurrent()
		{
			this._current.CopyAllValuesTo(this._default);
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000AD0B0 File Offset: 0x000AB2B0
		public List<string> GetMultiplayerOptionsTextList(MultiplayerOptions.OptionType optionType)
		{
			List<string> list = new List<string>();
			string str = new TextObject("{=vBkrw5VV}Random", null).ToString();
			string item = "-- " + str + " --";
			switch (optionType)
			{
			case MultiplayerOptions.OptionType.PremadeMatchGameMode:
				return (from q in Module.CurrentModule.GetMultiplayerGameTypes()
				where q.GameType == "Skirmish" || q.GameType == "Captain"
				select GameTexts.FindText("str_multiplayer_official_game_type_name", q.GameType).ToString()).ToList<string>();
			case MultiplayerOptions.OptionType.GameType:
				return (from q in Module.CurrentModule.GetMultiplayerGameTypes()
				select GameTexts.FindText("str_multiplayer_official_game_type_name", q.GameType).ToString()).ToList<string>();
			case MultiplayerOptions.OptionType.PremadeGameType:
				break;
			case MultiplayerOptions.OptionType.Map:
			{
				List<string> list2 = new List<string>();
				if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.Default)
				{
					list2 = MultiplayerGameTypes.GetGameTypeInfo(MultiplayerOptions.OptionType.GameType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)).Scenes.ToList<string>();
				}
				else if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
				{
					list2 = this.GetAvailableClanMatchScenes();
					list.Insert(0, item);
				}
				using (List<string>.Enumerator enumerator = list2.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						TextObject textObject;
						string item2;
						if (GameTexts.TryGetText("str_multiplayer_scene_name", out textObject, text))
						{
							item2 = textObject.ToString();
						}
						else
						{
							item2 = text;
						}
						list.Add(item2);
					}
					return list;
				}
				break;
			}
			case MultiplayerOptions.OptionType.CultureTeam1:
			case MultiplayerOptions.OptionType.CultureTeam2:
				list = (from c in MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()
				where c.IsMainCulture
				select c into x
				select MultiplayerOptions.GetLocalizedCultureNameFromStringID(x.StringId)).ToList<string>();
				if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
				{
					list.Insert(0, item);
					return list;
				}
				return list;
			default:
				if (optionType != MultiplayerOptions.OptionType.SpectatorCamera)
				{
					return this.GetMultiplayerOptionsList(optionType);
				}
				return new List<string>
				{
					GameTexts.FindText("str_multiplayer_spectator_camera_type", SpectatorCameraTypes.LockToAnyAgent.ToString()).ToString(),
					GameTexts.FindText("str_multiplayer_spectator_camera_type", SpectatorCameraTypes.LockToAnyPlayer.ToString()).ToString(),
					GameTexts.FindText("str_multiplayer_spectator_camera_type", SpectatorCameraTypes.LockToTeamMembers.ToString()).ToString(),
					GameTexts.FindText("str_multiplayer_spectator_camera_type", SpectatorCameraTypes.LockToTeamMembersView.ToString()).ToString()
				};
			}
			list = new List<string>
			{
				new TextObject("{=H5tiRTya}Practice", null).ToString(),
				new TextObject("{=YNkPy4ta}Clan Match", null).ToString()
			};
			return list;
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000AD398 File Offset: 0x000AB598
		public List<string> GetMultiplayerOptionsList(MultiplayerOptions.OptionType optionType)
		{
			List<string> list = new List<string>();
			switch (optionType)
			{
			case MultiplayerOptions.OptionType.PremadeMatchGameMode:
				list = (from q in Module.CurrentModule.GetMultiplayerGameTypes()
				select q.GameType).ToList<string>();
				list.Remove("TeamDeathmatch");
				list.Remove("Duel");
				list.Remove("Siege");
				break;
			case MultiplayerOptions.OptionType.GameType:
				list = (from q in Module.CurrentModule.GetMultiplayerGameTypes()
				select q.GameType).ToList<string>();
				break;
			case MultiplayerOptions.OptionType.PremadeGameType:
				list = new List<string>
				{
					PremadeGameType.Practice.ToString(),
					PremadeGameType.Clan.ToString()
				};
				break;
			case MultiplayerOptions.OptionType.Map:
				if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.Default)
				{
					list = MultiplayerGameTypes.GetGameTypeInfo(MultiplayerOptions.OptionType.GameType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)).Scenes.ToList<string>();
				}
				else if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
				{
					MultiplayerOptions.OptionType.PremadeMatchGameMode.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					list = this.GetAvailableClanMatchScenes();
					list.Insert(0, "RandomSelection");
				}
				break;
			case MultiplayerOptions.OptionType.CultureTeam1:
			case MultiplayerOptions.OptionType.CultureTeam2:
				list = (from c in MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()
				where c.IsMainCulture
				select c into x
				select x.StringId).ToList<string>();
				if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
				{
					list.Insert(0, Parameters.RandomSelectionString);
				}
				break;
			default:
				if (optionType == MultiplayerOptions.OptionType.SpectatorCamera)
				{
					list = new List<string>
					{
						SpectatorCameraTypes.LockToAnyAgent.ToString(),
						SpectatorCameraTypes.LockToAnyPlayer.ToString(),
						SpectatorCameraTypes.LockToTeamMembers.ToString(),
						SpectatorCameraTypes.LockToTeamMembersView.ToString()
					};
				}
				break;
			}
			return list;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000AD5C0 File Offset: 0x000AB7C0
		private List<string> GetAvailableClanMatchScenes()
		{
			string[] source = new string[0];
			string[] array;
			if (NetworkMain.GameClient.AvailableScenes.ScenesByGameTypes.TryGetValue(MultiplayerOptions.OptionType.PremadeMatchGameMode.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions), out array))
			{
				source = array;
			}
			return source.ToList<string>();
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000AD5FC File Offset: 0x000AB7FC
		private MultiplayerOptions.MultiplayerOptionsContainer GetContainer(MultiplayerOptions.MultiplayerOptionsAccessMode mode = MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)
		{
			switch (mode)
			{
			case MultiplayerOptions.MultiplayerOptionsAccessMode.DefaultMapOptions:
				return this._default;
			case MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions:
				return this._current;
			case MultiplayerOptions.MultiplayerOptionsAccessMode.NextMapOptions:
				return this._next;
			default:
				return null;
			}
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000AD628 File Offset: 0x000AB828
		public void InitializeAllOptionsFromNext()
		{
			this._next.CopyAllValuesTo(this._current);
			this.UpdateMbMultiplayerData(this._current);
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000AD648 File Offset: 0x000AB848
		private void UpdateMbMultiplayerData(MultiplayerOptions.MultiplayerOptionsContainer container)
		{
			container.GetOptionFromOptionType(MultiplayerOptions.OptionType.ServerName).GetValue(out MBMultiplayerData.ServerName);
			if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.Default)
			{
				container.GetOptionFromOptionType(MultiplayerOptions.OptionType.GameType).GetValue(out MBMultiplayerData.GameType);
			}
			else if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
			{
				container.GetOptionFromOptionType(MultiplayerOptions.OptionType.PremadeMatchGameMode).GetValue(out MBMultiplayerData.GameType);
			}
			container.GetOptionFromOptionType(MultiplayerOptions.OptionType.Map).GetValue(out MBMultiplayerData.Map);
			container.GetOptionFromOptionType(MultiplayerOptions.OptionType.MaxNumberOfPlayers).GetValue(out MBMultiplayerData.PlayerCountLimit);
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000AD6C4 File Offset: 0x000AB8C4
		public MBList<string> GetMapList()
		{
			MultiplayerGameTypeInfo multiplayerGameTypeInfo = null;
			if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.Default)
			{
				multiplayerGameTypeInfo = MultiplayerGameTypes.GetGameTypeInfo(MultiplayerOptions.OptionType.GameType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			}
			else if (this.CurrentOptionsCategory == MultiplayerOptions.OptionsCategory.PremadeMatch)
			{
				multiplayerGameTypeInfo = MultiplayerGameTypes.GetGameTypeInfo(MultiplayerOptions.OptionType.PremadeMatchGameMode.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			}
			MBList<string> mblist = new MBList<string>();
			if (multiplayerGameTypeInfo.Scenes.Count > 0)
			{
				mblist.Add(multiplayerGameTypeInfo.Scenes[0]);
				MultiplayerOptions.OptionType.Map.SetValue(mblist[0], MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			}
			return mblist;
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000AD738 File Offset: 0x000AB938
		public string GetValueTextForOptionWithMultipleSelection(MultiplayerOptions.OptionType optionType)
		{
			MultiplayerOptionsProperty optionProperty = optionType.GetOptionProperty();
			MultiplayerOptions.OptionValueType optionValueType = optionProperty.OptionValueType;
			if (optionValueType == MultiplayerOptions.OptionValueType.Enum)
			{
				return Enum.ToObject(optionProperty.EnumType, optionType.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)).ToString();
			}
			if (optionValueType != MultiplayerOptions.OptionValueType.String)
			{
				return null;
			}
			return optionType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000AD780 File Offset: 0x000AB980
		public void SetValueForOptionWithMultipleSelectionFromText(MultiplayerOptions.OptionType optionType, string value)
		{
			MultiplayerOptionsProperty optionProperty = optionType.GetOptionProperty();
			MultiplayerOptions.OptionValueType optionValueType = optionProperty.OptionValueType;
			if (optionValueType != MultiplayerOptions.OptionValueType.Enum)
			{
				if (optionValueType == MultiplayerOptions.OptionValueType.String)
				{
					optionType.SetValue(value, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
				}
			}
			else
			{
				optionType.SetValue((int)Enum.Parse(optionProperty.EnumType, value), MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			}
			if (optionType == MultiplayerOptions.OptionType.GameType || optionType == MultiplayerOptions.OptionType.PremadeMatchGameMode)
			{
				this.OnGameTypeChanged(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			}
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000AD7D8 File Offset: 0x000AB9D8
		private static string GetLocalizedCultureNameFromStringID(string cultureID)
		{
			if (cultureID == "sturgia")
			{
				return new TextObject("{=PjO7oY16}Sturgia", null).ToString();
			}
			if (cultureID == "vlandia")
			{
				return new TextObject("{=FjwRsf1C}Vlandia", null).ToString();
			}
			if (cultureID == "battania")
			{
				return new TextObject("{=0B27RrYJ}Battania", null).ToString();
			}
			if (cultureID == "empire")
			{
				return new TextObject("{=empirefaction}Empire", null).ToString();
			}
			if (cultureID == "khuzait")
			{
				return new TextObject("{=sZLd6VHi}Khuzait", null).ToString();
			}
			if (!(cultureID == "aserai"))
			{
				Debug.FailedAssert("Unidentified culture id: " + cultureID, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Network\\Gameplay\\MultiplayerOptions.cs", "GetLocalizedCultureNameFromStringID", 974);
				return "";
			}
			return new TextObject("{=aseraifaction}Aserai", null).ToString();
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000AD8C0 File Offset: 0x000ABAC0
		public static bool TryGetOptionTypeFromString(string optionTypeString, out MultiplayerOptions.OptionType optionType, out MultiplayerOptionsProperty optionAttribute)
		{
			optionAttribute = null;
			for (optionType = MultiplayerOptions.OptionType.ServerName; optionType < MultiplayerOptions.OptionType.NumOfSlots; optionType++)
			{
				MultiplayerOptionsProperty optionProperty = optionType.GetOptionProperty();
				if (optionProperty != null && optionType.ToString().Equals(optionTypeString))
				{
					optionAttribute = optionProperty;
					return true;
				}
			}
			return false;
		}

		// Token: 0x040011BC RID: 4540
		private const int PlayerCountLimitMin = 1;

		// Token: 0x040011BD RID: 4541
		private const int PlayerCountLimitMax = 1023;

		// Token: 0x040011BE RID: 4542
		private const int PlayerCountLimitForMatchStartMin = 0;

		// Token: 0x040011BF RID: 4543
		private const int PlayerCountLimitForMatchStartMax = 20;

		// Token: 0x040011C0 RID: 4544
		private const int MapTimeLimitMin = 1;

		// Token: 0x040011C1 RID: 4545
		private const int MapTimeLimitMax = 60;

		// Token: 0x040011C2 RID: 4546
		private const int WarmupTimeLimitMin = 60;

		// Token: 0x040011C3 RID: 4547
		private const int WarmupTimeLimitMax = 3600;

		// Token: 0x040011C4 RID: 4548
		private const int RoundLimitMin = 1;

		// Token: 0x040011C5 RID: 4549
		private const int RoundLimitMax = 99;

		// Token: 0x040011C6 RID: 4550
		private const int RoundTimeLimitMin = 60;

		// Token: 0x040011C7 RID: 4551
		private const int RoundTimeLimitMax = 3600;

		// Token: 0x040011C8 RID: 4552
		private const int RoundPreparationTimeLimitMin = 2;

		// Token: 0x040011C9 RID: 4553
		private const int RoundPreparationTimeLimitMax = 60;

		// Token: 0x040011CA RID: 4554
		private const int RespawnPeriodMin = 1;

		// Token: 0x040011CB RID: 4555
		private const int RespawnPeriodMax = 60;

		// Token: 0x040011CC RID: 4556
		private const int GoldGainChangePercentageMin = -100;

		// Token: 0x040011CD RID: 4557
		private const int GoldGainChangePercentageMax = 100;

		// Token: 0x040011CE RID: 4558
		private const int PollAcceptThresholdMin = 0;

		// Token: 0x040011CF RID: 4559
		private const int PollAcceptThresholdMax = 10;

		// Token: 0x040011D0 RID: 4560
		private const int BotsPerTeamLimitMin = 0;

		// Token: 0x040011D1 RID: 4561
		private const int BotsPerTeamLimitMax = 510;

		// Token: 0x040011D2 RID: 4562
		private const int BotsPerFormationLimitMin = 0;

		// Token: 0x040011D3 RID: 4563
		private const int BotsPerFormationLimitMax = 100;

		// Token: 0x040011D4 RID: 4564
		private const int FriendlyFireDamagePercentMin = 0;

		// Token: 0x040011D5 RID: 4565
		private const int FriendlyFireDamagePercentMax = 2000;

		// Token: 0x040011D6 RID: 4566
		private const int GameDefinitionIdMin = -2147483648;

		// Token: 0x040011D7 RID: 4567
		private const int GameDefinitionIdMax = 2147483647;

		// Token: 0x040011D8 RID: 4568
		private const int MaxScoreToEndDuel = 7;

		// Token: 0x040011D9 RID: 4569
		private static MultiplayerOptions _instance;

		// Token: 0x040011DA RID: 4570
		private readonly MultiplayerOptions.MultiplayerOptionsContainer _default;

		// Token: 0x040011DB RID: 4571
		private readonly MultiplayerOptions.MultiplayerOptionsContainer _current;

		// Token: 0x040011DC RID: 4572
		private readonly MultiplayerOptions.MultiplayerOptionsContainer _next;

		// Token: 0x040011DD RID: 4573
		public MultiplayerOptions.OptionsCategory CurrentOptionsCategory;

		// Token: 0x020005F5 RID: 1525
		public enum MultiplayerOptionsAccessMode
		{
			// Token: 0x04002005 RID: 8197
			DefaultMapOptions,
			// Token: 0x04002006 RID: 8198
			CurrentMapOptions,
			// Token: 0x04002007 RID: 8199
			NextMapOptions,
			// Token: 0x04002008 RID: 8200
			NumAccessModes
		}

		// Token: 0x020005F6 RID: 1526
		public enum OptionValueType
		{
			// Token: 0x0400200A RID: 8202
			Bool,
			// Token: 0x0400200B RID: 8203
			Integer,
			// Token: 0x0400200C RID: 8204
			Enum,
			// Token: 0x0400200D RID: 8205
			String
		}

		// Token: 0x020005F7 RID: 1527
		public enum OptionType
		{
			// Token: 0x0400200F RID: 8207
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Changes the name of the server in the server list", 0, 0, null, false, null)]
			ServerName,
			// Token: 0x04002010 RID: 8208
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Welcome messages which is shown to all players when they enter the server.", 0, 0, null, false, null)]
			WelcomeMessage,
			// Token: 0x04002011 RID: 8209
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.Never, "Sets a password that clients have to enter before connecting to the server.", 0, 0, null, false, null)]
			GamePassword,
			// Token: 0x04002012 RID: 8210
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.Never, "Sets a password that allows players access to admin tools during the game.", 0, 0, null, false, null)]
			AdminPassword,
			// Token: 0x04002013 RID: 8211
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Never, "Sets ID of the private game definition.", -2147483648, 2147483647, null, false, null)]
			GameDefinitionId,
			// Token: 0x04002014 RID: 8212
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Allow players to start polls to kick other players.", 0, 0, null, false, null)]
			AllowPollsToKickPlayers,
			// Token: 0x04002015 RID: 8213
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Allow players to start polls to ban other players.", 0, 0, null, false, null)]
			AllowPollsToBanPlayers,
			// Token: 0x04002016 RID: 8214
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Allow players to start polls to change the current map.", 0, 0, null, false, null)]
			AllowPollsToChangeMaps,
			// Token: 0x04002017 RID: 8215
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Allow players to use their custom banner.", 0, 0, null, false, null)]
			AllowIndividualBanners,
			// Token: 0x04002018 RID: 8216
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Use animation progress dependent blocking.", 0, 0, null, false, null)]
			UseRealisticBlocking,
			// Token: 0x04002019 RID: 8217
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Changes the game type.", 0, 0, null, true, null)]
			PremadeMatchGameMode,
			// Token: 0x0400201A RID: 8218
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Changes the game type.", 0, 0, null, true, null)]
			GameType,
			// Token: 0x0400201B RID: 8219
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Enum, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Type of the premade game.", 0, 1, null, true, typeof(PremadeGameType))]
			PremadeGameType,
			// Token: 0x0400201C RID: 8220
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Map of the game.", 0, 0, null, true, null)]
			Map,
			// Token: 0x0400201D RID: 8221
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Sets culture for team 1", 0, 0, null, true, null)]
			CultureTeam1,
			// Token: 0x0400201E RID: 8222
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.String, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Sets culture for team 2", 0, 0, null, true, null)]
			CultureTeam2,
			// Token: 0x0400201F RID: 8223
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Set the maximum amount of player allowed on the server.", 1, 1023, null, false, null)]
			MaxNumberOfPlayers,
			// Token: 0x04002020 RID: 8224
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Set the amount of players that are needed to start the first round. If not met, players will just wait.", 0, 20, null, false, null)]
			MinNumberOfPlayersForMatchStart,
			// Token: 0x04002021 RID: 8225
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Amount of bots on team 1", 0, 510, null, false, null)]
			NumberOfBotsTeam1,
			// Token: 0x04002022 RID: 8226
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Amount of bots on team 2", 0, 510, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			NumberOfBotsTeam2,
			// Token: 0x04002023 RID: 8227
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Amount of bots per formation", 0, 100, new string[]
			{
				"Captain"
			}, false, null)]
			NumberOfBotsPerFormation,
			// Token: 0x04002024 RID: 8228
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "A percentage of how much melee damage inflicted upon a friend is dealt back to the inflictor.", 0, 2000, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			FriendlyFireDamageMeleeSelfPercent,
			// Token: 0x04002025 RID: 8229
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "A percentage of how much melee damage inflicted upon a friend is actually dealt.", 0, 2000, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			FriendlyFireDamageMeleeFriendPercent,
			// Token: 0x04002026 RID: 8230
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "A percentage of how much ranged damage inflicted upon a friend is dealt back to the inflictor.", 0, 2000, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			FriendlyFireDamageRangedSelfPercent,
			// Token: 0x04002027 RID: 8231
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "A percentage of how much ranged damage inflicted upon a friend is actually dealt.", 0, 2000, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			FriendlyFireDamageRangedFriendPercent,
			// Token: 0x04002028 RID: 8232
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Enum, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Who can spectators look at, and how.", 0, 7, null, true, typeof(SpectatorCameraTypes))]
			SpectatorCamera,
			// Token: 0x04002029 RID: 8233
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Maximum duration for the warmup. In seconds.", 60, 3600, null, false, null)]
			WarmupTimeLimitInSeconds,
			// Token: 0x0400202A RID: 8234
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Maximum duration for the map. In minutes.", 1, 60, null, false, null)]
			MapTimeLimit,
			// Token: 0x0400202B RID: 8235
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Maximum duration for each round. In seconds.", 60, 3600, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege"
			}, false, null)]
			RoundTimeLimit,
			// Token: 0x0400202C RID: 8236
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Time available to select class/equipment. In seconds.", 2, 60, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege"
			}, false, null)]
			RoundPreparationTimeLimit,
			// Token: 0x0400202D RID: 8237
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Maximum amount of rounds before the game ends.", 1, 99, new string[]
			{
				"Battle",
				"NewBattle",
				"ClassicBattle",
				"Captain",
				"Skirmish",
				"Siege"
			}, false, null)]
			RoundTotal,
			// Token: 0x0400202E RID: 8238
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Wait time after death, before respawning again. In seconds.", 1, 60, new string[]
			{
				"Siege"
			}, false, null)]
			RespawnPeriodTeam1,
			// Token: 0x0400202F RID: 8239
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Wait time after death, before respawning again. In seconds.", 1, 60, new string[]
			{
				"Siege"
			}, false, null)]
			RespawnPeriodTeam2,
			// Token: 0x04002030 RID: 8240
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Unlimited gold option.", 0, 0, new string[]
			{
				"Battle",
				"Skirmish",
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			UnlimitedGold,
			// Token: 0x04002031 RID: 8241
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Gold gain multiplier from agent deaths.", -100, 100, new string[]
			{
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			GoldGainChangePercentageTeam1,
			// Token: 0x04002032 RID: 8242
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Gold gain multiplier from agent deaths.", -100, 100, new string[]
			{
				"Siege",
				"TeamDeathmatch"
			}, false, null)]
			GoldGainChangePercentageTeam2,
			// Token: 0x04002033 RID: 8243
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Min score to win match.", 0, 1023000, new string[]
			{
				"TeamDeathmatch"
			}, false, null)]
			MinScoreToWinMatch,
			// Token: 0x04002034 RID: 8244
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Min score to win duel.", 0, 7, new string[]
			{
				"Duel"
			}, false, null)]
			MinScoreToWinDuel,
			// Token: 0x04002035 RID: 8245
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Minimum needed difference in poll results before it is accepted.", 0, 10, null, false, null)]
			PollAcceptThreshold,
			// Token: 0x04002036 RID: 8246
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Integer, MultiplayerOptionsProperty.ReplicationOccurrence.Immediately, "Maximum player imbalance between team 1 and team 2. Selecting 0 will disable auto team balancing.", 0, 30, null, false, null)]
			AutoTeamBalanceThreshold,
			// Token: 0x04002037 RID: 8247
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Enables mission recording.", 0, 0, null, false, null)]
			EnableMissionRecording,
			// Token: 0x04002038 RID: 8248
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Sets if the game mode uses single spawning.", 0, 0, null, false, null)]
			SingleSpawn,
			// Token: 0x04002039 RID: 8249
			[MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType.Bool, MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad, "Disables the inactivity kick timer.", 0, 0, null, false, null)]
			DisableInactivityKick,
			// Token: 0x0400203A RID: 8250
			NumOfSlots
		}

		// Token: 0x020005F8 RID: 1528
		public enum OptionsCategory
		{
			// Token: 0x0400203C RID: 8252
			Default,
			// Token: 0x0400203D RID: 8253
			PremadeMatch
		}

		// Token: 0x020005F9 RID: 1529
		public class MultiplayerOption
		{
			// Token: 0x06003FAB RID: 16299 RVA: 0x000F8F5A File Offset: 0x000F715A
			public static MultiplayerOptions.MultiplayerOption CreateMultiplayerOption(MultiplayerOptions.OptionType optionType)
			{
				return new MultiplayerOptions.MultiplayerOption(optionType);
			}

			// Token: 0x06003FAC RID: 16300 RVA: 0x000F8F62 File Offset: 0x000F7162
			public static MultiplayerOptions.MultiplayerOption CopyMultiplayerOption(MultiplayerOptions.MultiplayerOption option)
			{
				return new MultiplayerOptions.MultiplayerOption(option.OptionType)
				{
					_intValue = option._intValue,
					_stringValue = option._stringValue
				};
			}

			// Token: 0x06003FAD RID: 16301 RVA: 0x000F8F88 File Offset: 0x000F7188
			private MultiplayerOption(MultiplayerOptions.OptionType optionType)
			{
				this.OptionType = optionType;
				if (optionType.GetOptionProperty().OptionValueType == MultiplayerOptions.OptionValueType.String)
				{
					this._intValue = MultiplayerOptions.MultiplayerOption.IntegerValue.Invalid;
					this._stringValue = MultiplayerOptions.MultiplayerOption.StringValue.Create();
					return;
				}
				this._intValue = MultiplayerOptions.MultiplayerOption.IntegerValue.Create();
				this._stringValue = MultiplayerOptions.MultiplayerOption.StringValue.Invalid;
			}

			// Token: 0x06003FAE RID: 16302 RVA: 0x000F8FDD File Offset: 0x000F71DD
			public MultiplayerOptions.MultiplayerOption UpdateValue(bool value)
			{
				this.UpdateValue(value ? 1 : 0);
				return this;
			}

			// Token: 0x06003FAF RID: 16303 RVA: 0x000F8FEE File Offset: 0x000F71EE
			public MultiplayerOptions.MultiplayerOption UpdateValue(int value)
			{
				this._intValue.UpdateValue(value);
				return this;
			}

			// Token: 0x06003FB0 RID: 16304 RVA: 0x000F8FFD File Offset: 0x000F71FD
			public MultiplayerOptions.MultiplayerOption UpdateValue(string value)
			{
				this._stringValue.UpdateValue(value);
				return this;
			}

			// Token: 0x06003FB1 RID: 16305 RVA: 0x000F900C File Offset: 0x000F720C
			public void GetValue(out bool value)
			{
				value = (this._intValue.Value == 1);
			}

			// Token: 0x06003FB2 RID: 16306 RVA: 0x000F901E File Offset: 0x000F721E
			public void GetValue(out int value)
			{
				value = this._intValue.Value;
			}

			// Token: 0x06003FB3 RID: 16307 RVA: 0x000F902D File Offset: 0x000F722D
			public void GetValue(out string value)
			{
				value = this._stringValue.Value;
			}

			// Token: 0x0400203E RID: 8254
			public readonly MultiplayerOptions.OptionType OptionType;

			// Token: 0x0400203F RID: 8255
			private MultiplayerOptions.MultiplayerOption.IntegerValue _intValue;

			// Token: 0x04002040 RID: 8256
			private MultiplayerOptions.MultiplayerOption.StringValue _stringValue;

			// Token: 0x020006CB RID: 1739
			private struct IntegerValue
			{
				// Token: 0x17000B20 RID: 2848
				// (get) Token: 0x060042BD RID: 17085 RVA: 0x000FF874 File Offset: 0x000FDA74
				public static MultiplayerOptions.MultiplayerOption.IntegerValue Invalid
				{
					get
					{
						return default(MultiplayerOptions.MultiplayerOption.IntegerValue);
					}
				}

				// Token: 0x17000B21 RID: 2849
				// (get) Token: 0x060042BE RID: 17086 RVA: 0x000FF88A File Offset: 0x000FDA8A
				// (set) Token: 0x060042BF RID: 17087 RVA: 0x000FF892 File Offset: 0x000FDA92
				public bool IsValid { get; private set; }

				// Token: 0x17000B22 RID: 2850
				// (get) Token: 0x060042C0 RID: 17088 RVA: 0x000FF89B File Offset: 0x000FDA9B
				// (set) Token: 0x060042C1 RID: 17089 RVA: 0x000FF8A3 File Offset: 0x000FDAA3
				public int Value { get; private set; }

				// Token: 0x060042C2 RID: 17090 RVA: 0x000FF8AC File Offset: 0x000FDAAC
				public static MultiplayerOptions.MultiplayerOption.IntegerValue Create()
				{
					return new MultiplayerOptions.MultiplayerOption.IntegerValue
					{
						IsValid = true
					};
				}

				// Token: 0x060042C3 RID: 17091 RVA: 0x000FF8CA File Offset: 0x000FDACA
				public void UpdateValue(int value)
				{
					this.Value = value;
				}
			}

			// Token: 0x020006CC RID: 1740
			private struct StringValue
			{
				// Token: 0x17000B23 RID: 2851
				// (get) Token: 0x060042C4 RID: 17092 RVA: 0x000FF8D4 File Offset: 0x000FDAD4
				public static MultiplayerOptions.MultiplayerOption.StringValue Invalid
				{
					get
					{
						return default(MultiplayerOptions.MultiplayerOption.StringValue);
					}
				}

				// Token: 0x17000B24 RID: 2852
				// (get) Token: 0x060042C5 RID: 17093 RVA: 0x000FF8EA File Offset: 0x000FDAEA
				// (set) Token: 0x060042C6 RID: 17094 RVA: 0x000FF8F2 File Offset: 0x000FDAF2
				public bool IsValid { get; private set; }

				// Token: 0x17000B25 RID: 2853
				// (get) Token: 0x060042C7 RID: 17095 RVA: 0x000FF8FB File Offset: 0x000FDAFB
				// (set) Token: 0x060042C8 RID: 17096 RVA: 0x000FF903 File Offset: 0x000FDB03
				public string Value { get; private set; }

				// Token: 0x060042C9 RID: 17097 RVA: 0x000FF90C File Offset: 0x000FDB0C
				public static MultiplayerOptions.MultiplayerOption.StringValue Create()
				{
					return new MultiplayerOptions.MultiplayerOption.StringValue
					{
						IsValid = true
					};
				}

				// Token: 0x060042CA RID: 17098 RVA: 0x000FF92A File Offset: 0x000FDB2A
				public void UpdateValue(string value)
				{
					this.Value = value;
				}
			}
		}

		// Token: 0x020005FA RID: 1530
		private class MultiplayerOptionsContainer
		{
			// Token: 0x06003FB4 RID: 16308 RVA: 0x000F903C File Offset: 0x000F723C
			public MultiplayerOptionsContainer()
			{
				this._multiplayerOptions = new MultiplayerOptions.MultiplayerOption[43];
			}

			// Token: 0x06003FB5 RID: 16309 RVA: 0x000F9051 File Offset: 0x000F7251
			public MultiplayerOptions.MultiplayerOption GetOptionFromOptionType(MultiplayerOptions.OptionType optionType)
			{
				return this._multiplayerOptions[(int)optionType];
			}

			// Token: 0x06003FB6 RID: 16310 RVA: 0x000F905B File Offset: 0x000F725B
			private void CopyOptionFromOther(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOption option)
			{
				this._multiplayerOptions[(int)optionType] = MultiplayerOptions.MultiplayerOption.CopyMultiplayerOption(option);
			}

			// Token: 0x06003FB7 RID: 16311 RVA: 0x000F906B File Offset: 0x000F726B
			public void CreateOption(MultiplayerOptions.OptionType optionType)
			{
				this._multiplayerOptions[(int)optionType] = MultiplayerOptions.MultiplayerOption.CreateMultiplayerOption(optionType);
			}

			// Token: 0x06003FB8 RID: 16312 RVA: 0x000F907B File Offset: 0x000F727B
			public void UpdateOptionValue(MultiplayerOptions.OptionType optionType, int value)
			{
				this._multiplayerOptions[(int)optionType].UpdateValue(value);
			}

			// Token: 0x06003FB9 RID: 16313 RVA: 0x000F908C File Offset: 0x000F728C
			public void UpdateOptionValue(MultiplayerOptions.OptionType optionType, string value)
			{
				this._multiplayerOptions[(int)optionType].UpdateValue(value);
			}

			// Token: 0x06003FBA RID: 16314 RVA: 0x000F909D File Offset: 0x000F729D
			public void UpdateOptionValue(MultiplayerOptions.OptionType optionType, bool value)
			{
				this._multiplayerOptions[(int)optionType].UpdateValue(value ? 1 : 0);
			}

			// Token: 0x06003FBB RID: 16315 RVA: 0x000F90B4 File Offset: 0x000F72B4
			public void CopyAllValuesTo(MultiplayerOptions.MultiplayerOptionsContainer other)
			{
				for (MultiplayerOptions.OptionType optionType = MultiplayerOptions.OptionType.ServerName; optionType < MultiplayerOptions.OptionType.NumOfSlots; optionType++)
				{
					other.CopyOptionFromOther(optionType, this._multiplayerOptions[(int)optionType]);
				}
			}

			// Token: 0x04002041 RID: 8257
			private readonly MultiplayerOptions.MultiplayerOption[] _multiplayerOptions;
		}
	}
}
