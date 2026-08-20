using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000EA RID: 234
	[Serializable]
	public class Announcement
	{
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000513A File Offset: 0x0000333A
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00005142 File Offset: 0x00003342
		public int Id { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000514B File Offset: 0x0000334B
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00005153 File Offset: 0x00003353
		public Guid BattleId { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000515C File Offset: 0x0000335C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00005164 File Offset: 0x00003364
		public AnnouncementType Type { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000516D File Offset: 0x0000336D
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00005175 File Offset: 0x00003375
		public string Text { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000517E File Offset: 0x0000337E
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00005186 File Offset: 0x00003386
		public bool IsEnabled { get; set; }

		// Token: 0x0600047D RID: 1149 RVA: 0x0000518F File Offset: 0x0000338F
		public Announcement()
		{
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00005197 File Offset: 0x00003397
		public Announcement(int id, Guid battleId, AnnouncementType type, string text, bool isEnabled)
		{
			this.Id = id;
			this.BattleId = battleId;
			this.Type = type;
			this.Text = text;
			this.IsEnabled = isEnabled;
		}
	}
}
