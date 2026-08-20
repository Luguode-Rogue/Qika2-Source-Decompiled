using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.MapSiege
{
	// Token: 0x02000053 RID: 83
	public class MapSiegeProductionMachineVM : ViewModel
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001414B File Offset: 0x0001234B
		public SiegeEngineType Engine { get; }

		// Token: 0x0600053E RID: 1342 RVA: 0x00014153 File Offset: 0x00012353
		public MapSiegeProductionMachineVM(SiegeEngineType engineType, int number, Action<MapSiegeProductionMachineVM> onSelection)
		{
			this._onSelection = onSelection;
			this.Engine = engineType;
			this.NumberOfMachines = number;
			this.MachineID = engineType.StringId;
			this.IsReserveOption = false;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00014183 File Offset: 0x00012383
		public MapSiegeProductionMachineVM(Action<MapSiegeProductionMachineVM> onSelection, bool isCancel)
		{
			this._onSelection = onSelection;
			this.Engine = null;
			this.NumberOfMachines = 0;
			this.MachineID = "reserve";
			this.IsReserveOption = true;
			this._isCancel = isCancel;
			this.RefreshValues();
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000141BF File Offset: 0x000123BF
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ActionText = (this._isCancel ? GameTexts.FindText("str_cancel", null).ToString() : GameTexts.FindText("str_siege_move_to_reserve", null).ToString());
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000141F7 File Offset: 0x000123F7
		public void OnSelection()
		{
			this._onSelection(this);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00014205 File Offset: 0x00012405
		public void ExecuteShowTooltip()
		{
			if (this.Engine != null)
			{
				InformationManager.ShowTooltip(typeof(List<TooltipProperty>), new object[]
				{
					SandBoxUIHelper.GetSiegeEngineTooltip(this.Engine)
				});
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00014232 File Offset: 0x00012432
		public void ExecuteHideTooltip()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00014239 File Offset: 0x00012439
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00014241 File Offset: 0x00012441
		[DataSourceProperty]
		public int MachineType
		{
			get
			{
				return this._machineType;
			}
			set
			{
				if (value != this._machineType)
				{
					this._machineType = value;
					base.OnPropertyChangedWithValue(value, "MachineType");
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001425F File Offset: 0x0001245F
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x00014267 File Offset: 0x00012467
		[DataSourceProperty]
		public string MachineID
		{
			get
			{
				return this._machineID;
			}
			set
			{
				if (value != this._machineID)
				{
					this._machineID = value;
					base.OnPropertyChangedWithValue<string>(value, "MachineID");
				}
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001428A File Offset: 0x0001248A
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x00014292 File Offset: 0x00012492
		[DataSourceProperty]
		public int NumberOfMachines
		{
			get
			{
				return this._numberOfMachines;
			}
			set
			{
				if (value != this._numberOfMachines)
				{
					this._numberOfMachines = value;
					base.OnPropertyChangedWithValue(value, "NumberOfMachines");
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x000142B0 File Offset: 0x000124B0
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x000142B8 File Offset: 0x000124B8
		[DataSourceProperty]
		public string ActionText
		{
			get
			{
				return this._actionText;
			}
			set
			{
				if (value != this._actionText)
				{
					this._actionText = value;
					base.OnPropertyChangedWithValue<string>(value, "ActionText");
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x000142DB File Offset: 0x000124DB
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x000142E3 File Offset: 0x000124E3
		[DataSourceProperty]
		public bool IsReserveOption
		{
			get
			{
				return this._isReserveOption;
			}
			set
			{
				if (value != this._isReserveOption)
				{
					this._isReserveOption = value;
					base.OnPropertyChangedWithValue(value, "IsReserveOption");
				}
			}
		}

		// Token: 0x040002A4 RID: 676
		private Action<MapSiegeProductionMachineVM> _onSelection;

		// Token: 0x040002A6 RID: 678
		private bool _isCancel;

		// Token: 0x040002A7 RID: 679
		private int _machineType;

		// Token: 0x040002A8 RID: 680
		private int _numberOfMachines;

		// Token: 0x040002A9 RID: 681
		private string _machineID;

		// Token: 0x040002AA RID: 682
		private bool _isReserveOption;

		// Token: 0x040002AB RID: 683
		private string _actionText;
	}
}
