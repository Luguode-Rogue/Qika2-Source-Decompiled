using System;
using Helpers;
using NavalDLC.View.GameMenus;
using NavalDLC.ViewModelCollection;
using SandBox.View.Map;
using SandBox.View.Menu;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.View.Map
{
	// Token: 0x02000032 RID: 50
	[GameStateScreen(typeof(MapState))]
	public class NavalMapScreen : MapScreen
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0000935D File Offset: 0x0000755D
		public NavalMapScreen(MapState mapState) : base(mapState)
		{
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00009368 File Offset: 0x00007568
		protected override bool TickNavigationInput(float dt)
		{
			if (base.TickNavigationInput(dt))
			{
				return true;
			}
			if (base.SceneLayer.Input.IsGameKeyPressed(45) && base.NavigationHandler.GetElement("manage_fleet").Permission.IsAuthorized)
			{
				this.OpenManageFleet();
				return true;
			}
			return false;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000093BC File Offset: 0x000075BC
		protected override SPScoreboardVM CreateSimulationScoreboardDatasource(BattleSimulation battleSimulation)
		{
			MapEvent mapEvent = battleSimulation.MapEvent;
			if ((mapEvent != null && mapEvent.IsNavalMapEvent) || MapEventHelper.IsNavalRaid(battleSimulation.MapEvent))
			{
				return NavalScoreboardVM.CreateSimulation(battleSimulation);
			}
			return base.CreateSimulationScoreboardDatasource(battleSimulation);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000093ED File Offset: 0x000075ED
		protected override MenuViewContext CreateMenuViewContext(MenuContext menuContext)
		{
			return new NavalMenuViewContext(this, menuContext);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000093F6 File Offset: 0x000075F6
		private void OpenManageFleet()
		{
			if (Hero.MainHero != null && !Hero.MainHero.IsPrisoner && !Hero.MainHero.IsDead)
			{
				PortStateHelper.OpenAsManageFleet(new MBReadOnlyList<Ship>());
			}
		}
	}
}
