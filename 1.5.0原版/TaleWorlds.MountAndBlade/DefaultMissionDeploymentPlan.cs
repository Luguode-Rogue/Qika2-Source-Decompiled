using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000213 RID: 531
	public class DefaultMissionDeploymentPlan : IMissionDeploymentPlan
	{
		// Token: 0x06001EF9 RID: 7929 RVA: 0x0006B84C File Offset: 0x00069A4C
		public DefaultMissionDeploymentPlan(Mission mission)
		{
			this._mission = mission;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x0006B874 File Offset: 0x00069A74
		public void Initialize()
		{
			foreach (Team team in this._mission.Teams)
			{
				if (team.Side != BattleSideEnum.None)
				{
					DefaultTeamDeploymentPlan item = new DefaultTeamDeploymentPlan(this._mission, team);
					this._teamDeploymentPlans.Add(new ValueTuple<Team, DefaultTeamDeploymentPlan>(team, item));
				}
			}
			for (int i = 0; i < 2; i++)
			{
				this._playerSpawnFrames[i] = null;
			}
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x0006B90C File Offset: 0x00069B0C
		public void ClearDeploymentPlan(Team team)
		{
			this.GetTeamPlan(team).ClearPlan(false);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x0006B91B File Offset: 0x00069B1B
		public void ClearReinforcementPlan(Team team)
		{
			this.GetTeamPlan(team).ClearPlan(true);
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x0006B92A File Offset: 0x00069B2A
		public bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			return this._playerSpawnFrames[(int)battleSide] != null;
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x0006B940 File Offset: 0x00069B40
		public bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			WorldFrame? worldFrame = this._playerSpawnFrames[(int)battleSide];
			if (worldFrame != null)
			{
				Scene scene = Mission.Current.Scene;
				UIntPtr zero = UIntPtr.Zero;
				WorldFrame value = worldFrame.Value;
				position = new WorldPosition(scene, zero, value.Origin.GetGroundVec3(), false);
				value = worldFrame.Value;
				direction = value.Rotation.f.AsVec2.Normalized();
				return true;
			}
			position = WorldPosition.Invalid;
			direction = Vec2.Invalid;
			return false;
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x0006B9D2 File Offset: 0x00069BD2
		public static bool HasSignificantMountedTroops(int footTroopCount, int mountedTroopCount)
		{
			return (float)mountedTroopCount / Math.Max((float)(mountedTroopCount + footTroopCount), 1f) >= 0.1f;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x0006B9EF File Offset: 0x00069BEF
		public void ClearAddedTroops(Team team, bool isReinforcement = false)
		{
			this.GetTeamPlan(team).ClearAddedTroops(isReinforcement);
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x0006BA00 File Offset: 0x00069C00
		public void ClearAll()
		{
			foreach (ValueTuple<Team, DefaultTeamDeploymentPlan> valueTuple in this._teamDeploymentPlans)
			{
				DefaultTeamDeploymentPlan item = valueTuple.Item2;
				item.ClearAddedTroops(false);
				item.ClearPlan(false);
				item.ClearAddedTroops(true);
				item.ClearPlan(true);
			}
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x0006BA6C File Offset: 0x00069C6C
		public void AddTroops(Team team, FormationClass formationClass, int footTroopCount, int mountedTroopCount = 0, bool isReinforcement = false)
		{
			BattleSideEnum side = team.Side;
			this.GetTeamPlan(team).AddTroops(formationClass, footTroopCount, mountedTroopCount, isReinforcement);
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x0006BA87 File Offset: 0x00069C87
		public void SetSpawnWithHorses(Team team, bool spawnWithHorses)
		{
			this.GetTeamPlan(team).SetSpawnWithHorses(spawnWithHorses);
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x0006BA98 File Offset: 0x00069C98
		public void MakeDefaultDeploymentPlans()
		{
			foreach (ValueTuple<Team, DefaultTeamDeploymentPlan> valueTuple in this._teamDeploymentPlans)
			{
				Team item = valueTuple.Item1;
				this.MakeDeploymentPlan(item, 0f, 0f);
				this.MakeReinforcementDeploymentPlan(item);
			}
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x0006BB04 File Offset: 0x00069D04
		public void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
			if (!this.IsPlanMade(team))
			{
				this.MakeDeploymentPlanAux(team, false, spawnPathOffset, targetOffset);
				bool isFirstPlan;
				if (this.IsPlanMade(team, out isFirstPlan))
				{
					this._mission.OnDeploymentPlanMade(team, isFirstPlan);
				}
			}
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0006BB3C File Offset: 0x00069D3C
		public void MakeReinforcementDeploymentPlan(Team team)
		{
			if (!this.IsReinforcementPlanMade(team))
			{
				this.MakeDeploymentPlanAux(team, true, 0f, 0f);
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0006BB5C File Offset: 0x00069D5C
		public bool RemakeDeploymentPlan(Team team)
		{
			this.IsPlanMade(team);
			float spawnPathOffset = this.GetSpawnPathOffset(team);
			float targetOffset = this.GetTargetOffset(team);
			ValueTuple<int, int>[] array = new ValueTuple<int, int>[11];
			foreach (Agent agent2 in from agent in this._mission.AllAgents
			where agent.IsHuman && agent.Team != null && agent.Team == team && agent.Formation != null
			select agent)
			{
				int formationIndex = (int)agent2.Formation.FormationIndex;
				ValueTuple<int, int> valueTuple = array[formationIndex];
				array[formationIndex] = (agent2.HasMount ? new ValueTuple<int, int>(valueTuple.Item1, valueTuple.Item2 + 1) : new ValueTuple<int, int>(valueTuple.Item1 + 1, valueTuple.Item2));
			}
			if (!this.IsInitialPlanSuitableForFormations(team, array))
			{
				this.ClearAddedTroops(team, false);
				this.ClearDeploymentPlan(team);
				for (int i = 0; i < 11; i++)
				{
					ValueTuple<int, int> valueTuple2 = array[i];
					int item = valueTuple2.Item1;
					int item2 = valueTuple2.Item2;
					if (item + item2 > 0)
					{
						this.AddTroops(team, (FormationClass)i, item, item2, false);
					}
				}
				this.MakeDeploymentPlan(team, spawnPathOffset, targetOffset);
				return this.IsPlanMade(team);
			}
			return false;
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0006BCD8 File Offset: 0x00069ED8
		public bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			ValueTuple<string, MBList<Vec2>> valueTuple;
			return this.GetTeamPlan(team).IsPositionInsideDeploymentBoundaries(position, out valueTuple);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x0006BCF4 File Offset: 0x00069EF4
		public Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			return this.GetTeamPlan(team).GetClosestDeploymentBoundaryPosition(position);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x0006BD03 File Offset: 0x00069F03
		public bool SupportsReinforcements()
		{
			return true;
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x0006BD06 File Offset: 0x00069F06
		public bool SupportsNavmesh(Team team)
		{
			return true;
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x0006BD09 File Offset: 0x00069F09
		public bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			return this.GetTeamPlan(team).GetPathDeploymentBoundaryIntersection(startPosition, endPosition, out intersection);
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x0006BD1C File Offset: 0x00069F1C
		public bool IsPositionInsideSiegeDeploymentBoundaries(in Vec2 position)
		{
			bool result = false;
			foreach (ICollection<Vec2> source in this._mission.Boundaries.Values)
			{
				if (MBSceneUtilities.IsPointInsideBoundaries(position, source.ToMBList<Vec2>(), 0.05f))
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x0006BD88 File Offset: 0x00069F88
		public float GetSpawnPathOffset(Team team)
		{
			return this.GetTeamPlan(team).GetSpawnPathOffset(false);
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x0006BD97 File Offset: 0x00069F97
		public float GetTargetOffset(Team team)
		{
			return this.GetTeamPlan(team).GetTargetOffset(false);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x0006BDA6 File Offset: 0x00069FA6
		public int GetTroopCount(Team team, bool isReinforcement = false)
		{
			return this.GetTeamPlan(team).GetTroopCount(isReinforcement);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x0006BDB5 File Offset: 0x00069FB5
		public IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement)
		{
			return this.GetTeamPlan(team).GetFormationPlan(fClass, isReinforcement);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0006BDC8 File Offset: 0x00069FC8
		public bool IsPlanMade(Team team)
		{
			DefaultTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.IsPlanMade(false);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x0006BDEC File Offset: 0x00069FEC
		public bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			DefaultTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			isFirstPlan = false;
			if (teamPlanAux != null && teamPlanAux.IsPlanMade(false))
			{
				isFirstPlan = teamPlanAux.IsFirstPlan(false);
				return true;
			}
			return false;
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0006BE1C File Offset: 0x0006A01C
		public bool IsReinforcementPlanMade(Team team)
		{
			DefaultTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.IsPlanMade(true);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x0006BE3D File Offset: 0x0006A03D
		public bool IsInitialPlanSuitableForFormations(Team team, [TupleElementNames(new string[]
		{
			"footTroopCount",
			"mountedTroopCount"
		})] ValueTuple<int, int>[] troopDataPerFormationClass)
		{
			return this.GetTeamPlan(team).IsInitialPlanSuitableForFormations(troopDataPerFormationClass);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0006BE4C File Offset: 0x0006A04C
		public bool HasDeploymentBoundaries(Team team)
		{
			DefaultTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.HasDeploymentBoundaries();
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0006BE6C File Offset: 0x0006A06C
		public MatrixFrame GetDeploymentZoneFrame(Team team)
		{
			return this.GetTeamPlan(team).GetDeploymentZoneFrame();
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0006BE7A File Offset: 0x0006A07A
		public MatrixFrame GetFormationsCenterFrameAndExtents(Team team, out Vec2 halfExtents, bool ignoreDimensionlessFormations = true)
		{
			return this.GetTeamPlan(team).GetFormationsCenterFrameAndExtents(out halfExtents, ignoreDimensionlessFormations);
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x0006BE8C File Offset: 0x0006A08C
		public void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition endPosition)
		{
			if (this.HasDeploymentBoundaries(team))
			{
				Vec2 asVec = endPosition.AsVec2;
				if (!this.IsPositionInsideDeploymentBoundaries(team, asVec))
				{
					WorldPosition navmeshValidPositionInDeploymentZone = this.GetNavmeshValidPositionInDeploymentZone(team);
					WorldPosition worldPosition;
					if (this.GetPathDeploymentBoundaryIntersection(team, navmeshValidPositionInDeploymentZone, endPosition, out worldPosition))
					{
						endPosition = worldPosition;
					}
				}
			}
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0006BED1 File Offset: 0x0006A0D1
		[return: TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		public MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			return this.GetTeamPlan(team).GetDeploymentBoundaries();
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0006BEDF File Offset: 0x0006A0DF
		public Vec3 GetMeanPosition(Team team, bool isReinforcement = false)
		{
			return this.GetTeamPlan(team).GetMeanPosition(isReinforcement);
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0006BEEE File Offset: 0x0006A0EE
		public void UpdateReinforcementPlan(Team team)
		{
			this.GetTeamPlan(team).UpdateReinforcementPlans();
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x0006BEFC File Offset: 0x0006A0FC
		public MatrixFrame GetZoomFocusFrame(Team team)
		{
			Vec2 vec;
			return this.GetFormationsCenterFrameAndExtents(team, out vec, true);
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0006BF13 File Offset: 0x0006A113
		public float GetZoomOffset(Team team, float fovAngle)
		{
			return 0.2f * (float)this.GetTroopCount(team, false);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x0006BF24 File Offset: 0x0006A124
		private void MakeDeploymentPlanAux(Team team, bool isReinforcement = false, float spawnOffset = 0f, float targetOffset = 0f)
		{
			DefaultTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (teamPlan.IsPlanMade(isReinforcement))
			{
				teamPlan.ClearPlan(isReinforcement);
			}
			if (!this._mission.HasSpawnPath && this._formationSceneSpawnEntries == null)
			{
				this.ReadSpawnEntitiesFromScene(this._mission.IsFieldBattle);
			}
			teamPlan.MakeDeploymentPlan(spawnOffset, targetOffset, this._formationSceneSpawnEntries, isReinforcement);
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0006BF80 File Offset: 0x0006A180
		private void ReadSpawnEntitiesFromScene(bool isFieldBattle)
		{
			for (int i = 0; i < 2; i++)
			{
				this._playerSpawnFrames[i] = null;
			}
			this._formationSceneSpawnEntries = new FormationSceneSpawnEntry[2, 11];
			Scene scene = this._mission.Scene;
			if (isFieldBattle)
			{
				for (int j = 0; j < 2; j++)
				{
					string str = (j == 1) ? "attacker_" : "defender_";
					for (int k = 0; k < 11; k++)
					{
						FormationClass formationClass = (FormationClass)k;
						WeakGameEntity weakGameEntity = scene.FindWeakEntityWithTag(str + formationClass.GetName().ToLower());
						if (weakGameEntity == null)
						{
							FormationClass formationClass2 = formationClass.FallbackClass();
							int num = (int)formationClass2;
							GameEntity spawnEntity = this._formationSceneSpawnEntries[j, num].SpawnEntity;
							weakGameEntity = ((spawnEntity != null) ? spawnEntity.WeakEntity : scene.FindWeakEntityWithTag(str + formationClass2.GetName().ToLower()));
							formationClass = ((weakGameEntity != null) ? formationClass2 : FormationClass.NumberOfAllFormations);
						}
						GameEntity gameEntity = null;
						if (weakGameEntity.IsValid)
						{
							gameEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
						}
						this._formationSceneSpawnEntries[j, k] = new FormationSceneSpawnEntry(formationClass, gameEntity, gameEntity);
					}
				}
				return;
			}
			GameEntity gameEntity2 = null;
			if (this._mission.IsSallyOutBattle)
			{
				gameEntity2 = scene.FindEntityWithTag("sally_out_ambush_battle_set");
			}
			if (gameEntity2 != null)
			{
				this.ReadSallyOutEntitiesFromScene(gameEntity2);
			}
			else
			{
				this.ReadSiegeBattleEntitiesFromScene(scene, BattleSideEnum.Defender);
			}
			this.ReadSiegeBattleEntitiesFromScene(scene, BattleSideEnum.Attacker);
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x0006C100 File Offset: 0x0006A300
		private void ReadSallyOutEntitiesFromScene(GameEntity sallyOutSetEntity)
		{
			int num = 0;
			MatrixFrame globalFrame = sallyOutSetEntity.GetFirstChildEntityWithTag("sally_out_ambush_player").GetGlobalFrame();
			WorldPosition origin = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalFrame.origin, false);
			this._playerSpawnFrames[num] = new WorldFrame?(new WorldFrame(globalFrame.rotation, origin));
			GameEntity firstChildEntityWithTag = sallyOutSetEntity.GetFirstChildEntityWithTag("sally_out_ambush_infantry");
			GameEntity firstChildEntityWithTag2 = sallyOutSetEntity.GetFirstChildEntityWithTag("sally_out_ambush_archer");
			GameEntity firstChildEntityWithTag3 = sallyOutSetEntity.GetFirstChildEntityWithTag("sally_out_ambush_cavalry");
			for (int i = 0; i < 11; i++)
			{
				FormationClass formationClass = (FormationClass)i;
				FormationClass formationClass2 = formationClass.FallbackClass();
				GameEntity gameEntity = null;
				switch (formationClass2)
				{
				case FormationClass.Infantry:
					gameEntity = firstChildEntityWithTag;
					break;
				case FormationClass.Ranged:
					gameEntity = firstChildEntityWithTag2;
					break;
				case FormationClass.Cavalry:
				case FormationClass.HorseArcher:
					gameEntity = firstChildEntityWithTag3;
					break;
				}
				this._formationSceneSpawnEntries[num, i] = new FormationSceneSpawnEntry(formationClass, gameEntity, gameEntity);
			}
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x0006C1E4 File Offset: 0x0006A3E4
		private void ReadSiegeBattleEntitiesFromScene(Scene missionScene, BattleSideEnum battleSide)
		{
			int num = (int)battleSide;
			string str = battleSide.ToString().ToLower() + "_";
			for (int i = 0; i < 11; i++)
			{
				FormationClass formationClass = (FormationClass)i;
				string text = str + formationClass.GetName().ToLower();
				string tag = text + "_reinforcement";
				GameEntity gameEntity = missionScene.FindEntityWithTag(text);
				GameEntity gameEntity2;
				if (gameEntity == null)
				{
					FormationClass formationClass2 = formationClass.FallbackClass();
					int num2 = (int)formationClass2;
					FormationSceneSpawnEntry formationSceneSpawnEntry = this._formationSceneSpawnEntries[num, num2];
					if (formationSceneSpawnEntry.SpawnEntity != null)
					{
						gameEntity = formationSceneSpawnEntry.SpawnEntity;
						gameEntity2 = formationSceneSpawnEntry.ReinforcementSpawnEntity;
					}
					else
					{
						text = str + formationClass2.GetName().ToLower();
						tag = text + "_reinforcement";
						gameEntity = missionScene.FindEntityWithTag(text);
						gameEntity2 = missionScene.FindEntityWithTag(tag);
					}
					formationClass = ((gameEntity != null) ? formationClass2 : FormationClass.NumberOfAllFormations);
				}
				else
				{
					gameEntity2 = missionScene.FindEntityWithTag(tag);
				}
				if (gameEntity2 == null)
				{
					gameEntity2 = gameEntity;
				}
				this._formationSceneSpawnEntries[num, i] = new FormationSceneSpawnEntry(formationClass, gameEntity, gameEntity2);
			}
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x0006C317 File Offset: 0x0006A517
		private DefaultTeamDeploymentPlan GetTeamPlan(Team team)
		{
			return this.GetTeamPlanAux(team);
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x0006C320 File Offset: 0x0006A520
		private DefaultTeamDeploymentPlan GetTeamPlanAux(Team team)
		{
			return this._teamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"plan"
			})] ValueTuple<Team, DefaultTeamDeploymentPlan> t) => t.Item1 == team).Item2;
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x0006C358 File Offset: 0x0006A558
		private WorldPosition GetNavmeshValidPositionInDeploymentZone(Team team)
		{
			DefaultTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			Scene scene = Mission.Current.Scene;
			Vec3 origin = teamPlan.GetDeploymentZoneFrame().origin;
			UIntPtr navigationMeshForPosition = scene.GetNavigationMeshForPosition(origin);
			if (navigationMeshForPosition != UIntPtr.Zero)
			{
				return new WorldPosition(scene, navigationMeshForPosition, origin, false);
			}
			for (FormationClass formationClass = FormationClass.Infantry; formationClass < FormationClass.NumberOfAllFormations; formationClass++)
			{
				IFormationDeploymentPlan formationPlan = teamPlan.GetFormationPlan(formationClass, false);
				if (formationPlan.HasFrame())
				{
					Vec3 origin2 = formationPlan.GetFrame().origin;
					return new WorldPosition(scene, UIntPtr.Zero, origin2, false);
				}
			}
			Debug.FailedAssert("Unable to find a formation frame that is on navmesh", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Deployment\\DefaultMissionDeploymentPlan.cs", "GetNavmeshValidPositionInDeploymentZone", 623);
			return new WorldPosition(scene, UIntPtr.Zero, origin, false);
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x0006C40C File Offset: 0x0006A60C
		bool IMissionDeploymentPlan.IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			return this.IsPositionInsideDeploymentBoundaries(team, position);
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x0006C416 File Offset: 0x0006A616
		Vec2 IMissionDeploymentPlan.GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			return this.GetClosestDeploymentBoundaryPosition(team, position);
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x0006C420 File Offset: 0x0006A620
		bool IMissionDeploymentPlan.GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			return this.GetPathDeploymentBoundaryIntersection(team, startPosition, endPosition, out intersection);
		}

		// Token: 0x04000AA3 RID: 2723
		private readonly Mission _mission;

		// Token: 0x04000AA4 RID: 2724
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private readonly MBList<ValueTuple<Team, DefaultTeamDeploymentPlan>> _teamDeploymentPlans = new MBList<ValueTuple<Team, DefaultTeamDeploymentPlan>>();

		// Token: 0x04000AA5 RID: 2725
		private readonly WorldFrame?[] _playerSpawnFrames = new WorldFrame?[2];

		// Token: 0x04000AA6 RID: 2726
		private FormationSceneSpawnEntry[,] _formationSceneSpawnEntries;
	}
}
