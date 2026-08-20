using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000062 RID: 98
	public static class ManagedDllFolder
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00008718 File Offset: 0x00006918
		public static string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(ManagedDllFolder._overridenFolder))
				{
					return ManagedDllFolder._overridenFolder;
				}
				if (ApplicationPlatform.CurrentPlatform == Platform.Orbis)
				{
					return "/app0/";
				}
				if (ApplicationPlatform.CurrentPlatform == Platform.Durango)
				{
					return "/";
				}
				return "";
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000874D File Offset: 0x0000694D
		public static void OverrideManagedDllFolder(string overridenFolder)
		{
			ManagedDllFolder._overridenFolder = overridenFolder;
		}

		// Token: 0x04000123 RID: 291
		private static string _overridenFolder;
	}
}
