using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Conversation
{
	// Token: 0x0200016F RID: 367
	public class ConversationOptionListPanel : ListPanel
	{
		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x000348A7 File Offset: 0x00032AA7
		// (set) Token: 0x0600134B RID: 4939 RVA: 0x000348AF File Offset: 0x00032AAF
		public ButtonWidget OptionButtonWidget { get; set; }

		// Token: 0x0600134C RID: 4940 RVA: 0x000348B8 File Offset: 0x00032AB8
		public ConversationOptionListPanel(UIContext context) : base(context)
		{
		}
	}
}
