using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D0 RID: 208
	public class NavalCustomBattleWindAndWaveLogic : MissionLogic
	{
		// Token: 0x06000FC4 RID: 4036 RVA: 0x00078BB0 File Offset: 0x00076DB0
		public NavalCustomBattleWindAndWaveLogic(NavalCustomBattleWindConfig.Direction windDirection, TerrainType terrainType)
		{
			this._windDirection = windDirection;
			this._terrainType = terrainType;
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00078BC6 File Offset: 0x00076DC6
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._deploymentMissionController = base.Mission.GetMissionBehavior<DeploymentMissionController>();
			this._deploymentMissionController.OnAfterSetupTeams += this.OnAfterSetupTeams;
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00078BF6 File Offset: 0x00076DF6
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._deploymentMissionController.OnAfterSetupTeams -= this.OnAfterSetupTeams;
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x00078C15 File Offset: 0x00076E15
		public override void AfterStart()
		{
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00078C17 File Offset: 0x00076E17
		public void OnAfterSetupTeams()
		{
			this.UpdateSceneWindDirection();
			this.UpdateSceneWaterStrength();
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x00078C28 File Offset: 0x00076E28
		private void UpdateSceneWindDirection()
		{
			Vec2 vec = Vec2.Zero;
			Vec2 vec2 = Vec2.Zero;
			int num = 0;
			int num2 = 0;
			Vec2 vec3;
			foreach (Team team in Mission.Current.Teams)
			{
				if (team.Side == BattleSideEnum.Attacker)
				{
					Vec2 v = vec;
					MatrixFrame formationsCenterFrameAndExtents = base.Mission.DeploymentPlan.GetFormationsCenterFrameAndExtents(team, out vec3, true);
					vec = v + formationsCenterFrameAndExtents.origin.AsVec2;
					num++;
				}
				else if (team.Side == BattleSideEnum.Defender)
				{
					Vec2 v2 = vec2;
					MatrixFrame formationsCenterFrameAndExtents = base.Mission.DeploymentPlan.GetFormationsCenterFrameAndExtents(team, out vec3, true);
					vec2 = v2 + formationsCenterFrameAndExtents.origin.AsVec2;
					num2++;
				}
			}
			vec /= (float)num;
			vec2 /= (float)num2;
			vec3 = vec2 - vec;
			Vec2 v3 = vec3.Normalized();
			vec3 = Mission.Current.Scene.GetGlobalWindVelocity();
			float length = vec3.Length;
			Vec2 v4 = length * v3;
			switch (this._windDirection)
			{
			case NavalCustomBattleWindConfig.Direction.TowardsDefender:
				v4.RotateCCW(-0.5235988f);
				break;
			case NavalCustomBattleWindConfig.Direction.TowardsAttacker:
				v4 *= -1f;
				v4.RotateCCW(-0.5235988f);
				break;
			case NavalCustomBattleWindConfig.Direction.Side:
				v4 = Vec3.CrossProduct(Vec3.Up, v3.ToVec3(0f)).AsVec2 * length;
				break;
			case NavalCustomBattleWindConfig.Direction.Random:
			{
				float f = length;
				vec3 = new Vec2(MBRandom.RandomFloatNormal, MBRandom.RandomFloatNormal);
				v4 = f * vec3.Normalized();
				break;
			}
			}
			Mission.Current.Scene.SetGlobalWindVelocity(v4);
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00078DF0 File Offset: 0x00076FF0
		private void UpdateSceneWaterStrength()
		{
			if (this._terrainType == TerrainType.River)
			{
				Mission.Current.Scene.SetWaterStrength(0.5f);
			}
		}

		// Token: 0x040009A4 RID: 2468
		private NavalCustomBattleWindConfig.Direction _windDirection;

		// Token: 0x040009A5 RID: 2469
		private TerrainType _terrainType;

		// Token: 0x040009A6 RID: 2470
		private DeploymentMissionController _deploymentMissionController;
	}
}
