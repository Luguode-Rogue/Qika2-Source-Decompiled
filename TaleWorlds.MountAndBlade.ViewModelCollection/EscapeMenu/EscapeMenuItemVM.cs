using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.EscapeMenu
{
	// Token: 0x0200007F RID: 127
	public class EscapeMenuItemVM : ViewModel
	{
		// Token: 0x06000A95 RID: 2709 RVA: 0x00025EBF File Offset: 0x000240BF
		public EscapeMenuItemVM(TextObject item, Action<object> onExecute, object identifier, Func<Tuple<bool, TextObject>> getIsDisabledAndReason, bool isPositiveBehaviored = false)
		{
			this._onExecute = onExecute;
			this._identifier = identifier;
			this._itemObj = item;
			this.ActionText = this._itemObj.ToString();
			this.IsPositiveBehaviored = isPositiveBehaviored;
			this._getIsDisabledAndReason = getIsDisabledAndReason;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00025F00 File Offset: 0x00024100
		public override void RefreshValues()
		{
			base.RefreshValues();
			Func<Tuple<bool, TextObject>> getIsDisabledAndReason = this._getIsDisabledAndReason;
			Tuple<bool, TextObject> tuple = (getIsDisabledAndReason != null) ? getIsDisabledAndReason() : null;
			this.IsDisabled = tuple.Item1;
			this.DisabledHint = new HintViewModel(tuple.Item2, null);
			this.ActionText = this._itemObj.ToString();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00025F55 File Offset: 0x00024155
		public void ExecuteAction()
		{
			this._onExecute(this._identifier);
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00025F68 File Offset: 0x00024168
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x00025F70 File Offset: 0x00024170
		[DataSourceProperty]
		public HintViewModel DisabledHint
		{
			get
			{
				return this._disabledHint;
			}
			set
			{
				if (value != this._disabledHint)
				{
					this._disabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DisabledHint");
				}
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00025F8E File Offset: 0x0002418E
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00025F96 File Offset: 0x00024196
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

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00025FB9 File Offset: 0x000241B9
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00025FC1 File Offset: 0x000241C1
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

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x00025FDF File Offset: 0x000241DF
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x00025FE7 File Offset: 0x000241E7
		[DataSourceProperty]
		public bool IsPositiveBehaviored
		{
			get
			{
				return this._isPositiveBehaviored;
			}
			set
			{
				if (value != this._isPositiveBehaviored)
				{
					this._isPositiveBehaviored = value;
					base.OnPropertyChangedWithValue(value, "IsPositiveBehaviored");
				}
			}
		}

		// Token: 0x040004DB RID: 1243
		private readonly object _identifier;

		// Token: 0x040004DC RID: 1244
		private readonly Action<object> _onExecute;

		// Token: 0x040004DD RID: 1245
		private readonly TextObject _itemObj;

		// Token: 0x040004DE RID: 1246
		private readonly Func<Tuple<bool, TextObject>> _getIsDisabledAndReason;

		// Token: 0x040004DF RID: 1247
		private HintViewModel _disabledHint;

		// Token: 0x040004E0 RID: 1248
		private string _actionText;

		// Token: 0x040004E1 RID: 1249
		private bool _isDisabled;

		// Token: 0x040004E2 RID: 1250
		private bool _isPositiveBehaviored;
	}
}
