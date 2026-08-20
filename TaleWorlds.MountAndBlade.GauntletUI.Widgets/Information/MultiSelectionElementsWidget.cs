using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information
{
	// Token: 0x02000146 RID: 326
	public class MultiSelectionElementsWidget : Widget
	{
		// Token: 0x06001140 RID: 4416 RVA: 0x0002F931 File Offset: 0x0002DB31
		public MultiSelectionElementsWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0002F945 File Offset: 0x0002DB45
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._updateRequired)
			{
				this.UpdateElementsList();
				this._updateRequired = false;
			}
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0002F963 File Offset: 0x0002DB63
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			if (child is ListPanel)
			{
				this._elementContainer = (child as ListPanel);
				this._elementContainer.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnElementAdded));
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0002F99C File Offset: 0x0002DB9C
		private void OnElementAdded(Widget parentWidget, Widget addedWidget)
		{
			this._updateRequired = true;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0002F9A8 File Offset: 0x0002DBA8
		private void UpdateElementsList()
		{
			this._elementsList.Clear();
			for (int i = 0; i < this._elementContainer.ChildCount; i++)
			{
				ButtonWidget item = this._elementContainer.GetChild(i).GetChild(0) as ButtonWidget;
				this._elementsList.Add(item);
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0002F9FA File Offset: 0x0002DBFA
		// (set) Token: 0x06001146 RID: 4422 RVA: 0x0002FA02 File Offset: 0x0002DC02
		[Editor(false)]
		public ButtonWidget DoneButtonWidget
		{
			get
			{
				return this._doneButtonWidget;
			}
			set
			{
				if (this._doneButtonWidget != value)
				{
					this._doneButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "DoneButtonWidget");
				}
			}
		}

		// Token: 0x040007D0 RID: 2000
		private bool _updateRequired;

		// Token: 0x040007D1 RID: 2001
		private List<ButtonWidget> _elementsList = new List<ButtonWidget>();

		// Token: 0x040007D2 RID: 2002
		private ButtonWidget _doneButtonWidget;

		// Token: 0x040007D3 RID: 2003
		private ListPanel _elementContainer;
	}
}
