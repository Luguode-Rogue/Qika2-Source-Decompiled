using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x02000106 RID: 262
	public class AutoClosePopupWidget : Widget
	{
		// Token: 0x06000DFE RID: 3582 RVA: 0x000266B0 File Offset: 0x000248B0
		public AutoClosePopupWidget(UIContext context) : base(context)
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				AutoClosePopupClosingWidget item;
				if ((item = (base.GetChild(i) as AutoClosePopupClosingWidget)) != null)
				{
					this._closingWidgets.Add(item);
				}
			}
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x000266FC File Offset: 0x000248FC
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible && base.EventManager.LatestMouseUpWidget != this.PopupParentWidget && base.EventManager.LatestMouseUpWidget != this._lastCheckedMouseUpWidget)
			{
				base.IsVisible = (base.EventManager.LatestMouseUpWidget == this || base.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget));
				this.CheckClosingWidgetsAndUpdateVisibility();
				this._lastCheckedMouseUpWidget = (base.IsVisible ? base.EventManager.LatestMouseUpWidget : null);
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00026788 File Offset: 0x00024988
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			AutoClosePopupClosingWidget item;
			if ((item = (child as AutoClosePopupClosingWidget)) != null)
			{
				this._closingWidgets.Add(item);
			}
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x000267B4 File Offset: 0x000249B4
		protected void CheckClosingWidgetsAndUpdateVisibility()
		{
			if (base.IsVisible)
			{
				using (List<AutoClosePopupClosingWidget>.Enumerator enumerator = this._closingWidgets.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.ShouldClosePopup())
						{
							base.IsVisible = false;
							break;
						}
					}
				}
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00026818 File Offset: 0x00024A18
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x00026820 File Offset: 0x00024A20
		[Editor(false)]
		public Widget PopupParentWidget
		{
			get
			{
				return this._popupParentWidget;
			}
			set
			{
				if (this._popupParentWidget != value)
				{
					this._popupParentWidget = value;
					base.OnPropertyChanged<Widget>(value, "PopupParentWidget");
				}
			}
		}

		// Token: 0x04000657 RID: 1623
		private List<AutoClosePopupClosingWidget> _closingWidgets = new List<AutoClosePopupClosingWidget>();

		// Token: 0x04000658 RID: 1624
		protected Widget _lastCheckedMouseUpWidget;

		// Token: 0x04000659 RID: 1625
		private Widget _popupParentWidget;
	}
}
