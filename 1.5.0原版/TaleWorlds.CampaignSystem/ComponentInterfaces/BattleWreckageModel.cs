using System;
using TaleWorlds.CampaignSystem.BattleWreckages;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200020C RID: 524
	public abstract class BattleWreckageModel : MBGameModel<BattleWreckageModel>
	{
		// Token: 0x06002059 RID: 8281
		public abstract bool CanPlayerInteractWithWreckage(out TextObject explanation);

		// Token: 0x0600205A RID: 8282
		public abstract int GetMaxWreckageCountForMapEventType(MapEvent mapEvent);

		// Token: 0x0600205B RID: 8283
		public abstract BattleWreckage.WreckageType GetWreckageTypeForMapEvent(MapEvent mapEvent);

		// Token: 0x0600205C RID: 8284
		public abstract int GetWreckageCreationBattleSizeThreshold(MapEvent mapEvent);
	}
}
