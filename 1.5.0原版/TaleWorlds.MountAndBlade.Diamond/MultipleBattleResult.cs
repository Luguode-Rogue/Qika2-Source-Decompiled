using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000FC RID: 252
	[Serializable]
	public class MultipleBattleResult
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00005CD9 File Offset: 0x00003ED9
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00005CE1 File Offset: 0x00003EE1
		public List<BattleResult> BattleResults { get; set; }

		// Token: 0x0600050F RID: 1295 RVA: 0x00005CEA File Offset: 0x00003EEA
		public MultipleBattleResult()
		{
			this.BattleResults = new List<BattleResult>();
			this._currentBattleIndex = -1;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00005D04 File Offset: 0x00003F04
		public void CreateNewBattleResult(string gameType)
		{
			BattleResult battleResult = new BattleResult();
			this.BattleResults.Add(battleResult);
			this._currentBattleIndex++;
			if (this._currentBattleIndex > 0)
			{
				foreach (KeyValuePair<string, BattlePlayerEntry> keyValuePair in this.BattleResults[this._currentBattleIndex - 1].PlayerEntries)
				{
					battleResult.AddOrUpdatePlayerEntry(PlayerId.FromString(keyValuePair.Key), keyValuePair.Value.TeamNo, gameType, Guid.Empty, -1);
				}
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00005DB0 File Offset: 0x00003FB0
		public BattleResult GetCurrentBattleResult()
		{
			return this.BattleResults[this._currentBattleIndex];
		}

		// Token: 0x040001B1 RID: 433
		private int _currentBattleIndex;
	}
}
