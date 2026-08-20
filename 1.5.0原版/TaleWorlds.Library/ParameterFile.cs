using System;
using System.IO;
using System.Xml;

namespace TaleWorlds.Library
{
	// Token: 0x02000077 RID: 119
	public class ParameterFile
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		public string Path { get; private set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000F1E5 File Offset: 0x0000D3E5
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x0000F1ED File Offset: 0x0000D3ED
		public DateTime LastCheckedTime { get; private set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000F1F6 File Offset: 0x0000D3F6
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0000F1FE File Offset: 0x0000D3FE
		public ParameterContainer ParameterContainer { get; private set; }

		// Token: 0x0600044D RID: 1101 RVA: 0x0000F207 File Offset: 0x0000D407
		public ParameterFile(string path)
		{
			this.ParameterContainer = new ParameterContainer();
			this.Path = path;
			this.LastCheckedTime = DateTime.MinValue;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000F22C File Offset: 0x0000D42C
		public bool CheckIfNeedsToBeRefreshed()
		{
			return File.GetLastWriteTime(this.Path) > this.LastCheckedTime;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0000F244 File Offset: 0x0000D444
		public void Refresh()
		{
			this.ParameterContainer.ClearParameters();
			DateTime lastWriteTime = File.GetLastWriteTime(this.Path);
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.Load(this.Path);
			}
			catch
			{
				this._failedAttemptsCount++;
				if (this._failedAttemptsCount >= 100)
				{
					Debug.FailedAssert("Could not load parameters file", "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.Library\\ParameterFile.cs", "Refresh", 47);
				}
				return;
			}
			this._failedAttemptsCount = 0;
			foreach (object obj in xmlDocument.FirstChild.ChildNodes)
			{
				XmlElement xmlElement = (XmlElement)obj;
				string attribute = xmlElement.GetAttribute("name");
				string attribute2 = xmlElement.GetAttribute("value");
				this.ParameterContainer.AddParameter(attribute, attribute2, true);
			}
			this.LastCheckedTime = lastWriteTime;
		}

		// Token: 0x04000153 RID: 339
		private int _failedAttemptsCount;

		// Token: 0x04000154 RID: 340
		private const int MaxFailedAttemptsCount = 100;
	}
}
