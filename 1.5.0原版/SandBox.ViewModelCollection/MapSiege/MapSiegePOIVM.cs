using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.MapSiege
{
	// Token: 0x02000051 RID: 81
	public class MapSiegePOIVM : ViewModel
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00013198 File Offset: 0x00011398
		private SiegeEvent Siege
		{
			get
			{
				return PlayerSiege.PlayerSiegeEvent;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0001319F File Offset: 0x0001139F
		private BattleSideEnum PlayerSide
		{
			get
			{
				return PlayerSiege.PlayerSide;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000131A6 File Offset: 0x000113A6
		private Settlement Settlement
		{
			get
			{
				return this.Siege.BesiegedSettlement;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x000131B3 File Offset: 0x000113B3
		public MapSiegePOIVM.POIType Type { get; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000131BB File Offset: 0x000113BB
		public int MachineIndex { get; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x000131C3 File Offset: 0x000113C3
		public float LatestW
		{
			get
			{
				return this._latestW;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x000131CB File Offset: 0x000113CB
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x000131D3 File Offset: 0x000113D3
		public SiegeEvent.SiegeEngineConstructionProgress Machine { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x000131DC File Offset: 0x000113DC
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x000131E4 File Offset: 0x000113E4
		public MatrixFrame MapSceneLocationFrame { get; private set; }

		// Token: 0x060004FF RID: 1279 RVA: 0x000131F0 File Offset: 0x000113F0
		public MapSiegePOIVM(MapSiegePOIVM.POIType type, MatrixFrame mapSceneLocation, Camera mapCamera, int machineIndex, Action<MapSiegePOIVM> onSelection)
		{
			this.Type = type;
			this._onSelection = onSelection;
			this._thisSide = ((this.Type == MapSiegePOIVM.POIType.AttackerRamSiegeMachine || this.Type == MapSiegePOIVM.POIType.AttackerTowerSiegeMachine || this.Type == MapSiegePOIVM.POIType.AttackerRangedSiegeMachine) ? BattleSideEnum.Attacker : BattleSideEnum.Defender);
			this.MapSceneLocationFrame = mapSceneLocation;
			this._mapSceneLocation = this.MapSceneLocationFrame.origin;
			this._mapCamera = mapCamera;
			this.MachineIndex = machineIndex;
			Color sidePrimaryColor;
			if (this._thisSide != BattleSideEnum.Attacker)
			{
				IFaction mapFaction = this.Siege.BesiegedSettlement.MapFaction;
				sidePrimaryColor = Color.FromUint((mapFaction != null) ? mapFaction.Color : 0U);
			}
			else
			{
				IFaction mapFaction2 = this.Siege.BesiegerCamp.MapFaction;
				sidePrimaryColor = Color.FromUint((mapFaction2 != null) ? mapFaction2.Color : 0U);
			}
			this.SidePrimaryColor = sidePrimaryColor;
			Color sideSecondaryColor;
			if (this._thisSide != BattleSideEnum.Attacker)
			{
				IFaction mapFaction3 = this.Siege.BesiegedSettlement.MapFaction;
				sideSecondaryColor = Color.FromUint((mapFaction3 != null) ? mapFaction3.Color2 : 0U);
			}
			else
			{
				IFaction mapFaction4 = this.Siege.BesiegerCamp.MapFaction;
				sideSecondaryColor = Color.FromUint((mapFaction4 != null) ? mapFaction4.Color2 : 0U);
			}
			this.SideSecondaryColor = sideSecondaryColor;
			this.IsPlayerSidePOI = this.DetermineIfPOIIsPlayerSide();
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001331E File Offset: 0x0001151E
		public void ExecuteSelection()
		{
			this._onSelection(this);
			this.IsSelected = true;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00013334 File Offset: 0x00011534
		public void UpdateProperties()
		{
			this.Machine = this.GetDesiredMachine();
			this._bindHasItem = (this.Type == MapSiegePOIVM.POIType.WallSection || this.Machine != null);
			SiegeEvent.SiegeEngineConstructionProgress machine = this.Machine;
			this._bindIsConstructing = (machine != null && !machine.IsActive);
			this.RefreshMachineType();
			this.RefreshHitpoints();
			this.RefreshQueueIndex();
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00013394 File Offset: 0x00011594
		public void RefreshDistanceValue(float newDistance)
		{
			this._bindIsInVisibleRange = (newDistance <= 20f);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000133A8 File Offset: 0x000115A8
		public void RefreshPosition()
		{
			this._latestX = 0f;
			this._latestY = 0f;
			this._latestW = 0f;
			MBWindowManager.WorldToScreenInsideUsableArea(this._mapCamera, this._mapSceneLocation, ref this._latestX, ref this._latestY, ref this._latestW);
			if (!MathF.IsValidValue(this._latestX) || !MathF.IsValidValue(this._latestY) || !MathF.IsValidValue(this._latestW))
			{
				this._latestX = -10000f;
				this._latestY = -10000f;
				this._latestW = -1f;
			}
			this._bindWPos = this._latestW;
			this._bindWSign = (int)this._bindWPos;
			this._bindIsInside = this.IsInsideWindow();
			this._bindPosition = new Vec2(this._latestX, this._latestY);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00013480 File Offset: 0x00011680
		public void RefreshBinding()
		{
			this.Position = this._bindPosition;
			this.IsInside = this._bindIsInside;
			this.CurrentHitpoints = this._bindCurrentHitpoints;
			this.MaxHitpoints = this._bindMaxHitpoints;
			this.HasItem = this._bindHasItem;
			this.IsConstructing = this._bindIsConstructing;
			this.MachineType = this._bindMachineType;
			this.QueueIndex = this._bindQueueIndex;
			this.IsInVisibleRange = this._bindIsInVisibleRange;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000134FC File Offset: 0x000116FC
		private void RefreshHitpoints()
		{
			if (this.Siege == null)
			{
				this._bindCurrentHitpoints = 0f;
				this._bindMaxHitpoints = 0f;
				return;
			}
			MapSiegePOIVM.POIType type = this.Type;
			if (type == MapSiegePOIVM.POIType.WallSection)
			{
				MBReadOnlyList<float> settlementWallSectionHitPointsRatioList = this.Settlement.SettlementWallSectionHitPointsRatioList;
				this._bindMaxHitpoints = this.Settlement.MaxWallHitPoints / (float)this.Settlement.WallSectionCount;
				this._bindCurrentHitpoints = settlementWallSectionHitPointsRatioList[this.MachineIndex] * this._bindMaxHitpoints;
				this._bindMachineType = ((this._bindCurrentHitpoints <= 0f) ? 1 : 0);
				return;
			}
			if (type - MapSiegePOIVM.POIType.DefenderSiegeMachine > 3)
			{
				return;
			}
			if (this.Machine == null)
			{
				this._bindCurrentHitpoints = 0f;
				this._bindMaxHitpoints = 0f;
				return;
			}
			if (this.Machine.IsActive)
			{
				this._bindCurrentHitpoints = this.Machine.Hitpoints;
				this._bindMaxHitpoints = this.Machine.MaxHitPoints;
				return;
			}
			if (this.Machine.IsBeingRedeployed)
			{
				this._bindCurrentHitpoints = this.Machine.RedeploymentProgress;
				this._bindMaxHitpoints = 1f;
				return;
			}
			this._bindCurrentHitpoints = this.Machine.Progress;
			this._bindMaxHitpoints = 1f;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001362C File Offset: 0x0001182C
		private void RefreshMachineType()
		{
			if (this.Siege == null)
			{
				this._bindMachineType = -1;
				return;
			}
			MapSiegePOIVM.POIType type = this.Type;
			if (type == MapSiegePOIVM.POIType.WallSection)
			{
				this._bindMachineType = 0;
				return;
			}
			if (type - MapSiegePOIVM.POIType.DefenderSiegeMachine > 3)
			{
				return;
			}
			this._bindMachineType = (int)((this.Machine != null) ? this.GetMachineTypeFromId(this.Machine.SiegeEngine.StringId) : MapSiegePOIVM.MachineTypes.None);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001368C File Offset: 0x0001188C
		private void RefreshQueueIndex()
		{
			int bindQueueIndex;
			if (this.Machine == null)
			{
				bindQueueIndex = -1;
			}
			else
			{
				bindQueueIndex = (from e in this.Siege.GetSiegeEventSide(this.PlayerSide).SiegeEngines.DeployedSiegeEngines
				where !e.IsActive
				select e).ToList<SiegeEvent.SiegeEngineConstructionProgress>().IndexOf(this.Machine);
			}
			this._bindQueueIndex = bindQueueIndex;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000136FC File Offset: 0x000118FC
		private bool DetermineIfPOIIsPlayerSide()
		{
			MapSiegePOIVM.POIType type = this.Type;
			if (type > MapSiegePOIVM.POIType.DefenderSiegeMachine)
			{
				return type - MapSiegePOIVM.POIType.AttackerRamSiegeMachine <= 2 && this.PlayerSide == BattleSideEnum.Attacker;
			}
			return this.PlayerSide == BattleSideEnum.Defender;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00013734 File Offset: 0x00011934
		private bool IsInsideWindow()
		{
			return this._latestX - 100f <= Screen.RealScreenResolutionWidth && this._latestY - 100f <= Screen.RealScreenResolutionHeight && this._latestX + 100f >= 0f && this._latestY + 100f >= 0f;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00013792 File Offset: 0x00011992
		public void ExecuteShowTooltip()
		{
			InformationManager.ShowTooltip(typeof(List<TooltipProperty>), new object[]
			{
				SandBoxUIHelper.GetSiegeEngineInProgressTooltip(this.Machine)
			});
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000137B7 File Offset: 0x000119B7
		public void ExecuteHideTooltip()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000137C0 File Offset: 0x000119C0
		private MapSiegePOIVM.MachineTypes GetMachineTypeFromId(string id)
		{
			string text = id.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num > 746114623U)
			{
				if (num <= 1820818168U)
				{
					if (num <= 1241455715U)
					{
						if (num != 808481256U)
						{
							if (num != 1241455715U)
							{
								return MapSiegePOIVM.MachineTypes.None;
							}
							if (!(text == "ram"))
							{
								return MapSiegePOIVM.MachineTypes.None;
							}
							return MapSiegePOIVM.MachineTypes.Ram;
						}
						else if (!(text == "fire_ballista"))
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
					}
					else if (num != 1748194790U)
					{
						if (num != 1820818168U)
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						if (!(text == "fire_onager"))
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						return MapSiegePOIVM.MachineTypes.Mangonel;
					}
					else
					{
						if (!(text == "fire_catapult"))
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						return MapSiegePOIVM.MachineTypes.Mangonel;
					}
				}
				else if (num <= 1898442385U)
				{
					if (num != 1839032341U)
					{
						if (num != 1898442385U)
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						if (!(text == "catapult"))
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						return MapSiegePOIVM.MachineTypes.Mangonel;
					}
					else
					{
						if (!(text == "trebuchet"))
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						return MapSiegePOIVM.MachineTypes.Trebuchet;
					}
				}
				else if (num != 2806198843U)
				{
					if (num != 4036530155U)
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
					if (!(text == "ballista"))
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
				}
				else
				{
					if (!(text == "onager"))
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
					return MapSiegePOIVM.MachineTypes.Mangonel;
				}
				return MapSiegePOIVM.MachineTypes.Ballista;
			}
			if (num > 473034592U)
			{
				if (num <= 712590611U)
				{
					if (num != 695812992U)
					{
						if (num != 712590611U)
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
						if (!(text == "siege_tower_level2"))
						{
							return MapSiegePOIVM.MachineTypes.None;
						}
					}
					else if (!(text == "siege_tower_level3"))
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
				}
				else if (num != 729368230U)
				{
					if (num != 746114623U)
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
					if (!(text == "fire_mangonel"))
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
					return MapSiegePOIVM.MachineTypes.Mangonel;
				}
				else if (!(text == "siege_tower_level1"))
				{
					return MapSiegePOIVM.MachineTypes.None;
				}
				return MapSiegePOIVM.MachineTypes.SiegeTower;
			}
			if (num != 6339497U)
			{
				if (num != 390431385U)
				{
					if (num != 473034592U)
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
					if (!(text == "mangonel"))
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
				}
				else
				{
					if (!(text == "bricole"))
					{
						return MapSiegePOIVM.MachineTypes.None;
					}
					return MapSiegePOIVM.MachineTypes.Trebuchet;
				}
			}
			else
			{
				if (!(text == "ladder"))
				{
					return MapSiegePOIVM.MachineTypes.None;
				}
				return MapSiegePOIVM.MachineTypes.Ladder;
			}
			return MapSiegePOIVM.MachineTypes.Mangonel;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000139E4 File Offset: 0x00011BE4
		private SiegeEvent.SiegeEngineConstructionProgress GetDesiredMachine()
		{
			if (this.Siege != null)
			{
				switch (this.Type)
				{
				case MapSiegePOIVM.POIType.DefenderSiegeMachine:
					return this.Siege.GetSiegeEventSide(BattleSideEnum.Defender).SiegeEngines.DeployedRangedSiegeEngines[this.MachineIndex];
				case MapSiegePOIVM.POIType.AttackerRamSiegeMachine:
				case MapSiegePOIVM.POIType.AttackerTowerSiegeMachine:
					return this.Siege.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines[this.MachineIndex];
				case MapSiegePOIVM.POIType.AttackerRangedSiegeMachine:
					return this.Siege.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedRangedSiegeEngines[this.MachineIndex];
				}
				return null;
			}
			return null;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00013A79 File Offset: 0x00011C79
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00013A81 File Offset: 0x00011C81
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChangedWithValue(value, "Position");
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00013AA4 File Offset: 0x00011CA4
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00013AAC File Offset: 0x00011CAC
		public Color SidePrimaryColor
		{
			get
			{
				return this._sidePrimaryColor;
			}
			set
			{
				if (this._sidePrimaryColor != value)
				{
					this._sidePrimaryColor = value;
					base.OnPropertyChangedWithValue(value, "SidePrimaryColor");
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00013ACF File Offset: 0x00011CCF
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00013AD7 File Offset: 0x00011CD7
		public Color SideSecondaryColor
		{
			get
			{
				return this._sideSecondaryColor;
			}
			set
			{
				if (this._sideSecondaryColor != value)
				{
					this._sideSecondaryColor = value;
					base.OnPropertyChangedWithValue(value, "SideSecondaryColor");
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00013AFA File Offset: 0x00011CFA
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x00013B02 File Offset: 0x00011D02
		public int QueueIndex
		{
			get
			{
				return this._queueIndex;
			}
			set
			{
				if (this._queueIndex != value)
				{
					this._queueIndex = value;
					base.OnPropertyChangedWithValue(value, "QueueIndex");
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00013B20 File Offset: 0x00011D20
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00013B28 File Offset: 0x00011D28
		public int MachineType
		{
			get
			{
				return this._machineType;
			}
			set
			{
				if (this._machineType != value)
				{
					this._machineType = value;
					base.OnPropertyChangedWithValue(value, "MachineType");
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00013B46 File Offset: 0x00011D46
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00013B4E File Offset: 0x00011D4E
		public float CurrentHitpoints
		{
			get
			{
				return this._currentHitpoints;
			}
			set
			{
				if (this._currentHitpoints != value)
				{
					this._currentHitpoints = value;
					base.OnPropertyChangedWithValue(value, "CurrentHitpoints");
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00013B6C File Offset: 0x00011D6C
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00013B74 File Offset: 0x00011D74
		public float MaxHitpoints
		{
			get
			{
				return this._maxHitpoints;
			}
			set
			{
				if (this._maxHitpoints != value)
				{
					this._maxHitpoints = value;
					base.OnPropertyChangedWithValue(value, "MaxHitpoints");
				}
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00013B92 File Offset: 0x00011D92
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00013B9A File Offset: 0x00011D9A
		public bool IsPlayerSidePOI
		{
			get
			{
				return this._isPlayerSidePOI;
			}
			set
			{
				if (this._isPlayerSidePOI != value)
				{
					this._isPlayerSidePOI = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerSidePOI");
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00013BB8 File Offset: 0x00011DB8
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00013BC0 File Offset: 0x00011DC0
		public bool IsFireVersion
		{
			get
			{
				return this._isFireVersion;
			}
			set
			{
				if (this._isFireVersion != value)
				{
					this._isFireVersion = value;
					base.OnPropertyChangedWithValue(value, "IsFireVersion");
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00013BDE File Offset: 0x00011DDE
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00013BE6 File Offset: 0x00011DE6
		public bool IsInVisibleRange
		{
			get
			{
				return this._isInVisibleRange;
			}
			set
			{
				if (this._isInVisibleRange != value)
				{
					this._isInVisibleRange = value;
					base.OnPropertyChangedWithValue(value, "IsInVisibleRange");
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00013C04 File Offset: 0x00011E04
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00013C0C File Offset: 0x00011E0C
		public bool IsConstructing
		{
			get
			{
				return this._isConstructing;
			}
			set
			{
				if (this._isConstructing != value)
				{
					this._isConstructing = value;
					base.OnPropertyChangedWithValue(value, "IsConstructing");
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00013C2A File Offset: 0x00011E2A
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00013C32 File Offset: 0x00011E32
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (this._isSelected != value)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00013C50 File Offset: 0x00011E50
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x00013C58 File Offset: 0x00011E58
		public bool HasItem
		{
			get
			{
				return this._hasItem;
			}
			set
			{
				if (this._hasItem != value)
				{
					this._hasItem = value;
					base.OnPropertyChangedWithValue(value, "HasItem");
				}
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00013C76 File Offset: 0x00011E76
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00013C7E File Offset: 0x00011E7E
		public bool IsInside
		{
			get
			{
				return this._isInside;
			}
			set
			{
				if (this._isInside != value)
				{
					this._isInside = value;
					base.OnPropertyChangedWithValue(value, "IsInside");
				}
			}
		}

		// Token: 0x04000281 RID: 641
		private readonly Vec3 _mapSceneLocation;

		// Token: 0x04000282 RID: 642
		private readonly Camera _mapCamera;

		// Token: 0x04000283 RID: 643
		private readonly BattleSideEnum _thisSide;

		// Token: 0x04000284 RID: 644
		private readonly Action<MapSiegePOIVM> _onSelection;

		// Token: 0x04000285 RID: 645
		private float _latestX;

		// Token: 0x04000286 RID: 646
		private float _latestY;

		// Token: 0x04000287 RID: 647
		private float _latestW;

		// Token: 0x04000288 RID: 648
		private float _bindCurrentHitpoints;

		// Token: 0x04000289 RID: 649
		private float _bindMaxHitpoints;

		// Token: 0x0400028A RID: 650
		private float _bindWPos;

		// Token: 0x0400028B RID: 651
		private int _bindWSign;

		// Token: 0x0400028C RID: 652
		private int _bindMachineType = -1;

		// Token: 0x0400028D RID: 653
		private int _bindQueueIndex;

		// Token: 0x0400028E RID: 654
		private bool _bindIsInside;

		// Token: 0x0400028F RID: 655
		private bool _bindHasItem;

		// Token: 0x04000290 RID: 656
		private bool _bindIsConstructing;

		// Token: 0x04000291 RID: 657
		private Vec2 _bindPosition;

		// Token: 0x04000292 RID: 658
		private bool _bindIsInVisibleRange;

		// Token: 0x04000293 RID: 659
		private Color _sidePrimaryColor;

		// Token: 0x04000294 RID: 660
		private Color _sideSecondaryColor;

		// Token: 0x04000295 RID: 661
		private Vec2 _position;

		// Token: 0x04000296 RID: 662
		private float _currentHitpoints;

		// Token: 0x04000297 RID: 663
		private int _machineType = -1;

		// Token: 0x04000298 RID: 664
		private float _maxHitpoints;

		// Token: 0x04000299 RID: 665
		private int _queueIndex;

		// Token: 0x0400029A RID: 666
		private bool _isInside;

		// Token: 0x0400029B RID: 667
		private bool _hasItem;

		// Token: 0x0400029C RID: 668
		private bool _isConstructing;

		// Token: 0x0400029D RID: 669
		private bool _isPlayerSidePOI;

		// Token: 0x0400029E RID: 670
		private bool _isFireVersion;

		// Token: 0x0400029F RID: 671
		private bool _isInVisibleRange;

		// Token: 0x040002A0 RID: 672
		private bool _isSelected;

		// Token: 0x020000AA RID: 170
		public enum POIType
		{
			// Token: 0x04000400 RID: 1024
			WallSection,
			// Token: 0x04000401 RID: 1025
			DefenderSiegeMachine,
			// Token: 0x04000402 RID: 1026
			AttackerRamSiegeMachine,
			// Token: 0x04000403 RID: 1027
			AttackerTowerSiegeMachine,
			// Token: 0x04000404 RID: 1028
			AttackerRangedSiegeMachine
		}

		// Token: 0x020000AB RID: 171
		public enum MachineTypes
		{
			// Token: 0x04000406 RID: 1030
			None = -1,
			// Token: 0x04000407 RID: 1031
			Wall,
			// Token: 0x04000408 RID: 1032
			BrokenWall,
			// Token: 0x04000409 RID: 1033
			Ballista,
			// Token: 0x0400040A RID: 1034
			Trebuchet,
			// Token: 0x0400040B RID: 1035
			Ladder,
			// Token: 0x0400040C RID: 1036
			Ram,
			// Token: 0x0400040D RID: 1037
			SiegeTower,
			// Token: 0x0400040E RID: 1038
			Mangonel
		}
	}
}
