using System;
using TaleWorlds.GauntletUI;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x02000066 RID: 102
	public class PartyListPanel : NavigatableListPanel
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x000107B5 File Offset: 0x0000E9B5
		public PartyListPanel(UIContext context) : base(context)
		{
			base.ClearSelectedOnRemoval = true;
		}
	}
}
