using System;
using TaleWorlds.Library;

namespace NavalDLC
{
	// Token: 0x02000029 RID: 41
	public class VirtualFolders
	{
		// Token: 0x02000197 RID: 407
		[VirtualDirectory("__MODULE_NAME__NavalDLC__MODULE_NAME__\\Parameters")]
		public class Parameters
		{
			// Token: 0x04000CC7 RID: 3271
			[VirtualFile("Version.xml", "<Version>\t<Singleplayer Value=\"v1.3.0.120240\"/></Version>")]
			public string Version;
		}
	}
}
