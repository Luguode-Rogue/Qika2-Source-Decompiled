using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Missions.Hints
{
	// Token: 0x020003F2 RID: 1010
	public class MissionHint
	{
		// Token: 0x060037B9 RID: 14265 RVA: 0x000E733C File Offset: 0x000E553C
		public MissionHint(TextObject description)
		{
			this.Description = description;
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x000E734B File Offset: 0x000E554B
		public static MissionHint CreateWithKeyAndAction(TextObject actionText, string hotKeyId)
		{
			TextObject textObject = GameTexts.FindText("str_key_action", null).CopyTextObject();
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(hotKeyId, 1f));
			textObject.SetTextVariable("ACTION", actionText);
			return new MissionHint(textObject);
		}

		// Token: 0x040017EF RID: 6127
		public readonly TextObject Description;
	}
}
