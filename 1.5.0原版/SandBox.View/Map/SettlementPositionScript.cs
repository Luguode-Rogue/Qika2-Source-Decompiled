using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Map.DistanceCache;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;

namespace SandBox.View.Map
{
	// Token: 0x02000060 RID: 96
	public class SettlementPositionScript : ScriptComponentBehavior
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0001CE28 File Offset: 0x0001B028
		private string SettlementsXmlPath
		{
			get
			{
				string text = base.Scene.GetModulePath();
				if (text.Contains("$BASE"))
				{
					text = text.Remove(0, 6);
					text = BasePath.Name + text;
				}
				return text + "ModuleData/settlements.xml";
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001CE70 File Offset: 0x0001B070
		protected override void OnInit()
		{
			try
			{
				this.InitializeCachedVariables();
				bool useNavalNavigation = false;
				if (this.GetMapIsNavalDLC() || (!this.GetMapIsSandBox() && ModuleHelper.IsModuleActive("NavalDLC")))
				{
					useNavalNavigation = true;
				}
				this.RegisterNavigationCachesOnGameLoad(useNavalNavigation);
			}
			catch (Exception ex)
			{
				Debug.Print("Error when reading distance cache " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.Print("SettlementsDistanceCacheFilePath could not be read!. Campaign starting performance will be affected very badly, cache will be initialized now.", 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.FailedAssert("SettlementsDistanceCacheFilePath could not be read!. Campaign starting performance will be affected very badly, cache will be initialized now.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "OnInit", 538);
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001CF10 File Offset: 0x0001B110
		private void RegisterNavigationCachesOnGameLoad(bool useNavalNavigation)
		{
			SandBoxNavigationCache cacheToRegister = this.ReadNavigationCacheForNavigationTypeOnGameLoad(MobileParty.NavigationType.Default);
			this._mapDistanceModel.RegisterDistanceCache(MobileParty.NavigationType.Default, cacheToRegister);
			if (useNavalNavigation)
			{
				SandBoxNavigationCache cacheToRegister2 = this.ReadNavigationCacheForNavigationTypeOnGameLoad(MobileParty.NavigationType.Naval);
				SandBoxNavigationCache cacheToRegister3 = this.ReadNavigationCacheForNavigationTypeOnGameLoad(MobileParty.NavigationType.All);
				this._mapDistanceModel.RegisterDistanceCache(MobileParty.NavigationType.Naval, cacheToRegister2);
				this._mapDistanceModel.RegisterDistanceCache(MobileParty.NavigationType.All, cacheToRegister3);
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001CF60 File Offset: 0x0001B160
		private SandBoxNavigationCache ReadNavigationCacheForNavigationTypeOnGameLoad(MobileParty.NavigationType navigationCapability)
		{
			string text = string.Empty;
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetActiveModules())
			{
				string text2;
				if (moduleInfo.IsActive && this.GetSettlementsDistanceCacheFileForCapability(moduleInfo.Id, navigationCapability, out text2))
				{
					text = text2;
				}
			}
			SandBoxNavigationCache sandBoxNavigationCache;
			if (!string.IsNullOrEmpty(text))
			{
				sandBoxNavigationCache = this.ReadNavigationCacheOnGameLoad(text, navigationCapability);
			}
			else
			{
				Debug.FailedAssert(string.Format("Navigation type with id {0} file is not found, this should not be happening, will generate cache (this will take some time)", navigationCapability), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "ReadNavigationCacheForNavigationTypeOnGameLoad", 578);
				sandBoxNavigationCache = new SandBoxNavigationCache(navigationCapability);
				sandBoxNavigationCache.GenerateCacheData();
			}
			return sandBoxNavigationCache;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001D014 File Offset: 0x0001B214
		private SandBoxNavigationCache ReadNavigationCacheOnGameLoad(string path, MobileParty.NavigationType navigationCapability)
		{
			SandBoxNavigationCache sandBoxNavigationCache = new SandBoxNavigationCache(navigationCapability);
			sandBoxNavigationCache.Deserialize(path);
			return sandBoxNavigationCache;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001D023 File Offset: 0x0001B223
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			this._partyNavigationModelOverriddenClassName = "";
			this._distanceModelOverridenClassName = "";
			this.InitializeCachedVariables();
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001D048 File Offset: 0x0001B248
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "SavePositions")
			{
				this.SaveSettlementPositions();
			}
			if (variableName == "ComputeAndSaveSettlementDistanceCache")
			{
				bool useNavalNavigation = !this.GetMapIsSandBox() && ModuleHelper.IsModuleActive("NavalDLC");
				this.SaveSettlementDistanceCacheEditor(useNavalNavigation);
			}
			if (variableName == "CheckPositions")
			{
				this.CheckSettlementPositions();
			}
			if (variableName == "_partyNavigationModelOverriddenClassName" || variableName == "_distanceModelOverridenClassName")
			{
				this.InitializeCachedVariables();
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001D0CC File Offset: 0x0001B2CC
		protected override void OnSceneSave(string saveFolder)
		{
			base.OnSceneSave(saveFolder);
			this.SaveSettlementPositions();
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		private void CheckSettlementPositions()
		{
			XmlDocument xmlDocument = this.LoadXmlFile(this.SettlementsXmlPath);
			base.GameEntity.RemoveAllChildren();
			PartyNavigationModel partyNavigationModel = this.GetPartyNavigationModel();
			bool[] regionMapping = SandBoxHelpers.MapSceneHelper.GetRegionMapping(partyNavigationModel);
			base.GameEntity.Scene.SetNavMeshRegionMap(regionMapping);
			List<int> list = partyNavigationModel.GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType.Default).ToList<int>();
			list.Add(0);
			List<int> list2 = null;
			foreach (object obj in xmlDocument.DocumentElement.SelectNodes("Settlement"))
			{
				string value = ((XmlNode)obj).Attributes["id"].Value;
				GameEntity campaignEntityWithName = base.Scene.GetCampaignEntityWithName(value);
				if (campaignEntityWithName != null)
				{
					Vec3 origin = campaignEntityWithName.GetGlobalFrame().origin;
					Vec3 vec = default(Vec3);
					Vec3 pos = default(Vec3);
					List<GameEntity> list3 = new List<GameEntity>();
					campaignEntityWithName.GetChildrenRecursive(ref list3);
					bool flag = false;
					bool flag2 = false;
					foreach (GameEntity gameEntity in list3)
					{
						if (gameEntity.HasTag("main_map_city_gate"))
						{
							vec = gameEntity.GetGlobalFrame().origin;
							flag = true;
						}
						if (gameEntity.HasTag("main_map_city_port"))
						{
							pos = gameEntity.GetGlobalFrame().origin;
							flag2 = true;
						}
					}
					Vec3 pos2 = origin;
					if (flag)
					{
						pos2 = vec;
					}
					PathFaceRecord nullFaceRecord = PathFaceRecord.NullFaceRecord;
					base.GameEntity.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, pos2.AsVec2, true, true, false);
					int item = 0;
					if (nullFaceRecord.IsValid())
					{
						item = nullFaceRecord.FaceGroupIndex;
					}
					if (list.Contains(item))
					{
						Debug.Print(string.Format("There is gate position problem with settlement {0} at position:  {1}", campaignEntityWithName.Name, pos2.AsVec2), 0, Debug.DebugColor.White, 17592186044416UL);
						MBEditor.ZoomToPosition(pos2);
						break;
					}
					if (flag2)
					{
						if (list2 == null)
						{
							list2 = partyNavigationModel.GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType.Naval).ToList<int>();
							list2.Add(0);
						}
						nullFaceRecord = PathFaceRecord.NullFaceRecord;
						base.GameEntity.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, pos.AsVec2, false, true, false);
						item = 0;
						if (nullFaceRecord.IsValid())
						{
							item = nullFaceRecord.FaceGroupIndex;
						}
						if (list2.Contains(item))
						{
							Debug.Print(string.Format("There is port position problem with settlement {0} at position:  {1}", campaignEntityWithName.Name, pos.AsVec2), 0, Debug.DebugColor.White, 17592186044416UL);
							MBEditor.ZoomToPosition(pos);
							break;
						}
					}
				}
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001D3B4 File Offset: 0x0001B5B4
		private void InitializeCachedVariables()
		{
			this._mapIsNavalDLC = string.Equals("NavalDLC", this.GetMapModuleId(), StringComparison.CurrentCultureIgnoreCase);
			this._mapIsSandBox = string.Equals("Sandbox", this.GetMapModuleId(), StringComparison.CurrentCultureIgnoreCase);
			this._partyNavigationModel = this.GetPartyNavigationModel();
			this._mapDistanceModel = this.GetMapDistanceModel();
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001D407 File Offset: 0x0001B607
		protected override bool IsOnlyVisual()
		{
			return true;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001D40A File Offset: 0x0001B60A
		private bool GetMapIsNavalDLC()
		{
			return this._mapIsNavalDLC;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001D412 File Offset: 0x0001B612
		private bool GetMapIsSandBox()
		{
			return this._mapIsSandBox;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001D41A File Offset: 0x0001B61A
		private string GetMapModuleId()
		{
			return base.Scene.GetModulePath().Trim().TrimEnd(new char[]
			{
				'/'
			}).Split(new char[]
			{
				'/'
			}).Last<string>();
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001D454 File Offset: 0x0001B654
		private PartyNavigationModel GetPartyNavigationModel()
		{
			if (Campaign.Current != null)
			{
				return Campaign.Current.Models.PartyNavigationModel;
			}
			if (string.IsNullOrEmpty(this._partyNavigationModelOverriddenClassName))
			{
				if (this.GetMapIsSandBox())
				{
					this._partyNavigationModelOverriddenClassName = "DefaultPartyNavigationModel";
					return SettlementPositionScript.CreateBaseNavigationModel(false);
				}
				if (this.GetMapIsNavalDLC())
				{
					if (!ModuleHelper.IsModuleActive("NavalDLC"))
					{
						throw new ApplicationException("NavalDlc map changes can not be made without NavalDlc module!");
					}
					this._partyNavigationModelOverriddenClassName = "NavalPartyNavigationModel";
					return SettlementPositionScript.CreateBaseNavigationModel(true);
				}
				else
				{
					if (ModuleHelper.IsModuleActive("NavalDLC"))
					{
						this._partyNavigationModelOverriddenClassName = "NavalPartyNavigationModel";
						return SettlementPositionScript.CreateBaseNavigationModel(true);
					}
					this._partyNavigationModelOverriddenClassName = "DefaultPartyNavigationModel";
					return SettlementPositionScript.CreateBaseNavigationModel(false);
				}
			}
			else
			{
				if (SettlementPositionScript.FindClass(this._partyNavigationModelOverriddenClassName) == null)
				{
					Debug.FailedAssert("Cant find custom navigation model", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "GetPartyNavigationModel", 829);
					return SettlementPositionScript.CreateBaseNavigationModel(this.GetMapIsNavalDLC());
				}
				return SettlementPositionScript.CreateCustomNavigationModel(this._partyNavigationModelOverriddenClassName, !this.GetMapIsSandBox() && ModuleHelper.IsModuleActive("NavalDLC"));
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001D558 File Offset: 0x0001B758
		private MapDistanceModel GetMapDistanceModel()
		{
			if (Campaign.Current != null)
			{
				return Campaign.Current.Models.MapDistanceModel;
			}
			if (string.IsNullOrEmpty(this._distanceModelOverridenClassName))
			{
				if (this.GetMapIsSandBox())
				{
					this._distanceModelOverridenClassName = "DefaultMapDistanceModel";
					return SettlementPositionScript.CreateBaseDistanceModel(false);
				}
				if (this.GetMapIsNavalDLC())
				{
					if (!ModuleHelper.IsModuleActive("NavalDLC"))
					{
						throw new ApplicationException("NavalDlc map changes can not be made without NavalDlc module!");
					}
					this._distanceModelOverridenClassName = "NavalDLCMapDistanceModel";
					return SettlementPositionScript.CreateBaseDistanceModel(true);
				}
				else
				{
					if (ModuleHelper.IsModuleActive("NavalDLC"))
					{
						this._distanceModelOverridenClassName = "NavalDLCMapDistanceModel";
						return SettlementPositionScript.CreateBaseDistanceModel(true);
					}
					this._distanceModelOverridenClassName = "DefaultMapDistanceModel";
					return SettlementPositionScript.CreateBaseDistanceModel(false);
				}
			}
			else
			{
				if (SettlementPositionScript.FindClass(this._distanceModelOverridenClassName) == null)
				{
					Debug.FailedAssert("Cant find custom navigation model", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "GetMapDistanceModel", 885);
					return SettlementPositionScript.CreateBaseDistanceModel(this.GetMapIsNavalDLC());
				}
				return SettlementPositionScript.CreateCustomMapDistanceModel(this._distanceModelOverridenClassName, !this.GetMapIsSandBox() && ModuleHelper.IsModuleActive("NavalDLC"));
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001D65C File Offset: 0x0001B85C
		private static PartyNavigationModel CreateCustomNavigationModel(string name, bool naval)
		{
			if (name == "DefaultPartyNavigationModel")
			{
				return SettlementPositionScript.CreateBaseNavigationModel(false);
			}
			Type type = SettlementPositionScript.FindClass(name);
			if (type == null)
			{
				Debug.FailedAssert("Cant find custom navigation model", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "CreateCustomNavigationModel", 906);
				return SettlementPositionScript.CreateBaseNavigationModel(naval);
			}
			if (type.GetConstructor(new Type[]
			{
				typeof(PartyNavigationModel)
			}) != null)
			{
				return (PartyNavigationModel)Activator.CreateInstance(type, new object[]
				{
					SettlementPositionScript.CreateBaseNavigationModel(naval)
				});
			}
			return (PartyNavigationModel)Activator.CreateInstance(type);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001D6F4 File Offset: 0x0001B8F4
		private static MapDistanceModel CreateCustomMapDistanceModel(string name, bool naval)
		{
			if (name == "DefaultMapDistanceModel")
			{
				return SettlementPositionScript.CreateBaseDistanceModel(false);
			}
			Type type = SettlementPositionScript.FindClass(name);
			if (type == null)
			{
				Debug.FailedAssert("Cant find custom navigation model", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "CreateCustomMapDistanceModel", 933);
				return SettlementPositionScript.CreateBaseDistanceModel(naval);
			}
			return (MapDistanceModel)Activator.CreateInstance(type);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001D750 File Offset: 0x0001B950
		private static Type FindClass(string name)
		{
			Type result = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				foreach (Type type in assemblies[i].GetTypesSafe(null))
				{
					if (type.Name == name)
					{
						result = type;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0001D7D0 File Offset: 0x0001B9D0
		private static PartyNavigationModel CreateBaseNavigationModel(bool naval)
		{
			if (!naval)
			{
				return new DefaultPartyNavigationModel();
			}
			Type type = SettlementPositionScript.FindClass("NavalPartyNavigationModel");
			if (type == null)
			{
				throw new ArgumentException("Cant find naval navigation model");
			}
			return (PartyNavigationModel)Activator.CreateInstance(type, new object[]
			{
				SettlementPositionScript.CreateBaseNavigationModel(false)
			});
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001D820 File Offset: 0x0001BA20
		private static MapDistanceModel CreateBaseDistanceModel(bool naval)
		{
			if (!naval)
			{
				return new DefaultMapDistanceModel();
			}
			Type type = SettlementPositionScript.FindClass("NavalDLCMapDistanceModel");
			if (type == null)
			{
				throw new ArgumentException("Cant find naval navigation model");
			}
			return (MapDistanceModel)Activator.CreateInstance(type);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001D860 File Offset: 0x0001BA60
		private static MapDistanceModel CreateBaseDistanceModel()
		{
			return new DefaultMapDistanceModel();
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001D868 File Offset: 0x0001BA68
		private bool GetSettlementsDistanceCacheFileForCapability(string moduleId, MobileParty.NavigationType navigationType, out string filePath)
		{
			string text = ModuleHelper.GetModuleFullPath(moduleId) + "ModuleData/DistanceCaches";
			string str = navigationType.ToString();
			filePath = text + "/settlements_distance_cache_" + str + ".bin";
			bool flag = File.Exists(filePath);
			if (flag)
			{
				Debug.Print(string.Format("Found distance cache at: {0}, {1}, {2}", moduleId, text, navigationType), 0, Debug.DebugColor.White, 17592186044416UL);
			}
			return flag;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001D8D4 File Offset: 0x0001BAD4
		private List<SettlementPositionScript.SettlementRecord> LoadSettlementData(XmlDocument settlementDocument)
		{
			List<SettlementPositionScript.SettlementRecord> list = new List<SettlementPositionScript.SettlementRecord>();
			base.GameEntity.RemoveAllChildren();
			foreach (object obj in settlementDocument.DocumentElement.SelectNodes("Settlement"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				string value = xmlNode.Attributes["name"].Value;
				string value2 = xmlNode.Attributes["id"].Value;
				GameEntity campaignEntityWithName = base.Scene.GetCampaignEntityWithName(value2);
				if (!(campaignEntityWithName == null))
				{
					Vec2 asVec = campaignEntityWithName.GetGlobalFrame().origin.AsVec2;
					Vec2 vec = default(Vec2);
					List<GameEntity> list2 = new List<GameEntity>();
					campaignEntityWithName.GetChildrenRecursive(ref list2);
					bool flag = false;
					bool hasPort = false;
					Vec2 portPosition = default(Vec2);
					foreach (GameEntity gameEntity in list2)
					{
						if (gameEntity.HasTag("main_map_city_gate"))
						{
							vec = gameEntity.GetGlobalFrame().origin.AsVec2;
							flag = true;
						}
						if (gameEntity.HasTag("main_map_city_port"))
						{
							portPosition = gameEntity.GetGlobalFrame().origin.AsVec2;
							hasPort = true;
						}
						if (gameEntity.HasTag("main_map_village_dropoff"))
						{
							portPosition = gameEntity.GetGlobalFrame().origin.AsVec2;
							hasPort = true;
						}
					}
					bool isFortification = false;
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2.Name.Equals("Components"))
						{
							using (IEnumerator enumerator4 = xmlNode2.ChildNodes.GetEnumerator())
							{
								while (enumerator4.MoveNext())
								{
									object obj3 = enumerator4.Current;
									XmlNode xmlNode3 = (XmlNode)obj3;
									if (xmlNode3.Name.Equals("Town"))
									{
										if (xmlNode3.Attributes["is_castle"] != null)
										{
											bool.Parse(xmlNode3.Attributes["is_castle"].Value);
										}
										isFortification = true;
										break;
									}
								}
								break;
							}
						}
					}
					list.Add(new SettlementPositionScript.SettlementRecord(value2, asVec, flag ? vec : asVec, xmlNode, flag, portPosition, hasPort, isFortification));
				}
			}
			return list;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0001DBDC File Offset: 0x0001BDDC
		private XmlDocument LoadXmlFile(string path)
		{
			Debug.Print("opening " + path, 0, Debug.DebugColor.White, 17592186044416UL);
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(path);
			string xml = streamReader.ReadToEnd();
			xmlDocument.LoadXml(xml);
			streamReader.Close();
			return xmlDocument;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0001DC28 File Offset: 0x0001BE28
		private void SaveSettlementPositions()
		{
			XmlDocument xmlDocument = this.LoadXmlFile(this.SettlementsXmlPath);
			foreach (SettlementPositionScript.SettlementRecord settlementRecord in this.LoadSettlementData(xmlDocument))
			{
				string value = settlementRecord.Node.Attributes["name"].Value;
				if (settlementRecord.Node.Attributes["posX"] == null)
				{
					XmlAttribute node = xmlDocument.CreateAttribute("posX");
					settlementRecord.Node.Attributes.Append(node);
				}
				settlementRecord.Node.Attributes["posX"].Value = settlementRecord.Position.X.ToString();
				if (settlementRecord.Node.Attributes["posY"] == null)
				{
					XmlAttribute node2 = xmlDocument.CreateAttribute("posY");
					settlementRecord.Node.Attributes.Append(node2);
				}
				settlementRecord.Node.Attributes["posY"].Value = settlementRecord.Position.Y.ToString();
				if (settlementRecord.HasGate)
				{
					if (settlementRecord.Node.Attributes["gate_posX"] == null)
					{
						XmlAttribute node3 = xmlDocument.CreateAttribute("gate_posX");
						settlementRecord.Node.Attributes.Append(node3);
					}
					settlementRecord.Node.Attributes["gate_posX"].Value = settlementRecord.GatePosition.X.ToString();
					if (settlementRecord.Node.Attributes["gate_posY"] == null)
					{
						XmlAttribute node4 = xmlDocument.CreateAttribute("gate_posY");
						settlementRecord.Node.Attributes.Append(node4);
					}
					settlementRecord.Node.Attributes["gate_posY"].Value = settlementRecord.GatePosition.Y.ToString();
				}
				if (settlementRecord.HasPort)
				{
					if (settlementRecord.Node.Attributes["port_posX"] == null)
					{
						XmlAttribute node5 = xmlDocument.CreateAttribute("port_posX");
						settlementRecord.Node.Attributes.Append(node5);
					}
					settlementRecord.Node.Attributes["port_posX"].Value = settlementRecord.PortPosition.X.ToString();
					if (settlementRecord.Node.Attributes["port_posY"] == null)
					{
						XmlAttribute node6 = xmlDocument.CreateAttribute("port_posY");
						settlementRecord.Node.Attributes.Append(node6);
					}
					settlementRecord.Node.Attributes["port_posY"].Value = settlementRecord.PortPosition.Y.ToString();
				}
			}
			xmlDocument.Save(this.SettlementsXmlPath);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001DF48 File Offset: 0x0001C148
		private void SaveSettlementDistanceCacheEditor(bool useNavalNavigation)
		{
			string path;
			this.GetSettlementsDistanceCacheFileForCapability(this.GetMapModuleId(), MobileParty.NavigationType.Default, out path);
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				MBDebug.ShowMessageBox("Directory not found:\n" + directoryName + "\n\nPlease create the 'DistanceCaches' folder in your module's ModuleData directory before computing the cache.", "Settlement Distance Cache", 5U);
				return;
			}
			MBDebug.ShowMessageBox("Cache computation is starting. The editor will be unresponsive during this process.\nPlease wait for the completion message.\n\nClick OK to start.", "Settlement Distance Cache", 129U);
			bool[] regionMapping = SandBoxHelpers.MapSceneHelper.GetRegionMapping(this._partyNavigationModel);
			base.Scene.SetNavMeshRegionMap(regionMapping);
			List<MobileParty.NavigationType> list = new List<MobileParty.NavigationType>
			{
				MobileParty.NavigationType.Default
			};
			if (useNavalNavigation)
			{
				list.Add(MobileParty.NavigationType.Naval);
				list.Add(MobileParty.NavigationType.All);
			}
			foreach (MobileParty.NavigationType navigationType in list)
			{
				int[] invalidTerrainTypesForNavigationType = this._partyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationType);
				try
				{
					XmlDocument settlementDocument = this.LoadXmlFile(this.SettlementsXmlPath);
					List<SettlementPositionScript.SettlementRecord> settlementRecords = this.LoadSettlementData(settlementDocument);
					foreach (int faceGroupId in invalidTerrainTypesForNavigationType)
					{
						base.Scene.SetAbilityOfFacesWithId(faceGroupId, false);
					}
					SettlementPositionScript.SettlementPositionScriptNavigationCache settlementPositionScriptNavigationCache = new SettlementPositionScript.SettlementPositionScriptNavigationCache(settlementRecords, base.Scene, this._mapDistanceModel, this._partyNavigationModel, navigationType);
					settlementPositionScriptNavigationCache.GenerateCacheData();
					string path2;
					this.GetSettlementsDistanceCacheFileForCapability(this.GetMapModuleId(), navigationType, out path2);
					settlementPositionScriptNavigationCache.Serialize(path2);
				}
				catch (Exception ex)
				{
					MBDebug.ShowMessageBox(string.Format("Error computing settlement distance cache for '{0}'.\n\nMessage: {1}\n\nStackTrace:\n{2}", navigationType, ex.Message, ex.StackTrace), "Settlement Distance Cache Error", 5U);
				}
				finally
				{
					foreach (int faceGroupId2 in invalidTerrainTypesForNavigationType)
					{
						base.Scene.SetAbilityOfFacesWithId(faceGroupId2, true);
					}
				}
			}
			MBDebug.ShowMessageBox("Settlement distance cache computation completed successfully!", "Settlement Distance Cache", 129U);
		}

		// Token: 0x040001DE RID: 478
		private const string SandBoxModuleId = "Sandbox";

		// Token: 0x040001DF RID: 479
		private const string NavalDLCModuleId = "NavalDLC";

		// Token: 0x040001E0 RID: 480
		private const string NavalPartyNavigationModelName = "NavalPartyNavigationModel";

		// Token: 0x040001E1 RID: 481
		private const string NavalMapDistanceModelName = "NavalDLCMapDistanceModel";

		// Token: 0x040001E2 RID: 482
		private bool _mapIsSandBox;

		// Token: 0x040001E3 RID: 483
		private bool _mapIsNavalDLC;

		// Token: 0x040001E4 RID: 484
		[EditableScriptComponentVariable(true, "")]
		private string _partyNavigationModelOverriddenClassName;

		// Token: 0x040001E5 RID: 485
		[EditableScriptComponentVariable(true, "")]
		private string _distanceModelOverridenClassName;

		// Token: 0x040001E6 RID: 486
		private PartyNavigationModel _partyNavigationModel;

		// Token: 0x040001E7 RID: 487
		private MapDistanceModel _mapDistanceModel;

		// Token: 0x040001E8 RID: 488
		public SimpleButton CheckPositions;

		// Token: 0x040001E9 RID: 489
		public SimpleButton SavePositions;

		// Token: 0x040001EA RID: 490
		public SimpleButton ComputeAndSaveSettlementDistanceCache;

		// Token: 0x020000B9 RID: 185
		private sealed class SettlementRecord : ISettlementDataHolder
		{
			// Token: 0x0600065B RID: 1627 RVA: 0x0002B1C8 File Offset: 0x000293C8
			public SettlementRecord(string settlementId, Vec2 position, Vec2 gatePosition, XmlNode node, bool hasGate, Vec2 portPosition, bool hasPort, bool isFortification)
			{
				this.SettlementId = settlementId;
				this.Position = position;
				this.GatePosition = gatePosition;
				this.Node = node;
				this.HasGate = hasGate;
				this.PortPosition = portPosition;
				this.HasPort = hasPort;
				this.IsFortification = isFortification;
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x0600065C RID: 1628 RVA: 0x0002B218 File Offset: 0x00029418
			public string StringId
			{
				get
				{
					return this.SettlementId;
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x0600065D RID: 1629 RVA: 0x0002B220 File Offset: 0x00029420
			CampaignVec2 ISettlementDataHolder.GatePosition
			{
				get
				{
					return new CampaignVec2(this.GatePosition, true);
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x0600065E RID: 1630 RVA: 0x0002B22E File Offset: 0x0002942E
			CampaignVec2 ISettlementDataHolder.PortPosition
			{
				get
				{
					return new CampaignVec2(this.PortPosition, false);
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x0600065F RID: 1631 RVA: 0x0002B23C File Offset: 0x0002943C
			bool ISettlementDataHolder.IsFortification
			{
				get
				{
					return this.IsFortification;
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000660 RID: 1632 RVA: 0x0002B244 File Offset: 0x00029444
			bool ISettlementDataHolder.HasPort
			{
				get
				{
					return this.HasPort;
				}
			}

			// Token: 0x040003A0 RID: 928
			public readonly string SettlementId;

			// Token: 0x040003A1 RID: 929
			public readonly XmlNode Node;

			// Token: 0x040003A2 RID: 930
			public readonly Vec2 Position;

			// Token: 0x040003A3 RID: 931
			public readonly Vec2 GatePosition;

			// Token: 0x040003A4 RID: 932
			public readonly bool HasGate;

			// Token: 0x040003A5 RID: 933
			public readonly Vec2 PortPosition;

			// Token: 0x040003A6 RID: 934
			public readonly bool HasPort;

			// Token: 0x040003A7 RID: 935
			public readonly bool IsFortification;
		}

		// Token: 0x020000BA RID: 186
		private sealed class SettlementPositionScriptNavigationCache : NavigationCache<SettlementPositionScript.SettlementRecord>
		{
			// Token: 0x06000661 RID: 1633 RVA: 0x0002B24C File Offset: 0x0002944C
			public SettlementPositionScriptNavigationCache(List<SettlementPositionScript.SettlementRecord> settlementRecords, Scene scene, MapDistanceModel mapDistanceModel, PartyNavigationModel partyNavigationModel, MobileParty.NavigationType navigationType) : base(navigationType)
			{
				this.Scene = scene;
				this._settlementRecords = settlementRecords;
				this._excludedFaceIds = partyNavigationModel.GetInvalidTerrainTypesForNavigationType(base._navigationType);
				this._regionSwitchCostTo0 = mapDistanceModel.RegionSwitchCostFromLandToSea;
				this._regionSwitchCostTo1 = mapDistanceModel.RegionSwitchCostFromSeaToLand;
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x0002B29A File Offset: 0x0002949A
			protected override NavigationCacheElement<SettlementPositionScript.SettlementRecord> GetCacheElement(SettlementPositionScript.SettlementRecord settlement, bool isPortUsed)
			{
				return new NavigationCacheElement<SettlementPositionScript.SettlementRecord>(settlement, isPortUsed);
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x0002B2A4 File Offset: 0x000294A4
			protected override SettlementPositionScript.SettlementRecord GetCacheElement(string settlementId)
			{
				return this._settlementRecords.Single((SettlementPositionScript.SettlementRecord x) => x.SettlementId == settlementId);
			}

			// Token: 0x06000664 RID: 1636 RVA: 0x0002B2D5 File Offset: 0x000294D5
			public override void GetSceneXmlCrcValues(out uint sceneXmlCrc, out uint sceneNavigationMeshCrc)
			{
				sceneXmlCrc = this.Scene.GetSceneXMLCRC();
				sceneNavigationMeshCrc = this.Scene.GetNavigationMeshCRC();
			}

			// Token: 0x06000665 RID: 1637 RVA: 0x0002B2F1 File Offset: 0x000294F1
			protected override int GetNavMeshFaceCount()
			{
				return this.Scene.GetNavMeshFaceCount();
			}

			// Token: 0x06000666 RID: 1638 RVA: 0x0002B300 File Offset: 0x00029500
			protected override Vec2 GetNavMeshFaceCenterPosition(int faceIndex)
			{
				Vec3 zero = Vec3.Zero;
				this.Scene.GetNavMeshCenterPosition(faceIndex, ref zero);
				return zero.AsVec2;
			}

			// Token: 0x06000667 RID: 1639 RVA: 0x0002B328 File Offset: 0x00029528
			protected override PathFaceRecord GetFaceRecordAtIndex(int faceIndex)
			{
				return this.Scene.GetNavMeshPathFaceRecord(faceIndex);
			}

			// Token: 0x06000668 RID: 1640 RVA: 0x0002B336 File Offset: 0x00029536
			protected override int[] GetExcludedFaceIds()
			{
				return this._excludedFaceIds;
			}

			// Token: 0x06000669 RID: 1641 RVA: 0x0002B33E File Offset: 0x0002953E
			protected override int GetRegionSwitchCostTo0()
			{
				return this._regionSwitchCostTo0;
			}

			// Token: 0x0600066A RID: 1642 RVA: 0x0002B346 File Offset: 0x00029546
			protected override int GetRegionSwitchCostTo1()
			{
				return this._regionSwitchCostTo1;
			}

			// Token: 0x0600066B RID: 1643 RVA: 0x0002B350 File Offset: 0x00029550
			protected override IEnumerable<SettlementPositionScript.SettlementRecord> GetClosestSettlementsToPositionInCache(Vec2 checkPosition, List<SettlementPositionScript.SettlementRecord> settlements)
			{
				if (base._navigationType == MobileParty.NavigationType.Naval)
				{
					return from x in settlements
					where x.HasPort
					orderby checkPosition.DistanceSquared(x.PortPosition)
					select x;
				}
				if (base._navigationType == MobileParty.NavigationType.Default)
				{
					return from x in settlements
					orderby checkPosition.DistanceSquared(x.GatePosition)
					select x;
				}
				return settlements.OrderBy(delegate(SettlementPositionScript.SettlementRecord x)
				{
					if (!x.HasPort)
					{
						return checkPosition.DistanceSquared(x.GatePosition);
					}
					return MathF.Min(checkPosition.DistanceSquared(x.GatePosition), checkPosition.DistanceSquared(x.PortPosition));
				});
			}

			// Token: 0x0600066C RID: 1644 RVA: 0x0002B3D8 File Offset: 0x000295D8
			protected override float GetRealPathDistanceFromPositionToSettlement(Vec2 checkPosition, PathFaceRecord currentFaceRecord, float maxDistanceToLookForPathDetection, SettlementPositionScript.SettlementRecord currentSettlementToLook, out bool isPort)
			{
				float result = float.MaxValue;
				isPort = false;
				PathFaceRecord nullFaceRecord = PathFaceRecord.NullFaceRecord;
				switch (base._navigationType)
				{
				case MobileParty.NavigationType.Default:
				{
					this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, currentSettlementToLook.GatePosition, true, false, true);
					float num;
					if (this.Scene.GetPathDistanceBetweenAIFaces(currentFaceRecord.FaceIndex, nullFaceRecord.FaceIndex, checkPosition, currentSettlementToLook.GatePosition, 0.3f, maxDistanceToLookForPathDetection, out num, this._excludedFaceIds, this._regionSwitchCostTo0, this._regionSwitchCostTo1))
					{
						result = num;
					}
					break;
				}
				case MobileParty.NavigationType.Naval:
				{
					this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, currentSettlementToLook.PortPosition, false, false, true);
					float num2;
					if (this.Scene.GetPathDistanceBetweenAIFaces(currentFaceRecord.FaceIndex, nullFaceRecord.FaceIndex, checkPosition, currentSettlementToLook.PortPosition, 0.3f, maxDistanceToLookForPathDetection, out num2, this._excludedFaceIds, this._regionSwitchCostTo0, this._regionSwitchCostTo1))
					{
						result = num2;
						isPort = true;
					}
					break;
				}
				case MobileParty.NavigationType.All:
				{
					this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, currentSettlementToLook.GatePosition, true, false, true);
					float num3;
					if (this.Scene.GetPathDistanceBetweenAIFaces(currentFaceRecord.FaceIndex, nullFaceRecord.FaceIndex, checkPosition, currentSettlementToLook.GatePosition, 0.3f, maxDistanceToLookForPathDetection, out num3, this._excludedFaceIds, this._regionSwitchCostTo0, this._regionSwitchCostTo1))
					{
						result = num3;
					}
					if (currentSettlementToLook.HasPort)
					{
						this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, currentSettlementToLook.PortPosition, false, false, true);
						float num4;
						if (this.Scene.GetPathDistanceBetweenAIFaces(currentFaceRecord.FaceIndex, nullFaceRecord.FaceIndex, checkPosition, currentSettlementToLook.PortPosition, 0.3f, maxDistanceToLookForPathDetection, out num4, this._excludedFaceIds, this._regionSwitchCostTo0, this._regionSwitchCostTo1) && num4 < num3)
						{
							result = num4;
							isPort = true;
						}
					}
					break;
				}
				}
				return result;
			}

			// Token: 0x0600066D RID: 1645 RVA: 0x0002B590 File Offset: 0x00029790
			protected override float GetRealDistanceAndLandRatioBetweenSettlements(NavigationCacheElement<SettlementPositionScript.SettlementRecord> settlement1, NavigationCacheElement<SettlementPositionScript.SettlementRecord> settlement2, out float landRatio)
			{
				Vec2 vec = settlement1.IsPortUsed ? settlement1.PortPosition.ToVec2() : settlement1.GatePosition.ToVec2();
				Vec2 vec2 = settlement2.IsPortUsed ? settlement2.PortPosition.ToVec2() : settlement2.GatePosition.ToVec2();
				PathFaceRecord nullFaceRecord = PathFaceRecord.NullFaceRecord;
				this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, vec, !settlement1.IsPortUsed, false, true);
				PathFaceRecord nullFaceRecord2 = PathFaceRecord.NullFaceRecord;
				this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord2, vec2, !settlement2.IsPortUsed, false, true);
				landRatio = 1f;
				if (base._navigationType == MobileParty.NavigationType.Naval)
				{
					landRatio = 0f;
				}
				else if (base._navigationType == MobileParty.NavigationType.All)
				{
					NavigationPath path = new NavigationPath();
					this.Scene.GetPathBetweenAIFaces(nullFaceRecord.FaceIndex, nullFaceRecord2.FaceIndex, vec, vec2, 0.3f, path, this._excludedFaceIds, 1f, this._regionSwitchCostTo0, this._regionSwitchCostTo1);
					landRatio = base.GetLandRatioOfPath(path, vec);
				}
				float result;
				this.Scene.GetPathDistanceBetweenAIFaces(nullFaceRecord.FaceIndex, nullFaceRecord2.FaceIndex, vec, vec2, 0.3f, float.PositiveInfinity, out result, this._excludedFaceIds, this._regionSwitchCostTo0, this._regionSwitchCostTo1);
				return result;
			}

			// Token: 0x0600066E RID: 1646 RVA: 0x0002B6D8 File Offset: 0x000298D8
			protected override void GetFaceRecordForPoint(Vec2 position, out bool isOnRegion1)
			{
				isOnRegion1 = true;
				PathFaceRecord nullFaceRecord = PathFaceRecord.NullFaceRecord;
				this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, position, isOnRegion1, false, true);
				if (!nullFaceRecord.IsValid())
				{
					isOnRegion1 = false;
					this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, position, isOnRegion1, false, true);
				}
				if (!nullFaceRecord.IsValid())
				{
					Debug.Print(string.Format("{0} has no region data.", position), 0, Debug.DebugColor.Red, 17592186044416UL);
				}
			}

			// Token: 0x0600066F RID: 1647 RVA: 0x0002B748 File Offset: 0x00029948
			protected override bool CheckBeingNeighbor(List<SettlementPositionScript.SettlementRecord> settlementsToConsider, SettlementPositionScript.SettlementRecord settlement1, SettlementPositionScript.SettlementRecord settlement2, bool useGate1, bool useGate2, out float distance)
			{
				Vec2 vec = useGate1 ? settlement1.GatePosition : settlement1.PortPosition;
				Vec2 vec2 = useGate2 ? settlement2.GatePosition : settlement2.PortPosition;
				PathFaceRecord nullFaceRecord = PathFaceRecord.NullFaceRecord;
				this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, vec, useGate1, false, true);
				PathFaceRecord nullFaceRecord2 = PathFaceRecord.NullFaceRecord;
				this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord2, vec2, useGate2, false, true);
				if (!nullFaceRecord.IsValid() || !nullFaceRecord2.IsValid())
				{
					Debug.FailedAssert("Settlement navFace index should not be -1, check here", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\SettlementPositionScript.cs", "CheckBeingNeighbor", 393);
				}
				NavigationPath navigationPath = new NavigationPath();
				float num = ((float)(this._regionSwitchCostTo0 + this._regionSwitchCostTo1) > 0f) ? 2f : 0f;
				if (num > 0f)
				{
					this.Scene.GetPathBetweenAIFaces(nullFaceRecord.FaceIndex, nullFaceRecord2.FaceIndex, vec, vec2, 0.3f, navigationPath, this._excludedFaceIds, num, this._regionSwitchCostTo0, this._regionSwitchCostTo1);
				}
				else
				{
					this.Scene.GetPathBetweenAIFaces(nullFaceRecord.FaceIndex, nullFaceRecord2.FaceIndex, vec, vec2, 0.3f, navigationPath, this._excludedFaceIds, 0f);
				}
				bool flag = navigationPath.Size > 0 || nullFaceRecord.FaceIndex == nullFaceRecord2.FaceIndex;
				bool flag2 = useGate1;
				if (!this.Scene.GetPathDistanceBetweenAIFaces(nullFaceRecord.FaceIndex, nullFaceRecord2.FaceIndex, vec, vec2, 0.3f, 1784684f, out distance, this.GetExcludedFaceIds(), this._regionSwitchCostTo0, this._regionSwitchCostTo1))
				{
					distance = 1784684f;
				}
				int num2 = 0;
				while (num2 < navigationPath.Size && flag)
				{
					Vec2 v = navigationPath[num2] - ((num2 == 0) ? vec : navigationPath[num2 - 1]);
					float num3 = v.Length / 1f;
					v.Normalize();
					int num4 = 0;
					while ((float)num4 < num3)
					{
						Vec2 vec3 = ((num2 == 0) ? vec : navigationPath[num2 - 1]) + v * 1f * (float)num4;
						if (vec3 != vec && vec3 != vec2)
						{
							PathFaceRecord nullFaceRecord3 = PathFaceRecord.NullFaceRecord;
							this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord3, vec3, flag2, false, true);
							if (nullFaceRecord3.FaceIndex == -1)
							{
								flag2 = !flag2;
								this.Scene.GetNavMeshFaceIndex(ref nullFaceRecord3, vec3, flag2, false, true);
							}
							bool flag3;
							float realPathDistanceFromPositionToSettlement = this.GetRealPathDistanceFromPositionToSettlement(vec3, nullFaceRecord3, distance, settlement1, out flag3);
							float realPathDistanceFromPositionToSettlement2 = this.GetRealPathDistanceFromPositionToSettlement(vec3, nullFaceRecord3, distance, settlement2, out flag3);
							float num5 = (realPathDistanceFromPositionToSettlement < realPathDistanceFromPositionToSettlement2) ? realPathDistanceFromPositionToSettlement : realPathDistanceFromPositionToSettlement2;
							if (nullFaceRecord3.FaceIndex != -1)
							{
								SettlementPositionScript.SettlementRecord closestSettlementToPosition = base.GetClosestSettlementToPosition(vec3, nullFaceRecord3, this._excludedFaceIds, settlementsToConsider, this._regionSwitchCostTo0, this._regionSwitchCostTo1, num5 * 0.8f, out flag3, true);
								if (closestSettlementToPosition != null && closestSettlementToPosition != settlement1 && closestSettlementToPosition != settlement2)
								{
									flag = false;
									break;
								}
							}
						}
						num4++;
					}
					num2++;
				}
				return flag;
			}

			// Token: 0x06000670 RID: 1648 RVA: 0x0002BA40 File Offset: 0x00029C40
			protected override List<SettlementPositionScript.SettlementRecord> GetAllRegisteredSettlements()
			{
				return this._settlementRecords;
			}

			// Token: 0x040003A8 RID: 936
			private readonly Scene Scene;

			// Token: 0x040003A9 RID: 937
			private readonly List<SettlementPositionScript.SettlementRecord> _settlementRecords;

			// Token: 0x040003AA RID: 938
			private readonly int[] _excludedFaceIds;

			// Token: 0x040003AB RID: 939
			private readonly int _regionSwitchCostTo0;

			// Token: 0x040003AC RID: 940
			private readonly int _regionSwitchCostTo1;
		}
	}
}
