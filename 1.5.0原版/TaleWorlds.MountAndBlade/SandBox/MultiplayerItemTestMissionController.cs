using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox
{
	// Token: 0x020000DC RID: 220
	public class MultiplayerItemTestMissionController : MissionLogic
	{
		// Token: 0x060008FD RID: 2301 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
		public MultiplayerItemTestMissionController(BasicCultureObject culture)
		{
			this._culture = culture;
			if (!MultiplayerItemTestMissionController._initializeFlag)
			{
				Game.Current.ObjectManager.LoadXML("MPCharacters", false);
				MultiplayerItemTestMissionController._initializeFlag = true;
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0000F255 File Offset: 0x0000D455
		public override void AfterStart()
		{
			this.GetAllTroops();
			this.SpawnMainAgent();
			this.SpawnMultiplayerTroops();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0000F269 File Offset: 0x0000D469
		public override void OnAfterMissionLoadingFinished()
		{
			base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0000F278 File Offset: 0x0000D478
		private void SpawnMultiplayerTroops()
		{
			foreach (BasicCharacterObject basicCharacterObject in this._troops)
			{
				Vec3 v;
				Vec2 vec;
				this.GetNextSpawnFrame(out v, out vec);
				foreach (Equipment equipment in basicCharacterObject.BattleEquipments)
				{
					base.Mission.SpawnAgent(new AgentBuildData(new BasicBattleAgentOrigin(basicCharacterObject)).Equipment(equipment).InitialPosition(v).InitialDirection(vec), false, null, null);
					v += new Vec3(0f, 2f, 0f, -1f);
				}
				foreach (Equipment equipment2 in basicCharacterObject.CivilianEquipments)
				{
					base.Mission.SpawnAgent(new AgentBuildData(new BasicBattleAgentOrigin(basicCharacterObject)).Equipment(equipment2).InitialPosition(v).InitialDirection(vec), false, null, null);
					v += new Vec3(0f, 2f, 0f, -1f);
				}
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0000F40C File Offset: 0x0000D60C
		private void GetNextSpawnFrame(out Vec3 position, out Vec2 direction)
		{
			this._coordinate += new Vec3(3f, 0f, 0f, -1f);
			if (this._coordinate.x > (float)this._mapHorizontalEndCoordinate)
			{
				this._coordinate.x = 3f;
				this._coordinate.y = this._coordinate.y + 3f;
			}
			position = this._coordinate;
			direction = new Vec2(0f, -1f);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0000F49C File Offset: 0x0000D69C
		private XmlDocument LoadXmlFile(string path)
		{
			Debug.Print("opening " + path, 0, Debug.DebugColor.White, 17592186044416UL);
			XmlDocument xmlDocument = new XmlDocument();
			string xml = new StreamReader(path).ReadToEnd();
			xmlDocument.LoadXml(xml);
			return xmlDocument;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
		private void SpawnMainAgent()
		{
			if (this.mainAgent == null || this.mainAgent.State != AgentState.Active)
			{
				BasicCharacterObject @object = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("main_hero");
				Mission mission = base.Mission;
				AgentBuildData agentBuildData = new AgentBuildData(new BasicBattleAgentOrigin(@object)).Team(base.Mission.DefenderTeam);
				Vec3 vec = new Vec3(200f + (float)MBRandom.RandomInt(15), 200f + (float)MBRandom.RandomInt(15), 1f, -1f);
				this.mainAgent = mission.SpawnAgent(agentBuildData.InitialPosition(vec).InitialDirection(Vec2.Forward).Controller(AgentControllerType.Player), false, null, null);
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0000F590 File Offset: 0x0000D790
		private void GetAllTroops()
		{
			foreach (object obj in this.LoadXmlFile(BasePath.Name + "/Modules/Native/ModuleData/mpcharacters.xml").DocumentElement.SelectNodes("NPCCharacter"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (((attributes != null) ? attributes["occupation"] : null) != null && xmlNode.Attributes["occupation"].InnerText == "Soldier")
				{
					string innerText = xmlNode.Attributes["id"].InnerText;
					BasicCharacterObject @object = Game.Current.ObjectManager.GetObject<BasicCharacterObject>(innerText);
					if (@object != null && @object.Culture == this._culture)
					{
						this._troops.Add(@object);
					}
				}
			}
		}

		// Token: 0x04000211 RID: 529
		private Agent mainAgent;

		// Token: 0x04000212 RID: 530
		private BasicCultureObject _culture;

		// Token: 0x04000213 RID: 531
		private List<BasicCharacterObject> _troops = new List<BasicCharacterObject>();

		// Token: 0x04000214 RID: 532
		private const float HorizontalGap = 3f;

		// Token: 0x04000215 RID: 533
		private const float VerticalGap = 3f;

		// Token: 0x04000216 RID: 534
		private Vec3 _coordinate = new Vec3(200f, 200f, 0f, -1f);

		// Token: 0x04000217 RID: 535
		private int _mapHorizontalEndCoordinate = 800;

		// Token: 0x04000218 RID: 536
		private static bool _initializeFlag;
	}
}
