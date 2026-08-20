using System;
using System.Collections.Generic;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.CampaignSystem.Incidents;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Map.Incidents
{
	// Token: 0x0200004C RID: 76
	public class MapIncidentVM : ViewModel
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x00012748 File Offset: 0x00010948
		public MapIncidentVM(Incident incident, Action onClose)
		{
			this._incident = incident;
			this._onClose = onClose;
			this.IncidentType = incident.TypeId;
			this.ConfirmHint = new HintViewModel();
			this.Options = new MBBindingList<MapIncidentOptionVM>();
			this.PopulateOptions();
			this.RefreshValues();
			this.UpdateCanConfirm();
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000127A0 File Offset: 0x000109A0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Title = this._incident.Title.ToString();
			this.Description = this._incident.Description.ToString();
			this.ConfirmText = new TextObject("{=WiNRdfsm}Done", null).ToString();
			this.Options.ApplyActionOnAllItems(delegate(MapIncidentOptionVM o)
			{
				o.RefreshValues();
			});
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001281F File Offset: 0x00010A1F
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Options.ApplyActionOnAllItems(delegate(MapIncidentOptionVM o)
			{
				o.OnFinalize();
			});
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00012854 File Offset: 0x00010A54
		public void ExecuteConfirm()
		{
			if (this.SelectedOption != null)
			{
				int index = this.SelectedOption.Index;
				if (index >= 0 && index < this._incident.NumOfOptions)
				{
					using (List<TextObject>.Enumerator enumerator = this._incident.InvokeOption(index).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TextObject message = enumerator.Current;
							MBInformationManager.AddQuickInformation(message, 0, null, null, "");
						}
						goto IL_95;
					}
				}
				Debug.FailedAssert("Selected incident option is out of bounds. Action won't be invoked", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Map\\Incidents\\MapIncidentVM.cs", "ExecuteConfirm", 69);
			}
			else
			{
				Debug.FailedAssert("An incident option must be selected before confirm", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Map\\Incidents\\MapIncidentVM.cs", "ExecuteConfirm", 74);
			}
			IL_95:
			this._onClose();
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00012914 File Offset: 0x00010B14
		private void PopulateOptions()
		{
			this.Options.Clear();
			for (int i = 0; i < this._incident.NumOfOptions; i++)
			{
				TextObject optionText = this._incident.GetOptionText(i);
				List<TextObject> optionHint = this._incident.GetOptionHint(i);
				MapIncidentOptionVM item = new MapIncidentOptionVM(optionText, optionHint, i, new Action<MapIncidentOptionVM>(this.OnOptionSelected), new Action<MapIncidentOptionVM>(this.OnOptionFocused));
				this.Options.Add(item);
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00012987 File Offset: 0x00010B87
		private void OnOptionSelected(MapIncidentOptionVM option)
		{
			this.SelectedOption = option;
			this.UpdateActiveHint();
			this.UpdateCanConfirm();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001299C File Offset: 0x00010B9C
		private void OnOptionFocused(MapIncidentOptionVM option)
		{
			this.FocusedOption = option;
			this.UpdateActiveHint();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000129AC File Offset: 0x00010BAC
		private void UpdateActiveHint()
		{
			if (this.FocusedOption != null)
			{
				this.ActiveHint = this.FocusedOption.Hint;
				return;
			}
			if (this.SelectedOption != null)
			{
				this.ActiveHint = this.SelectedOption.Hint;
				return;
			}
			this.ActiveHint = string.Empty;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000129F8 File Offset: 0x00010BF8
		private void UpdateCanConfirm()
		{
			if (this.SelectedOption == null)
			{
				this.CanConfirm = false;
				this.ConfirmHint.HintText = new TextObject("{=R3Zn7x07}You must select an option", null);
				return;
			}
			this.CanConfirm = true;
			this.ConfirmHint.HintText = TextObject.GetEmpty();
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00012A37 File Offset: 0x00010C37
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00012A3F File Offset: 0x00010C3F
		[DataSourceProperty]
		public bool CanConfirm
		{
			get
			{
				return this._canConfirm;
			}
			set
			{
				if (value != this._canConfirm)
				{
					this._canConfirm = value;
					base.OnPropertyChangedWithValue(value, "CanConfirm");
				}
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00012A5D File Offset: 0x00010C5D
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x00012A65 File Offset: 0x00010C65
		[DataSourceProperty]
		public bool HasFocusedOption
		{
			get
			{
				return this._hasFocusedOption;
			}
			set
			{
				if (value != this._hasFocusedOption)
				{
					this._hasFocusedOption = value;
					base.OnPropertyChangedWithValue(value, "HasFocusedOption");
				}
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00012A83 File Offset: 0x00010C83
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00012A8B File Offset: 0x00010C8B
		[DataSourceProperty]
		public bool HasSelectedOption
		{
			get
			{
				return this._hasSelectedOption;
			}
			set
			{
				if (value != this._hasSelectedOption)
				{
					this._hasSelectedOption = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedOption");
				}
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00012AA9 File Offset: 0x00010CA9
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00012AB1 File Offset: 0x00010CB1
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00012AD4 File Offset: 0x00010CD4
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00012ADC File Offset: 0x00010CDC
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00012AFF File Offset: 0x00010CFF
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x00012B07 File Offset: 0x00010D07
		[DataSourceProperty]
		public string ConfirmText
		{
			get
			{
				return this._confirmText;
			}
			set
			{
				if (value != this._confirmText)
				{
					this._confirmText = value;
					base.OnPropertyChangedWithValue<string>(value, "ConfirmText");
				}
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00012B2A File Offset: 0x00010D2A
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x00012B32 File Offset: 0x00010D32
		[DataSourceProperty]
		public string IncidentType
		{
			get
			{
				return this._incidentType;
			}
			set
			{
				if (value != this._incidentType)
				{
					this._incidentType = value;
					base.OnPropertyChangedWithValue<string>(value, "IncidentType");
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00012B55 File Offset: 0x00010D55
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x00012B5D File Offset: 0x00010D5D
		[DataSourceProperty]
		public string ActiveHint
		{
			get
			{
				return this._activeHint;
			}
			set
			{
				if (value != this._activeHint)
				{
					this._activeHint = value;
					base.OnPropertyChangedWithValue<string>(value, "ActiveHint");
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00012B80 File Offset: 0x00010D80
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00012B88 File Offset: 0x00010D88
		[DataSourceProperty]
		public HintViewModel ConfirmHint
		{
			get
			{
				return this._confirmHint;
			}
			set
			{
				if (value != this._confirmHint)
				{
					this._confirmHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ConfirmHint");
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00012BA6 File Offset: 0x00010DA6
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00012BB0 File Offset: 0x00010DB0
		[DataSourceProperty]
		public MapIncidentOptionVM FocusedOption
		{
			get
			{
				return this._focusedOption;
			}
			set
			{
				if (value != this._focusedOption)
				{
					if (this._focusedOption != null)
					{
						this._focusedOption.IsFocused = false;
					}
					this._focusedOption = value;
					base.OnPropertyChangedWithValue<MapIncidentOptionVM>(value, "FocusedOption");
					if (this._focusedOption != null)
					{
						this._focusedOption.IsFocused = true;
					}
					this.HasFocusedOption = (value != null);
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00012C0B File Offset: 0x00010E0B
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00012C14 File Offset: 0x00010E14
		[DataSourceProperty]
		public MapIncidentOptionVM SelectedOption
		{
			get
			{
				return this._selectedOption;
			}
			set
			{
				if (value != this._selectedOption)
				{
					if (this._selectedOption != null)
					{
						this._selectedOption.IsSelected = false;
					}
					this._selectedOption = value;
					base.OnPropertyChangedWithValue<MapIncidentOptionVM>(value, "SelectedOption");
					if (this._selectedOption != null)
					{
						this._selectedOption.IsSelected = true;
					}
					this.HasSelectedOption = (value != null);
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00012C6F File Offset: 0x00010E6F
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00012C77 File Offset: 0x00010E77
		[DataSourceProperty]
		public MBBindingList<MapIncidentOptionVM> Options
		{
			get
			{
				return this._options;
			}
			set
			{
				if (value != this._options)
				{
					this._options = value;
					base.OnPropertyChangedWithValue<MBBindingList<MapIncidentOptionVM>>(value, "Options");
				}
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00012C95 File Offset: 0x00010E95
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00012CA4 File Offset: 0x00010EA4
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00012CAC File Offset: 0x00010EAC
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x04000261 RID: 609
		private readonly Incident _incident;

		// Token: 0x04000262 RID: 610
		private readonly Action _onClose;

		// Token: 0x04000263 RID: 611
		private bool _canConfirm;

		// Token: 0x04000264 RID: 612
		private bool _hasFocusedOption;

		// Token: 0x04000265 RID: 613
		private bool _hasSelectedOption;

		// Token: 0x04000266 RID: 614
		private string _title;

		// Token: 0x04000267 RID: 615
		private string _description;

		// Token: 0x04000268 RID: 616
		private string _confirmText;

		// Token: 0x04000269 RID: 617
		private string _incidentType;

		// Token: 0x0400026A RID: 618
		private string _activeHint;

		// Token: 0x0400026B RID: 619
		private HintViewModel _confirmHint;

		// Token: 0x0400026C RID: 620
		private MapIncidentOptionVM _focusedOption;

		// Token: 0x0400026D RID: 621
		private MapIncidentOptionVM _selectedOption;

		// Token: 0x0400026E RID: 622
		private MBBindingList<MapIncidentOptionVM> _options;

		// Token: 0x0400026F RID: 623
		private InputKeyItemVM _doneInputKey;
	}
}
