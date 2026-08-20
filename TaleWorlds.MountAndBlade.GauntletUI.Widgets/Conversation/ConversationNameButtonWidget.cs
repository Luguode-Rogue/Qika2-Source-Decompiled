using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Conversation
{
	// Token: 0x0200016E RID: 366
	public class ConversationNameButtonWidget : ButtonWidget
	{
		// Token: 0x06001343 RID: 4931 RVA: 0x00034825 File Offset: 0x00032A25
		public ConversationNameButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0003482E File Offset: 0x00032A2E
		protected override void OnHoverBegin()
		{
			base.OnHoverBegin();
			this.RelationBarContainer.IsVisible = this.IsRelationEnabled;
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00034847 File Offset: 0x00032A47
		protected override void OnHoverEnd()
		{
			base.OnHoverEnd();
			this.RelationBarContainer.IsVisible = false;
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x0003485B File Offset: 0x00032A5B
		// (set) Token: 0x06001347 RID: 4935 RVA: 0x00034863 File Offset: 0x00032A63
		[Editor(false)]
		public bool IsRelationEnabled
		{
			get
			{
				return this._isRelationEnabled;
			}
			set
			{
				if (value != this._isRelationEnabled)
				{
					this._isRelationEnabled = value;
					base.OnPropertyChanged(value, "IsRelationEnabled");
				}
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x00034881 File Offset: 0x00032A81
		// (set) Token: 0x06001349 RID: 4937 RVA: 0x00034889 File Offset: 0x00032A89
		[Editor(false)]
		public Widget RelationBarContainer
		{
			get
			{
				return this._relationBarContainer;
			}
			set
			{
				if (value != this._relationBarContainer)
				{
					this._relationBarContainer = value;
					base.OnPropertyChanged<Widget>(value, "RelationBarContainer");
				}
			}
		}

		// Token: 0x040008BC RID: 2236
		private bool _isRelationEnabled;

		// Token: 0x040008BD RID: 2237
		private Widget _relationBarContainer;
	}
}
