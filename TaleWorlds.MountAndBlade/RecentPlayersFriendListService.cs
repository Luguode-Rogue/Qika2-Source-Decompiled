using System;
using System.Collections.Generic;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200038A RID: 906
	public class RecentPlayersFriendListService : BannerlordFriendListService, IFriendListService
	{
		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x000D8531 File Offset: 0x000D6731
		bool IFriendListService.IncludeInAllFriends
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x0600344C RID: 13388 RVA: 0x000D8534 File Offset: 0x000D6734
		bool IFriendListService.CanInvitePlayersToPlatformSession
		{
			get
			{
				return PlatformServices.InvitationServices != null;
			}
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x000D853E File Offset: 0x000D673E
		TextObject IFriendListService.GetServiceLocalizedName()
		{
			return new TextObject("{=XvSRoOzM}Recently Played Players", null);
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x000D854B File Offset: 0x000D674B
		string IFriendListService.GetServiceCodeName()
		{
			return "RecentlyPlayedPlayers";
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x000D8552 File Offset: 0x000D6752
		IEnumerable<PlayerId> IFriendListService.GetAllFriends()
		{
			return RecentPlayersManager.GetPlayersOrdered();
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x000D8559 File Offset: 0x000D6759
		FriendListServiceType IFriendListService.GetFriendListServiceType()
		{
			return FriendListServiceType.RecentPlayers;
		}
	}
}
