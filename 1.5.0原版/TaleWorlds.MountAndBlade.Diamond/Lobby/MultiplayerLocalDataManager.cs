using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby
{
	// Token: 0x02000170 RID: 368
	public class MultiplayerLocalDataManager
	{
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x00010511 File Offset: 0x0000E711
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x00010518 File Offset: 0x0000E718
		public static MultiplayerLocalDataManager Instance { get; private set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x00010520 File Offset: 0x0000E720
		// (set) Token: 0x06000A27 RID: 2599 RVA: 0x00010528 File Offset: 0x0000E728
		public TauntSlotDataContainer TauntSlotData { get; private set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x00010531 File Offset: 0x0000E731
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x00010539 File Offset: 0x0000E739
		public MatchHistoryDataContainer MatchHistory { get; private set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00010542 File Offset: 0x0000E742
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x0001054A File Offset: 0x0000E74A
		public FavoriteServerDataContainer FavoriteServers { get; private set; }

		// Token: 0x06000A2C RID: 2604 RVA: 0x00010553 File Offset: 0x0000E753
		private MultiplayerLocalDataManager()
		{
			this.TauntSlotData = new TauntSlotDataContainer();
			this.MatchHistory = new MatchHistoryDataContainer();
			this.FavoriteServers = new FavoriteServerDataContainer();
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0001057C File Offset: 0x0000E77C
		public static void InitializeManager()
		{
			if (MultiplayerLocalDataManager.Instance != null)
			{
				Debug.FailedAssert("Multiplayer local data manager is already initialized", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "InitializeManager", 34);
				return;
			}
			MultiplayerLocalDataManager.Instance = new MultiplayerLocalDataManager();
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000105A6 File Offset: 0x0000E7A6
		public static void FinalizeManager()
		{
			if (MultiplayerLocalDataManager.Instance == null)
			{
				Debug.FailedAssert("Multiplayer local data manager is not initialized", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "FinalizeManager", 45);
				return;
			}
			MultiplayerLocalDataManager.Instance.WaitForAsyncOperations();
			MultiplayerLocalDataManager.Instance = null;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x000105D8 File Offset: 0x0000E7D8
		public async void Tick(float dt)
		{
			if (!this._isBusy)
			{
				this._isBusy = true;
				await this.TauntSlotData.Tick(dt);
				await this.MatchHistory.Tick(dt);
				await this.FavoriteServers.Tick(dt);
				this._isBusy = false;
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00010619 File Offset: 0x0000E819
		private void WaitForAsyncOperations()
		{
			while (this._isBusy)
			{
			}
		}

		// Token: 0x04000511 RID: 1297
		internal const float FileUpdateIntervalInSeconds = 2f;

		// Token: 0x04000515 RID: 1301
		private bool _isBusy;
	}
}
