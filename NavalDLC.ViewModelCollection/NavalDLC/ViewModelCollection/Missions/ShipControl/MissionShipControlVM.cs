using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.Missions.ShipControl
{
	// Token: 0x0200002C RID: 44
	public class MissionShipControlVM : ViewModel
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x0001381C File Offset: 0x00011A1C
		public MissionShipControlVM()
		{
			this._activeSailState = MissionShipControlVM.SailStateVisual.Invalid;
			this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Invalid;
			this.ShipHitPoints = new MissionHitPointPropertiesVM();
			this.SailHitPoints = new MissionHitPointPropertiesVM();
			this.FireHitPoints = new MissionHitPointPropertiesVM();
			Game.Current.EventManager.RegisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChanged));
			this.RefreshValues();
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00013880 File Offset: 0x00011A80
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CancelText = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
			MissionShipControlVM.ShipControlInputKeyItemVM changeCameraKey = this.ChangeCameraKey;
			if (changeCameraKey != null)
			{
				changeCameraKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM cutLooseKey = this.CutLooseKey;
			if (cutLooseKey != null)
			{
				cutLooseKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleOarsmenKey = this.ToggleOarsmenKey;
			if (toggleOarsmenKey != null)
			{
				toggleOarsmenKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleSailKey = this.ToggleSailKey;
			if (toggleSailKey != null)
			{
				toggleSailKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleBallistaKey = this.ToggleBallistaKey;
			if (toggleBallistaKey != null)
			{
				toggleBallistaKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM attemptBoardingKey = this.AttemptBoardingKey;
			if (attemptBoardingKey != null)
			{
				attemptBoardingKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM stopUsingShipKey = this.StopUsingShipKey;
			if (stopUsingShipKey == null)
			{
				return;
			}
			stopUsingShipKey.RefreshValues();
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00013920 File Offset: 0x00011B20
		public override void OnFinalize()
		{
			base.OnFinalize();
			MissionShipControlVM.ShipControlInputKeyItemVM changeCameraKey = this.ChangeCameraKey;
			if (changeCameraKey != null)
			{
				changeCameraKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM cutLooseKey = this.CutLooseKey;
			if (cutLooseKey != null)
			{
				cutLooseKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleOarsmenKey = this.ToggleOarsmenKey;
			if (toggleOarsmenKey != null)
			{
				toggleOarsmenKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleSailKey = this.ToggleSailKey;
			if (toggleSailKey != null)
			{
				toggleSailKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleBallistaKey = this.ToggleBallistaKey;
			if (toggleBallistaKey != null)
			{
				toggleBallistaKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM attemptBoardingKey = this.AttemptBoardingKey;
			if (attemptBoardingKey != null)
			{
				attemptBoardingKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM stopUsingShipKey = this.StopUsingShipKey;
			if (stopUsingShipKey != null)
			{
				stopUsingShipKey.OnFinalize();
			}
			Game.Current.EventManager.UnregisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChanged));
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000139C8 File Offset: 0x00011BC8
		public void SetTargetedShip(MissionShip ship, float screenX = -5000f, float screenY = -5000f, float screenW = -1f)
		{
			if (ship == null)
			{
				this.HasTargetedShip = false;
				this.IsTargetedShipPlayerTeam = false;
				this.IsTargetedShipPlayerAllyTeam = false;
				this.IsTargetedShipEnemyTeam = false;
				this.TargetedShipPosition = new Vec2(-5000f, -5000f);
				this.TargetedShipWSign = -1;
				return;
			}
			this.HasTargetedShip = true;
			Team team = ship.Team;
			this.IsTargetedShipPlayerTeam = (team != null && team.TeamSide == TeamSideEnum.PlayerTeam);
			Team team2 = ship.Team;
			this.IsTargetedShipPlayerAllyTeam = (team2 != null && team2.TeamSide == TeamSideEnum.PlayerAllyTeam);
			Team team3 = ship.Team;
			this.IsTargetedShipEnemyTeam = (team3 != null && team3.TeamSide == TeamSideEnum.EnemyTeam);
			this.TargetedShipPosition = new Vec2(screenX, screenY);
			this.TargetedShipWSign = ((screenW > 0f) ? 1 : -1);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00013A8C File Offset: 0x00011C8C
		public void SetBoardingTargetShip(MissionShip ship, float screenX = -5000f, float screenY = -5000f, float screenW = -1f)
		{
			if (ship == null)
			{
				this.BoardingTargetShipPosition = new Vec2(-5000f, -5000f);
				this.BoardingTargetShipWSign = -1;
				return;
			}
			this.BoardingTargetShipPosition = new Vec2(screenX, screenY);
			this.BoardingTargetShipWSign = ((screenW > 0f) ? 1 : -1);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00013ADC File Offset: 0x00011CDC
		public void SetSailState(SailInput input)
		{
			MissionShipControlVM.SailStateVisual sailVisual = MissionShipControlVM.GetSailVisual(input);
			if (this._activeSailState == sailVisual)
			{
				return;
			}
			this.SailState = sailVisual.ToString();
			this._activeSailState = sailVisual;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00013B14 File Offset: 0x00011D14
		public void SetOarsmanLevel(int level)
		{
			if (level == (int)this._activeOarsmenState)
			{
				return;
			}
			if (level == 0)
			{
				this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Idle;
			}
			else if (level == 1)
			{
				this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Normal;
			}
			else if (level == 2)
			{
				this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Fast;
			}
			else
			{
				Debug.FailedAssert(string.Format("Invalid oarsman state: {0}", level), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Missions\\ShipControl\\MissionShipControlVM.cs", "SetOarsmanLevel", 157);
			}
			this.OarsmenState = this._activeOarsmenState.ToString();
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00013B8C File Offset: 0x00011D8C
		public void SetSailType(bool hasLateenSail, bool hasSquareSail)
		{
			if (hasLateenSail && hasSquareSail)
			{
				this._activeSailType = MissionShipControlVM.SailTypeVisual.Hybrid;
			}
			else if (hasLateenSail)
			{
				this._activeSailType = MissionShipControlVM.SailTypeVisual.Lateen;
			}
			else
			{
				this._activeSailType = MissionShipControlVM.SailTypeVisual.Square;
			}
			this.SailType = (int)this._activeSailType;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00013BBB File Offset: 0x00011DBB
		private static MissionShipControlVM.SailStateVisual GetSailVisual(SailInput input)
		{
			switch (input)
			{
			case SailInput.Raised:
				return MissionShipControlVM.SailStateVisual.Raised;
			case SailInput.SquareSailsRaised:
				return MissionShipControlVM.SailStateVisual.SquareSailsRaised;
			case SailInput.Full:
				return MissionShipControlVM.SailStateVisual.Full;
			default:
				return MissionShipControlVM.SailStateVisual.Invalid;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00013BD8 File Offset: 0x00011DD8
		private void OnTutorialNotificationElementIDChanged(TutorialNotificationElementChangeEvent obj)
		{
			this.IsSailHighlightActive = (obj.NewNotificationElementID == "SailToggle");
			this.IsOarsmenHighlightActive = (obj.NewNotificationElementID == "OarsmenToggle");
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00013C06 File Offset: 0x00011E06
		public void SetChangeCameraKey(GameKey gameKey)
		{
			this.ChangeCameraKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00013C1A File Offset: 0x00011E1A
		public void SetToggleSailKey(GameKey gameKey)
		{
			this.ToggleSailKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00013C2E File Offset: 0x00011E2E
		public void SetCutLooseKey(GameKey gameKey)
		{
			this.CutLooseKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00013C42 File Offset: 0x00011E42
		public void SetToggleOarsmenKey(GameKey gameKey)
		{
			this.ToggleOarsmenKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00013C56 File Offset: 0x00011E56
		public void SetToggleBallistaKey(GameKey gameKey)
		{
			this.ToggleBallistaKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00013C6A File Offset: 0x00011E6A
		public void SetAttemptBoardingKey(GameKey gameKey)
		{
			this.AttemptBoardingKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00013C7E File Offset: 0x00011E7E
		public void SetStopUsingShipKey(GameKey gameKey)
		{
			this.StopUsingShipKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromGameKey(gameKey, false));
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00013C92 File Offset: 0x00011E92
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00013C9A File Offset: 0x00011E9A
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ChangeCameraKey
		{
			get
			{
				return this._changeCameraKey;
			}
			set
			{
				if (value != this._changeCameraKey)
				{
					this._changeCameraKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ChangeCameraKey");
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00013CB8 File Offset: 0x00011EB8
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00013CC0 File Offset: 0x00011EC0
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ToggleSailKey
		{
			get
			{
				return this._toggleSailKey;
			}
			set
			{
				if (value != this._toggleSailKey)
				{
					this._toggleSailKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ToggleSailKey");
				}
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00013CDE File Offset: 0x00011EDE
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00013CE6 File Offset: 0x00011EE6
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM CutLooseKey
		{
			get
			{
				return this._cutLooseKey;
			}
			set
			{
				if (value != this._cutLooseKey)
				{
					this._cutLooseKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "CutLooseKey");
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00013D04 File Offset: 0x00011F04
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00013D0C File Offset: 0x00011F0C
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ToggleOarsmenKey
		{
			get
			{
				return this._toggleOarsmenKey;
			}
			set
			{
				if (value != this._toggleOarsmenKey)
				{
					this._toggleOarsmenKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ToggleOarsmenKey");
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00013D2A File Offset: 0x00011F2A
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00013D32 File Offset: 0x00011F32
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ToggleBallistaKey
		{
			get
			{
				return this._toggleBallistaKey;
			}
			set
			{
				if (value != this._toggleBallistaKey)
				{
					this._toggleBallistaKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ToggleBallistaKey");
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00013D50 File Offset: 0x00011F50
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00013D58 File Offset: 0x00011F58
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM AttemptBoardingKey
		{
			get
			{
				return this._attemptBoardingKey;
			}
			set
			{
				if (value != this._attemptBoardingKey)
				{
					this._attemptBoardingKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "AttemptBoardingKey");
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00013D76 File Offset: 0x00011F76
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00013D7E File Offset: 0x00011F7E
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM StopUsingShipKey
		{
			get
			{
				return this._stopUsingShipKey;
			}
			set
			{
				if (value != this._stopUsingShipKey)
				{
					this._stopUsingShipKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "StopUsingShipKey");
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00013D9C File Offset: 0x00011F9C
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x00013DA4 File Offset: 0x00011FA4
		[DataSourceProperty]
		public bool IsControllingShip
		{
			get
			{
				return this._isControllingShip;
			}
			set
			{
				if (value != this._isControllingShip)
				{
					this._isControllingShip = value;
					base.OnPropertyChangedWithValue(value, "IsControllingShip");
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00013DC2 File Offset: 0x00011FC2
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00013DCA File Offset: 0x00011FCA
		[DataSourceProperty]
		public bool IsUsingBallistaRemotely
		{
			get
			{
				return this._isUsingBallistaRemotely;
			}
			set
			{
				if (value != this._isUsingBallistaRemotely)
				{
					this._isUsingBallistaRemotely = value;
					base.OnPropertyChangedWithValue(value, "IsUsingBallistaRemotely");
				}
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00013DE8 File Offset: 0x00011FE8
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00013DF0 File Offset: 0x00011FF0
		[DataSourceProperty]
		public bool IsUsingBallistaDirectly
		{
			get
			{
				return this._isUsingBallistaDirectly;
			}
			set
			{
				if (value != this._isUsingBallistaDirectly)
				{
					this._isUsingBallistaDirectly = value;
					base.OnPropertyChangedWithValue(value, "IsUsingBallistaDirectly");
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00013E0E File Offset: 0x0001200E
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00013E16 File Offset: 0x00012016
		[DataSourceProperty]
		public bool HasTargetedShip
		{
			get
			{
				return this._hasTargetedShip;
			}
			set
			{
				if (value != this._hasTargetedShip)
				{
					this._hasTargetedShip = value;
					base.OnPropertyChangedWithValue(value, "HasTargetedShip");
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00013E34 File Offset: 0x00012034
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00013E3C File Offset: 0x0001203C
		[DataSourceProperty]
		public bool IsTargetedShipPlayerTeam
		{
			get
			{
				return this._isTargetedShipPlayerTeam;
			}
			set
			{
				if (value != this._isTargetedShipPlayerTeam)
				{
					this._isTargetedShipPlayerTeam = value;
					base.OnPropertyChangedWithValue(value, "IsTargetedShipPlayerTeam");
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00013E5A File Offset: 0x0001205A
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00013E62 File Offset: 0x00012062
		[DataSourceProperty]
		public bool IsTargetedShipPlayerAllyTeam
		{
			get
			{
				return this._isTargetedShipPlayerAllyTeam;
			}
			set
			{
				if (value != this._isTargetedShipPlayerAllyTeam)
				{
					this._isTargetedShipPlayerAllyTeam = value;
					base.OnPropertyChangedWithValue(value, "IsTargetedShipPlayerAllyTeam");
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00013E80 File Offset: 0x00012080
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00013E88 File Offset: 0x00012088
		[DataSourceProperty]
		public bool IsTargetedShipEnemyTeam
		{
			get
			{
				return this._isTargetedShipEnemyTeam;
			}
			set
			{
				if (value != this._isTargetedShipEnemyTeam)
				{
					this._isTargetedShipEnemyTeam = value;
					base.OnPropertyChangedWithValue(value, "IsTargetedShipEnemyTeam");
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00013EA6 File Offset: 0x000120A6
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00013EAE File Offset: 0x000120AE
		[DataSourceProperty]
		public bool TargetedShipHasAction
		{
			get
			{
				return this._targetedShipHasAction;
			}
			set
			{
				if (value != this._targetedShipHasAction)
				{
					this._targetedShipHasAction = value;
					base.OnPropertyChangedWithValue(value, "TargetedShipHasAction");
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00013ECC File Offset: 0x000120CC
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00013ED4 File Offset: 0x000120D4
		[DataSourceProperty]
		public bool IsSailHighlightActive
		{
			get
			{
				return this._isSailHighlightActive;
			}
			set
			{
				if (value != this._isSailHighlightActive)
				{
					this._isSailHighlightActive = value;
					base.OnPropertyChangedWithValue(value, "IsSailHighlightActive");
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00013EF2 File Offset: 0x000120F2
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00013EFA File Offset: 0x000120FA
		[DataSourceProperty]
		public bool IsOarsmenHighlightActive
		{
			get
			{
				return this._isOarsmenHighlightActive;
			}
			set
			{
				if (value != this._isOarsmenHighlightActive)
				{
					this._isOarsmenHighlightActive = value;
					base.OnPropertyChangedWithValue(value, "IsOarsmenHighlightActive");
				}
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00013F18 File Offset: 0x00012118
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00013F20 File Offset: 0x00012120
		[DataSourceProperty]
		public MissionHitPointPropertiesVM ShipHitPoints
		{
			get
			{
				return this._shipHitPoints;
			}
			set
			{
				if (value != this._shipHitPoints)
				{
					this._shipHitPoints = value;
					base.OnPropertyChangedWithValue<MissionHitPointPropertiesVM>(value, "ShipHitPoints");
				}
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00013F3E File Offset: 0x0001213E
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00013F46 File Offset: 0x00012146
		[DataSourceProperty]
		public MissionHitPointPropertiesVM SailHitPoints
		{
			get
			{
				return this._sailHitPoints;
			}
			set
			{
				if (value != this._sailHitPoints)
				{
					this._sailHitPoints = value;
					base.OnPropertyChangedWithValue<MissionHitPointPropertiesVM>(value, "SailHitPoints");
				}
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00013F64 File Offset: 0x00012164
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00013F6C File Offset: 0x0001216C
		[DataSourceProperty]
		public Vec2 TargetedShipPosition
		{
			get
			{
				return this._targetedShipPosition;
			}
			set
			{
				if (value != this._targetedShipPosition)
				{
					this._targetedShipPosition = value;
					base.OnPropertyChangedWithValue(value, "TargetedShipPosition");
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00013F8F File Offset: 0x0001218F
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00013F97 File Offset: 0x00012197
		[DataSourceProperty]
		public Vec2 BoardingTargetShipPosition
		{
			get
			{
				return this._boardingTargetShipPosition;
			}
			set
			{
				if (value != this._boardingTargetShipPosition)
				{
					this._boardingTargetShipPosition = value;
					base.OnPropertyChangedWithValue(value, "BoardingTargetShipPosition");
				}
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00013FBA File Offset: 0x000121BA
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00013FC2 File Offset: 0x000121C2
		[DataSourceProperty]
		public MissionHitPointPropertiesVM FireHitPoints
		{
			get
			{
				return this._fireHitPoints;
			}
			set
			{
				if (value != this._fireHitPoints)
				{
					this._fireHitPoints = value;
					base.OnPropertyChangedWithValue<MissionHitPointPropertiesVM>(value, "FireHitPoints");
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00013FE0 File Offset: 0x000121E0
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00013FE8 File Offset: 0x000121E8
		[DataSourceProperty]
		public int TargetedShipWSign
		{
			get
			{
				return this._targetedShipWSign;
			}
			set
			{
				if (value != this._targetedShipWSign)
				{
					this._targetedShipWSign = value;
					base.OnPropertyChangedWithValue(value, "TargetedShipWSign");
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00014006 File Offset: 0x00012206
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0001400E File Offset: 0x0001220E
		[DataSourceProperty]
		public int BoardingTargetShipWSign
		{
			get
			{
				return this._boardingTargetShipWSign;
			}
			set
			{
				if (value != this._boardingTargetShipWSign)
				{
					this._boardingTargetShipWSign = value;
					base.OnPropertyChangedWithValue(value, "BoardingTargetShipWSign");
				}
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0001402C File Offset: 0x0001222C
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00014034 File Offset: 0x00012234
		[DataSourceProperty]
		public string SailState
		{
			get
			{
				return this._sailState;
			}
			set
			{
				if (value != this._sailState)
				{
					this._sailState = value;
					base.OnPropertyChangedWithValue<string>(value, "SailState");
				}
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00014057 File Offset: 0x00012257
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0001405F File Offset: 0x0001225F
		[DataSourceProperty]
		public string OarsmenState
		{
			get
			{
				return this._oarsmenState;
			}
			set
			{
				if (value != this._oarsmenState)
				{
					this._oarsmenState = value;
					base.OnPropertyChangedWithValue<string>(value, "OarsmenState");
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00014082 File Offset: 0x00012282
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0001408A File Offset: 0x0001228A
		[DataSourceProperty]
		public string CancelText
		{
			get
			{
				return this._cancelText;
			}
			set
			{
				if (value != this._cancelText)
				{
					this._cancelText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelText");
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x000140AD File Offset: 0x000122AD
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x000140B5 File Offset: 0x000122B5
		[DataSourceProperty]
		public Vec2 ProjectedWindDirection
		{
			get
			{
				return this._projectedWindDirection;
			}
			set
			{
				if (value != this._projectedWindDirection)
				{
					this._projectedWindDirection = value;
					base.OnPropertyChangedWithValue(value, "ProjectedWindDirection");
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000140D8 File Offset: 0x000122D8
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000140E0 File Offset: 0x000122E0
		[DataSourceProperty]
		public int SailType
		{
			get
			{
				return this._sailType;
			}
			set
			{
				if (value != this._sailType)
				{
					this._sailType = value;
					base.OnPropertyChangedWithValue(value, "SailType");
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000140FE File Offset: 0x000122FE
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00014106 File Offset: 0x00012306
		[DataSourceProperty]
		public int BallistaAmmoCount
		{
			get
			{
				return this._ballistaAmmoCount;
			}
			set
			{
				if (value != this._ballistaAmmoCount)
				{
					this._ballistaAmmoCount = value;
					base.OnPropertyChangedWithValue(value, "BallistaAmmoCount");
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00014124 File Offset: 0x00012324
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0001412C File Offset: 0x0001232C
		[DataSourceProperty]
		public bool IsAmmoCountWarned
		{
			get
			{
				return this._isAmmoCountWarned;
			}
			set
			{
				if (value != this._isAmmoCountWarned)
				{
					this._isAmmoCountWarned = value;
					base.OnPropertyChangedWithValue(value, "IsAmmoCountWarned");
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0001414A File Offset: 0x0001234A
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00014152 File Offset: 0x00012352
		[DataSourceProperty]
		public bool IsCutLooseOrderActive
		{
			get
			{
				return this._isCutLooseOrderActive;
			}
			set
			{
				if (value != this._isCutLooseOrderActive)
				{
					this._isCutLooseOrderActive = value;
					base.OnPropertyChangedWithValue(value, "IsCutLooseOrderActive");
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00014170 File Offset: 0x00012370
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00014178 File Offset: 0x00012378
		[DataSourceProperty]
		public bool IsAttemptBoardingOrderActive
		{
			get
			{
				return this._isAttemptBoardingOrderActive;
			}
			set
			{
				if (value != this._isAttemptBoardingOrderActive)
				{
					this._isAttemptBoardingOrderActive = value;
					base.OnPropertyChangedWithValue(value, "IsAttemptBoardingOrderActive");
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00014196 File Offset: 0x00012396
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x0001419E File Offset: 0x0001239E
		[DataSourceProperty]
		public bool IsCancelBoardingOrderAvailable
		{
			get
			{
				return this._isCancelBoardingOrderAvailable;
			}
			set
			{
				if (value != this._isCancelBoardingOrderAvailable)
				{
					this._isCancelBoardingOrderAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsCancelBoardingOrderAvailable");
				}
			}
		}

		// Token: 0x04000186 RID: 390
		public const int WindSailSegmentCount = 24;

		// Token: 0x04000187 RID: 391
		private MissionShipControlVM.OarsmenStateVisual _activeOarsmenState;

		// Token: 0x04000188 RID: 392
		private MissionShipControlVM.SailStateVisual _activeSailState;

		// Token: 0x04000189 RID: 393
		private MissionShipControlVM.SailTypeVisual _activeSailType;

		// Token: 0x0400018A RID: 394
		private MissionShipControlVM.ShipControlInputKeyItemVM _changeCameraKey;

		// Token: 0x0400018B RID: 395
		private MissionShipControlVM.ShipControlInputKeyItemVM _toggleSailKey;

		// Token: 0x0400018C RID: 396
		private MissionShipControlVM.ShipControlInputKeyItemVM _cutLooseKey;

		// Token: 0x0400018D RID: 397
		private MissionShipControlVM.ShipControlInputKeyItemVM _toggleOarsmenKey;

		// Token: 0x0400018E RID: 398
		private MissionShipControlVM.ShipControlInputKeyItemVM _toggleBallistaKey;

		// Token: 0x0400018F RID: 399
		private MissionShipControlVM.ShipControlInputKeyItemVM _attemptBoardingKey;

		// Token: 0x04000190 RID: 400
		private MissionShipControlVM.ShipControlInputKeyItemVM _stopUsingShipKey;

		// Token: 0x04000191 RID: 401
		private bool _isControllingShip;

		// Token: 0x04000192 RID: 402
		private bool _isUsingBallistaRemotely;

		// Token: 0x04000193 RID: 403
		private bool _isUsingBallistaDirectly;

		// Token: 0x04000194 RID: 404
		private bool _hasTargetedShip;

		// Token: 0x04000195 RID: 405
		private bool _isTargetedShipPlayerTeam;

		// Token: 0x04000196 RID: 406
		private bool _isTargetedShipPlayerAllyTeam;

		// Token: 0x04000197 RID: 407
		private bool _isTargetedShipEnemyTeam;

		// Token: 0x04000198 RID: 408
		private bool _targetedShipHasAction;

		// Token: 0x04000199 RID: 409
		private Vec2 _targetedShipPosition;

		// Token: 0x0400019A RID: 410
		private Vec2 _boardingTargetShipPosition;

		// Token: 0x0400019B RID: 411
		private bool _isSailHighlightActive;

		// Token: 0x0400019C RID: 412
		private bool _isOarsmenHighlightActive;

		// Token: 0x0400019D RID: 413
		private int _targetedShipWSign;

		// Token: 0x0400019E RID: 414
		private int _boardingTargetShipWSign;

		// Token: 0x0400019F RID: 415
		private string _sailState;

		// Token: 0x040001A0 RID: 416
		private string _oarsmenState;

		// Token: 0x040001A1 RID: 417
		private string _cancelText;

		// Token: 0x040001A2 RID: 418
		private int _sailType;

		// Token: 0x040001A3 RID: 419
		private Vec2 _projectedWindDirection;

		// Token: 0x040001A4 RID: 420
		private int _ballistaAmmoCount;

		// Token: 0x040001A5 RID: 421
		private bool _isAmmoCountWarned;

		// Token: 0x040001A6 RID: 422
		private bool _isCutLooseOrderActive;

		// Token: 0x040001A7 RID: 423
		private bool _isAttemptBoardingOrderActive;

		// Token: 0x040001A8 RID: 424
		private bool _isCancelBoardingOrderAvailable;

		// Token: 0x040001A9 RID: 425
		private MissionHitPointPropertiesVM _shipHitPoints;

		// Token: 0x040001AA RID: 426
		private MissionHitPointPropertiesVM _sailHitPoints;

		// Token: 0x040001AB RID: 427
		private MissionHitPointPropertiesVM _fireHitPoints;

		// Token: 0x02000079 RID: 121
		private enum SailStateVisual
		{
			// Token: 0x04000262 RID: 610
			Invalid = -1,
			// Token: 0x04000263 RID: 611
			Raised,
			// Token: 0x04000264 RID: 612
			SquareSailsRaised,
			// Token: 0x04000265 RID: 613
			Full
		}

		// Token: 0x0200007A RID: 122
		private enum OarsmenStateVisual
		{
			// Token: 0x04000267 RID: 615
			Invalid = -1,
			// Token: 0x04000268 RID: 616
			Idle,
			// Token: 0x04000269 RID: 617
			Normal,
			// Token: 0x0400026A RID: 618
			Fast
		}

		// Token: 0x0200007B RID: 123
		private enum SailTypeVisual
		{
			// Token: 0x0400026C RID: 620
			Square,
			// Token: 0x0400026D RID: 621
			Lateen,
			// Token: 0x0400026E RID: 622
			Hybrid
		}

		// Token: 0x0200007C RID: 124
		public class ShipControlInputKeyItemVM : ViewModel
		{
			// Token: 0x060005A4 RID: 1444 RVA: 0x00016D5F File Offset: 0x00014F5F
			public ShipControlInputKeyItemVM(InputKeyItemVM key)
			{
				this.Key = key;
				this.RefreshValues();
			}

			// Token: 0x060005A5 RID: 1445 RVA: 0x00016D74 File Offset: 0x00014F74
			public override void RefreshValues()
			{
				base.RefreshValues();
				this.Key.RefreshValues();
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x00016D87 File Offset: 0x00014F87
			public override void OnFinalize()
			{
				base.OnFinalize();
				this.Key.OnFinalize();
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00016D9A File Offset: 0x00014F9A
			// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00016DA2 File Offset: 0x00014FA2
			[DataSourceProperty]
			public bool IsVisible
			{
				get
				{
					return this._isVisible;
				}
				set
				{
					if (value != this._isVisible)
					{
						this._isVisible = value;
						base.OnPropertyChangedWithValue(value, "IsVisible");
					}
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00016DC0 File Offset: 0x00014FC0
			// (set) Token: 0x060005AA RID: 1450 RVA: 0x00016DC8 File Offset: 0x00014FC8
			[DataSourceProperty]
			public bool IsDisabled
			{
				get
				{
					return this._isDisabled;
				}
				set
				{
					if (value != this._isDisabled)
					{
						this._isDisabled = value;
						base.OnPropertyChangedWithValue(value, "IsDisabled");
					}
				}
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x060005AB RID: 1451 RVA: 0x00016DE6 File Offset: 0x00014FE6
			// (set) Token: 0x060005AC RID: 1452 RVA: 0x00016DEE File Offset: 0x00014FEE
			[DataSourceProperty]
			public InputKeyItemVM Key
			{
				get
				{
					return this._key;
				}
				set
				{
					if (value != this._key)
					{
						this._key = value;
						base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "Key");
					}
				}
			}

			// Token: 0x0400026F RID: 623
			private bool _isVisible;

			// Token: 0x04000270 RID: 624
			private bool _isDisabled;

			// Token: 0x04000271 RID: 625
			private InputKeyItemVM _key;
		}
	}
}
