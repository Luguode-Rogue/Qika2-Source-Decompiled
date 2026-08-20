using System;
using System.Threading.Tasks;
using System.Xml;

namespace TaleWorlds.Library
{
	// Token: 0x02000032 RID: 50
	public static class FileHelperExtensions
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00006E3C File Offset: 0x0000503C
		public static void Load(this XmlDocument document, PlatformFilePath path)
		{
			string fileContentString = FileHelper.GetFileContentString(path);
			if (!string.IsNullOrEmpty(fileContentString))
			{
				document.LoadXml(fileContentString);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00006E60 File Offset: 0x00005060
		public static async Task LoadAsync(this XmlDocument document, PlatformFilePath path)
		{
			string text = await FileHelper.GetFileContentStringAsync(path);
			if (!string.IsNullOrEmpty(text))
			{
				document.LoadXml(text);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00006EB0 File Offset: 0x000050B0
		public static void Save(this XmlDocument document, PlatformFilePath path)
		{
			string outerXml = document.OuterXml;
			FileHelper.SaveFileString(path, outerXml);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00006ECC File Offset: 0x000050CC
		public static async Task SaveAsync(this XmlDocument document, PlatformFilePath path)
		{
			string outerXml = document.OuterXml;
			await FileHelper.SaveFileStringAsync(path, outerXml);
		}
	}
}
