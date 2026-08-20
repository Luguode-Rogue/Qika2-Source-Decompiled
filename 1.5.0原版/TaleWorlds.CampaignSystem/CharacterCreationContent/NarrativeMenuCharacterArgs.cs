using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x0200021E RID: 542
	public readonly struct NarrativeMenuCharacterArgs
	{
		// Token: 0x060020E6 RID: 8422 RVA: 0x00093D70 File Offset: 0x00091F70
		public NarrativeMenuCharacterArgs(string characterId, int age, string equipmentId, string animationId, string spawnPointEntityId, string leftHandItemId = "", string rightHandItemId = "", MountCreationKey mountCreationKey = null, bool isHuman = true, bool isFemale = false)
		{
			this.CharacterId = characterId;
			this.Age = age;
			this.EquipmentId = equipmentId;
			this.AnimationId = animationId;
			this.SpawnPointEntityId = spawnPointEntityId;
			this.LeftHandItemId = leftHandItemId;
			this.RightHandItemId = rightHandItemId;
			this.MountCreationKey = mountCreationKey;
			this.IsHuman = isHuman;
			this.IsFemale = isFemale;
		}

		// Token: 0x04000999 RID: 2457
		public readonly string CharacterId;

		// Token: 0x0400099A RID: 2458
		public readonly int Age;

		// Token: 0x0400099B RID: 2459
		public readonly string EquipmentId;

		// Token: 0x0400099C RID: 2460
		public readonly string AnimationId;

		// Token: 0x0400099D RID: 2461
		public readonly string SpawnPointEntityId;

		// Token: 0x0400099E RID: 2462
		public readonly string LeftHandItemId;

		// Token: 0x0400099F RID: 2463
		public readonly string RightHandItemId;

		// Token: 0x040009A0 RID: 2464
		public readonly MountCreationKey MountCreationKey;

		// Token: 0x040009A1 RID: 2465
		public readonly bool IsHuman;

		// Token: 0x040009A2 RID: 2466
		public readonly bool IsFemale;
	}
}
