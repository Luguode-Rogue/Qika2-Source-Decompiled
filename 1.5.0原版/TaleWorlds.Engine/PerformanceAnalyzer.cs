using System;
using System.Collections.Generic;
using System.Xml;

namespace TaleWorlds.Engine
{
	// Token: 0x02000075 RID: 117
	public class PerformanceAnalyzer
	{
		// Token: 0x06000A9D RID: 2717 RVA: 0x0000ADA4 File Offset: 0x00008FA4
		public void Start(string name)
		{
			PerformanceAnalyzer.PerformanceObject item = new PerformanceAnalyzer.PerformanceObject(name);
			this.currentObject = item;
			this.objects.Add(item);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0000ADCB File Offset: 0x00008FCB
		public void End()
		{
			this.currentObject = null;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0000ADD4 File Offset: 0x00008FD4
		public void FinalizeAndWrite(string filePath)
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlNode xmlNode = xmlDocument.CreateElement("objects");
				xmlDocument.AppendChild(xmlNode);
				foreach (PerformanceAnalyzer.PerformanceObject performanceObject in this.objects)
				{
					XmlNode xmlNode2 = xmlDocument.CreateElement("object");
					performanceObject.Write(xmlNode2, xmlDocument);
					xmlNode.AppendChild(xmlNode2);
				}
				xmlDocument.Save(filePath);
			}
			catch (Exception ex)
			{
				MBDebug.ShowWarning("Exception occurred while trying to write " + filePath + ": " + ex.ToString());
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0000AE8C File Offset: 0x0000908C
		public void Tick(float dt)
		{
			if (this.currentObject != null)
			{
				this.currentObject.AddFps(Utilities.GetFps(), Utilities.GetMainFps(), Utilities.GetRendererFps());
			}
		}

		// Token: 0x04000162 RID: 354
		private List<PerformanceAnalyzer.PerformanceObject> objects = new List<PerformanceAnalyzer.PerformanceObject>();

		// Token: 0x04000163 RID: 355
		private PerformanceAnalyzer.PerformanceObject currentObject;

		// Token: 0x020000CD RID: 205
		private class PerformanceObject
		{
			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06001011 RID: 4113 RVA: 0x00014CF2 File Offset: 0x00012EF2
			private float AverageMainFps
			{
				get
				{
					if (this.frameCount > 0)
					{
						return this.totalMainFps / (float)this.frameCount;
					}
					return 0f;
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06001012 RID: 4114 RVA: 0x00014D11 File Offset: 0x00012F11
			private float AverageRendererFps
			{
				get
				{
					if (this.frameCount > 0)
					{
						return this.totalRendererFps / (float)this.frameCount;
					}
					return 0f;
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06001013 RID: 4115 RVA: 0x00014D30 File Offset: 0x00012F30
			private float AverageFps
			{
				get
				{
					if (this.frameCount > 0)
					{
						return this.totalFps / (float)this.frameCount;
					}
					return 0f;
				}
			}

			// Token: 0x06001014 RID: 4116 RVA: 0x00014D4F File Offset: 0x00012F4F
			public void AddFps(float fps, float main, float renderer)
			{
				this.frameCount++;
				this.totalFps += fps;
				this.totalMainFps += main;
				this.totalRendererFps += renderer;
			}

			// Token: 0x06001015 RID: 4117 RVA: 0x00014D8C File Offset: 0x00012F8C
			public void Write(XmlNode node, XmlDocument document)
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("name");
				xmlAttribute.Value = this.name;
				node.Attributes.Append(xmlAttribute);
				XmlAttribute xmlAttribute2 = document.CreateAttribute("frameCount");
				xmlAttribute2.Value = this.frameCount.ToString();
				node.Attributes.Append(xmlAttribute2);
				XmlAttribute xmlAttribute3 = document.CreateAttribute("averageFps");
				xmlAttribute3.Value = this.AverageFps.ToString();
				node.Attributes.Append(xmlAttribute3);
				XmlAttribute xmlAttribute4 = document.CreateAttribute("averageMainFps");
				xmlAttribute4.Value = this.AverageMainFps.ToString();
				node.Attributes.Append(xmlAttribute4);
				XmlAttribute xmlAttribute5 = document.CreateAttribute("averageRendererFps");
				xmlAttribute5.Value = this.AverageRendererFps.ToString();
				node.Attributes.Append(xmlAttribute5);
			}

			// Token: 0x06001016 RID: 4118 RVA: 0x00014E75 File Offset: 0x00013075
			public PerformanceObject(string objectName)
			{
				this.name = objectName;
			}

			// Token: 0x04000436 RID: 1078
			private string name;

			// Token: 0x04000437 RID: 1079
			private int frameCount;

			// Token: 0x04000438 RID: 1080
			private float totalMainFps;

			// Token: 0x04000439 RID: 1081
			private float totalRendererFps;

			// Token: 0x0400043A RID: 1082
			private float totalFps;
		}
	}
}
