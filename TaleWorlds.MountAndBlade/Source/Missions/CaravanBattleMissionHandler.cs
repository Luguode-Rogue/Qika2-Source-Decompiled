using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003D4 RID: 980
	public class CaravanBattleMissionHandler : MissionLogic
	{
		// Token: 0x060036D4 RID: 14036 RVA: 0x000E2F14 File Offset: 0x000E1114
		public CaravanBattleMissionHandler(IBattleCombatant caravanCombatant, bool isCamelCulture, bool isCaravan, BattleSideEnum playerSide)
		{
			this._isCaravan = isCaravan;
			this._isCamelCulture = isCamelCulture;
			this._caravanCombatant = caravanCombatant;
			this._playerSide = playerSide;
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000E2FBC File Offset: 0x000E11BC
		public override void OnBattleSideSpawned(BattleSideEnum side)
		{
			if (side == this._caravanCombatant.Side)
			{
				IMissionDeploymentPlan deploymentPlan = base.Mission.DeploymentPlan;
				Vec2 vec;
				MatrixFrame formationsCenterFrameAndExtents;
				if (side != this._playerSide)
				{
					this._caravanTeam = Mission.GetTeam(TeamSideEnum.EnemyTeam);
					formationsCenterFrameAndExtents = deploymentPlan.GetFormationsCenterFrameAndExtents(this._caravanTeam, out vec, false);
				}
				else
				{
					IBattleCombatant battleCombatant;
					base.Mission.GetMissionBehavior<MissionCombatantsLogic>().SupportsAllyTeamOnPlayerSide(out battleCombatant);
					this._caravanTeam = Mission.GetTeam((battleCombatant != null && battleCombatant == this._caravanCombatant) ? TeamSideEnum.PlayerAllyTeam : TeamSideEnum.PlayerTeam);
					formationsCenterFrameAndExtents = deploymentPlan.GetFormationsCenterFrameAndExtents(this._caravanTeam, out vec, false);
				}
				MatrixFrame frame = formationsCenterFrameAndExtents;
				frame.Advance(-(vec.y + 2f));
				frame.origin.z = base.Mission.Scene.GetTerrainHeight(frame.origin.AsVec2, true);
				this._entity = GameEntity.Instantiate(Mission.Current.Scene, this._isCaravan ? "caravan_scattered_goods_prop" : "villager_scattered_goods_prop", frame, true);
				this._entity.SetMobility(GameEntity.Mobility.Dynamic);
				foreach (GameEntity gameEntity in this._entity.GetChildren())
				{
					float z;
					Vec3 u;
					base.Mission.Scene.GetTerrainHeightAndNormal(gameEntity.GlobalPosition.AsVec2, out z, out u);
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					globalFrame.origin.z = z;
					globalFrame.rotation.u = u;
					globalFrame.rotation.Orthonormalize();
					gameEntity.SetGlobalFrame(globalFrame, true);
				}
				IEnumerable<GameEntity> enumerable = from c in this._entity.GetChildren()
				where c.HasTag("caravan_animal_spawn")
				select c;
				int num = (int)((float)enumerable.Count<GameEntity>() * 0.4f);
				foreach (GameEntity gameEntity2 in enumerable)
				{
					MatrixFrame globalFrame2 = gameEntity2.GetGlobalFrame();
					string objectName;
					if (this._isCamelCulture)
					{
						if (num > 0)
						{
							int num2 = MBRandom.RandomInt(this._camelMountableHarnesses.Length);
							objectName = this._camelMountableHarnesses[num2];
						}
						else
						{
							int num3 = MBRandom.RandomInt(this._camelLoadHarnesses.Length);
							objectName = this._camelLoadHarnesses[num3];
						}
					}
					else if (num > 0)
					{
						int num4 = MBRandom.RandomInt(this._muleMountableHarnesses.Length);
						objectName = this._muleMountableHarnesses[num4];
					}
					else
					{
						int num5 = MBRandom.RandomInt(this._muleLoadHarnesses.Length);
						objectName = this._muleLoadHarnesses[num5];
					}
					ItemRosterElement itemRosterElement = new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>(objectName), 0, null);
					ItemRosterElement itemRosterElement2 = this._isCamelCulture ? ((num-- > 0) ? new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("pack_camel"), 0, null) : new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("pack_camel_unmountable"), 0, null)) : ((num-- > 0) ? new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("mule"), 0, null) : new ItemRosterElement(Game.Current.ObjectManager.GetObject<ItemObject>("mule_unmountable"), 0, null));
					Mission mission = Mission.Current;
					ItemRosterElement rosterElement = itemRosterElement2;
					ItemRosterElement harnessRosterElement = itemRosterElement;
					Vec2 vec2 = globalFrame2.rotation.f.AsVec2;
					vec2 = vec2.Normalized();
					Agent agent = mission.SpawnMonster(rosterElement, harnessRosterElement, globalFrame2.origin, vec2, -1);
					agent.SetAgentFlags(agent.GetAgentFlags() & ~AgentFlag.CanWander);
					this._entity.GetFirstScriptInFamilyDescending<TacticalPosition>().UpdateLinkedTacticalPositions();
				}
			}
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x000E3388 File Offset: 0x000E1588
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			TacticalPosition firstScriptInFamilyDescending = this._entity.GetFirstScriptInFamilyDescending<TacticalPosition>();
			if (firstScriptInFamilyDescending != null)
			{
				foreach (Team team in Mission.Current.Teams)
				{
					team.TeamAI.TacticalPositions.Add(firstScriptInFamilyDescending);
					if (team == this._caravanTeam && (!team.IsPlayerTeam || !team.IsPlayerGeneral))
					{
						team.TeamAI.ResetTactic(false);
					}
				}
			}
		}

		// Token: 0x0400178D RID: 6029
		private const float CaravanDeploymentOffset = 2f;

		// Token: 0x0400178E RID: 6030
		private GameEntity _entity;

		// Token: 0x0400178F RID: 6031
		private bool _isCamelCulture;

		// Token: 0x04001790 RID: 6032
		private bool _isCaravan;

		// Token: 0x04001791 RID: 6033
		private Team _caravanTeam;

		// Token: 0x04001792 RID: 6034
		private BattleSideEnum _playerSide;

		// Token: 0x04001793 RID: 6035
		private IBattleCombatant _caravanCombatant;

		// Token: 0x04001794 RID: 6036
		private readonly string[] _camelLoadHarnesses = new string[]
		{
			"camel_saddle_a",
			"camel_saddle_b"
		};

		// Token: 0x04001795 RID: 6037
		private readonly string[] _camelMountableHarnesses = new string[]
		{
			"camel_saddle"
		};

		// Token: 0x04001796 RID: 6038
		private readonly string[] _muleLoadHarnesses = new string[]
		{
			"mule_load_a",
			"mule_load_b",
			"mule_load_c"
		};

		// Token: 0x04001797 RID: 6039
		private readonly string[] _muleMountableHarnesses = new string[]
		{
			"aseran_village_harness",
			"steppe_fur_harness",
			"steppe_harness"
		};

		// Token: 0x04001798 RID: 6040
		private const string CaravanPrefabName = "caravan_scattered_goods_prop";

		// Token: 0x04001799 RID: 6041
		private const string VillagerGoodsPrefabName = "villager_scattered_goods_prop";
	}
}
