using System;
using System.Threading.Tasks;
using TaleWorlds.Library.Http;

namespace TaleWorlds.Library
{
	// Token: 0x02000036 RID: 54
	public static class HttpHelper
	{
		// Token: 0x060001BD RID: 445 RVA: 0x000070FB File Offset: 0x000052FB
		public static Task<string> DownloadStringTaskAsync(string url)
		{
			return HttpDriverManager.GetDefaultHttpDriver().HttpGetString(url, false);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007109 File Offset: 0x00005309
		public static Task<byte[]> DownloadDataTaskAsync(string url)
		{
			return HttpDriverManager.GetDefaultHttpDriver().HttpDownloadData(url);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00007116 File Offset: 0x00005316
		public static Task<string> PostStringAsync(string url, string postData, string mediaType = "application/json")
		{
			return HttpDriverManager.GetDefaultHttpDriver().HttpPostString(url, postData, mediaType, false);
		}
	}
}
