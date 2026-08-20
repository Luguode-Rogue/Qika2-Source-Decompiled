using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Popup
{
	// Token: 0x02000062 RID: 98
	public class TextQueryParentWidget : Widget
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x00010159 File Offset: 0x0000E359
		public TextQueryParentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00010162 File Offset: 0x0000E362
		private void FocusOnTextQuery()
		{
			base.EventManager.FocusedWidget = this.TextInputWidget;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00010175 File Offset: 0x0000E375
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			if (this.TextInputWidget != null)
			{
				this.FocusOnTextQuery();
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001018B File Offset: 0x0000E38B
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00010193 File Offset: 0x0000E393
		[Editor(false)]
		public EditableTextWidget TextInputWidget
		{
			get
			{
				return this._editableTextWidget;
			}
			set
			{
				if (value != this._editableTextWidget)
				{
					this._editableTextWidget = value;
					this.FocusOnTextQuery();
				}
			}
		}

		// Token: 0x04000247 RID: 583
		private EditableTextWidget _editableTextWidget;
	}
}
