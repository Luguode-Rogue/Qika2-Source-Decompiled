using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000132 RID: 306
	[Serializable]
	public class LobbyNotification
	{
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x0000BF17 File Offset: 0x0000A117
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x0000BF1F File Offset: 0x0000A11F
		public int Id { get; set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x0000BF28 File Offset: 0x0000A128
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x0000BF30 File Offset: 0x0000A130
		public NotificationType Type { get; set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x0000BF39 File Offset: 0x0000A139
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x0000BF41 File Offset: 0x0000A141
		public DateTime Date { get; set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x0000BF4A File Offset: 0x0000A14A
		// (set) Token: 0x06000839 RID: 2105 RVA: 0x0000BF52 File Offset: 0x0000A152
		public string Message { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x0000BF5B File Offset: 0x0000A15B
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x0000BF63 File Offset: 0x0000A163
		public Dictionary<string, string> Parameters { get; set; }

		// Token: 0x0600083C RID: 2108 RVA: 0x0000BF6C File Offset: 0x0000A16C
		public LobbyNotification()
		{
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0000BF74 File Offset: 0x0000A174
		public LobbyNotification(NotificationType type, DateTime date, string message)
		{
			this.Id = -1;
			this.Type = type;
			this.Date = date;
			this.Message = message;
			this.Parameters = new Dictionary<string, string>();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
		public LobbyNotification(int id, NotificationType type, DateTime date, string message, string serializedParameters)
		{
			this.Id = id;
			this.Type = type;
			this.Date = date;
			this.Message = message;
			try
			{
				this.Parameters = JsonConvert.DeserializeObject<Dictionary<string, string>>(serializedParameters);
			}
			catch (Exception)
			{
				this.Parameters = new Dictionary<string, string>();
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0000C004 File Offset: 0x0000A204
		public string GetParametersAsString()
		{
			string result = "{}";
			try
			{
				result = JsonConvert.SerializeObject(this.Parameters, Formatting.None);
			}
			catch (Exception)
			{
			}
			return result;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0000C03C File Offset: 0x0000A23C
		public TextObject GetTextObjectOfMessage()
		{
			TextObject result;
			if (!GameTexts.TryGetText(this.Message, out result, null))
			{
				result = new TextObject("{=!}" + this.Message, null);
			}
			return result;
		}

		// Token: 0x04000363 RID: 867
		public const string BadgeIdParameterName = "badge_id";

		// Token: 0x04000364 RID: 868
		public const string FriendRequesterParameterName = "friend_requester";
	}
}
