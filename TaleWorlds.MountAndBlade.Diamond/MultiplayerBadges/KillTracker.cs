using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges
{
	// Token: 0x0200016E RID: 366
	public class KillTracker : GameBadgeTracker
	{
		// Token: 0x06000A1C RID: 2588 RVA: 0x00010384 File Offset: 0x0000E584
		public KillTracker(string badgeId, BadgeCondition condition, Dictionary<ValueTuple<PlayerId, string, string>, int> dataDictionary)
		{
			this._badgeId = badgeId;
			this._condition = condition;
			this._dataDictionary = dataDictionary;
			this._faction = null;
			this._troop = null;
			string faction;
			if (condition.Parameters.TryGetValue("faction", out faction))
			{
				this._faction = faction;
			}
			string troop;
			if (condition.Parameters.TryGetValue("troop", out troop))
			{
				this._troop = troop;
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000103F0 File Offset: 0x0000E5F0
		public override void OnKill(KillData killData)
		{
			if (killData.KillerId.IsValid && killData.VictimId.IsValid && !killData.KillerId.Equals(killData.VictimId) && (this._faction == null || this._faction == killData.KillerFaction) && (this._troop == null || this._troop == killData.KillerTroop))
			{
				int num;
				if (!this._dataDictionary.TryGetValue(new ValueTuple<PlayerId, string, string>(killData.KillerId, this._badgeId, this._condition.StringId), out num))
				{
					num = 0;
				}
				this._dataDictionary[new ValueTuple<PlayerId, string, string>(killData.KillerId, this._badgeId, this._condition.StringId)] = num + 1;
			}
		}

		// Token: 0x04000509 RID: 1289
		private readonly string _badgeId;

		// Token: 0x0400050A RID: 1290
		private readonly BadgeCondition _condition;

		// Token: 0x0400050B RID: 1291
		private readonly Dictionary<ValueTuple<PlayerId, string, string>, int> _dataDictionary;

		// Token: 0x0400050C RID: 1292
		private readonly string _faction;

		// Token: 0x0400050D RID: 1293
		private readonly string _troop;
	}
}
