using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.Multiplayer.View.MissionViews;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TaleWorlds.MountAndBlade.Multiplayer.GauntletUI.Mission
{
	// Token: 0x0200000F RID: 15
	[OverrideView(typeof(MultiplayerEndOfBattleUIHandler))]
	public class MissionGauntletEndOfBattle : MissionView
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x000054C4 File Offset: 0x000036C4
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this.ViewOrderPriority = 30;
			this._dataSource = new MultiplayerEndOfBattleVM();
			this._gauntletLayer = new GauntletLayer("MultiplayerEndOfBattle", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("MultiplayerEndOfBattle", this._dataSource);
			this._lobbyComponent = base.Mission.GetMissionBehavior<MissionLobbyComponent>();
			this._lobbyComponent.OnPostMatchEnded += this.OnPostMatchEnded;
			base.MissionScreen.AddLayer(this._gauntletLayer);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005551 File Offset: 0x00003751
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			this._lobbyComponent.OnPostMatchEnded -= this.OnPostMatchEnded;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005570 File Offset: 0x00003770
		private void OnPostMatchEnded()
		{
			this._dataSource.OnBattleEnded();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000557D File Offset: 0x0000377D
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			this._dataSource.OnTick(dt);
		}

		// Token: 0x04000049 RID: 73
		private MultiplayerEndOfBattleVM _dataSource;

		// Token: 0x0400004A RID: 74
		private GauntletLayer _gauntletLayer;

		// Token: 0x0400004B RID: 75
		private MissionLobbyComponent _lobbyComponent;
	}
}
