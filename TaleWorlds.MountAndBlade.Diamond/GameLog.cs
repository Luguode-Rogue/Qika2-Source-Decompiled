using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200011B RID: 283
	[Serializable]
	public class GameLog
	{
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0000802A File Offset: 0x0000622A
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x00008032 File Offset: 0x00006232
		public int Id { get; set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0000803B File Offset: 0x0000623B
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00008043 File Offset: 0x00006243
		public GameLogType Type { get; set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0000804C File Offset: 0x0000624C
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00008054 File Offset: 0x00006254
		public PlayerId Player { get; set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000805D File Offset: 0x0000625D
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00008065 File Offset: 0x00006265
		public float GameTime { get; set; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000806E File Offset: 0x0000626E
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00008076 File Offset: 0x00006276
		public Dictionary<string, string> Data { get; set; }

		// Token: 0x06000633 RID: 1587 RVA: 0x0000807F File Offset: 0x0000627F
		public GameLog()
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00008087 File Offset: 0x00006287
		public GameLog(GameLogType type, PlayerId player, float gameTime)
		{
			this.Type = type;
			this.Player = player;
			this.GameTime = gameTime;
			this.Data = new Dictionary<string, string>();
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000080B0 File Offset: 0x000062B0
		public string GetDataAsString()
		{
			string result = "{}";
			try
			{
				result = JsonConvert.SerializeObject(this.Data, Formatting.None);
			}
			catch (Exception)
			{
			}
			return result;
		}
	}
}
