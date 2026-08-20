using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002BD RID: 701
	public class MultiplayerMissionAgentVisualSpawnComponent : MissionNetwork
	{
		// Token: 0x14000064 RID: 100
		// (add) Token: 0x0600285D RID: 10333 RVA: 0x0009927C File Offset: 0x0009747C
		// (remove) Token: 0x0600285E RID: 10334 RVA: 0x000992B4 File Offset: 0x000974B4
		public event Action OnMyAgentVisualSpawned;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x0600285F RID: 10335 RVA: 0x000992EC File Offset: 0x000974EC
		// (remove) Token: 0x06002860 RID: 10336 RVA: 0x00099324 File Offset: 0x00097524
		public event Action OnMyAgentSpawnedFromVisual;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x06002861 RID: 10337 RVA: 0x0009935C File Offset: 0x0009755C
		// (remove) Token: 0x06002862 RID: 10338 RVA: 0x00099394 File Offset: 0x00097594
		public event Action OnMyAgentVisualRemoved;

		// Token: 0x06002863 RID: 10339 RVA: 0x000993CC File Offset: 0x000975CC
		public void SpawnAgentVisualsForPeer(MissionPeer missionPeer, AgentBuildData buildData, int selectedEquipmentSetIndex = -1, bool isBot = false, int totalTroopCount = 0)
		{
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			if (myPeer != null)
			{
				myPeer.GetComponent<MissionPeer>();
			}
			if (buildData.AgentVisualsIndex == 0)
			{
				missionPeer.ClearAllVisuals(false);
			}
			missionPeer.ClearVisuals(buildData.AgentVisualsIndex);
			Equipment equipment = new Equipment(buildData.AgentOverridenSpawnEquipment);
			ItemObject item = equipment[10].Item;
			MatrixFrame spawnPointFrameForPlayer = this._spawnFrameSelectionHelper.GetSpawnPointFrameForPlayer(missionPeer.Peer, missionPeer.Team.Side, buildData.AgentVisualsIndex, totalTroopCount, item != null);
			ActionIndexCache actionIndexCache = (item == null) ? ActionIndexCache.act_walk_idle_unarmed : ActionIndexCache.act_horse_stand_1;
			MultiplayerClassDivisions.MPHeroClass mpheroClassForCharacter = MultiplayerClassDivisions.GetMPHeroClassForCharacter(buildData.AgentCharacter);
			MBReadOnlyList<MPPerkObject> selectedPerks = missionPeer.SelectedPerks;
			float parameter = 0.1f + MBRandom.RandomFloat * 0.8f;
			IAgentVisual agentVisual = null;
			if (item != null)
			{
				Monster monster = item.HorseComponent.Monster;
				AgentVisualsData agentVisualsData = new AgentVisualsData().Equipment(equipment).Scale(item.ScaleFactor).Frame(MatrixFrame.Identity).ActionSet(MBGlobals.GetActionSet(monster.ActionSetCode)).Scene(Mission.Current.Scene).Monster(monster).PrepareImmediately(false).MountCreationKey(MountCreationKey.GetRandomMountKeyString(item, MBRandom.RandomInt()));
				agentVisual = Mission.Current.AgentVisualCreator.Create(agentVisualsData, "Agent " + buildData.AgentCharacter.StringId + " mount", true, false);
				MatrixFrame globalFrame = spawnPointFrameForPlayer;
				globalFrame.rotation.ApplyScaleLocal(agentVisualsData.ScaleData);
				ActionIndexCache action = ActionIndexCache.act_none;
				foreach (MPPerkObject mpperkObject in selectedPerks)
				{
					if (!isBot && mpperkObject.HeroMountIdleAnimOverride != null)
					{
						action = ActionIndexCache.Create(mpperkObject.HeroMountIdleAnimOverride);
						break;
					}
					if (isBot && mpperkObject.TroopMountIdleAnimOverride != null)
					{
						action = ActionIndexCache.Create(mpperkObject.TroopMountIdleAnimOverride);
						break;
					}
				}
				if (action == ActionIndexCache.act_none)
				{
					if (item.StringId == "mp_aserai_camel")
					{
						Debug.Print("Client is spawning a camel for without mountCustomAction from the perk.", 0, Debug.DebugColor.White, 17179869184UL);
						action = ((!isBot) ? ActionIndexCache.act_hero_mount_idle_camel : ActionIndexCache.act_camel_idle_1);
					}
					else
					{
						if (!isBot && !string.IsNullOrEmpty(mpheroClassForCharacter.HeroMountIdleAnim))
						{
							action = ActionIndexCache.Create(mpheroClassForCharacter.HeroMountIdleAnim);
						}
						if (isBot && !string.IsNullOrEmpty(mpheroClassForCharacter.TroopMountIdleAnim))
						{
							action = ActionIndexCache.Create(mpheroClassForCharacter.TroopMountIdleAnim);
						}
					}
				}
				if (action != ActionIndexCache.act_none)
				{
					agentVisual.SetAction(action, 0f, true);
					agentVisual.GetVisuals().GetSkeleton().SetAnimationParameterAtChannel(0, parameter);
					agentVisual.GetVisuals().GetSkeleton().TickAnimationsAndForceUpdate(0.1f, globalFrame, true);
				}
				agentVisual.GetVisuals().GetEntity().SetFrame(ref globalFrame, true);
			}
			ActionIndexCache action2 = actionIndexCache;
			if (agentVisual != null)
			{
				action2 = agentVisual.GetVisuals().GetSkeleton().GetActionAtChannel(0);
			}
			else
			{
				foreach (MPPerkObject mpperkObject2 in selectedPerks)
				{
					if (!isBot && mpperkObject2.HeroIdleAnimOverride != null)
					{
						action2 = ActionIndexCache.Create(mpperkObject2.HeroIdleAnimOverride);
						break;
					}
					if (isBot && mpperkObject2.TroopIdleAnimOverride != null)
					{
						action2 = ActionIndexCache.Create(mpperkObject2.TroopIdleAnimOverride);
						break;
					}
				}
				if (action2 == actionIndexCache)
				{
					if (!isBot && !string.IsNullOrEmpty(mpheroClassForCharacter.HeroIdleAnim))
					{
						action2 = ActionIndexCache.Create(mpheroClassForCharacter.HeroIdleAnim);
					}
					if (isBot && !string.IsNullOrEmpty(mpheroClassForCharacter.TroopIdleAnim))
					{
						action2 = ActionIndexCache.Create(mpheroClassForCharacter.TroopIdleAnim);
					}
				}
			}
			Monster baseMonsterFromRace = FaceGen.GetBaseMonsterFromRace(buildData.AgentCharacter.Race);
			IAgentVisual agentVisual2 = Mission.Current.AgentVisualCreator.Create(new AgentVisualsData().Equipment(equipment).BodyProperties(buildData.AgentBodyProperties).Frame(spawnPointFrameForPlayer).ActionSet(MBActionSet.GetActionSet(baseMonsterFromRace.ActionSetCode)).Scene(Mission.Current.Scene).Monster(baseMonsterFromRace).PrepareImmediately(false).UseMorphAnims(true).SkeletonType(buildData.AgentIsFemale ? SkeletonType.Female : SkeletonType.Male).ClothColor1(buildData.AgentClothingColor1).ClothColor2(buildData.AgentClothingColor2).AddColorRandomness(buildData.AgentVisualsIndex != 0).ActionCode(action2), "Mission::SpawnAgentVisuals", true, false);
			agentVisual2.SetAction(action2, 0f, true);
			agentVisual2.GetVisuals().GetSkeleton().SetAnimationParameterAtChannel(0, parameter);
			agentVisual2.GetVisuals().GetSkeleton().TickAnimationsAndForceUpdate(0.1f, spawnPointFrameForPlayer, true);
			agentVisual2.GetVisuals().SetFrame(ref spawnPointFrameForPlayer);
			agentVisual2.SetCharacterObjectID(buildData.AgentCharacter.StringId);
			EquipmentIndex slotIndexRightHand;
			EquipmentIndex slotIndexLeftHand;
			bool flag;
			equipment.GetInitialWeaponIndicesToEquip(out slotIndexRightHand, out slotIndexLeftHand, out flag, Equipment.InitialWeaponEquipPreference.Any);
			if (flag)
			{
				slotIndexLeftHand = EquipmentIndex.None;
			}
			agentVisual2.GetVisuals().SetWieldedWeaponIndices((int)slotIndexRightHand, (int)slotIndexLeftHand);
			PeerVisualsHolder peerVisualsHolder = new PeerVisualsHolder(missionPeer, buildData.AgentVisualsIndex, agentVisual2, agentVisual);
			missionPeer.OnVisualsSpawned(peerVisualsHolder, peerVisualsHolder.VisualsIndex);
			if (missionPeer.IsMine && buildData.AgentVisualsIndex == 0)
			{
				Action onMyAgentVisualSpawned = this.OnMyAgentVisualSpawned;
				if (onMyAgentVisualSpawned == null)
				{
					return;
				}
				onMyAgentVisualSpawned();
			}
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x000998F8 File Offset: 0x00097AF8
		public void RemoveAgentVisuals(MissionPeer missionPeer, bool sync = false)
		{
			missionPeer.ClearAllVisuals(false);
			if (!GameNetwork.IsDedicatedServer && !missionPeer.Peer.IsMine)
			{
				this._spawnFrameSelectionHelper.FreeSpawnPointFromPlayer(missionPeer.Peer);
			}
			if (this.OnMyAgentVisualRemoved != null && missionPeer.IsMine)
			{
				this.OnMyAgentVisualRemoved();
			}
			Debug.Print("Removed visuals for " + missionPeer.Name + ".", 0, Debug.DebugColor.White, 17179869184UL);
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x00099972 File Offset: 0x00097B72
		public void OnMyAgentSpawned()
		{
			Action onMyAgentSpawnedFromVisual = this.OnMyAgentSpawnedFromVisual;
			if (onMyAgentSpawnedFromVisual == null)
			{
				return;
			}
			onMyAgentSpawnedFromVisual();
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x00099984 File Offset: 0x00097B84
		public override void OnPreMissionTick(float dt)
		{
			if (!GameNetwork.IsDedicatedServer && this._spawnFrameSelectionHelper == null && Mission.Current != null && GameNetwork.MyPeer != null)
			{
				this._spawnFrameSelectionHelper = new MultiplayerMissionAgentVisualSpawnComponent.VisualSpawnFrameSelectionHelper();
			}
		}

		// Token: 0x04000F72 RID: 3954
		private MultiplayerMissionAgentVisualSpawnComponent.VisualSpawnFrameSelectionHelper _spawnFrameSelectionHelper;

		// Token: 0x020005A8 RID: 1448
		private class VisualSpawnFrameSelectionHelper
		{
			// Token: 0x06003E5A RID: 15962 RVA: 0x000F6B7C File Offset: 0x000F4D7C
			public VisualSpawnFrameSelectionHelper()
			{
				this._visualSpawnPoints = new GameEntity[6];
				this._visualAttackerSpawnPoints = new GameEntity[6];
				this._visualDefenderSpawnPoints = new GameEntity[6];
				this._visualSpawnPointUsers = new VirtualPlayer[6];
				for (int i = 0; i < 6; i++)
				{
					GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("sp_visual_" + i);
					if (gameEntity != null)
					{
						this._visualSpawnPoints[i] = gameEntity;
					}
					gameEntity = Mission.Current.Scene.FindEntityWithTag("sp_visual_attacker_" + i);
					if (gameEntity != null)
					{
						this._visualAttackerSpawnPoints[i] = gameEntity;
					}
					gameEntity = Mission.Current.Scene.FindEntityWithTag("sp_visual_defender_" + i);
					if (gameEntity != null)
					{
						this._visualDefenderSpawnPoints[i] = gameEntity;
					}
				}
				this._visualSpawnPointUsers[0] = GameNetwork.MyPeer.VirtualPlayer;
			}

			// Token: 0x06003E5B RID: 15963 RVA: 0x000F6C7C File Offset: 0x000F4E7C
			public MatrixFrame GetSpawnPointFrameForPlayer(VirtualPlayer player, BattleSideEnum side, int agentVisualIndex, int totalTroopCount, bool isMounted = false)
			{
				if (agentVisualIndex == 0)
				{
					int num = -1;
					int num2 = -1;
					for (int i = 0; i < this._visualSpawnPointUsers.Length; i++)
					{
						if (this._visualSpawnPointUsers[i] == player)
						{
							num = i;
							break;
						}
						if (num2 < 0 && this._visualSpawnPointUsers[i] == null)
						{
							num2 = i;
						}
					}
					int num3 = (num >= 0) ? num : num2;
					if (num3 >= 0)
					{
						this._visualSpawnPointUsers[num3] = player;
						GameEntity gameEntity = null;
						if (side == BattleSideEnum.Attacker)
						{
							gameEntity = this._visualAttackerSpawnPoints[num3];
						}
						else if (side == BattleSideEnum.Defender)
						{
							gameEntity = this._visualDefenderSpawnPoints[num3];
						}
						MatrixFrame result = (gameEntity != null) ? gameEntity.GetGlobalFrame() : this._visualSpawnPoints[num3].GetGlobalFrame();
						result.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
						return result;
					}
					Debug.FailedAssert("Couldn't find a valid spawn point for player.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\MissionNetworkLogics\\MultiplayerMissionAgentVisualSpawnComponent.cs", "GetSpawnPointFrameForPlayer", 139);
					return MatrixFrame.Identity;
				}
				else
				{
					Vec3 origin = this._visualSpawnPoints[3].GetGlobalFrame().origin;
					Vec3 origin2 = this._visualSpawnPoints[1].GetGlobalFrame().origin;
					Vec3 origin3 = this._visualSpawnPoints[5].GetGlobalFrame().origin;
					Mat3 rotation = this._visualSpawnPoints[0].GetGlobalFrame().rotation;
					rotation.MakeUnit();
					List<WorldFrame> formationFramesForBeforeFormationCreation = Formation.GetFormationFramesForBeforeFormationCreation(origin2.Distance(origin3), totalTroopCount, isMounted, new WorldPosition(Mission.Current.Scene, origin), rotation);
					if (formationFramesForBeforeFormationCreation.Count < agentVisualIndex)
					{
						return new MatrixFrame(ref rotation, ref origin);
					}
					return formationFramesForBeforeFormationCreation[agentVisualIndex - 1].ToGroundMatrixFrame();
				}
			}

			// Token: 0x06003E5C RID: 15964 RVA: 0x000F6DF0 File Offset: 0x000F4FF0
			public void FreeSpawnPointFromPlayer(VirtualPlayer player)
			{
				for (int i = 0; i < this._visualSpawnPointUsers.Length; i++)
				{
					if (this._visualSpawnPointUsers[i] == player)
					{
						this._visualSpawnPointUsers[i] = null;
						return;
					}
				}
			}

			// Token: 0x04001EF7 RID: 7927
			private const string SpawnPointTagPrefix = "sp_visual_";

			// Token: 0x04001EF8 RID: 7928
			private const string AttackerSpawnPointTagPrefix = "sp_visual_attacker_";

			// Token: 0x04001EF9 RID: 7929
			private const string DefenderSpawnPointTagPrefix = "sp_visual_defender_";

			// Token: 0x04001EFA RID: 7930
			private const int NumberOfSpawnPoints = 6;

			// Token: 0x04001EFB RID: 7931
			private const int PlayerSpawnPointIndex = 0;

			// Token: 0x04001EFC RID: 7932
			private GameEntity[] _visualSpawnPoints;

			// Token: 0x04001EFD RID: 7933
			private GameEntity[] _visualAttackerSpawnPoints;

			// Token: 0x04001EFE RID: 7934
			private GameEntity[] _visualDefenderSpawnPoints;

			// Token: 0x04001EFF RID: 7935
			private VirtualPlayer[] _visualSpawnPointUsers;
		}
	}
}
