using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Inquiries
{
	// Token: 0x02000048 RID: 72
	public class TextQueryPopUpVM : PopUpBaseVM
	{
		// Token: 0x06000607 RID: 1543 RVA: 0x000164EA File Offset: 0x000146EA
		public TextQueryPopUpVM(Action closeQuery) : base(closeQuery)
		{
			this.DoneButtonDisabledReasonHint = new HintViewModel();
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00016500 File Offset: 0x00014700
		public void SetData(TextInquiryData data)
		{
			this._data = data;
			base.TitleText = this._data.TitleText;
			base.PopUpLabel = this._data.Text;
			base.ButtonOkLabel = this._data.AffirmativeText;
			base.ButtonCancelLabel = this._data.NegativeText;
			base.IsButtonOkShown = this._data.IsAffirmativeOptionShown;
			base.IsButtonCancelShown = this._data.IsNegativeOptionShown;
			this.IsInputObfuscated = this._data.IsInputObfuscated;
			this.InputText = this._data.DefaultInputText;
			Func<string, Tuple<bool, string>> textCondition = this._data.TextCondition;
			base.IsButtonOkEnabled = (textCondition == null || textCondition(this.InputText).Item1);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000165C4 File Offset: 0x000147C4
		public override void ExecuteAffirmativeAction()
		{
			Action<string> affirmativeAction = this._data.AffirmativeAction;
			if (affirmativeAction != null)
			{
				affirmativeAction(this.InputText);
			}
			base.CloseQuery();
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000165E8 File Offset: 0x000147E8
		public override void ExecuteNegativeAction()
		{
			Action negativeAction = this._data.NegativeAction;
			if (negativeAction != null)
			{
				negativeAction();
			}
			base.CloseQuery();
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00016606 File Offset: 0x00014806
		public override void OnClearData()
		{
			base.OnClearData();
			this._data = null;
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000166AC File Offset: 0x000148AC
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00016618 File Offset: 0x00014818
		[DataSourceProperty]
		public string InputText
		{
			get
			{
				return this._inputText;
			}
			set
			{
				if (value != this._inputText)
				{
					this._inputText = value;
					base.OnPropertyChangedWithValue<string>(value, "InputText");
					Func<string, Tuple<bool, string>> textCondition = this._data.TextCondition;
					Tuple<bool, string> tuple = (textCondition != null) ? textCondition(value) : null;
					base.IsButtonOkEnabled = (tuple == null || tuple.Item1);
					this.DoneButtonDisabledReasonHint.HintText = (string.IsNullOrEmpty((tuple != null) ? tuple.Item2 : null) ? TextObject.GetEmpty() : new TextObject("{=!}" + tuple.Item2, null));
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x000166B4 File Offset: 0x000148B4
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x000166BC File Offset: 0x000148BC
		public bool IsInputObfuscated
		{
			get
			{
				return this._isInputObfuscated;
			}
			set
			{
				if (value != this._isInputObfuscated)
				{
					this._isInputObfuscated = value;
					base.OnPropertyChangedWithValue(value, "IsInputObfuscated");
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x000166DA File Offset: 0x000148DA
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x000166E2 File Offset: 0x000148E2
		[DataSourceProperty]
		public HintViewModel DoneButtonDisabledReasonHint
		{
			get
			{
				return this._doneButtonDisabledReasonHint;
			}
			set
			{
				if (value != this._doneButtonDisabledReasonHint)
				{
					this._doneButtonDisabledReasonHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DoneButtonDisabledReasonHint");
				}
			}
		}

		// Token: 0x040002B6 RID: 694
		private TextInquiryData _data;

		// Token: 0x040002B7 RID: 695
		[DataSourceProperty]
		private string _inputText;

		// Token: 0x040002B8 RID: 696
		private bool _isInputObfuscated;

		// Token: 0x040002B9 RID: 697
		private HintViewModel _doneButtonDisabledReasonHint;
	}
}
