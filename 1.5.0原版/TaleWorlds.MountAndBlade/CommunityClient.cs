using System;
using TaleWorlds.Library.Http;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E7 RID: 743
	public class CommunityClient
	{
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x000A6AFD File Offset: 0x000A4CFD
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x000A6B05 File Offset: 0x000A4D05
		public bool IsInGame { get; private set; }

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x000A6B0E File Offset: 0x000A4D0E
		// (set) Token: 0x06002B31 RID: 11057 RVA: 0x000A6B16 File Offset: 0x000A4D16
		public ICommunityClientHandler Handler { get; set; }

		// Token: 0x06002B32 RID: 11058 RVA: 0x000A6B1F File Offset: 0x000A4D1F
		public CommunityClient()
		{
			this._httpDriver = HttpDriverManager.GetDefaultHttpDriver();
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x000A6B32 File Offset: 0x000A4D32
		public void QuitFromGame()
		{
			if (this.IsInGame)
			{
				this.IsInGame = false;
				ICommunityClientHandler handler = this.Handler;
				if (handler == null)
				{
					return;
				}
				handler.OnQuitFromGame();
			}
		}

		// Token: 0x04001070 RID: 4208
		private IHttpDriver _httpDriver;
	}
}
