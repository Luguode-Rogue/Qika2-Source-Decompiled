using System;
using TaleWorlds.CampaignSystem.MapNotificationTypes;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes
{
	// Token: 0x02000045 RID: 69
	public class BloodFeudEndedMapNotificationItemVM : MapNotificationItemBaseVM
	{
		// Token: 0x06000601 RID: 1537 RVA: 0x0001F9A6 File Offset: 0x0001DBA6
		public BloodFeudEndedMapNotificationItemVM(BloodFeudEndedMapNotification data) : base(data)
		{
			base.NotificationIdentifier = "blood_feud_ended";
			this._onInspect = new Action(this.OnInspect);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001F9CC File Offset: 0x0001DBCC
		private void OnInspect()
		{
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001F9CE File Offset: 0x0001DBCE
		public override void OnFinalize()
		{
			base.OnFinalize();
		}
	}
}
