using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000323 RID: 803
	[AttributeUsage(AttributeTargets.Field)]
	public class NotificationProperty : Attribute
	{
		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06002DEA RID: 11754 RVA: 0x000B2121 File Offset: 0x000B0321
		// (set) Token: 0x06002DEB RID: 11755 RVA: 0x000B2129 File Offset: 0x000B0329
		public string StringId { get; private set; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06002DEC RID: 11756 RVA: 0x000B2132 File Offset: 0x000B0332
		// (set) Token: 0x06002DED RID: 11757 RVA: 0x000B213A File Offset: 0x000B033A
		public string SoundIdOne { get; private set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x000B2143 File Offset: 0x000B0343
		// (set) Token: 0x06002DEF RID: 11759 RVA: 0x000B214B File Offset: 0x000B034B
		public string SoundIdTwo { get; private set; }

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000B2154 File Offset: 0x000B0354
		public NotificationProperty(string stringId, string soundIdOne, string soundIdTwo = "")
		{
			this.StringId = stringId;
			this.SoundIdOne = soundIdOne;
			this.SoundIdTwo = soundIdTwo;
		}
	}
}
