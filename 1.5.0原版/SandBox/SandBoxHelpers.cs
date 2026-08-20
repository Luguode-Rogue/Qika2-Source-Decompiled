using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.MountAndBlade.Source.Objects;
using TaleWorlds.ObjectSystem;

namespace SandBox
{
	// Token: 0x02000024 RID: 36
	public static class SandBoxHelpers
	{
		// Token: 0x0200013C RID: 316
		public static class MissionHelper
		{
			// Token: 0x06000E1D RID: 3613 RVA: 0x00065040 File Offset: 0x00063240
			public static void FollowAgent(Agent agent, Agent target)
			{
				if (agent != null && target != null && agent.IsActive() && target.IsActive())
				{
					AgentBehaviorGroup activeBehaviorGroup = agent.GetComponent<CampaignAgentComponent>().AgentNavigator.GetActiveBehaviorGroup();
					if (activeBehaviorGroup != null)
					{
						FollowAgentBehavior followAgentBehavior = activeBehaviorGroup.GetBehavior<FollowAgentBehavior>();
						if (followAgentBehavior == null)
						{
							followAgentBehavior = activeBehaviorGroup.AddBehavior<FollowAgentBehavior>();
						}
						activeBehaviorGroup.SetScriptedBehavior<FollowAgentBehavior>();
						followAgentBehavior.SetTargetAgent(target);
						return;
					}
				}
				else
				{
					Debug.FailedAssert("Cant follow agent", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\SandboxHelpers.cs", "FollowAgent", 47);
				}
			}

			// Token: 0x06000E1E RID: 3614 RVA: 0x000650AC File Offset: 0x000632AC
			public static void UnfollowAgent(Agent agent)
			{
				if (agent != null && agent.IsActive())
				{
					AgentBehaviorGroup activeBehaviorGroup = agent.GetComponent<CampaignAgentComponent>().AgentNavigator.GetActiveBehaviorGroup();
					if (activeBehaviorGroup != null && activeBehaviorGroup.GetBehavior<FollowAgentBehavior>() != null)
					{
						activeBehaviorGroup.RemoveBehavior<FollowAgentBehavior>();
						return;
					}
				}
				else
				{
					Debug.FailedAssert("Cant unfollow agent", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\SandboxHelpers.cs", "UnfollowAgent", 68);
				}
			}

			// Token: 0x06000E1F RID: 3615 RVA: 0x00065100 File Offset: 0x00063300
			public static void FadeOutAgents(IEnumerable<Agent> agents, bool hideInstantly, bool hideMount)
			{
				if (agents != null)
				{
					Agent[] array = agents.ToArray<Agent>();
					foreach (Agent agent in array)
					{
						if (!agent.IsMount)
						{
							agent.FadeOut(hideInstantly, hideMount);
						}
					}
					foreach (Agent agent2 in array)
					{
						if (agent2.State != AgentState.Routed)
						{
							agent2.FadeOut(hideInstantly, hideMount);
						}
					}
				}
			}

			// Token: 0x06000E20 RID: 3616 RVA: 0x00065164 File Offset: 0x00063364
			public static void DisableGenericMissionEventScript(string triggeringObjectTag, GenericMissionEvent missionEvent)
			{
				using (IEnumerator<ScriptComponentBehavior> enumerator = Mission.Current.Scene.FindEntityWithTag(triggeringObjectTag).GetScriptComponents().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GenericMissionEventScript genericMissionEventScript;
						if ((genericMissionEventScript = (enumerator.Current as GenericMissionEventScript)) != null && genericMissionEventScript.EventId.Equals(missionEvent.EventId) && genericMissionEventScript.Parameter.Equals(missionEvent.Parameter))
						{
							genericMissionEventScript.IsDisabled = true;
						}
					}
				}
			}

			// Token: 0x06000E21 RID: 3617 RVA: 0x000651F0 File Offset: 0x000633F0
			public static void SpawnPlayer(bool civilianEquipment = false, bool noHorses = false, bool noWeapon = false, bool wieldInitialWeapons = false, string spawnTag = "")
			{
				GameEntity spawnPosition;
				if (!string.IsNullOrEmpty(spawnTag))
				{
					spawnPosition = Mission.Current.Scene.FindEntityWithTag(spawnTag);
				}
				else
				{
					spawnPosition = Mission.Current.Scene.FindEntityWithTag("spawnpoint_player");
				}
				SandBoxHelpers.MissionHelper.SpawnPlayer(spawnPosition, civilianEquipment, noHorses, noWeapon, wieldInitialWeapons);
			}

			// Token: 0x06000E22 RID: 3618 RVA: 0x0006523C File Offset: 0x0006343C
			public static void SpawnPlayer(GameEntity spawnPosition, bool civilianEquipment = false, bool noHorses = false, bool noWeapon = false, bool wieldInitialWeapons = false)
			{
				if (Campaign.Current.GameMode != CampaignGameMode.Campaign)
				{
					civilianEquipment = false;
				}
				MatrixFrame matrixFrame = MatrixFrame.Identity;
				if (spawnPosition != null)
				{
					matrixFrame = spawnPosition.GetGlobalFrame();
					matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				}
				CampaignEventDispatcher.Instance.OnBeforePlayerAgentSpawn(ref matrixFrame);
				CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
				AgentBuildData agentBuildData = new AgentBuildData(playerCharacter).Team(Mission.Current.PlayerTeam).InitialPosition(matrixFrame.origin);
				Vec2 vec = matrixFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(vec).CivilianEquipment(civilianEquipment).NoHorses(noHorses).NoWeapons(noWeapon).ClothingColor1(Mission.Current.PlayerTeam.Color).ClothingColor2(Mission.Current.PlayerTeam.Color2).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, playerCharacter, -1, default(UniqueTroopDescriptor), false, false)).MountKey(MountCreationKey.GetRandomMountKeyString(playerCharacter.Equipment[EquipmentIndex.ArmorItemEndSlot].Item, playerCharacter.GetMountKeySeed())).Controller(AgentControllerType.Player);
				Debug.Print(string.Format("Spawn position: {0}", matrixFrame.origin), 0, Debug.DebugColor.White, 17592186044416UL);
				Hero heroObject = playerCharacter.HeroObject;
				if (((heroObject != null) ? heroObject.ClanBanner : null) != null)
				{
					agentBuildData2.Banner(playerCharacter.HeroObject.ClanBanner);
				}
				if (Campaign.Current.GameMode != CampaignGameMode.Campaign)
				{
					agentBuildData2.TroopOrigin(new SimpleAgentOrigin(CharacterObject.PlayerCharacter, -1, null, default(UniqueTroopDescriptor)));
				}
				if (Campaign.Current.IsMainHeroDisguised)
				{
					MBEquipmentRoster @object = MBObjectManager.Instance.GetObject<MBEquipmentRoster>("npc_disguised_hero_equipment_template");
					agentBuildData2.Equipment(@object.DefaultEquipment);
				}
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false, null, null);
				if (wieldInitialWeapons)
				{
					agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
				}
				CampaignEventDispatcher.Instance.OnPlayerAgentSpawned();
				if (spawnPosition != null)
				{
					foreach (string tag in spawnPosition.Tags)
					{
						agent.AgentVisuals.GetEntity().AddTag(tag);
					}
				}
				for (int j = 0; j < 3; j++)
				{
					Agent.Main.AgentVisuals.GetSkeleton().TickAnimations(0.1f, Agent.Main.AgentVisuals.GetGlobalFrame(), true);
				}
			}

