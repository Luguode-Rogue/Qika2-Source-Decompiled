using System;
using System.Collections.Generic;

namespace TaleWorlds.Engine
{
	// Token: 0x02000050 RID: 80
	public class Highlights
	{
		// Token: 0x06000871 RID: 2161 RVA: 0x00006A65 File Offset: 0x00004C65
		public static void Initialize()
		{
			EngineApplicationInterface.IHighlights.Initialize();
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00006A71 File Offset: 0x00004C71
		public static void OpenGroup(string id)
		{
			EngineApplicationInterface.IHighlights.OpenGroup(id);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00006A7E File Offset: 0x00004C7E
		public static void CloseGroup(string id, bool destroy = false)
		{
			EngineApplicationInterface.IHighlights.CloseGroup(id, destroy);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00006A8C File Offset: 0x00004C8C
		public static void SaveScreenshot(string highlightId, string groupId)
		{
			EngineApplicationInterface.IHighlights.SaveScreenshot(highlightId, groupId);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00006A9A File Offset: 0x00004C9A
		public static void SaveVideo(string highlightId, string groupId, int startDelta, int endDelta)
		{
			EngineApplicationInterface.IHighlights.SaveVideo(highlightId, groupId, startDelta, endDelta);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00006AAC File Offset: 0x00004CAC
		public static void OpenSummary(List<string> groups)
		{
			string groups2 = string.Join("::", groups);
			EngineApplicationInterface.IHighlights.OpenSummary(groups2);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00006AD0 File Offset: 0x00004CD0
		public static void AddHighlight(string id, string name)
		{
			EngineApplicationInterface.IHighlights.AddHighlight(id, name);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00006ADE File Offset: 0x00004CDE
		public static void RemoveHighlight(string id)
		{
			EngineApplicationInterface.IHighlights.RemoveHighlight(id);
		}

		// Token: 0x020000BF RID: 191
		public enum Significance
		{
			// Token: 0x040003AA RID: 938
			None,
			// Token: 0x040003AB RID: 939
			ExtremelyBad,
			// Token: 0x040003AC RID: 940
			VeryBad,
			// Token: 0x040003AD RID: 941
			Bad = 4,
			// Token: 0x040003AE RID: 942
			Neutral = 16,
			// Token: 0x040003AF RID: 943
			Good = 256,
			// Token: 0x040003B0 RID: 944
			VeryGood = 512,
			// Token: 0x040003B1 RID: 945
			ExtremelyGoods = 1024,
			// Token: 0x040003B2 RID: 946
			Max = 2048
		}

		// Token: 0x020000C0 RID: 192
		public enum Type
		{
			// Token: 0x040003B4 RID: 948
			None,
			// Token: 0x040003B5 RID: 949
			Milestone,
			// Token: 0x040003B6 RID: 950
			Achievement,
			// Token: 0x040003B7 RID: 951
			Incident = 4,
			// Token: 0x040003B8 RID: 952
			StateChange = 8,
			// Token: 0x040003B9 RID: 953
			Unannounced = 16,
			// Token: 0x040003BA RID: 954
			Max = 32
		}
	}
}
