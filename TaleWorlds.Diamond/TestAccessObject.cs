using System;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class TestAccessObject : AccessObject
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x0000354C File Offset: 0x0000174C
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00003554 File Offset: 0x00001754
		[JsonProperty]
		public string UserName { get; private set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000355D File Offset: 0x0000175D
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00003565 File Offset: 0x00001765
		[JsonProperty]
		public string Password { get; private set; }

		// Token: 0x060000EB RID: 235 RVA: 0x0000356E File Offset: 0x0000176E
		public TestAccessObject()
		{
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003576 File Offset: 0x00001776
		public TestAccessObject(string userName, string password)
		{
			base.Type = "Test";
			this.UserName = userName;
			this.Password = password;
		}
	}
}
