using System;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001B RID: 27
	public readonly struct PortActionInfo
	{
		// Token: 0x06000226 RID: 550 RVA: 0x0000BE7A File Offset: 0x0000A07A
		private PortActionInfo(bool isRelevant, bool isEnabled, int goldCost, TextObject actionName, TextObject tooltip = null)
		{
			this.IsRelevant = isRelevant;
			this.IsEnabled = isEnabled;
			this.GoldCost = goldCost;
			this.ActionName = actionName;
			this.Tooltip = (tooltip ?? TextObject.GetEmpty());
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000BEAA File Offset: 0x0000A0AA
		public static PortActionInfo CreateValid(bool isEnabled, int goldCost, TextObject name, TextObject tooltip)
		{
			return new PortActionInfo(true, isEnabled, goldCost, name, tooltip);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000BEB6 File Offset: 0x0000A0B6
		public static PortActionInfo CreateInvalid(TextObject reason = null)
		{
			return new PortActionInfo(false, false, 0, TextObject.GetEmpty(), reason);
		}

		// Token: 0x040000DB RID: 219
		public readonly bool IsRelevant;

		// Token: 0x040000DC RID: 220
		public readonly bool IsEnabled;

		// Token: 0x040000DD RID: 221
		public readonly int GoldCost;

		// Token: 0x040000DE RID: 222
		public readonly TextObject ActionName;

		// Token: 0x040000DF RID: 223
		public readonly TextObject Tooltip;
	}
}
