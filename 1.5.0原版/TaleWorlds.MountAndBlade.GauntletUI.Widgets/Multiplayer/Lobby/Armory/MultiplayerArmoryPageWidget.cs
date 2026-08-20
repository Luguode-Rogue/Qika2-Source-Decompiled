using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.GamepadNavigation;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000B6 RID: 182
	public class MultiplayerArmoryPageWidget : Widget
	{
		// Token: 0x06000984 RID: 2436 RVA: 0x0001AE11 File Offset: 0x00019011
		public MultiplayerArmoryPageWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0001AE1C File Offset: 0x0001901C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.IsTauntAssignmentActive && !Input.IsGamepadActive)
			{
				Widget latestMouseUpWidget = base.EventManager.LatestMouseUpWidget;
				Widget latestMouseDownWidget = base.EventManager.LatestMouseDownWidget;
				if (latestMouseUpWidget != null && latestMouseUpWidget == latestMouseDownWidget && !this.IsWidgetUsedForTauntSelection(latestMouseUpWidget))
				{
					base.EventFired("ReleaseTauntSelections", Array.Empty<object>());
				}
			}
			if (this.TauntSlotsContainer != null && this.TauntCircleActionSelector != null)
			{
				this.TauntCircleActionSelector.IsCircularInputEnabled = (this.IsTauntControlsOpen && this.TauntSlotsContainer.IsPointInsideMeasuredArea(base.EventManager.MousePosition));
			}
			if (this._cosmeticPanelScrollTarget != null && this._cosmeticsScrollablePanel != null)
			{
				ScrollablePanel.AutoScrollParameters scrollParameters = new ScrollablePanel.AutoScrollParameters(0f, 0f, 0f, 0f, -1f, 0.5f, 0.3f);
				this._cosmeticsScrollablePanel.ScrollToChild(this._cosmeticPanelScrollTarget, scrollParameters);
				this._cosmeticPanelScrollTarget = null;
			}
			this.UpdateTauntControlStates(dt);
			this.AnimateTauntAssignmentStates(dt);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0001AF14 File Offset: 0x00019114
		private bool IsWidgetUsedForTauntSelection(Widget widget)
		{
			CircleActionSelectorWidget tauntCircleActionSelector = this.TauntCircleActionSelector;
			MultiplayerLobbyArmoryCosmeticItemButtonWidget multiplayerLobbyArmoryCosmeticItemButtonWidget;
			return (tauntCircleActionSelector != null && tauntCircleActionSelector.CheckIsMyChildRecursive(widget)) || ((multiplayerLobbyArmoryCosmeticItemButtonWidget = (widget as MultiplayerLobbyArmoryCosmeticItemButtonWidget)) != null && multiplayerLobbyArmoryCosmeticItemButtonWidget.IsSelected);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0001AF4D File Offset: 0x0001914D
		private void RegisterForStateUpdate()
		{
			this._isTauntStateDirty = true;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0001AF58 File Offset: 0x00019158
		private void UpdateTauntControlStates(float dt)
		{
			if (this._isTauntStateDirty)
			{
				string state = this.IsTauntControlsOpen ? "TauntEnabled" : "Default";
				if (this.TauntCircleActionSelector != null)
				{
					this.TauntCircleActionSelector.AnimateDistanceFromCenterTo((float)(this.IsTauntControlsOpen ? this.TauntEnabledRadialDistance : this.TauntDisabledRadialDistance), this.TauntStateAnimationDuration);
					this.TauntCircleActionSelector.IsEnabled = this.IsTauntControlsOpen;
					this.TauntCircleActionSelector.SetGlobalAlphaRecursively(this.IsTauntControlsOpen ? 1f : 0.6f);
				}
				Widget tauntSlotsContainer = this.TauntSlotsContainer;
				if (tauntSlotsContainer != null)
				{
					tauntSlotsContainer.SetState(state);
				}
				Widget manageTauntsButton = this.ManageTauntsButton;
				if (manageTauntsButton != null)
				{
					manageTauntsButton.SetState(state);
				}
				Widget leftSideParent = this.LeftSideParent;
				if (leftSideParent != null)
				{
					leftSideParent.SetState(state);
				}
				Widget gameModesDropdownParent = this.GameModesDropdownParent;
				if (gameModesDropdownParent != null)
				{
					gameModesDropdownParent.SetState(state);
				}
				Widget heroPreviewParent = this.HeroPreviewParent;
				if (heroPreviewParent != null)
				{
					heroPreviewParent.SetState(state);
				}
				if (this.RightPanelTabControl != null && this.IsTauntControlsOpen)
				{
					this.RightPanelTabControl.SelectedIndex = 1;
				}
				this._isTauntStateDirty = false;
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0001B064 File Offset: 0x00019264
		private void OnTauntAssignmentStateChanged(bool isTauntAssignmentActive)
		{
			this._tauntAssignmentStateTimer = 0f;
			if (isTauntAssignmentActive && this.TauntCircleActionSelector != null)
			{
				if (this.TauntCircleActionSelector.GetFirstInChildrenRecursive(delegate(Widget c)
				{
					ButtonWidget buttonWidget = c as ButtonWidget;
					return buttonWidget != null && buttonWidget.IsSelected;
				}) != null)
				{
					if (this._cosmeticsScrollablePanel == null)
					{
						this._cosmeticsScrollablePanel = (this.RightPanelTabControl.GetFirstInChildrenRecursive((Widget c) => c is ScrollablePanel) as ScrollablePanel);
					}
					if (this._cosmeticsScrollablePanel != null)
					{
						Widget firstInChildrenRecursive = this._cosmeticsScrollablePanel.GetFirstInChildrenRecursive(delegate(Widget c)
						{
							MultiplayerLobbyArmoryCosmeticItemButtonWidget multiplayerLobbyArmoryCosmeticItemButtonWidget;
							return (multiplayerLobbyArmoryCosmeticItemButtonWidget = (c as MultiplayerLobbyArmoryCosmeticItemButtonWidget)) != null && multiplayerLobbyArmoryCosmeticItemButtonWidget.IsSelectable;
						});
						if (firstInChildrenRecursive != null)
						{
							this._cosmeticPanelScrollTarget = firstInChildrenRecursive;
						}
					}
				}
			}
			if (Input.IsGamepadActive && isTauntAssignmentActive)
			{
				GauntletGamepadNavigationManager.Instance.TryNavigateTo(this.ManageTauntsButton);
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0001B150 File Offset: 0x00019350
		private void AnimateTauntAssignmentStates(float dt)
		{
			float num;
			if (this._tauntAssignmentStateTimer < this.TauntStateAnimationDuration)
			{
				float amount = this._tauntAssignmentStateTimer / this.TauntStateAnimationDuration;
				float valueFrom = this.IsTauntAssignmentActive ? 0f : this.TauntAssignmentOverlayAlpha;
				float valueTo = this.IsTauntAssignmentActive ? this.TauntAssignmentOverlayAlpha : 0f;
				num = MathF.Lerp(valueFrom, valueTo, amount, 1E-05f);
				this._tauntAssignmentStateTimer += dt;
			}
			else
			{
				num = (this.IsTauntAssignmentActive ? this.TauntAssignmentOverlayAlpha : 0f);
			}
			if (this.TauntAssignmentOverlay != null)
			{
				this.TauntAssignmentOverlay.IsVisible = (num != 0f);
				this.TauntAssignmentOverlay.SetGlobalAlphaRecursively(num);
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0001B201 File Offset: 0x00019401
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x0001B209 File Offset: 0x00019409
		public bool IsTauntAssignmentActive
		{
			get
			{
				return this._isTauntAssignmentActive;
			}
			set
			{
				if (value != this._isTauntAssignmentActive)
				{
					this._isTauntAssignmentActive = value;
					base.OnPropertyChanged(value, "IsTauntAssignmentActive");
					this.OnTauntAssignmentStateChanged(value);
				}
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0001B22E File Offset: 0x0001942E
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x0001B236 File Offset: 0x00019436
		public bool IsTauntControlsOpen
		{
			get
			{
				return this._isTauntControlsOpen;
			}
			set
			{
				if (value != this._isTauntControlsOpen)
				{
					this._isTauntControlsOpen = value;
					base.OnPropertyChanged(value, "IsTauntControlsOpen");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0001B25A File Offset: 0x0001945A
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x0001B262 File Offset: 0x00019462
		public int TauntEnabledRadialDistance
		{
			get
			{
				return this._tauntEnabledRadialDistance;
			}
			set
			{
				if (value != this._tauntEnabledRadialDistance)
				{
					this._tauntEnabledRadialDistance = value;
					base.OnPropertyChanged(value, "TauntEnabledRadialDistance");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x0001B286 File Offset: 0x00019486
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x0001B28E File Offset: 0x0001948E
		public int TauntDisabledRadialDistance
		{
			get
			{
				return this._tauntDisabledRadialDistance;
			}
			set
			{
				if (value != this._tauntDisabledRadialDistance)
				{
					this._tauntDisabledRadialDistance = value;
					base.OnPropertyChanged(value, "TauntDisabledRadialDistance");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0001B2B2 File Offset: 0x000194B2
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x0001B2BA File Offset: 0x000194BA
		public float TauntStateAnimationDuration
		{
			get
			{
				return this._tauntStateAnimationDuration;
			}
			set
			{
				if (value != this._tauntStateAnimationDuration)
				{
					this._tauntStateAnimationDuration = value;
					base.OnPropertyChanged(value, "TauntStateAnimationDuration");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0001B2DE File Offset: 0x000194DE
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0001B2E6 File Offset: 0x000194E6
		public float TauntAssignmentOverlayAlpha
		{
			get
			{
				return this._tauntAssignmentOverlayAlpha;
			}
			set
			{
				if (value != this._tauntAssignmentOverlayAlpha)
				{
					this._tauntAssignmentOverlayAlpha = value;
					base.OnPropertyChanged(value, "TauntAssignmentOverlayAlpha");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0001B30A File Offset: 0x0001950A
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0001B312 File Offset: 0x00019512
		public Widget LeftSideParent
		{
			get
			{
				return this._leftSideParent;
			}
			set
			{
				if (value != this._leftSideParent)
				{
					this._leftSideParent = value;
					base.OnPropertyChanged<Widget>(value, "LeftSideParent");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0001B336 File Offset: 0x00019536
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x0001B33E File Offset: 0x0001953E
		public Widget GameModesDropdownParent
		{
			get
			{
				return this._gameModesDropdownParent;
			}
			set
			{
				if (value != this._gameModesDropdownParent)
				{
					this._gameModesDropdownParent = value;
					base.OnPropertyChanged<Widget>(value, "GameModesDropdownParent");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0001B362 File Offset: 0x00019562
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0001B36A File Offset: 0x0001956A
		public Widget HeroPreviewParent
		{
			get
			{
				return this._heroPreviewParent;
			}
			set
			{
				if (value != this._heroPreviewParent)
				{
					this._heroPreviewParent = value;
					base.OnPropertyChanged<Widget>(value, "HeroPreviewParent");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0001B38E File Offset: 0x0001958E
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x0001B396 File Offset: 0x00019596
		public Widget TauntAssignmentOverlay
		{
			get
			{
				return this._tauntAssignmentOverlay;
			}
			set
			{
				if (value != this._tauntAssignmentOverlay)
				{
					this._tauntAssignmentOverlay = value;
					base.OnPropertyChanged<Widget>(value, "TauntAssignmentOverlay");
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0001B3B4 File Offset: 0x000195B4
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x0001B3BC File Offset: 0x000195BC
		public Widget ManageTauntsButton
		{
			get
			{
				return this._manageTauntsButton;
			}
			set
			{
				if (value != this._manageTauntsButton)
				{
					this._manageTauntsButton = value;
					base.OnPropertyChanged<Widget>(value, "ManageTauntsButton");
				}
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0001B3DA File Offset: 0x000195DA
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0001B3E2 File Offset: 0x000195E2
		public Widget TauntSlotsContainer
		{
			get
			{
				return this._tauntSlotsContainer;
			}
			set
			{
				if (value != this._tauntSlotsContainer)
				{
					this._tauntSlotsContainer = value;
					base.OnPropertyChanged<Widget>(value, "TauntSlotsContainer");
				}
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0001B400 File Offset: 0x00019600
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0001B408 File Offset: 0x00019608
		public TabControl RightPanelTabControl
		{
			get
			{
				return this._rightPanelTabControl;
			}
			set
			{
				if (value != this._rightPanelTabControl)
				{
					this._rightPanelTabControl = value;
					base.OnPropertyChanged<TabControl>(value, "RightPanelTabControl");
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0001B42C File Offset: 0x0001962C
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x0001B434 File Offset: 0x00019634
		public CircleActionSelectorWidget TauntCircleActionSelector
		{
			get
			{
				return this._tauntCircleActionSelector;
			}
			set
			{
				if (value != this._tauntCircleActionSelector)
				{
					this._tauntCircleActionSelector = value;
					base.OnPropertyChanged<CircleActionSelectorWidget>(value, "TauntCircleActionSelector");
					if (this._tauntCircleActionSelector != null)
					{
						this._tauntCircleActionSelector.DistanceFromCenterModifier = (float)(this.IsTauntControlsOpen ? this.TauntEnabledRadialDistance : this.TauntDisabledRadialDistance);
					}
					this.RegisterForStateUpdate();
				}
			}
		}

		// Token: 0x04000449 RID: 1097
		private bool _isTauntStateDirty;

		// Token: 0x0400044A RID: 1098
		private float _tauntAssignmentStateTimer;

		// Token: 0x0400044B RID: 1099
		private ScrollablePanel _cosmeticsScrollablePanel;

		// Token: 0x0400044C RID: 1100
		private Widget _cosmeticPanelScrollTarget;

		// Token: 0x0400044D RID: 1101
		private bool _isTauntAssignmentActive;

		// Token: 0x0400044E RID: 1102
		private bool _isTauntControlsOpen;

		// Token: 0x0400044F RID: 1103
		private int _tauntEnabledRadialDistance;

		// Token: 0x04000450 RID: 1104
		private int _tauntDisabledRadialDistance;

		// Token: 0x04000451 RID: 1105
		private float _tauntStateAnimationDuration;

		// Token: 0x04000452 RID: 1106
		private float _tauntAssignmentOverlayAlpha;

		// Token: 0x04000453 RID: 1107
		private Widget _leftSideParent;

		// Token: 0x04000454 RID: 1108
		private Widget _gameModesDropdownParent;

		// Token: 0x04000455 RID: 1109
		private Widget _heroPreviewParent;

		// Token: 0x04000456 RID: 1110
		private Widget _tauntAssignmentOverlay;

		// Token: 0x04000457 RID: 1111
		private Widget _manageTauntsButton;

		// Token: 0x04000458 RID: 1112
		private Widget _tauntSlotsContainer;

		// Token: 0x04000459 RID: 1113
		private TabControl _rightPanelTabControl;

		// Token: 0x0400045A RID: 1114
		private CircleActionSelectorWidget _tauntCircleActionSelector;
	}
}
