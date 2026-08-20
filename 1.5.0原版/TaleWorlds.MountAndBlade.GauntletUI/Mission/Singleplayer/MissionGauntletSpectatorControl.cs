using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD;

namespace TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer
{
	// Token: 0x02000040 RID: 64
	[OverrideView(typeof(MissionSpectatorControlView))]
	public class MissionGauntletSpectatorControl : MissionView
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x000117D8 File Offset: 0x0000F9D8
		public override void EarlyStart()
		{
			base.EarlyStart();
			this.ViewOrderPriority = 14;
			this._dataSource = new MissionSpectatorControlVM(base.Mission);
			this._dataSource.SetPrevCharacterInputKey(HotKeyManager.GetCategory("CombatHotKeyCategory").GetGameKey(10));
			this._dataSource.SetNextCharacterInputKey(HotKeyManager.GetCategory("CombatHotKeyCategory").GetGameKey(9));
			this._dataSource.SetTakeControlInputKey(HotKeyManager.GetCategory("CombatHotKeyCategory").GetGameKey(16));
			this._gauntletLayer = new GauntletLayer("MissionSpectatorControl", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("SpectatorControl", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
			base.MissionScreen.OnSpectateAgentFocusIn += this._dataSource.OnSpectatedAgentFocusIn;
			base.MissionScreen.OnSpectateAgentFocusOut += this._dataSource.OnSpectatedAgentFocusOut;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000118D0 File Offset: 0x0000FAD0
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._dataSource != null)
			{
				Mission.SpectatorData spectatingData = base.MissionScreen.GetSpectatingData(base.MissionScreen.CombatCamera.Frame.origin);
				bool flag = spectatingData.CameraType == SpectatorCameraTypes.LockToMainPlayer || spectatingData.CameraType == SpectatorCameraTypes.LockToPosition;
				MissionSpectatorControlVM dataSource = this._dataSource;
				bool isEnabled;
				if ((!flag && base.Mission.Mode != MissionMode.Deployment) || (base.MissionScreen.IsCheatGhostMode && !base.Mission.IsOrderMenuOpen))
				{
					MissionMultiplayerGameModeBaseClient missionBehavior = base.Mission.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>();
					if ((missionBehavior == null || missionBehavior.IsRoundInProgress) && !base.MissionScreen.LockCameraMovement)
					{
						isEnabled = (base.MissionScreen.CustomCamera == null);
						goto IL_B6;
					}
				}
				isEnabled = false;
				IL_B6:
				dataSource.IsEnabled = isEnabled;
				bool flag2 = base.Mission.PlayerTeam != null && base.Mission.MainAgent == null;
				this._dataSource.SetMainAgentStatus(flag2);
				this._dataSource.IsTakeControlRelevant = (flag2 && base.Mission.CanPlayerTakeControlOfAnotherAgentWhenDead);
				this._dataSource.IsTakeControlEnabled = (base.MissionScreen.LastFollowedAgent != null && base.Mission.CanTakeControlOfAgent(base.MissionScreen.LastFollowedAgent));
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00011A10 File Offset: 0x0000FC10
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			base.MissionScreen.OnSpectateAgentFocusIn -= this._dataSource.OnSpectatedAgentFocusIn;
			base.MissionScreen.OnSpectateAgentFocusOut -= this._dataSource.OnSpectatedAgentFocusOut;
			this._dataSource.OnFinalize();
		}

		// Token: 0x04000181 RID: 385
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000182 RID: 386
		private MissionSpectatorControlVM _dataSource;
	}
}
