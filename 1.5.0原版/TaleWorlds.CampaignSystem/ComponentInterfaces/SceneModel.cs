using System;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000207 RID: 519
	public abstract class SceneModel : MBGameModel<SceneModel>
	{
		// Token: 0x06002034 RID: 8244
		public abstract string GetConversationSceneForMapPosition(CampaignVec2 campaignPosition);

		// Token: 0x06002035 RID: 8245
		public abstract string GetBattleSceneForMapPatch(MapPatchData mapPatch, bool isNavalEncounter);
	}
}
