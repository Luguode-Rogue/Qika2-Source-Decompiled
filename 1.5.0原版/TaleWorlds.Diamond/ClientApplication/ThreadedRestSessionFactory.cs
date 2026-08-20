using System;
using TaleWorlds.Diamond.Rest;
using TaleWorlds.Library;
using TaleWorlds.Library.Http;

namespace TaleWorlds.Diamond.ClientApplication
{
	// Token: 0x02000046 RID: 70
	public class ThreadedRestSessionFactory : IClientSessionFactory
	{
		// Token: 0x060001CE RID: 462 RVA: 0x00005C9E File Offset: 0x00003E9E
		public ThreadedRestSessionFactory(string address, IHttpDriver httpDriver, ParameterContainer parameters)
		{
			this._address = address;
			this._httpDriver = httpDriver;
			this._parameters = parameters;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00005CBC File Offset: 0x00003EBC
		public IClientSession CreateSession(int aliveCheckInterval)
		{
			int threadSleepTime;
			if (!this._parameters.TryGetParameterAsInt("ThreadedClientSession.ThreadSleepTime", out threadSleepTime))
			{
				threadSleepTime = 100;
			}
			return new ThreadedClientSession(new ClientRestSession(this._address, this._httpDriver, aliveCheckInterval), threadSleepTime);
		}

		// Token: 0x040000B0 RID: 176
		public const int DefaultThreadSleepTime = 100;

		// Token: 0x040000B1 RID: 177
		private readonly string _address;

		// Token: 0x040000B2 RID: 178
		private readonly IHttpDriver _httpDriver;

		// Token: 0x040000B3 RID: 179
		private readonly ParameterContainer _parameters;
	}
}
