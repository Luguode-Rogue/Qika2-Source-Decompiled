using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x0200002D RID: 45
	public class ListPanelDropdownWidget : DropdownWidget
	{
		// Token: 0x06000245 RID: 581 RVA: 0x000083D8 File Offset: 0x000065D8
		public ListPanelDropdownWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000083E1 File Offset: 0x000065E1
		protected override void OpenPanel()
		{
			base.OpenPanel();
			if (this.ListPanelContainer != null)
			{
				this.ListPanelContainer.IsVisible = true;
			}
			base.Button.IsSelected = true;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00008409 File Offset: 0x00006609
		protected override void ClosePanel()
		{
			if (this.ListPanelContainer != null)
			{
				this.ListPanelContainer.IsVisible = false;
			}
			base.Button.IsSelected = false;
			base.ClosePanel();
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00008431 File Offset: 0x00006631
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00008439 File Offset: 0x00006639
		[Editor(false)]
		public Widget ListPanelContainer
		{
			get
			{
				return this._listPanelContainer;
			}
			set
			{
				if (this._listPanelContainer != value)
				{
					this._listPanelContainer = value;
					base.OnPropertyChanged<Widget>(value, "ListPanelContainer");
				}
			}
		}

		// Token: 0x04000110 RID: 272
		private Widget _listPanelContainer;
	}
}