			// Token: 0x06000E23 RID: 3619 RVA: 0x00065494 File Offset: 0x00063694
			public static List<Agent> SpawnHorses()
			{
				List<Agent> list = new List<Agent>();
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_horse"))
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					string objectName = gameEntity.Tags[1];
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(objectName);
					ItemRosterElement itemRosterElement = new ItemRosterElement(@object, 1, null);
					ItemRosterElement itemRosterElement2 = default(ItemRosterElement);
					if (@object.HasHorseComponent)
					{
						globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
						Mission mission = Mission.Current;
						ItemRosterElement rosterElement = itemRosterElement;
						ItemRosterElement harnessRosterElement = itemRosterElement2;
						Vec2 asVec = globalFrame.rotation.f.AsVec2;
						Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame.origin, asVec, -1);
						AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
						SandBoxHelpers.MissionHelper.SimulateAnimalAnimations(agent);
						list.Add(agent);
					}
				}
				return list;
			}

			// Token: 0x06000E24 RID: 3620 RVA: 0x00065580 File Offset: 0x00063780
			public static void SpawnSheeps()
			{
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_sheep"))
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					ItemRosterElement itemRosterElement = new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("sheep"), 0, null);
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					Mission mission = Mission.Current;
					ItemRosterElement rosterElement = itemRosterElement;
					ItemRosterElement harnessRosterElement = default(ItemRosterElement);
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame.origin, asVec, -1);
					GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("navigation_mesh_deactivator");
					if (gameEntity2 != null)
					{
						NavigationMeshDeactivator firstScriptOfType = gameEntity2.GetFirstScriptOfType<NavigationMeshDeactivator>();
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithId, true);
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithIdForAnimals, true);
					}
					AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
					SandBoxHelpers.MissionHelper.SimulateAnimalAnimations(agent);
				}
			}

			// Token: 0x06000E25 RID: 3621 RVA: 0x00065690 File Offset: 0x00063890
			public static void SpawnCows()
			{
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_cow"))
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					ItemRosterElement itemRosterElement = new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("cow"), 0, null);
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					Mission mission = Mission.Current;
					ItemRosterElement rosterElement = itemRosterElement;
					ItemRosterElement harnessRosterElement = default(ItemRosterElement);
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame.origin, asVec, -1);
					GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("navigation_mesh_deactivator");
					if (gameEntity2 != null)
					{
						NavigationMeshDeactivator firstScriptOfType = gameEntity2.GetFirstScriptOfType<NavigationMeshDeactivator>();
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithId, true);
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithIdForAnimals, true);
					}
					AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
					SandBoxHelpers.MissionHelper.SimulateAnimalAnimations(agent);
				}
			}

			// Token: 0x06000E26 RID: 3622 RVA: 0x000657A0 File Offset: 0x000639A0
			public static void SpawnGeese()
			{
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_goose"))
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					ItemRosterElement itemRosterElement = new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("goose"), 0, null);
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					Mission mission = Mission.Current;
					ItemRosterElement rosterElement = itemRosterElement;
					ItemRosterElement harnessRosterElement = default(ItemRosterElement);
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame.origin, asVec, -1);
					GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("navigation_mesh_deactivator");
					if (gameEntity2 != null)
					{
						NavigationMeshDeactivator firstScriptOfType = gameEntity2.GetFirstScriptOfType<NavigationMeshDeactivator>();
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithId, true);
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithIdForAnimals, true);
					}
					AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
					SandBoxHelpers.MissionHelper.SimulateAnimalAnimations(agent);
				}
			}

			// Token: 0x06000E27 RID: 3623 RVA: 0x000658B0 File Offset: 0x00063AB0
			public static void SpawnChicken()
			{
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_chicken"))
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					ItemRosterElement itemRosterElement = new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("chicken"), 0, null);
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					Mission mission = Mission.Current;
					ItemRosterElement rosterElement = itemRosterElement;
					ItemRosterElement harnessRosterElement = default(ItemRosterElement);
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame.origin, asVec, -1);
					GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("navigation_mesh_deactivator");
					if (gameEntity2 != null)
					{
						NavigationMeshDeactivator firstScriptOfType = gameEntity2.GetFirstScriptOfType<NavigationMeshDeactivator>();
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithId, true);
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithIdForAnimals, true);
					}
					AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
					SandBoxHelpers.MissionHelper.SimulateAnimalAnimations(agent);
				}
			}

			// Token: 0x06000E28 RID: 3624 RVA: 0x000659C0 File Offset: 0x00063BC0
			public static void SpawnHogs()
			{
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_hog"))
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					ItemRosterElement itemRosterElement = new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("hog"), 0, null);
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					Mission mission = Mission.Current;
					ItemRosterElement rosterElement = itemRosterElement;
					ItemRosterElement harnessRosterElement = default(ItemRosterElement);
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame.origin, asVec, -1);
					GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("navigation_mesh_deactivator");
					if (gameEntity2 != null)
					{
						NavigationMeshDeactivator firstScriptOfType = gameEntity2.GetFirstScriptOfType<NavigationMeshDeactivator>();
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithId, true);
						agent.SetAgentExcludeStateForFaceGroupId(firstScriptOfType.DisableFaceWithIdForAnimals, true);
					}
					AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
					SandBoxHelpers.MissionHelper.SimulateAnimalAnimations(agent);
				}
			}

			// Token: 0x06000E29 RID: 3625 RVA: 0x00065AD0 File Offset: 0x00063CD0
			public static void RemapSpecialTagIfNecessary(LocationCharacter locationCharacter, MissionAgentHandler missionAgentHandler)
			{
				if (locationCharacter.SpecialTargetTag == "sp_throne" && !missionAgentHandler.HasUsablePointWithTag("sp_throne") && missionAgentHandler.HasUsablePointWithTag("sp_king"))
				{
					locationCharacter.SpecialTargetTag = "sp_king";
				}
			}

			// Token: 0x06000E2A RID: 3626 RVA: 0x00065B0C File Offset: 0x00063D0C
			private static void SimulateAnimalAnimations(Agent agent)
			{
				int num = 10 + MBRandom.RandomInt(90);
				for (int i = 0; i < num; i++)
				{
					agent.TickActionChannels(0.1f);
					Vec3 v = agent.ComputeAnimationDisplacement(0.1f);
					if (v.LengthSquared > 0f)
					{
						agent.TeleportToPosition(agent.Position + v);
					}
					agent.AgentVisuals.GetSkeleton().TickAnimations(0.1f, agent.AgentVisuals.GetGlobalFrame(), true);
				}
			}
		}

		// Token: 0x0200013D RID: 317
		public static class MapSceneHelper
		{
			// Token: 0x06000E2B RID: 3627 RVA: 0x00065B88 File Offset: 0x00063D88
			public static bool[] GetRegionMapping(PartyNavigationModel model)
			{
				TerrainType[] array = (TerrainType[])Enum.GetValues(typeof(TerrainType));
				bool[] array2 = new bool[array.Max((TerrainType v) => (int)v) + 1];
				foreach (TerrainType terrainType in array)
				{
					array2[(int)terrainType] = model.IsTerrainTypeValidForNavigationType(terrainType, MobileParty.NavigationType.Default);
				}
				return array2;
			}
		}
	}
}
