using System;
using System.Xml;
using TaleWorlds.Library;

namespace NavalDLC
{
	// Token: 0x02000026 RID: 38
	public class NavalVersion
	{
		// Token: 0x06000197 RID: 407 RVA: 0x0000A4D4 File Offset: 0x000086D4
		public static string GetApplicationVersionBuildNumber()
		{
			string filePath = "__MODULE_NAME__NavalDLC__MODULE_NAME__/Parameters/Version.xml";
			XmlDocument xmlDocument = new XmlDocument();
			string fileContent = VirtualFolders.GetFileContent(filePath, typeof(VirtualFolders));
			if (fileContent == "")
			{
				return "";
			}
			xmlDocument.LoadXml(fileContent);
			return xmlDocument.ChildNodes[0].ChildNodes[0].Attributes["Value"].InnerText;
		}
	}
}
