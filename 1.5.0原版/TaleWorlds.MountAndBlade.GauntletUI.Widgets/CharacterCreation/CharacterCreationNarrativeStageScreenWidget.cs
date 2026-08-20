using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterCreation
{
	// Token: 0x02000185 RID: 389
	public class CharacterCreationNarrativeStageScreenWidget : Widget
	{
		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x000372FF File Offset: 0x000354FF
		// (set) Token: 0x0600143B RID: 5179 RVA: 0x00037307 File Offset: 0x00035507
		public ButtonWidget NextButton { get; set; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x00037310 File Offset: 0x00035510
		// (set) Token: 0x0600143D RID: 5181 RVA: 0x00037318 File Offset: 0x00035518
		public ButtonWidget PreviousButton { get; set; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x00037321 File Offset: 0x00035521
		// (set) Token: 0x0600143F RID: 5183 RVA: 0x00037329 File Offset: 0x00035529
		public ListPanel ItemList { get; set; }

		// Token: 0x06001440 RID: 5184 RVA: 0x00037332 File Offset: 0x00035532
		public CharacterCreationNarrativeStageScreenWidget(UIContext context) : base(context)
		{
		}
	}
}
