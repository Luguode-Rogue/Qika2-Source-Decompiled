using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E3 RID: 483
	public class MBUnusedResourceManager
	{
		// Token: 0x06001C9F RID: 7327 RVA: 0x00061EAF File Offset: 0x000600AF
		public static void SetMeshUsed(string meshName)
		{
			MBAPI.IMBWorld.SetMeshUsed(meshName);
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x00061EBC File Offset: 0x000600BC
		public static void SetMaterialUsed(string meshName)
		{
			MBAPI.IMBWorld.SetMaterialUsed(meshName);
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00061EC9 File Offset: 0x000600C9
		public static void SetBodyUsed(string bodyName)
		{
			MBAPI.IMBWorld.SetBodyUsed(bodyName);
		}
	}
}
