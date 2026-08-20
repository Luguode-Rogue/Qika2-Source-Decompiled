using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E5 RID: 741
	public class BannerlordFriendListService : IFriendListService
	{
		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06002B12 RID: 11026 RVA: 0x000A6408 File Offset: 0x000A4608
		// (remove) Token: 0x06002B13 RID: 11027 RVA: 0x000A6440 File Offset: 0x000A4640
		public event Action<PlayerId> OnUserStatusChanged;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06002B14 RID: 11028 RVA: 0x000A6478 File Offset: 0x000A4678
		// (remove) Token: 0x06002B15 RID: 11029 RVA: 0x000A64B0 File Offset: 0x000A46B0
		public event Action<PlayerId> OnFriendRemoved;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06002B16 RID: 11030 RVA: 0x000A64E8 File Offset: 0x000A46E8
		// (remove) Token: 0x06002B17 RID: 11031 RVA: 0x000A6520 File Offset: 0x000A4720
		public event Action OnFriendListChanged;

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x000A6555 File Offset: 0x000A4755
		bool IFriendListService.InGameStatusFetchable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x000A6558 File Offset: 0x000A4758
		bool IFriendListService.AllowsFriendOperations
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06002B1A RID: 11034 RVA: 0x000A655B File Offset: 0x000A475B
		bool IFriendListService.CanInvitePlayersToPlatformSession
		{
			get
			{
				return PlatformServices.InvitationServices != null;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06002B1B RID: 11035 RVA: 0x000A6565 File Offset: 0x000A4765
		bool IFriendListService.IncludeInAllFriends
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000A6568 File Offset: 0x000A4768
		public BannerlordFriendListService()
		{
			this.Friends = new List<FriendInfo>();
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x000A657B File Offset: 0x000A477B
		string IFriendListService.GetServiceCodeName()
		{
			return "TaleWorlds";
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000A6582 File Offset: 0x000A4782
		TextObject IFriendListService.GetServiceLocalizedName()
		{
			return new TextObject("{=!}TaleWorlds", null);
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x000A658F File Offset: 0x000A478F
		FriendListServiceType IFriendListService.GetFriendListServiceType()
		{
			return FriendListServiceType.Bannerlord;
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000A6594 File Offset: 0x000A4794
		IEnumerable<PlayerId> IFriendListService.GetPendingRequests()
		{
			return from f in this.Friends
			where f.Status == FriendStatus.Pending
			select f.Id;
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000A65F0 File Offset: 0x000A47F0
		IEnumerable<PlayerId> IFriendListService.GetReceivedRequests()
		{
			return from f in this.Friends
			where f.Status == FriendStatus.Received
			select f.Id;
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x000A664C File Offset: 0x000A484C
		IEnumerable<PlayerId> IFriendListService.GetAllFriends()
		{
			return from f in this.Friends
			where f.Status == FriendStatus.Accepted
			select f.Id;
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000A66A8 File Offset: 0x000A48A8
		Task<bool> IFriendListService.GetUserOnlineStatus(PlayerId providedId)
		{
			foreach (FriendInfo friendInfo in this.Friends)
			{
				if (friendInfo.Id.Equals(providedId))
				{
					return Task.FromResult<bool>(friendInfo.IsOnline);
				}
			}
			return Task.FromResult<bool>(false);
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000A671C File Offset: 0x000A491C
		Task<bool> IFriendListService.IsPlayingThisGame(PlayerId providedId)
		{
			return ((IFriendListService)this).GetUserOnlineStatus(providedId);
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000A6728 File Offset: 0x000A4928
		Task<string> IFriendListService.GetUserName(PlayerId providedId)
		{
			foreach (FriendInfo friendInfo in this.Friends)
			{
				if (friendInfo.Id.Equals(providedId))
				{
					return Task.FromResult<string>(friendInfo.Name);
				}
			}
			return Task.FromResult<string>(null);
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000A679C File Offset: 0x000A499C
		Task<PlayerId> IFriendListService.GetUserWithName(string name)
		{
			foreach (FriendInfo friendInfo in this.Friends)
			{
				if (friendInfo.Name == name)
				{
					return Task.FromResult<PlayerId>(friendInfo.Id);
				}
			}
			return Task.FromResult<PlayerId>(default(PlayerId));
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000A6814 File Offset: 0x000A4A14
		public void OnFriendListReceived(FriendInfo[] friends)
		{
			List<FriendInfo> friends2 = this.Friends;
			this.Friends = new List<FriendInfo>(friends);
			List<PlayerId> list = null;
			bool flag = false;
			using (List<FriendInfo>.Enumerator enumerator = this.Friends.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FriendInfo friend = enumerator.Current;
					int num = friends2.FindIndex((FriendInfo o) => o.Id.Equals(friend.Id));
					if (num < 0)
					{
						flag = true;
					}
					else
					{
						FriendInfo friendInfo = friends2[num];
						friends2.RemoveAt(num);
						if (friendInfo.Status != friend.Status)
						{
							flag = true;
						}
						else if (friendInfo.IsOnline != friend.IsOnline)
						{
							if (list == null)
							{
								list = new List<PlayerId>();
							}
							list.Add(friendInfo.Id);
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				if (friends2.Count > 0)
				{
					foreach (FriendInfo friendInfo2 in friends2)
					{
						Action<PlayerId> onFriendRemoved = this.OnFriendRemoved;
						if (onFriendRemoved != null)
						{
							onFriendRemoved(friendInfo2.Id);
						}
					}
				}
				if (list != null)
				{
					foreach (PlayerId obj in list)
					{
						Action<PlayerId> onUserStatusChanged = this.OnUserStatusChanged;
						if (onUserStatusChanged != null)
						{
							onUserStatusChanged(obj);
						}
					}
				}
				return;
			}
			Action onFriendListChanged = this.OnFriendListChanged;
			if (onFriendListChanged == null)
			{
				return;
			}
			onFriendListChanged();
		}

		// Token: 0x04001068 RID: 4200
		protected List<FriendInfo> Friends;
	}
}
