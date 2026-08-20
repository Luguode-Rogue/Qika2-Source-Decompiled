using System;
using TaleWorlds.Localization;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000018 RID: 24
	public class AccessObjectResult
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002A37 File Offset: 0x00000C37
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002A3F File Offset: 0x00000C3F
		public AccessObject AccessObject { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002A48 File Offset: 0x00000C48
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002A50 File Offset: 0x00000C50
		public bool Success { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002A59 File Offset: 0x00000C59
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002A61 File Offset: 0x00000C61
		public TextObject FailReason { get; set; }

		// Token: 0x06000085 RID: 133 RVA: 0x00002A72 File Offset: 0x00000C72
		public static AccessObjectResult CreateSuccess(AccessObject accessObject)
		{
			return new AccessObjectResult
			{
				Success = true,
				AccessObject = accessObject
			};
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002A87 File Offset: 0x00000C87
		public static AccessObjectResult CreateFailed(TextObject failReason)
		{
			return new AccessObjectResult
			{
				Success = false,
				FailReason = failReason
			};
		}
	}
}
