using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using TaleWorlds.Library;

namespace TaleWorlds.Diamond.ClientApplication
{
	// Token: 0x02000041 RID: 65
	public class ClientApplicationConfiguration
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000548A File Offset: 0x0000368A
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00005492 File Offset: 0x00003692
		public string Name { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000549B File Offset: 0x0000369B
		// (set) Token: 0x060001AB RID: 427 RVA: 0x000054A3 File Offset: 0x000036A3
		public string InheritFrom { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001AC RID: 428 RVA: 0x000054AC File Offset: 0x000036AC
		// (set) Token: 0x060001AD RID: 429 RVA: 0x000054B4 File Offset: 0x000036B4
		public string[] Clients { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000054BD File Offset: 0x000036BD
		// (set) Token: 0x060001AF RID: 431 RVA: 0x000054C5 File Offset: 0x000036C5
		public SessionProviderType SessionProviderType { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000054CE File Offset: 0x000036CE
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x000054D6 File Offset: 0x000036D6
		public ParameterContainer Parameters { get; set; }

		// Token: 0x060001B2 RID: 434 RVA: 0x000054DF File Offset: 0x000036DF
		public ClientApplicationConfiguration()
		{
			this.Name = "NewlyCreated";
			this.InheritFrom = "";
			this.Clients = new string[0];
			this.Parameters = new ParameterContainer();
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00005514 File Offset: 0x00003714
		private void FillFromBase(ClientApplicationConfiguration baseConfiguration)
		{
			this.SessionProviderType = baseConfiguration.SessionProviderType;
			this.Parameters = baseConfiguration.Parameters.Clone();
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00005534 File Offset: 0x00003734
		public static string GetDefaultConfigurationFromFile()
		{
			XmlDocument xmlDocument = new XmlDocument();
			string fileContent = VirtualFolders.GetFileContent(BasePath.Name + "Parameters/ClientProfile.xml", null);
			if (fileContent == "")
			{
				return "";
			}
			xmlDocument.LoadXml(fileContent);
			return xmlDocument.ChildNodes[0].Attributes["Value"].InnerText;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00005597 File Offset: 0x00003797
		public static void SetDefaultConfigurationCategory(string category)
		{
			ClientApplicationConfiguration._defaultConfigurationCategory = category;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000559F File Offset: 0x0000379F
		public void FillFrom(string configurationName)
		{
			if (string.IsNullOrEmpty(ClientApplicationConfiguration._defaultConfigurationCategory))
			{
				ClientApplicationConfiguration._defaultConfigurationCategory = ClientApplicationConfiguration.GetDefaultConfigurationFromFile();
			}
			this.FillFrom(ClientApplicationConfiguration._defaultConfigurationCategory, configurationName);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000055C4 File Offset: 0x000037C4
		public void FillFrom(string configurationCategory, string configurationName)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (configurationCategory == "")
			{
				return;
			}
			string fileContent = VirtualFolders.GetFileContent(string.Concat(new string[]
			{
				BasePath.Name,
				"Parameters/ClientProfiles/",
				configurationCategory,
				"/",
				configurationName,
				".xml"
			}), null);
			if (fileContent == "")
			{
				return;
			}
			xmlDocument.LoadXml(fileContent);
			this.Name = Path.GetFileNameWithoutExtension(configurationName);
			XmlNode firstChild = xmlDocument.FirstChild;
			if (firstChild.Attributes != null && firstChild.Attributes["InheritFrom"] != null)
			{
				this.InheritFrom = firstChild.Attributes["InheritFrom"].InnerText;
				ClientApplicationConfiguration clientApplicationConfiguration = new ClientApplicationConfiguration();
				clientApplicationConfiguration.FillFrom(configurationCategory, this.InheritFrom);
				this.FillFromBase(clientApplicationConfiguration);
			}
			ParameterLoader.LoadParametersInto(string.Concat(new string[]
			{
				"ClientProfiles/",
				configurationCategory,
				"/",
				configurationName,
				".xml"
			}), this.Parameters);
			foreach (object obj in firstChild.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "SessionProvider")
				{
					string innerText = xmlNode.Attributes["Type"].InnerText;
					this.SessionProviderType = (SessionProviderType)Enum.Parse(typeof(SessionProviderType), innerText);
				}
				else if (xmlNode.Name == "Clients")
				{
					List<string> list = new List<string>();
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						string innerText2 = ((XmlNode)obj2).Attributes["Type"].InnerText;
						list.Add(innerText2);
					}
					this.Clients = list.ToArray();
				}
				else
				{
					xmlNode.Name == "Parameters";
				}
			}
		}

		// Token: 0x040000A3 RID: 163
		private static string _defaultConfigurationCategory = "";
	}
}
