using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI;
using TaleWorlds.MountAndBlade.Multiplayer.View.MissionViews;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.Order;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace TaleWorlds.MountAndBlade.Multiplayer.GauntletUI.Mission
{
	// Token: 0x02000016 RID: 22
	[OverrideView(typeof(MultiplayerMissionOrderUIHandler))]
	public class MissionGauntletMultiplayerOrderUIHandler : GauntletOrderUIHandler
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000632A File Offset: 0x0000452A
		public override bool IsDeployment
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000632D File Offset: 0x0000452D
		public override bool IsSiegeDeployment
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006330 File Offset: 0x00004530
		public override bool IsValidForTick
		{
			get
			{
				return this._shouldTick && (!base.MissionScreen.IsRadialMenuActive || this._dataSource.IsToggleOrderShown) && !GameStateManager.Current.ActiveStateDisabledByUser;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006363 File Offset: 0x00004563
		public MissionGauntletMultiplayerOrderUIHandler()
		{
			this.ViewOrderPriority = 19;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006373 File Offset: 0x00004573
		public override bool IsReady()
		{
			return true;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006378 File Offset: 0x00004578
		public override void AfterStart()
		{
			base.AfterStart();
			int num;
			MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.NumberOfBotsPerFormation, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out num);
			this._shouldTick = (num > 0);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000063AC File Offset: 0x000045AC
		public override void OnMissionScreenTick(float dt)
		{
			if (this.IsValidForTick)
			{
				if (!this._isInitialized)
				{
					Team team = GameNetwork.IsMyPeerReady ? GameNetwork.MyPeer.GetComponent<MissionPeer>().Team : null;
					if (team != null && (team == base.Mission.AttackerTeam || team == base.Mission.DefenderTeam))
					{
						this.InitializeInADisgustingManner();
					}
				}
				if (!this._isValid)
				{
					Team team2 = GameNetwork.IsMyPeerReady ? GameNetwork.MyPeer.GetComponent<MissionPeer>().Team : null;
					if (team2 != null && (team2 == base.Mission.AttackerTeam || team2 == base.Mission.DefenderTeam))
					{
						this.ValidateInADisgustingManner();
					}
					return;
				}
				if (this._shouldInitializeFormationInfo)
				{
					Team team3 = GameNetwork.IsMyPeerReady ? GameNetwork.MyPeer.GetComponent<MissionPeer>().Team : null;
					if (this._dataSource != null && team3 != null)
					{
						this._dataSource.AfterInitialize();
						this._shouldInitializeFormationInfo = false;
					}
				}
			}
			base.OnMissionScreenTick(dt);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000649C File Offset: 0x0000469C
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			base.MissionScreen.SceneLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("MissionOrderHotkeyCategory"));
			this._siegeDeploymentHandler = null;
			ManagedOptions.OnManagedOptionChanged = (ManagedOptions.OnManagedOptionChangedDelegate)Delegate.Combine(ManagedOptions.OnManagedOptionChanged, new ManagedOptions.OnManagedOptionChangedDelegate(this.OnManagedOptionChanged));
			MissionMultiplayerGameModeBaseClient missionBehavior = base.Mission.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>();
			this._roundComponent = ((missionBehavior != null) ? missionBehavior.RoundComponent : null);
			if (this._roundComponent != null)
			{
				this._roundComponent.OnRoundStarted += this.OnRoundStarted;
				this._roundComponent.OnPreparationEnded += this.OnPreparationEnded;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006548 File Offset: 0x00004748
		private void OnRoundStarted()
		{
			MissionOrderVM dataSource = this._dataSource;
			if (dataSource == null)
			{
				return;
			}
			dataSource.AfterInitialize();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000655A File Offset: 0x0000475A
		private void OnPreparationEnded()
		{
			this._shouldInitializeFormationInfo = true;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006564 File Offset: 0x00004764
		private void OnManagedOptionChanged(ManagedOptions.ManagedOptionsType changedManagedOptionsType)
		{
			if (changedManagedOptionsType == ManagedOptions.ManagedOptionsType.OrderType)
			{
				if (this._gauntletLayer != null && this._movie != null)
				{
					this._gauntletLayer.ReleaseMovie(this._movie);
					string movieName = (BannerlordConfig.OrderType == 0) ? this._barOrderMovieName : this._radialOrderMovieName;
					this._movie = this._gauntletLayer.LoadMovie(movieName, this._dataSource);
					return;
				}
			}
			else if (changedManagedOptionsType == ManagedOptions.ManagedOptionsType.OrderLayoutType)
			{
				MissionOrderVM dataSource = this._dataSource;
				if (dataSource == null)
				{
					return;
				}
				dataSource.OnOrderLayoutTypeChanged();
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000065DC File Offset: 0x000047DC
		public override void OnMissionScreenFinalize()
		{
			this.Clear();
			this._orderTroopPlacer = null;
			MissionPeer.OnTeamChanged -= this.TeamChange;
			ManagedOptions.OnManagedOptionChanged = (ManagedOptions.OnManagedOptionChangedDelegate)Delegate.Remove(ManagedOptions.OnManagedOptionChanged, new ManagedOptions.OnManagedOptionChangedDelegate(this.OnManagedOptionChanged));
			if (this._formationTargetHandler != null)
			{
				this._formationTargetHandler.OnFormationFocused -= this.OnFormationFocused;
				this._formationTargetHandler = null;
			}
			if (this._roundComponent != null)
			{
				this._roundComponent.OnRoundStarted -= this.OnRoundStarted;
				this._roundComponent.OnPreparationEnded -= this.OnPreparationEnded;
			}
			base.OnMissionScreenFinalize();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006689 File Offset: 0x00004889
		protected override void OnTransferFinished()
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000668C File Offset: 0x0000488C
		protected override void SetLayerEnabled(bool isEnabled)
		{
			if (isEnabled)
			{
				this._orderTroopPlacer.SuspendTroopPlacer = false;
				base.MissionScreen.SetOrderFlagVisibility(true);
				Game.Current.EventManager.TriggerEvent<MissionPlayerToggledOrderViewEvent>(new MissionPlayerToggledOrderViewEvent(true));
				return;
			}
			this._orderTroopPlacer.SuspendTroopPlacer = true;
			base.MissionScreen.SetOrderFlagVisibility(false);
			base.MissionScreen.UnregisterRadialMenuObject(this);
			Game.Current.EventManager.TriggerEvent<MissionPlayerToggledOrderViewEvent>(new MissionPlayerToggledOrderViewEvent(false));
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006704 File Offset: 0x00004904
		public void InitializeInADisgustingManner()
		{
			if (this._isInitialized)
			{
				Debug.Print("InitializeInADisgustingManner called while already initialized!", 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.FailedAssert("InitializeInADisgustingManner called while already initialized!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.GauntletUI\\Mission\\MissionGauntletMultiplayerOrderUIHandler.cs", "InitializeInADisgustingManner", 194);
			}
			Debug.Print(string.Format("InitializeInADisgustingManner is called. IsValidForTick: {0}", this.IsValidForTick), 0, Debug.DebugColor.White, 17592186044416UL);
			base.AfterStart();
			this._orderTroopPlacer = base.Mission.GetMissionBehavior<OrderTroopPlacer>();
			OrderTroopPlacer orderTroopPlacer = this._orderTroopPlacer;
			if (((orderTroopPlacer != null) ? orderTroopPlacer.OrderFlag : null) == null)
			{
				Debug.FailedAssert("Order troop placer's order flag is null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.GauntletUI\\Mission\\MissionGauntletMultiplayerOrderUIHandler.cs", "InitializeInADisgustingManner", 203);
			}
			base.MissionScreen.OrderFlag = this._orderTroopPlacer.OrderFlag;
			Debug.Print("MissionScreen.OrderFlag has been set (MP)", 0, Debug.DebugColor.White, 17592186044416UL);
			base.MissionScreen.SetOrderFlagVisibility(false);
			this._formationTargetHandler = base.Mission.GetMissionBehavior<MissionFormationTargetSelectionHandler>();
			if (this._formationTargetHandler != null)
			{
				this._formationTargetHandler.OnFormationFocused += this.OnFormationFocused;
			}
			MissionPeer.OnTeamChanged += this.TeamChange;
			this._isInitialized = true;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006832 File Offset: 0x00004A32
		private void OnFormationFocused(MBReadOnlyList<Formation> focusedFormations)
		{
			this._focusedFormationsCache = focusedFormations;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000683C File Offset: 0x00004A3C
		public void ValidateInADisgustingManner()
		{
			this._dataSource = new MissionOrderVM(base.Mission.PlayerTeam.PlayerOrderController, false, true);
			this._dataSource.SetCallbacks(new MissionOrderCallbacks
			{
				ToggleMissionInputs = new Action<bool>(base.ToggleScreenRotation),
				GetVisualOrderExecutionParameters = new MissionOrderCallbacks.GetOrderExecutionParametersDelegate(base.GetVisualOrderExecutionParameters),
				SetSuspendTroopPlacer = new MissionOrderCallbacks.ToggleOrderPositionVisibilityDelegate(this.SetSuspendTroopPlacer),
				OnActivateToggleOrder = new MissionOrderCallbacks.OnToggleActivateOrderStateDelegate(base.OnActivateToggleOrder),
				OnDeactivateToggleOrder = new MissionOrderCallbacks.OnToggleActivateOrderStateDelegate(base.OnDeactivateToggleOrder),
				OnTransferTroopsFinished = new MissionOrderCallbacks.OnTransferTroopsFinishedDelegate(this.OnTransferFinished),
				OnBeforeOrder = new MissionOrderCallbacks.OnBeforeOrderDelegate(base.OnBeforeOrder)
			});
			this._dataSource.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("ToggleEscapeMenu"));
			this._dataSource.TroopController.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
			this._dataSource.TroopController.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
			this._dataSource.TroopController.SetResetInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Reset"));
			GameKeyContext category = HotKeyManager.GetCategory("MissionOrderHotkeyCategory");
			this._dataSource.SetOrderIndexKey(0, category.GetGameKey(69));
			this._dataSource.SetOrderIndexKey(1, category.GetGameKey(70));
			this._dataSource.SetOrderIndexKey(2, category.GetGameKey(71));
			this._dataSource.SetOrderIndexKey(3, category.GetGameKey(72));
			this._dataSource.SetOrderIndexKey(4, category.GetGameKey(73));
			this._dataSource.SetOrderIndexKey(5, category.GetGameKey(74));
			this._dataSource.SetOrderIndexKey(6, category.GetGameKey(75));
			this._dataSource.SetOrderIndexKey(7, category.GetGameKey(76));
			this._dataSource.SetOrderIndexKey(8, category.GetGameKey(77));
			this._dataSource.SetReturnKey(category.GetGameKey(77));
			this._gauntletLayer = new GauntletLayer("MultiplayerOrder", this.ViewOrderPriority, false);
			this._spriteCategory = UIResourceManager.LoadSpriteCategory("ui_order");
			string movieName = (BannerlordConfig.OrderType == 0) ? this._barOrderMovieName : this._radialOrderMovieName;
			this._movie = this._gauntletLayer.LoadMovie(movieName, this._dataSource);
			this._dataSource.InputRestrictions = this._gauntletLayer.InputRestrictions;
			base.MissionScreen.AddLayer(this._gauntletLayer);
			this._dataSource.AfterInitialize();
			this._isValid = true;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006AEC File Offset: 0x00004CEC
		private void Clear()
		{
			if (this._gauntletLayer != null)
			{
				base.MissionScreen.RemoveLayer(this._gauntletLayer);
			}
			if (this._dataSource != null)
			{
				this._dataSource.OnFinalize();
			}
			this._gauntletLayer = null;
			this._dataSource = null;
			this._movie = null;
			if (this._isValid)
			{
				this._spriteCategory.Unload();
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006B4D File Offset: 0x00004D4D
		private void TeamChange(NetworkCommunicator peer, Team previousTeam, Team newTeam)
		{
			if (peer.IsMine)
			{
				this.Clear();
				this._isValid = false;
			}
		}

		// Token: 0x04000068 RID: 104
		private IRoundComponent _roundComponent;

		// Token: 0x04000069 RID: 105
		private bool _isValid;

		// Token: 0x0400006A RID: 106
		private bool _shouldTick;

		// Token: 0x0400006B RID: 107
		private bool _shouldInitializeFormationInfo;
	}
}
