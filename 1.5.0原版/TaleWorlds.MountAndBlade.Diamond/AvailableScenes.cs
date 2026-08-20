using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000ED RID: 237
	[Serializable]
	public class AvailableScenes
	{
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00005250 File Offset: 0x00003450
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00005257 File Offset: 0x00003457
		public static AvailableScenes Empty { get; private set; } = new AvailableScenes(new Dictionary<string, string[]>());

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00005270 File Offset: 0x00003470
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00005278 File Offset: 0x00003478
		public Dictionary<string, string[]> ScenesByGameTypes { get; set; }

		// Token: 0x06000488 RID: 1160 RVA: 0x00005281 File Offset: 0x00003481
		public AvailableScenes()
		{
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00005289 File Offset: 0x00003489
		public AvailableScenes(Dictionary<string, string[]> scenesByGameTypes)
		{
			this.ScenesByGameTypes = scenesByGameTypes;
		}
	}
}
