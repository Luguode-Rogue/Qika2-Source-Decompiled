using System;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000179 RID: 377
	public struct TauntIndexData
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x000114C7 File Offset: 0x0000F6C7
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x000114CF File Offset: 0x0000F6CF
		public string TauntId { get; set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x000114D8 File Offset: 0x0000F6D8
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x000114E0 File Offset: 0x0000F6E0
		public int TauntIndex { get; set; }

		// Token: 0x06000A95 RID: 2709 RVA: 0x000114E9 File Offset: 0x0000F6E9
		public TauntIndexData(string tauntId, int tauntIndex)
		{
			this.TauntId = tauntId;
			this.TauntIndex = tauntIndex;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000114FC File Offset: 0x0000F6FC
		public override bool Equals(object obj)
		{
			if (obj is TauntIndexData)
			{
				TauntIndexData tauntIndexData = (TauntIndexData)obj;
				return this.TauntId == tauntIndexData.TauntId && this.TauntIndex == tauntIndexData.TauntIndex;
			}
			return false;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00011544 File Offset: 0x0000F744
		public override int GetHashCode()
		{
			return this.TauntId.GetHashCode() * 397 ^ this.TauntIndex.GetHashCode();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00011571 File Offset: 0x0000F771
		public static bool operator ==(TauntIndexData first, TauntIndexData second)
		{
			return first.TauntId == second.TauntId && first.TauntIndex == second.TauntIndex;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0001159A File Offset: 0x0000F79A
		public static bool operator !=(TauntIndexData first, TauntIndexData second)
		{
			return !(first == second);
		}
	}
}
