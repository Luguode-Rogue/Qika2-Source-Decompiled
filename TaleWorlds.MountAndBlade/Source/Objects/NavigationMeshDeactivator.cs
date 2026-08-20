using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.Source.Objects
{
	// Token: 0x020003CF RID: 975
	public class NavigationMeshDeactivator : ScriptComponentBehavior
	{
		// Token: 0x060036A7 RID: 13991 RVA: 0x000E2053 File Offset: 0x000E0253
		public void DisableAssignedFaces(Scene scene)
		{
			scene.SetAbilityOfFacesWithId(this.DisableFaceWithId, false);
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x000E2063 File Offset: 0x000E0263
		public void EnableAssignedFaces(Scene scene)
		{
			scene.SetAbilityOfFacesWithId(this.DisableFaceWithId, true);
		}

		// Token: 0x0400176C RID: 5996
		public int DisableFaceWithId = -1;

		// Token: 0x0400176D RID: 5997
		public int DisableFaceWithIdForAnimals = -1;
	}
}
