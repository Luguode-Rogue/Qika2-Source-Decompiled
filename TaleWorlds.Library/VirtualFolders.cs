using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace TaleWorlds.Library
{
	// Token: 0x020000A6 RID: 166
	public class VirtualFolders
	{
		// Token: 0x0600065E RID: 1630 RVA: 0x000163F4 File Offset: 0x000145F4
		public static string GetFileContent(string filePath, Type type = null)
		{
			if (VirtualFolders._useVirtualFolders)
			{
				if (type == null)
				{
					type = typeof(VirtualFolders);
				}
				return VirtualFolders.GetVirtualFileContent(filePath, type);
			}
			if (filePath.Contains("__MODULE_NAME__"))
			{
				string text = "__MODULE_NAME__";
				string pattern = Regex.Escape(text) + "(.*?)" + Regex.Escape(text);
				string value = Regex.Match(filePath, pattern).Groups[1].Value;
				filePath = filePath.Replace(text + value + text, VirtualFolders.PlatformDLCPaths[value]);
			}
			if (!File.Exists(filePath))
			{
				return "";
			}
			return File.ReadAllText(filePath);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00016498 File Offset: 0x00014698
		private static string GetVirtualFileContent(string filePath, Type type)
		{
			string fileName = Path.GetFileName(filePath);
			string directoryName = Path.GetDirectoryName(filePath);
			Type type2 = VirtualFolders.GetNestedDirectory(directoryName, type);
			if (type2 == null)
			{
				type2 = type;
				string[] array = directoryName.Split(new char[]
				{
					Path.DirectorySeparatorChar
				});
				int num = 0;
				while (type2 != null && num != array.Length)
				{
					if (!string.IsNullOrEmpty(array[num]))
					{
						type2 = VirtualFolders.GetNestedDirectory(array[num], type2);
					}
					num++;
				}
			}
			if (type2 != null)
			{
				FieldInfo[] fields = type2.GetFields();
				for (int i = 0; i < fields.Length; i++)
				{
					VirtualFileAttribute[] array2 = (VirtualFileAttribute[])fields[i].GetCustomAttributesSafe(typeof(VirtualFileAttribute), false);
					if (array2[0].Name == fileName)
					{
						return array2[0].Content;
					}
				}
			}
			return "";
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00016570 File Offset: 0x00014770
		private static Type GetNestedDirectory(string name, Type type)
		{
			foreach (Type type2 in type.GetNestedTypes())
			{
				if (((VirtualDirectoryAttribute[])type2.GetCustomAttributesSafe(typeof(VirtualDirectoryAttribute), false))[0].Name == name)
				{
					return type2;
				}
			}
			return null;
		}

		// Token: 0x040001E3 RID: 483
		private static readonly bool _useVirtualFolders = true;

		// Token: 0x040001E4 RID: 484
		public static Dictionary<string, string> PlatformDLCPaths = new Dictionary<string, string>();

		// Token: 0x020000F3 RID: 243
		[VirtualDirectory("..")]
		public class Win64_Shipping_Client
		{
			// Token: 0x020000FE RID: 254
			[VirtualDirectory("..")]
			public class bin
			{
				// Token: 0x020000FF RID: 255
				[VirtualDirectory("Parameters")]
				public class Parameters
				{
					// Token: 0x0400034E RID: 846
					[VirtualFile("Environment", "aMw6kYVZVcc5ZfVhni.c2k6vnZvIfG_lKPh8TYgKP1JPjl81Oj6SVUPuzrRIU3Y309gWq8W0rJkwcTBAOlmaMGGFrZ0LR6_hKTsJ.pFs2EqxWSfaDamWngyU_mWbnAhNDe763FX2I7vZP7ioYp4ltv3qinmMAN6.IYB9ExSTMoM-")]
					public string Environment;

					// Token: 0x0400034F RID: 847
					[VirtualFile("Version.xml", "<Version>\t<Singleplayer Value=\"v1.5.0.120240\"/></Version> ")]
					public string Version;

					// Token: 0x04000350 RID: 848
					[VirtualFile("ClientProfile.xml", "<ClientProfile Value=\"Azure.Discovery\" />")]
					public string ClientProfile;

					// Token: 0x02000100 RID: 256
					[VirtualDirectory("ClientProfiles")]
					public class ClientProfiles
					{
						// Token: 0x02000101 RID: 257
						[VirtualDirectory("Azure.Discovery")]
						public class AzureDiscovery
						{
							// Token: 0x04000351 RID: 849
							[VirtualFile("LobbyClient.xml", "<Configuration>\t<SessionProvider Type=\"ThreadedRest\" />\t<Clients>\t\t<Client Type=\"LobbyClient\" />\t</Clients>\t<Parameters>\t\t<Parameter Name=\"LobbyClient.ServiceDiscovery.Address\" Value=\"https://bannerlord-service-discovery.bannerlord-services-3.net/\" />\t\t<Parameter Name=\"LobbyClient.Address\" Value=\"service://bannerlord.lobby/\" />\t</Parameters></Configuration>")]
							public string LobbyClient;
						}
					}
				}
			}
		}
	}
}
