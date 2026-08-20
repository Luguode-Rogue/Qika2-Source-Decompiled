using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer
{
	// Token: 0x02000036 RID: 54
	[OverrideView(typeof(MissionAgentLockVisualizerView))]
	public class MissionGauntletAgentLockVisualizerView : MissionBattleUIBaseView
	{
		// Token: 0x0600026D RID: 621 RVA: 0x0000E434 File Offset: 0x0000C634
		protected override void OnCreateView()
		{
			this._missionMainAgentController = base.Mission.GetMissionBehavior<MissionMainAgentController>();
			this._missionMainAgentController.OnLockedAgentChanged += this.OnLockedAgentChanged;
			this._missionMainAgentController.OnPotentialLockedAgentChanged += this.OnPotentialLockedAgentChanged;
			this._dataSource = new MissionAgentLockVisualizerVM();
			this._layer = new GauntletLayer("MissionAgentLockVisualizer", 10, false);
			this._layer.LoadMovie("AgentLockTargets", this._dataSource);
			base.MissionScreen.AddLayer(this._layer);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000E4C6 File Offset: 0x0000C6C6
		protected override void OnDestroyView()
		{
			base.MissionScreen.RemoveLayer(this._layer);
			this._dataSource.OnFinalize();
			this._dataSource = null;
			this._layer = null;
			this._missionMainAgentController = null;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000E4F9 File Offset: 0x0000C6F9
		protected override void OnSuspendView()
		{
			if (this._layer != null)
			{
				ScreenManager.SetSuspendLayer(this._layer, true);
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000E50F File Offset: 0x0000C70F
		protected override void OnResumeView()
		{
			if (this._layer != null)
			{
				ScreenManager.SetSuspendLayer(this._layer, false);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000E525 File Offset: 0x0000C725
		private void OnPotentialLockedAgentChanged(Agent newPotentialAgent)
		{
			MissionAgentLockVisualizerVM dataSource = this._dataSource;
			if (dataSource != null && dataSource.IsEnabled)
			{
				this._dataSource.OnPossibleLockAgentChange(this._latestPotentialLockedAgent, newPotentialAgent);
				this._latestPotentialLockedAgent = newPotentialAgent;
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000E554 File Offset: 0x0000C754
		private void OnLockedAgentChanged(Agent newAgent)
		{
			MissionAgentLockVisualizerVM dataSource = this._dataSource;
			if (dataSource != null && dataSource.IsEnabled)
			{
				this._dataSource.OnActiveLockAgentChange(this._latestLockedAgent, newAgent);
				this._latestLockedAgent = newAgent;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000E584 File Offset: 0x0000C784
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (base.IsViewCreated && this._dataSource != null)
			{
				this._dataSource.IsEnabled = this.IsMainAgentAvailable();
				if (this._dataSource.IsEnabled)
				{
					for (int i = 0; i < this._dataSource.AllTrackedAgents.Count; i++)
					{
						MissionAgentLockItemVM missionAgentLockItemVM = this._dataSource.AllTrackedAgents[i];
						float a = 0f;
						float b = 0f;
						float num = 0f;
						MBWindowManager.WorldToScreenInsideUsableArea(base.MissionScreen.CombatCamera, missionAgentLockItemVM.TrackedAgent.GetChestGlobalPosition(), ref a, ref b, ref num);
						missionAgentLockItemVM.Position = new Vec2(a, b);
					}
				}
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000E63B File Offset: 0x0000C83B
		private bool IsMainAgentAvailable()
		{
			Agent main = Agent.Main;
			return main != null && main.IsActive();
		}

		// Token: 0x04000142 RID: 322
		private GauntletLayer _layer;

		// Token: 0x04000143 RID: 323
		private MissionAgentLockVisualizerVM _dataSource;

		// Token: 0x04000144 RID: 324
		private MissionMainAgentController _missionMainAgentController;

		// Token: 0x04000145 RID: 325
		private Agent _latestLockedAgent;

		// Token: 0x04000146 RID: 326
		private Agent _latestPotentialLockedAgent;
	}
}
