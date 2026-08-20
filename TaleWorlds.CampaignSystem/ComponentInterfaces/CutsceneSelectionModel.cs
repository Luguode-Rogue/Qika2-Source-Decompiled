using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001FF RID: 511
	public abstract class CutsceneSelectionModel : MBGameModel<CutsceneSelectionModel>
	{
		// Token: 0x06001FF7 RID: 8183
		public abstract SceneNotificationData GetKingdomDestroyedSceneNotification(Kingdom kingdom);
	}
}
