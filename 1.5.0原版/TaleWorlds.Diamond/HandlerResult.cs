using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200000D RID: 13
	public class HandlerResult
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000029CE File Offset: 0x00000BCE
		public bool IsSuccessful { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000029D6 File Offset: 0x00000BD6
		public string Error { get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000029DE File Offset: 0x00000BDE
		public Message NextMessage { get; }

		// Token: 0x06000048 RID: 72 RVA: 0x000029E6 File Offset: 0x00000BE6
		protected HandlerResult(bool isSuccessful, string error = null, Message followUp = null)
		{
			this.IsSuccessful = isSuccessful;
			this.Error = error;
			this.NextMessage = followUp;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002A03 File Offset: 0x00000C03
		public static HandlerResult CreateSuccessful()
		{
			return new HandlerResult(true, null, null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002A0D File Offset: 0x00000C0D
		public static HandlerResult CreateSuccessful(Message nextMessage)
		{
			return new HandlerResult(true, null, nextMessage);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002A17 File Offset: 0x00000C17
		public static HandlerResult CreateFailed(string error)
		{
			return new HandlerResult(false, error, null);
		}
	}
}
