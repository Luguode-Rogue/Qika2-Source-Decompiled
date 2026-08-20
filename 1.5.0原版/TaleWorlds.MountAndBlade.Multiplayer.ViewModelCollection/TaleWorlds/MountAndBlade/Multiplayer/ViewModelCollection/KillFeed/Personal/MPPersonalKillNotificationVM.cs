using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.KillFeed.Personal
{
	// Token: 0x0200008B RID: 139
	public class MPPersonalKillNotificationVM : ViewModel
	{
		// Token: 0x06000D7D RID: 3453 RVA: 0x000297FD File Offset: 0x000279FD
		public MPPersonalKillNotificationVM()
		{
			this.NotificationList = new MBBindingList<MPPersonalKillNotificationItemVM>();
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00029810 File Offset: 0x00027A10
		public void OnGoldChange(int changeAmount, GoldGainFlags goldGainType)
		{
			this.NotificationList.Add(new MPPersonalKillNotificationItemVM(changeAmount, goldGainType, new Action<MPPersonalKillNotificationItemVM>(this.RemoveItem)));
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00029830 File Offset: 0x00027A30
		public void OnPersonalHit(int damageAmount, bool isFatal, bool isMountDamage, bool isFriendlyFire, bool isHeadshot, string killedAgentName)
		{
			this.NotificationList.Add(new MPPersonalKillNotificationItemVM(damageAmount, isFatal, isMountDamage, isFriendlyFire, isHeadshot, killedAgentName, new Action<MPPersonalKillNotificationItemVM>(this.RemoveItem)));
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00029862 File Offset: 0x00027A62
		public void OnPersonalAssist(string killedAgentName)
		{
			this.NotificationList.Add(new MPPersonalKillNotificationItemVM(killedAgentName, new Action<MPPersonalKillNotificationItemVM>(this.RemoveItem)));
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00029881 File Offset: 0x00027A81
		private void RemoveItem(MPPersonalKillNotificationItemVM item)
		{
			this.NotificationList.Remove(item);
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x00029890 File Offset: 0x00027A90
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x00029898 File Offset: 0x00027A98
		[DataSourceProperty]
		public MBBindingList<MPPersonalKillNotificationItemVM> NotificationList
		{
			get
			{
				return this._notificationList;
			}
			set
			{
				if (value != this._notificationList)
				{
					this._notificationList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPPersonalKillNotificationItemVM>>(value, "NotificationList");
				}
			}
		}

		// Token: 0x04000628 RID: 1576
		private MBBindingList<MPPersonalKillNotificationItemVM> _notificationList;
	}
}
