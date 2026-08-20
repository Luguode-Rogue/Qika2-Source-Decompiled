using System;
using System.Collections.Generic;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B9 RID: 697
	public abstract class MissionMultiplayerGameModeBase : MissionNetwork
	{
		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060027F1 RID: 10225
		public abstract bool IsGameModeHidingAllAgentVisuals { get; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060027F2 RID: 10226
		public abstract bool IsGameModeUsingOpposingTeams { get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x00096492 File Offset: 0x00094692
		public virtual bool IsGameModeAllowChargeDamageOnFriendly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x00096495 File Offset: 0x00094695
		// (set) Token: 0x060027F5 RID: 10229 RVA: 0x0009649D File Offset: 0x0009469D
		public SpawnComponent SpawnComponent { get; private set; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x000964A6 File Offset: 0x000946A6
		// (set) Token: 0x060027F7 RID: 10231 RVA: 0x000964AE File Offset: 0x000946AE
		private protected bool CanGameModeSystemsTickThisFrame { protected get; private set; }

		// Token: 0x060027F8 RID: 10232
		public abstract MultiplayerGameType GetMissionType();

		// Token: 0x060027F9 RID: 10233 RVA: 0x000964B7 File Offset: 0x000946B7
		public virtual bool CheckIfOvertime()
		{
			return false;
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x000964BC File Offset: 0x000946BC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this.MultiplayerTeamSelectComponent = base.Mission.GetMissionBehavior<MultiplayerTeamSelectComponent>();
			this.MissionLobbyComponent = base.Mission.GetMissionBehavior<MissionLobbyComponent>();
			this.GameModeBaseClient = base.Mission.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>();
			this.NotificationsComponent = base.Mission.GetMissionBehavior<MultiplayerGameNotificationsComponent>();
			this.RoundController = base.Mission.GetMissionBehavior<MultiplayerRoundController>();
			this.WarmupComponent = base.Mission.GetMissionBehavior<MultiplayerWarmupComponent>();
			this.TimerComponent = base.Mission.GetMissionBehavior<MultiplayerTimerComponent>();
			this.SpawnComponent = Mission.Current.GetMissionBehavior<SpawnComponent>();
			this._agentVisualSpawnComponent = base.Mission.GetMissionBehavior<MultiplayerMissionAgentVisualSpawnComponent>();
			this._lastPerkTickTime = Mission.Current.CurrentTime;
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x00096578 File Offset: 0x00094778
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (Mission.Current.CurrentTime - this._lastPerkTickTime >= 1f)
			{
				this._lastPerkTickTime = Mission.Current.CurrentTime;
				MPPerkObject.TickAllPeerPerks((int)(this._lastPerkTickTime / 1f));
			}
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x000965C6 File Offset: 0x000947C6
		public virtual bool CheckForWarmupEnd()
		{
			return false;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x000965C9 File Offset: 0x000947C9
		public virtual bool CheckForRoundEnd()
		{
			return false;
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x000965CC File Offset: 0x000947CC
		public virtual bool CheckForMatchEnd()
		{
			return false;
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x000965CF File Offset: 0x000947CF
		public virtual bool UseCultureSelection()
		{
			return false;
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x000965D2 File Offset: 0x000947D2
		public virtual bool UseRoundController()
		{
			return false;
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x000965D5 File Offset: 0x000947D5
		public virtual Team GetWinnerTeam()
		{
			return null;
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x000965D8 File Offset: 0x000947D8
		public virtual void OnPeerChangedTeam(NetworkCommunicator peer, Team oldTeam, Team newTeam)
		{
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x000965DA File Offset: 0x000947DA
		public override void OnClearScene()
		{
			base.OnClearScene();
			if (this.RoundController == null)
			{
				this.ClearPeerCounts();
			}
			this._lastPerkTickTime = Mission.Current.CurrentTime;
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x00096600 File Offset: 0x00094800
		public void ClearPeerCounts()
		{
			List<MissionPeer> list = VirtualPlayer.Peers<MissionPeer>();
			for (int i = 0; i < list.Count; i++)
			{
				MissionPeer missionPeer = list[i];
				missionPeer.AssistCount = 0;
				missionPeer.DeathCount = 0;
				missionPeer.KillCount = 0;
				missionPeer.Score = 0;
				missionPeer.ResetRequestedKickPollCount();
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new KillDeathCountChange(missionPeer.GetNetworkPeer(), null, missionPeer.KillCount, missionPeer.AssistCount, missionPeer.DeathCount, missionPeer.Score));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x00096684 File Offset: 0x00094884
		public bool ShouldSpawnVisualsForServer(NetworkCommunicator spawningNetworkPeer)
		{
			if (GameNetwork.IsDedicatedServer)
			{
				return false;
			}
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			if (missionPeer != null)
			{
				MissionPeer component = spawningNetworkPeer.GetComponent<MissionPeer>();
				return (!this.IsGameModeHidingAllAgentVisuals && component.Team == missionPeer.Team) || spawningNetworkPeer.IsServerPeer;
			}
			return false;
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x000966E4 File Offset: 0x000948E4
		public void HandleAgentVisualSpawning(NetworkCommunicator spawningNetworkPeer, AgentBuildData spawningAgentBuildData, int troopCountInFormation = 0, bool useCosmetics = true)
		{
			MissionPeer component = spawningNetworkPeer.GetComponent<MissionPeer>();
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new SyncPerksForCurrentlySelectedTroop(spawningNetworkPeer, component.Perks[component.SelectedTroopIndex]));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeOtherTeamPlayers, spawningNetworkPeer);
			component.HasSpawnedAgentVisuals = true;
			component.EquipmentUpdatingExpired = false;
			if (useCosmetics)
			{
				this.AddCosmeticItemsToEquipment(spawningAgentBuildData.AgentOverridenSpawnEquipment, this.GetUsedCosmeticsFromPeer(component, spawningAgentBuildData.AgentCharacter));
			}
			if (!this.IsGameModeHidingAllAgentVisuals)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new CreateAgentVisuals(spawningNetworkPeer, spawningAgentBuildData, component.SelectedTroopIndex, troopCountInFormation));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeOtherTeamPlayers, spawningNetworkPeer);
				return;
			}
			if (!spawningNetworkPeer.IsServerPeer)
			{
				GameNetwork.BeginModuleEventAsServer(spawningNetworkPeer);
				GameNetwork.WriteMessage(new CreateAgentVisuals(spawningNetworkPeer, spawningAgentBuildData, component.SelectedTroopIndex, troopCountInFormation));
				GameNetwork.EndModuleEventAsServer();
			}
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x0009679B File Offset: 0x0009499B
		public virtual bool AllowCustomPlayerBanners()
		{
			return true;
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x0009679E File Offset: 0x0009499E
		public virtual int GetScoreForKill(Agent killedAgent)
		{
			return 20;
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x000967A2 File Offset: 0x000949A2
		public virtual float GetTroopNumberMultiplierForMissingPlayer(MissionPeer spawningPeer)
		{
			return 1f;
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x000967A9 File Offset: 0x000949A9
		public int GetCurrentGoldForPeer(MissionPeer peer)
		{
			return peer.Representative.Gold;
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x000967B8 File Offset: 0x000949B8
		public void ChangeCurrentGoldForPeer(MissionPeer peer, int newAmount)
		{
			if (newAmount >= 0)
			{
				newAmount = MBMath.ClampInt(newAmount, 0, 2000);
			}
			if (peer.Peer.Communicator.IsConnectionActive)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SyncGoldsForSkirmish(peer.Peer, newAmount));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
			if (this.GameModeBaseClient != null)
			{
				this.GameModeBaseClient.OnGoldAmountChangedForRepresentative(peer.Representative, newAmount);
			}
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x00096820 File Offset: 0x00094A20
		protected override void HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
			if (this.GameModeBaseClient.IsGameModeUsingGold)
			{
				foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
				{
					if (networkCommunicator != networkPeer)
					{
						MissionRepresentativeBase component = networkCommunicator.GetComponent<MissionRepresentativeBase>();
						if (component != null)
						{
							GameNetwork.BeginModuleEventAsServer(networkPeer);
							GameNetwork.WriteMessage(new SyncGoldsForSkirmish(component.Peer, component.Gold));
							GameNetwork.EndModuleEventAsServer();
						}
					}
				}
			}
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x000968A8 File Offset: 0x00094AA8
		public virtual bool CheckIfPlayerCanDespawn(MissionPeer missionPeer)
		{
			return false;
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x000968AB File Offset: 0x00094AAB
		public override void OnPreMissionTick(float dt)
		{
			this.CanGameModeSystemsTickThisFrame = false;
			this._gameModeSystemTickTimer += dt;
			if (this._gameModeSystemTickTimer >= 0.25f)
			{
				this._gameModeSystemTickTimer -= 0.25f;
				this.CanGameModeSystemsTickThisFrame = true;
			}
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x000968E8 File Offset: 0x00094AE8
		public Dictionary<string, string> GetUsedCosmeticsFromPeer(MissionPeer missionPeer, BasicCharacterObject selectedTroopCharacter)
		{
			if (missionPeer.Peer.UsedCosmetics != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				MBReadOnlyList<MultiplayerClassDivisions.MPHeroClass> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<MultiplayerClassDivisions.MPHeroClass>();
				int num = -1;
				for (int i = 0; i < objectTypeList.Count; i++)
				{
					if (objectTypeList[i].HeroCharacter == selectedTroopCharacter || objectTypeList[i].TroopCharacter == selectedTroopCharacter)
					{
						num = i;
						break;
					}
				}
				List<int> list;
				missionPeer.Peer.UsedCosmetics.TryGetValue(num, out list);
				if (list != null)
				{
					foreach (int index in list)
					{
						ClothingCosmeticElement clothingCosmeticElement;
						if ((clothingCosmeticElement = (CosmeticsManager.CosmeticElementsList[index] as ClothingCosmeticElement)) != null)
						{
							foreach (string key in clothingCosmeticElement.ReplaceItemsId)
							{
								dictionary.Add(key, CosmeticsManager.CosmeticElementsList[index].Id);
							}
							foreach (Tuple<string, string> tuple in clothingCosmeticElement.ReplaceItemless)
							{
								if (tuple.Item1 == objectTypeList[num].StringId)
								{
									dictionary.Add(tuple.Item2, CosmeticsManager.CosmeticElementsList[index].Id);
									break;
								}
							}
						}
					}
				}
				return dictionary;
			}
			return null;
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x00096A9C File Offset: 0x00094C9C
		public void AddCosmeticItemsToEquipment(Equipment equipment, Dictionary<string, string> choosenCosmetics)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.ArmorItemEndSlot; equipmentIndex++)
			{
				if (equipment[equipmentIndex].Item == null)
				{
					string key = equipmentIndex.ToString();
					switch (equipmentIndex)
					{
					case EquipmentIndex.NumAllWeaponSlots:
						key = "Head";
						break;
					case EquipmentIndex.Body:
						key = "Body";
						break;
					case EquipmentIndex.Leg:
						key = "Leg";
						break;
					case EquipmentIndex.Gloves:
						key = "Gloves";
						break;
					case EquipmentIndex.Cape:
						key = "Cape";
						break;
					}
					string text = null;
					if (choosenCosmetics != null)
					{
						choosenCosmetics.TryGetValue(key, out text);
					}
					if (text != null)
					{
						ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(text);
						EquipmentElement value = equipment[equipmentIndex];
						value.CosmeticItem = @object;
						equipment[equipmentIndex] = value;
					}
				}
				else
				{
					string stringId = equipment[equipmentIndex].Item.StringId;
					string text2 = null;
					if (choosenCosmetics != null)
					{
						choosenCosmetics.TryGetValue(stringId, out text2);
					}
					if (text2 != null)
					{
						ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>(text2);
						EquipmentElement value2 = equipment[equipmentIndex];
						value2.CosmeticItem = object2;
						equipment[equipmentIndex] = value2;
					}
				}
			}
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x00096BB4 File Offset: 0x00094DB4
		public bool IsClassAvailable(MultiplayerClassDivisions.MPHeroClass heroClass)
		{
			FormationClass formationClass;
			if (Enum.TryParse<FormationClass>(heroClass.ClassGroup.StringId, out formationClass))
			{
				return this.MissionLobbyComponent.IsClassAvailable(formationClass);
			}
			Debug.FailedAssert("\"" + heroClass.ClassGroup.StringId + "\" does not match with any FormationClass.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\MissionNetworkLogics\\MultiplayerGameModeLogics\\ServerGameModeLogics\\MissionMultiplayerGameModeBase.cs", "IsClassAvailable", 390);
			return false;
		}

		// Token: 0x04000F3B RID: 3899
		public const int GoldCap = 2000;

		// Token: 0x04000F3C RID: 3900
		public const float PerkTickPeriod = 1f;

		// Token: 0x04000F3D RID: 3901
		public const float GameModeSystemTickPeriod = 0.25f;

		// Token: 0x04000F3E RID: 3902
		private float _lastPerkTickTime;

		// Token: 0x04000F40 RID: 3904
		private MultiplayerMissionAgentVisualSpawnComponent _agentVisualSpawnComponent;

		// Token: 0x04000F41 RID: 3905
		public MultiplayerTeamSelectComponent MultiplayerTeamSelectComponent;

		// Token: 0x04000F42 RID: 3906
		protected MissionLobbyComponent MissionLobbyComponent;

		// Token: 0x04000F43 RID: 3907
		protected MultiplayerGameNotificationsComponent NotificationsComponent;

		// Token: 0x04000F44 RID: 3908
		public MultiplayerRoundController RoundController;

		// Token: 0x04000F45 RID: 3909
		public MultiplayerWarmupComponent WarmupComponent;

		// Token: 0x04000F46 RID: 3910
		public MultiplayerTimerComponent TimerComponent;

		// Token: 0x04000F47 RID: 3911
		protected MissionMultiplayerGameModeBaseClient GameModeBaseClient;

		// Token: 0x04000F49 RID: 3913
		private float _gameModeSystemTickTimer;
	}
}
