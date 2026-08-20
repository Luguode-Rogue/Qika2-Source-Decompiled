using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000080 RID: 128
	public class CampaignTutorial
	{
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x00051584 File Offset: 0x0004F784
		public TextObject Description
		{
			get
			{
				return GameTexts.FindText("str_campaign_tutorial_description", this.TutorialTypeId);
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x00051596 File Offset: 0x0004F796
		public TextObject Title
		{
			get
			{
				return GameTexts.FindText("str_campaign_tutorial_title", this.TutorialTypeId);
			}
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x000515A8 File Offset: 0x0004F7A8
		public CampaignTutorial(string tutorialType, int priority)
		{
			this.TutorialTypeId = tutorialType;
			this.Priority = priority;
		}

		// Token: 0x040004B8 RID: 1208
		public readonly string TutorialTypeId;

		// Token: 0x040004B9 RID: 1209
		public readonly int Priority;
	}
}
