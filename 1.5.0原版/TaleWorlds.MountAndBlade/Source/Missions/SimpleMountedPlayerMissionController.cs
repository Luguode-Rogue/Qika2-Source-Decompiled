using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003DB RID: 987
	public class SimpleMountedPlayerMissionController : MissionLogic
	{
		// Token: 0x060036F2 RID: 14066 RVA: 0x000E3E60 File Offset: 0x000E2060
		public override void EarlyStart()
		{
			base.EarlyStart();
			foreach (MissionObject missionObject in base.Mission.ActiveMissionObjects.ToList<MissionObject>())
			{
				missionObject.SetDisabled(true);
			}
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x000E3EC4 File Offset: 0x000E20C4
		public override void AfterStart()
		{
			BasicCharacterObject @object = this._game.ObjectManager.GetObject<BasicCharacterObject>("aserai_tribal_horseman");
			WeakGameEntity weakGameEntity = Mission.Current.Scene.FindWeakEntityWithTag("spawnpoint_player_test");
			if (!weakGameEntity.IsValid)
			{
				weakGameEntity = Mission.Current.Scene.FindWeakEntityWithTag("spawnpoint_player");
			}
			MatrixFrame matrixFrame = weakGameEntity.IsValid ? weakGameEntity.GetGlobalFrame() : MatrixFrame.Identity;
			AgentBuildData agentBuildData = new AgentBuildData(new BasicBattleAgentOrigin(@object));
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(matrixFrame.origin);
			Vec2 vec = matrixFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			agentBuildData2.InitialDirection(vec).Controller(AgentControllerType.Player);
			base.Mission.SpawnAgent(agentBuildData, false, null, null).WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x000E3F87 File Offset: 0x000E2187
		public override void OnAfterMissionLoadingFinished()
		{
			base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x000E3F95 File Offset: 0x000E2195
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			return base.Mission.InputManager.IsGameKeyPressed(4);
		}

		// Token: 0x040017A0 RID: 6048
		private const string TestPlayerSpawnPoint = "spawnpoint_player_test";

		// Token: 0x040017A1 RID: 6049
		private const string PlayerSpawnPoint = "spawnpoint_player";

		// Token: 0x040017A2 RID: 6050
		private readonly Game _game = Game.Current;
	}
}
