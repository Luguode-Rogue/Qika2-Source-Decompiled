using System;
using TaleWorlds.CampaignSystem.MapNotificationTypes;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes
{
	// Token: 0x02000046 RID: 70
	public class BloodFeudStartedMapNotificationItemVM : MapNotificationItemBaseVM
	{
		// Token: 0x06000604 RID: 1540 RVA: 0x0001F9D6 File Offset: 0x0001DBD6
		public BloodFeudStartedMapNotificationItemVM(BloodFeudStartedMapNotification data) : base(data)
		{
			base.NotificationIdentifier = "blood_feud_started";
			this._onInspect = new Action(this.OnInspect);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001F9FC File Offset: 0x0001DBFC
		private void OnInspect()
		{
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001F9FE File Offset: 0x0001DBFE
		public override void OnFinalize()
		{
			base.OnFinalize();
		}
	}
}
