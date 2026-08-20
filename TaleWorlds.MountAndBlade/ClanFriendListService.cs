using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001ED RID: 493
	public class ClanFriendListService : IFriendListService
	{
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x000627AB File Offset: 0x000609AB
		bool IFriendListService.InGameStatusFetchable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001CD2 RID: 7378 RVA: 0x000627AE File Offset: 0x000609AE
		bool IFriendListService.AllowsFriendOperations
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x000627B1 File Offset: 0x000609B1
		bool IFriendListService.CanInvitePlayersToPlatformSession
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x000627B4 File Offset: 0x000609B4
		bool IFriendListService.IncludeInAllFriends
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000627B7 File Offset: 0x000609B7
		public ClanFriendListService()
		{
			this._clanPlayerInfos = new Dictionary<PlayerId, ClanPlayerInfo>();
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000627CA File Offset: 0x000609CA
		string IFriendListService.GetServiceCodeName()
		{
			return "ClanFriends";
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000627D1 File Offset: 0x000609D1
		TextObject IFriendListService.GetServiceLocalizedName()
		{
			return new TextObject("{=j4F7tTzy}Clan", null);
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x000627DE File Offset: 0x000609DE
		FriendListServiceType IFriendListService.GetFriendListServiceType()
		{
			return FriendListServiceType.Clan;
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x000627E1 File Offset: 0x000609E1
		IEnumerable<PlayerId> IFriendListService.GetAllFriends()
		{
			return this._clanPlayerInfos.Keys;
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001CDA RID: 7386 RVA: 0x000627F0 File Offset: 0x000609F0
		// (remove) Token: 0x06001CDB RID: 7387 RVA: 0x00062828 File Offset: 0x00060A28
		public event Action<PlayerId> OnUserStatusChanged;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001CDC RID: 7388 RVA: 0x00062860 File Offset: 0x00060A60
		// (remove) Token: 0x06001CDD RID: 7389 RVA: 0x00062898 File Offset: 0x00060A98
		public event Action<PlayerId> OnFriendRemoved;

		// Token: 0x06001CDE RID: 7390 RVA: 0x000628D0 File Offset: 0x00060AD0
		async Task<bool> IFriendListService.GetUserOnlineStatus(PlayerId providedId)
		{
			bool result = false;
			ClanPlayerInfo clanPlayerInfo;
			this._clanPlayerInfos.TryGetValue(providedId, out clanPlayerInfo);
			if (clanPlayerInfo != null)
			{
				result = (clanPlayerInfo.State == AnotherPlayerState.InMultiplayerGame || clanPlayerInfo.State == AnotherPlayerState.AtLobby || clanPlayerInfo.State == AnotherPlayerState.InParty);
			}
			return await Task.FromResult<bool>(result);
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x00062920 File Offset: 0x00060B20
		async Task<bool> IFriendListService.IsPlayingThisGame(PlayerId providedId)
		{
			return await((IFriendListService)this).GetUserOnlineStatus(providedId);
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x00062970 File Offset: 0x00060B70
		async Task<string> IFriendListService.GetUserName(PlayerId providedId)
		{
			ClanPlayerInfo clanPlayerInfo;
			this._clanPlayerInfos.TryGetValue(providedId, out clanPlayerInfo);
			return await Task.FromResult<string>((clanPlayerInfo != null) ? clanPlayerInfo.PlayerName : null);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x000629C0 File Offset: 0x00060BC0
		public async Task<PlayerId> GetUserWithName(string name)
		{
			ClanPlayerInfo clanPlayerInfo = this._clanPlayerInfos.Values.FirstOrDefaultQ((ClanPlayerInfo playerInfo) => playerInfo.PlayerName == name);
			return await Task.FromResult<PlayerId>((clanPlayerInfo != null) ? clanPlayerInfo.PlayerId : PlayerId.Empty);
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06001CE2 RID: 7394 RVA: 0x00062A10 File Offset: 0x00060C10
		// (remove) Token: 0x06001CE3 RID: 7395 RVA: 0x00062A48 File Offset: 0x00060C48
		public event Action OnFriendListChanged;

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00062A7D File Offset: 0x00060C7D
		public IEnumerable<PlayerId> GetPendingRequests()
		{
			return null;
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x00062A80 File Offset: 0x00060C80
		public IEnumerable<PlayerId> GetReceivedRequests()
		{
			return null;
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x00062A84 File Offset: 0x00060C84
		private void Dummy()
		{
			if (this.OnUserStatusChanged != null)
			{
				this.OnUserStatusChanged(default(PlayerId));
			}
			if (this.OnFriendRemoved != null)
			{
				this.OnFriendRemoved(default(PlayerId));
			}
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00062ACC File Offset: 0x00060CCC
		public void OnClanInfoChanged(List<ClanPlayerInfo> playerInfosInClan)
		{
			this._clanPlayerInfos.Clear();
			if (playerInfosInClan != null)
			{
				foreach (ClanPlayerInfo clanPlayerInfo in playerInfosInClan)
				{
					this._clanPlayerInfos.Add(clanPlayerInfo.PlayerId, clanPlayerInfo);
				}
			}
			Action onFriendListChanged = this.OnFriendListChanged;
			if (onFriendListChanged == null)
			{
				return;
			}
			onFriendListChanged();
		}

		// Token: 0x040009D8 RID: 2520
		public const string CodeName = "ClanFriends";

		// Token: 0x040009D9 RID: 2521
		private readonly Dictionary<PlayerId, ClanPlayerInfo> _clanPlayerInfos;
	}
}
