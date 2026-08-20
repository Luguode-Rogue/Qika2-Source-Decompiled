using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000E3 RID: 227
	public class NavalRaidMissionDeploymentPlanningLogic : MissionDeploymentPlanningLogic
	{
		// Token: 0x060011FB RID: 4603 RVA: 0x00083FD4 File Offset: 0x000821D4
		public override void Initialize()
		{
			this._attackerSideTeamDeploymentPlans.Clear();
			this._defenderSideTeamDeploymentPlans.Clear();
			foreach (Team team in base.Mission.Teams)
			{
				if (team.IsDefender)
				{
					DefaultTeamDeploymentPlan item = new DefaultTeamDeploymentPlan(base.Mission, team);
					this._defenderSideTeamDeploymentPlans.Add(new ValueTuple<Team, DefaultTeamDeploymentPlan>(team, item));
				}
				else
				{
					NavalTeamDeploymentPlan item2 = new NavalTeamDeploymentPlan(base.Mission, team);
					this._attackerSideTeamDeploymentPlans.Add(new ValueTuple<Team, NavalTeamDeploymentPlan>(team, item2));
				}
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00084084 File Offset: 0x00082284
		public override void ClearDeploymentPlan(Team team)
		{
			this.GetTeamPlan<ITeamDeploymentPlan>(team).ClearPlan(false);
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00084093 File Offset: 0x00082293
		public override bool SupportsReinforcements()
		{
			return true;
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00084096 File Offset: 0x00082296
		public override bool SupportsNavmesh(Team team)
		{
			return team.IsDefender;
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000840A3 File Offset: 0x000822A3
		public override void UpdateReinforcementPlan(Team team)
		{
			this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).UpdateReinforcementPlans();
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x000840B1 File Offset: 0x000822B1
		public override bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			return battleSide == BattleSideEnum.Defender && this._defenderSidePlayerSpawnFrame != null;
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x000840C4 File Offset: 0x000822C4
		public override bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			if (battleSide == BattleSideEnum.Defender && this._defenderSidePlayerSpawnFrame != null)
			{
				Scene scene = Mission.Current.Scene;
				UIntPtr zero = UIntPtr.Zero;
				WorldFrame value = this._defenderSidePlayerSpawnFrame.Value;
				position = new WorldPosition(scene, zero, value.Origin.GetGroundVec3(), false);
				value = this._defenderSidePlayerSpawnFrame.Value;
				direction = value.Rotation.f.AsVec2.Normalized();
				return true;
			}
			position = WorldPosition.Invalid;
			direction = Vec2.Invalid;
			return false;
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x00084158 File Offset: 0x00082358
		public void ClearAddedShips(Team team)
		{
			this.GetTeamPlan<NavalTeamDeploymentPlan>(team).ClearAddedShips();
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x00084166 File Offset: 0x00082366
		public void ClearAddedTroops(Team team)
		{
			this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).ClearAddedTroops(false);
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00084178 File Offset: 0x00082378
		public override void ClearAll()
		{
			foreach (ValueTuple<Team, DefaultTeamDeploymentPlan> valueTuple in this._defenderSideTeamDeploymentPlans)
			{
				valueTuple.Item2.ClearAddedTroops(false);
				valueTuple.Item2.ClearPlan(false);
			}
			foreach (ValueTuple<Team, NavalTeamDeploymentPlan> valueTuple2 in this._attackerSideTeamDeploymentPlans)
			{
				valueTuple2.Item2.ClearAddedShips();
				valueTuple2.Item2.ClearPlan(false);
			}
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x0008422C File Offset: 0x0008242C
		public void AddShip(Team team, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
			this.GetTeamPlan<NavalTeamDeploymentPlan>(team).AddShip(formationIndex, shipOrigin);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x0008423C File Offset: 0x0008243C
		public bool RemoveShip(Team team, FormationClass formationIndex)
		{
			return this.GetTeamPlan<NavalTeamDeploymentPlan>(team).RemoveShip(formationIndex);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x0008424B File Offset: 0x0008244B
		public void AddTroops(Team team, FormationClass formationClass, int footTroopCount, int mountedTroopCount = 0, bool isReinforcement = false)
		{
			BattleSideEnum side = team.Side;
			this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).AddTroops(formationClass, footTroopCount, mountedTroopCount, isReinforcement);
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00084266 File Offset: 0x00082466
		public void SetSpawnWithHorses(Team team, bool spawnWithHorses)
		{
			this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).SetSpawnWithHorses(spawnWithHorses);
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00084278 File Offset: 0x00082478
		public override void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
			if (!this.IsPlanMade(team))
			{
				this.MakeDeploymentPlanAux(team, false);
				bool isFirstPlan;
				if (this.IsPlanMade(team, out isFirstPlan))
				{
					base.Mission.OnDeploymentPlanMade(team, isFirstPlan);
				}
			}
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000842AE File Offset: 0x000824AE
		public void MakeReinforcementDeploymentPlan(Team team)
		{
			if (!this.IsReinforcementPlanMade(team))
			{
				this.MakeDeploymentPlanAux(team, true);
			}
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000842C4 File Offset: 0x000824C4
		public override bool RemakeDeploymentPlan(Team team)
		{
			this.IsPlanMade(team);
			if (!team.IsDefender)
			{
				this.ClearAddedShips(team);
				this.ClearDeploymentPlan(team);
				NavalShipsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalShipsLogic>();
				for (int i = 0; i < 11; i++)
				{
					FormationClass formationIndex = (FormationClass)i;
					ShipAssignment shipAssignment = missionBehavior.GetShipAssignment(team.TeamSide, formationIndex);
					if (shipAssignment.IsSet)
					{
						this.AddShip(team, formationIndex, shipAssignment.ShipOrigin);
					}
				}
				this.MakeDeploymentPlan(team, 0f, 0f);
				return this.IsPlanMade(team);
			}
			ValueTuple<int, int>[] array = new ValueTuple<int, int>[11];
			foreach (Agent agent2 in from agent in base.Mission.AllAgents
			where agent.IsHuman && agent.Team != null && agent.Team == team && agent.Formation != null
			select agent)
			{
				int formationIndex2 = (int)agent2.Formation.FormationIndex;
				ValueTuple<int, int> valueTuple = array[formationIndex2];
				array[formationIndex2] = (agent2.HasMount ? new ValueTuple<int, int>(valueTuple.Item1, valueTuple.Item2 + 1) : new ValueTuple<int, int>(valueTuple.Item1 + 1, valueTuple.Item2));
			}
			if (!this.IsInitialPlanSuitableForFormations(team, array))
			{
				this.ClearAddedTroops(team);
				this.ClearDeploymentPlan(team);
				for (int j = 0; j < 11; j++)
				{
					ValueTuple<int, int> valueTuple2 = array[j];
					int item = valueTuple2.Item1;
					int item2 = valueTuple2.Item2;
					if (item + item2 > 0)
					{
						this.AddTroops(team, (FormationClass)j, item, item2, false);
					}
				}
				this.MakeDeploymentPlan(team, 0f, 0f);
				return this.IsPlanMade(team);
			}
			return false;
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000844C8 File Offset: 0x000826C8
		public override bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			ITeamDeploymentPlan teamPlan = this.GetTeamPlan<ITeamDeploymentPlan>(team);
			if (teamPlan.HasDeploymentBoundaries())
			{
				ValueTuple<string, MBList<Vec2>> valueTuple;
				return teamPlan.IsPositionInsideDeploymentBoundaries(position, out valueTuple);
			}
			Debug.FailedAssert("Cannot check if position is within deployment boundaries as requested team " + team.TeamIndex + " does not have deployment boundaries.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalRaidMissionDeploymentPlanningLogic.cs", "IsPositionInsideDeploymentBoundaries", 278);
			return false;
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00084520 File Offset: 0x00082720
		public override Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			ITeamDeploymentPlan teamPlan = this.GetTeamPlan<ITeamDeploymentPlan>(team);
			if (teamPlan.HasDeploymentBoundaries())
			{
				return teamPlan.GetClosestDeploymentBoundaryPosition(position);
			}
			Debug.FailedAssert("Cannot retrieve closest deployment boundary position as requested team (index: " + team.TeamIndex + ") does not have deployment boundaries.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalRaidMissionDeploymentPlanningLogic.cs", "GetClosestDeploymentBoundaryPosition", 290);
			return position;
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x0008457C File Offset: 0x0008277C
		public override void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition endPosition)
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

		// Token: 0x0600120F RID: 4623 RVA: 0x000845C1 File Offset: 0x000827C1
		public override bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			return this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).GetPathDeploymentBoundaryIntersection(startPosition, endPosition, out intersection);
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x000845D3 File Offset: 0x000827D3
		public override float GetSpawnPathOffset(Team team)
		{
			return 0f;
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x000845DC File Offset: 0x000827DC
		public override MatrixFrame GetZoomFocusFrame(Team team)
		{
			Vec2 vec;
			if (team.IsDefender)
			{
				return this.GetFormationsCenterFrameAndExtents(team, out vec, true);
			}
			this.GetTeamPlan<NavalTeamDeploymentPlan>(team);
			return this.GetFormationsCenterFrameAndExtents(team, out vec, true);
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00084610 File Offset: 0x00082810
		public override float GetZoomOffset(Team team, float fovAngle)
		{
			ITeamDeploymentPlan teamPlan = this.GetTeamPlan<ITeamDeploymentPlan>(team);
			Vec2 asVec;
			MatrixFrame formationsCenterFrameAndExtents = this.GetFormationsCenterFrameAndExtents(team, out asVec, true);
			float num = float.MinValue;
			for (int i = 0; i < 11; i++)
			{
				IFormationDeploymentPlan formationPlan = teamPlan.GetFormationPlan((FormationClass)i, false);
				if (formationPlan.HasFrame())
				{
					asVec = formationPlan.GetFrame().origin.AsVec2;
					float b = asVec.DistanceSquared(formationsCenterFrameAndExtents.origin.AsVec2);
					num = MathF.Max(num, b);
				}
			}
			return (MathF.Sqrt(num) + 20f) / MathF.Max(MathF.Tan(fovAngle / 2f), 0.01f);
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x000846B4 File Offset: 0x000828B4
		public override IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false)
		{
			ITeamDeploymentPlan teamPlan = this.GetTeamPlan<ITeamDeploymentPlan>(team);
			if (team.IsAttacker)
			{
				return teamPlan.GetFormationPlan(fClass, false);
			}
			return teamPlan.GetFormationPlan(fClass, isReinforcement);
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x000846E4 File Offset: 0x000828E4
		public override bool IsPlanMade(Team team)
		{
			ITeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.IsPlanMade(false);
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x00084708 File Offset: 0x00082908
		public bool IsReinforcementPlanMade(Team team)
		{
			ITeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.IsPlanMade(true);
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0008472C File Offset: 0x0008292C
		public override bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			isFirstPlan = false;
			ITeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			if (teamPlanAux != null && teamPlanAux.IsPlanMade(false))
			{
				isFirstPlan = teamPlanAux.IsFirstPlan(false);
				return true;
			}
			return false;
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0008475C File Offset: 0x0008295C
		public override bool HasDeploymentBoundaries(Team team)
		{
			ITeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.HasDeploymentBoundaries();
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0008477C File Offset: 0x0008297C
		public override MatrixFrame GetDeploymentZoneFrame(Team team)
		{
			return this.GetTeamPlan<ITeamDeploymentPlan>(team).GetDeploymentZoneFrame();
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0008478A File Offset: 0x0008298A
		public override MatrixFrame GetFormationsCenterFrameAndExtents(Team team, out Vec2 halfExtents, bool ignoreDimensionlessFormations = true)
		{
			if (team.IsAttacker)
			{
				return this.GetTeamPlan<NavalTeamDeploymentPlan>(team).GetFormationsCenterFrameAndExtents(out halfExtents, ignoreDimensionlessFormations);
			}
			return this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).GetFormationsCenterFrameAndExtents(out halfExtents, ignoreDimensionlessFormations);
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x000847B1 File Offset: 0x000829B1
		public float GetTargetOffset(Team team)
		{
			return this.GetTeamPlan<ITeamDeploymentPlan>(team).GetTargetOffset(false);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x000847C0 File Offset: 0x000829C0
		public override MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			return this.GetTeamPlan<ITeamDeploymentPlan>(team).GetDeploymentBoundaries();
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x000847D0 File Offset: 0x000829D0
		public virtual bool GetMeanBoundaryPosition(Team team, out Vec2 meanPosition, int boundaryIndex = 0)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan<NavalTeamDeploymentPlan>(team);
			if (teamPlan != null && teamPlan.HasDeploymentBoundaries())
			{
				meanPosition = teamPlan.GetMeanBoundaryPosition(boundaryIndex);
				return true;
			}
			meanPosition = Vec2.Invalid;
			return false;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x0008480C File Offset: 0x00082A0C
		private T GetTeamPlan<T>(Team team) where T : ITeamDeploymentPlan
		{
			ITeamDeploymentPlan teamPlanAux;
			if ((teamPlanAux = this.GetTeamPlanAux(team)) is T)
			{
				return (T)((object)teamPlanAux);
			}
			Debug.FailedAssert("Unable to cast team plan to given type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalRaidMissionDeploymentPlanningLogic.cs", "GetTeamPlan", 530);
			return default(T);
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00084854 File Offset: 0x00082A54
		private ITeamDeploymentPlan GetTeamPlanAux(Team team)
		{
			if (team.IsDefender)
			{
				return this._defenderSideTeamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
				{
					"team",
					"plan"
				})] ValueTuple<Team, DefaultTeamDeploymentPlan> t) => t.Item1 == team).Item2;
			}
			if (team.IsAttacker)
			{
				return this._attackerSideTeamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
				{
					"team",
					"plan"
				})] ValueTuple<Team, NavalTeamDeploymentPlan> t) => t.Item1 == team).Item2;
			}
			return null;
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x000848C4 File Offset: 0x00082AC4
		private void MakeDeploymentPlanAux(Team team, bool isReinforcement)
		{
			ITeamDeploymentPlan teamPlan = this.GetTeamPlan<ITeamDeploymentPlan>(team);
			if (teamPlan.IsPlanMade(isReinforcement))
			{
				teamPlan.ClearPlan(false);
			}
			if (this._formationSceneSpawnEntries == null)
			{
				this.ReadSpawnEntitiesFromScene();
			}
			teamPlan.MakeDeploymentPlan(0f, 0f, this._formationSceneSpawnEntries, isReinforcement);
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00084910 File Offset: 0x00082B10
		private void ReadSpawnEntitiesFromScene()
		{
			this._defenderSidePlayerSpawnFrame = null;
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("player_spawn_frame");
			if (gameEntity != null)
			{
				MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
				WorldPosition origin = new WorldPosition(base.Mission.Scene, UIntPtr.Zero, globalFrame.origin, false);
				this._defenderSidePlayerSpawnFrame = new WorldFrame?(new WorldFrame(globalFrame.rotation, origin));
			}
			this._formationSceneSpawnEntries = new FormationSceneSpawnEntry[2, 11];
			Scene scene = base.Mission.Scene;
			for (int i = 0; i < 2; i++)
			{
				string str = (i == 1) ? "attacker_" : "defender_";
				for (int j = 0; j < 11; j++)
				{
					FormationClass formationClass = (FormationClass)j;
					string text = str + formationClass.GetName().ToLower();
					string tag = text + "_reinforcement";
					WeakGameEntity weakGameEntity = scene.FindWeakEntityWithTag(text);
					WeakGameEntity? weakGameEntity2 = null;
					if (weakGameEntity == null)
					{
						FormationClass formationClass2 = formationClass.FallbackClass();
						int num = (int)formationClass2;
						FormationSceneSpawnEntry formationSceneSpawnEntry = this._formationSceneSpawnEntries[i, num];
						if (formationSceneSpawnEntry.SpawnEntity != null)
						{
							weakGameEntity = formationSceneSpawnEntry.SpawnEntity.WeakEntity;
							weakGameEntity2 = new WeakGameEntity?(formationSceneSpawnEntry.ReinforcementSpawnEntity.WeakEntity);
						}
						else
						{
							text = str + formationClass2.GetName().ToLower();
							tag = text + "_reinforcement";
							weakGameEntity = scene.FindWeakEntityWithTag(text);
							weakGameEntity2 = new WeakGameEntity?(scene.FindWeakEntityWithTag(tag));
						}
						formationClass = ((weakGameEntity != null) ? formationClass2 : FormationClass.NumberOfAllFormations);
					}
					else
					{
						weakGameEntity2 = new WeakGameEntity?(scene.FindWeakEntityWithTag(tag));
					}
					GameEntity gameEntity2 = null;
					GameEntity gameEntity3 = null;
					if (weakGameEntity.IsValid)
					{
						gameEntity2 = GameEntity.CreateFromWeakEntity(weakGameEntity);
						if (weakGameEntity2 != null && weakGameEntity2.Value.IsValid)
						{
							gameEntity3 = GameEntity.CreateFromWeakEntity(weakGameEntity2.Value);
						}
					}
					if (gameEntity3 == null)
					{
						gameEntity3 = gameEntity2;
					}
					this._formationSceneSpawnEntries[i, j] = new FormationSceneSpawnEntry(formationClass, gameEntity2, gameEntity3);
				}
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00084B3C File Offset: 0x00082D3C
		private bool IsInitialPlanSuitableForFormations(Team team, [TupleElementNames(new string[]
		{
			"footTroopCount",
			"mountedTroopCount"
		})] ValueTuple<int, int>[] troopDataPerFormationClass)
		{
			return this.GetTeamPlan<DefaultTeamDeploymentPlan>(team).IsInitialPlanSuitableForFormations(troopDataPerFormationClass);
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00084B4C File Offset: 0x00082D4C
		private WorldPosition GetNavmeshValidPositionInDeploymentZone(Team team)
		{
			ITeamDeploymentPlan teamPlan = this.GetTeamPlan<ITeamDeploymentPlan>(team);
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
			Debug.FailedAssert("Unable to find a formation frame that is on navmesh", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalRaidMissionDeploymentPlanningLogic.cs", "GetNavmeshValidPositionInDeploymentZone", 693);
			return new WorldPosition(scene, UIntPtr.Zero, origin, false);
		}

		// Token: 0x04000A63 RID: 2659
		public const string DefenderPlayerSpawnEntityTag = "player_spawn_frame";

		// Token: 0x04000A64 RID: 2660
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private MBList<ValueTuple<Team, NavalTeamDeploymentPlan>> _attackerSideTeamDeploymentPlans = new MBList<ValueTuple<Team, NavalTeamDeploymentPlan>>();

		// Token: 0x04000A65 RID: 2661
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private MBList<ValueTuple<Team, DefaultTeamDeploymentPlan>> _defenderSideTeamDeploymentPlans = new MBList<ValueTuple<Team, DefaultTeamDeploymentPlan>>();

		// Token: 0x04000A66 RID: 2662
		private WorldFrame? _defenderSidePlayerSpawnFrame;

		// Token: 0x04000A67 RID: 2663
		private FormationSceneSpawnEntry[,] _formationSceneSpawnEntries;
	}
}
