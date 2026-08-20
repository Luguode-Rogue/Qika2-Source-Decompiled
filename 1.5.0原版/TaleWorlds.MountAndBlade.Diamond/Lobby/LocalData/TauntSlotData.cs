using System;
using System.Collections.Generic;
using System.Linq;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000178 RID: 376
	public class TauntSlotData : MultiplayerLocalData
	{
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0001144A File Offset: 0x0000F64A
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x00011452 File Offset: 0x0000F652
		public string PlayerId { get; set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0001145B File Offset: 0x0000F65B
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00011463 File Offset: 0x0000F663
		public List<TauntIndexData> TauntIndices { get; set; }

		// Token: 0x06000A8F RID: 2703 RVA: 0x0001146C File Offset: 0x0000F66C
		public TauntSlotData(string playerId)
		{
			this.PlayerId = playerId;
			this.TauntIndices = new List<TauntIndexData>();
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00011488 File Offset: 0x0000F688
		public override bool HasSameContentWith(MultiplayerLocalData other)
		{
			TauntSlotData tauntSlotData;
			return (tauntSlotData = (other as TauntSlotData)) != null && this.PlayerId == tauntSlotData.PlayerId && this.TauntIndices.SequenceEqual(tauntSlotData.TauntIndices);
		}
	}
}
