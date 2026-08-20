using System;
using TaleWorlds.CampaignSystem.MapNotificationTypes;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes
{
	// Token: 0x02000044 RID: 68
	public class BloodFeudClanMemberReleasedMapNotificationItemVM : MapNotificationItemBaseVM
	{
		// Token: 0x060005FE RID: 1534 RVA: 0x0001F976 File Offset: 0x0001DB76
		public BloodFeudClanMemberReleasedMapNotificationItemVM(BloodFeudClanMemberExecuteCancelledMapNotification data) : base(data)
		{
			base.NotificationIdentifier = "blood_feud_clan_member_released";
			this._onInspect = new Action(this.OnInspect);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001F99C File Offset: 0x0001DB9C
		private void OnInspect()
		{
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001F99E File Offset: 0x0001DB9E
		public override void OnFinalize()
		{
			base.OnFinalize();
		}
	}
}
