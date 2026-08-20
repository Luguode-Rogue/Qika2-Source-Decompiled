using System;
using NavalDLC.ViewModelCollection.Kingdom;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.GauntletUI.KingdomManagement
{
	// Token: 0x02000023 RID: 35
	[GameStateScreen(typeof(KingdomState))]
	public class NavalGauntletKingdomScreen : GauntletKingdomScreen
	{
		// Token: 0x06000105 RID: 261 RVA: 0x0000A43C File Offset: 0x0000863C
		public NavalGauntletKingdomScreen(KingdomState kingdomState) : base(kingdomState)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000A445 File Offset: 0x00008645
		protected override KingdomManagementVM CreateDataSource()
		{
			return new NavalKingdomManagementVM(new Action(base.CloseKingdomScreen), new Action(base.OpenArmyManagement), new Action<Army>(base.ShowArmyOnMap));
		}
	}
}
