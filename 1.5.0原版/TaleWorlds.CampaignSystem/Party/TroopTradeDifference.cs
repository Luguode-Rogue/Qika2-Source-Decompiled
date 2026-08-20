using System;

namespace TaleWorlds.CampaignSystem.Party
{
	// Token: 0x02000314 RID: 788
	public struct TroopTradeDifference
	{
		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x000C18B0 File Offset: 0x000BFAB0
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x000C18B8 File Offset: 0x000BFAB8
		public CharacterObject Troop { get; set; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x000C18C1 File Offset: 0x000BFAC1
		// (set) Token: 0x06002E27 RID: 11815 RVA: 0x000C18C9 File Offset: 0x000BFAC9
		public bool IsPrisoner { get; set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x000C18D2 File Offset: 0x000BFAD2
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x000C18DA File Offset: 0x000BFADA
		public int FromCount { get; set; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x000C18E3 File Offset: 0x000BFAE3
		// (set) Token: 0x06002E2B RID: 11819 RVA: 0x000C18EB File Offset: 0x000BFAEB
		public int ToCount { get; set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x000C18F4 File Offset: 0x000BFAF4
		public int DifferenceCount
		{
			get
			{
				return this.FromCount - this.ToCount;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x000C1903 File Offset: 0x000BFB03
		// (set) Token: 0x06002E2E RID: 11822 RVA: 0x000C190B File Offset: 0x000BFB0B
		public bool IsEmpty { get; private set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x000C1914 File Offset: 0x000BFB14
		public static TroopTradeDifference Empty
		{
			get
			{
				return new TroopTradeDifference
				{
					IsEmpty = true
				};
			}
		}
	}
}
