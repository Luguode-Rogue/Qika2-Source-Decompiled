using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer
{
	// Token: 0x0200003D RID: 61
	[OverrideView(typeof(MissionSiegeEngineMarkerView))]
	public class MissionGauntletSiegeEngineMarker : MissionBattleUIBaseView
	{
		// Token: 0x060002CD RID: 717 RVA: 0x00010A14 File Offset: 0x0000EC14
		protected override void OnCreateView()
		{
			this._dataSource = new MissionSiegeEngineMarkerVM(base.Mission, base.MissionScreen.CombatCamera);
			this._gauntletLayer = new GauntletLayer("MissionSiegeEngineMarker", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("SiegeEngineMarker", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
			this._orderHandler = base.Mission.GetMissionBehavior<MissionGauntletSingleplayerOrderUIHandler>();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00010A90 File Offset: 0x0000EC90
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._siegeEngines = new List<SiegeWeapon>();
			using (List<MissionObject>.Enumerator enumerator = base.Mission.ActiveMissionObjects.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SiegeWeapon siegeWeapon;
					if ((siegeWeapon = (enumerator.Current as SiegeWeapon)) != null && siegeWeapon.DestructionComponent != null && siegeWeapon.Side != BattleSideEnum.None)
					{
						this._siegeEngines.Add(siegeWeapon);
					}
				}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00010B18 File Offset: 0x0000ED18
		protected override void OnDestroyView()
		{
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer = null;
			this._dataSource.OnFinalize();
			this._dataSource = null;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00010B44 File Offset: 0x0000ED44
		protected override void OnSuspendView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00010B5A File Offset: 0x0000ED5A
		protected override void OnResumeView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00010B70 File Offset: 0x0000ED70
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (base.IsViewCreated)
			{
				if (!this._dataSource.IsInitialized && this._siegeEngines != null)
				{
					this._dataSource.InitializeWith(this._siegeEngines);
				}
				if (!this._orderHandler.IsDeployment)
				{
					this._dataSource.IsEnabled = base.Input.IsGameKeyDown(5);
				}
				this._dataSource.Tick(dt);
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00010BE2 File Offset: 0x0000EDE2
		public override void OnPhotoModeActivated()
		{
			base.OnPhotoModeActivated();
			if (base.IsViewCreated)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 0f;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010C07 File Offset: 0x0000EE07
		public override void OnPhotoModeDeactivated()
		{
			base.OnPhotoModeDeactivated();
			if (base.IsViewCreated)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 1f;
			}
		}

		// Token: 0x04000179 RID: 377
		private List<SiegeWeapon> _siegeEngines;

		// Token: 0x0400017A RID: 378
		private MissionSiegeEngineMarkerVM _dataSource;

		// Token: 0x0400017B RID: 379
		private GauntletLayer _gauntletLayer;

		// Token: 0x0400017C RID: 380
		private MissionGauntletSingleplayerOrderUIHandler _orderHandler;
	}
}
