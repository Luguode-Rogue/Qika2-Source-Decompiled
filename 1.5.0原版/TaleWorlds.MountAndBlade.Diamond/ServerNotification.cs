using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class ServerNotification
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0000F0D7 File Offset: 0x0000D2D7
		public ServerNotificationType Type { get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0000F0DF File Offset: 0x0000D2DF
		public string Message { get; }

		// Token: 0x060009A6 RID: 2470 RVA: 0x0000F0E7 File Offset: 0x0000D2E7
		public ServerNotification(ServerNotificationType type, string message)
		{
			this.Type = type;
			this.Message = message;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0000F100 File Offset: 0x0000D300
		public TextObject GetTextObjectOfMessage()
		{
			TextObject result;
			if (!GameTexts.TryGetText(this.Message, out result, null))
			{
				result = new TextObject("{=!}" + this.Message, null);
			}
			return result;
		}
	}
}
