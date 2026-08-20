using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.KillFeed.General
{
	// Token: 0x0200008D RID: 141
	public class MPGeneralKillNotificationVM : ViewModel
	{
		// Token: 0x06000DAD RID: 3501 RVA: 0x00029FE5 File Offset: 0x000281E5
		public MPGeneralKillNotificationVM()
		{
			this.NotificationList = new MBBindingList<MPGeneralKillNotificationItemVM>();
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00029FF8 File Offset: 0x000281F8
		public void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, Agent assistedAgent)
		{
			this.NotificationList.Add(new MPGeneralKillNotificationItemVM(affectedAgent, affectorAgent, assistedAgent, new Action<MPGeneralKillNotificationItemVM>(this.RemoveItem)));
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0002A019 File Offset: 0x00028219
		private void RemoveItem(MPGeneralKillNotificationItemVM item)
		{
			this.NotificationList.Remove(item);
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0002A028 File Offset: 0x00028228
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x0002A030 File Offset: 0x00028230
		[DataSourceProperty]
		public MBBindingList<MPGeneralKillNotificationItemVM> NotificationList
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
					base.OnPropertyChangedWithValue<MBBindingList<MPGeneralKillNotificationItemVM>>(value, "NotificationList");
				}
			}
		}

		// Token: 0x0400063C RID: 1596
		private MBBindingList<MPGeneralKillNotificationItemVM> _notificationList;
	}
}
