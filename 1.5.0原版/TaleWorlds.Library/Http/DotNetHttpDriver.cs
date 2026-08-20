using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TaleWorlds.Library.Http
{
	// Token: 0x020000AE RID: 174
	public class DotNetHttpDriver : IHttpDriver
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x00016CE8 File Offset: 0x00014EE8
		public DotNetHttpDriver()
		{
			ServicePointManager.DefaultConnectionLimit = 5;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			this._httpClient = new HttpClient();
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00016D0B File Offset: 0x00014F0B
		IHttpRequestTask IHttpDriver.CreateHttpPostRequestTask(string address, string postData, bool withUserToken, CancellationToken cancellationToken)
		{
			return new HttpPostRequest(this._httpClient, address, postData, cancellationToken);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00016D1C File Offset: 0x00014F1C
		IHttpRequestTask IHttpDriver.CreateHttpGetRequestTask(string address, bool withUserToken)
		{
			return new HttpGetRequest(this._httpClient, address);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00016D2C File Offset: 0x00014F2C
		async Task<string> IHttpDriver.HttpGetString(string url, bool withUserToken)
		{
			HttpResponseMessage httpResponseMessage = await this._httpClient.GetAsync(url);
			HttpResponseMessage responseMessage = httpResponseMessage;
			string text = await responseMessage.Content.ReadAsStringAsync();
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception(text);
			}
			return text;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00016D7C File Offset: 0x00014F7C
		async Task<string> IHttpDriver.HttpPostString(string url, string postData, string mediaType, bool withUserToken)
		{
			HttpResponseMessage httpResponseMessage = await this._httpClient.PostAsync(url, new StringContent(postData, Encoding.Unicode, mediaType));
			string result;
			using (HttpResponseMessage response = httpResponseMessage)
			{
				using (HttpContent content = response.Content)
				{
					result = await content.ReadAsStringAsync();
				}
			}
			return result;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00016DDC File Offset: 0x00014FDC
		async Task<byte[]> IHttpDriver.HttpDownloadData(string url)
		{
			return await this._httpClient.GetByteArrayAsync(url);
		}

		// Token: 0x040001FA RID: 506
		private HttpClient _httpClient;
	}
}
