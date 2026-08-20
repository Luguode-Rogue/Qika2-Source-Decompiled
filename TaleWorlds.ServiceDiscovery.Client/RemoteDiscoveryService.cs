using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TaleWorlds.Library;

namespace TaleWorlds.ServiceDiscovery.Client
{
	// Token: 0x02000003 RID: 3
	public class RemoteDiscoveryService : IDiscoveryService
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002048 File Offset: 0x00000248
		public RemoteDiscoveryService(string address)
		{
			this._address = address;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002058 File Offset: 0x00000258
		async Task<ServiceAddress[]> IDiscoveryService.ResolveService(string service, string tag)
		{
			ServiceAddress[] result;
			try
			{
				result = JsonConvert.DeserializeObject<ServiceAddress[]>(await HttpHelper.DownloadStringTaskAsync(string.Concat(new string[]
				{
					this._address,
					"Data/Resolve/",
					service,
					"/",
					tag
				})));
			}
			catch (Exception ex)
			{
				Debug.Print("Error on ResolveService: " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
				result = null;
			}
			return result;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020B0 File Offset: 0x000002B0
		async Task<ServiceResolvedAddress> IDiscoveryService.ResolveServiceByTag(string tag)
		{
			ServiceResolvedAddress result;
			try
			{
				string text = this._address + "Data/Resolve/" + tag;
				Debug.Print("Resolving service by tag:" + text, 3, Debug.DebugColor.White, 17592186044416UL);
				result = JsonConvert.DeserializeObject<ServiceResolvedAddress>(await HttpHelper.DownloadStringTaskAsync(text));
			}
			catch (Exception ex)
			{
				Debug.Print("Error on ResolveService: " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
				result = null;
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002100 File Offset: 0x00000300
		async Task<ServiceAddress[]> IDiscoveryService.DiscoverServices()
		{
			ServiceAddress[] result = null;
			try
			{
				using (HttpClient client = new HttpClient())
				{
					HttpResponseMessage httpResponseMessage = await client.GetAsync(this._address + "Data/GetDiscoveredServices");
					httpResponseMessage.EnsureSuccessStatusCode();
					result = JsonConvert.DeserializeObject<ServiceAddress[]>(await httpResponseMessage.Content.ReadAsStringAsync());
				}
				HttpClient client = null;
			}
			catch (Exception ex)
			{
				Debug.Print("Error on DiscoverServices: " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
				result = null;
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		private readonly string _address;
	}
}
