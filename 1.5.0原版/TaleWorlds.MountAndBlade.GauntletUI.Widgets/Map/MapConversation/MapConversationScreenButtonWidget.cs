using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapConversation
{
	// Token: 0x02000126 RID: 294
	public class MapConversationScreenButtonWidget : ButtonWidget
	{
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0002B105 File Offset: 0x00029305
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x0002B10D File Offset: 0x0002930D
		public Widget ConversationParent { get; set; }

		// Token: 0x06000F89 RID: 3977 RVA: 0x0002B116 File Offset: 0x00029316
		public MapConversationScreenButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x0002B11F File Offset: 0x0002931F
		// (set) Token: 0x06000F8B RID: 3979 RVA: 0x0002B127 File Offset: 0x00029327
		public bool IsBarterActive
		{
			get
			{
				return this._isBarterActive;
			}
			set
			{
				if (this._isBarterActive != value)
				{
					this._isBarterActive = value;
					this.ConversationParent.IsVisible = !this.IsBarterActive;
				}
			}
		}

		// Token: 0x04000710 RID: 1808
		private bool _isBarterActive;
	}
}
