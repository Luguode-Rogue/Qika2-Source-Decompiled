using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x0200021D RID: 541
	public class NarrativeMenuCharacter
	{
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x00093B98 File Offset: 0x00091D98
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x00093BA0 File Offset: 0x00091DA0
		public BodyProperties BodyProperties { get; private set; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x00093BA9 File Offset: 0x00091DA9
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x00093BB1 File Offset: 0x00091DB1
		public int Race { get; private set; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x00093BBA File Offset: 0x00091DBA
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x00093BC2 File Offset: 0x00091DC2
		public bool IsFemale { get; set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x00093BCB File Offset: 0x00091DCB
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x00093BD3 File Offset: 0x00091DD3
		public MBEquipmentRoster Equipment { get; private set; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x00093BDC File Offset: 0x00091DDC
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x00093BE4 File Offset: 0x00091DE4
		public string AnimationId { get; private set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x00093BED File Offset: 0x00091DED
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x00093BF5 File Offset: 0x00091DF5
		public MountCreationKey MountCreationKey { get; private set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00093BFE File Offset: 0x00091DFE
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x00093C06 File Offset: 0x00091E06
		public string Item1Id { get; private set; }

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x00093C0F File Offset: 0x00091E0F
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x00093C17 File Offset: 0x00091E17
		public string Item2Id { get; private set; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x00093C20 File Offset: 0x00091E20
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x00093C28 File Offset: 0x00091E28
		public EquipmentIndex RightHandEquipmentIndex { get; private set; }

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x00093C31 File Offset: 0x00091E31
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x00093C39 File Offset: 0x00091E39
		public EquipmentIndex LeftHandEquipmentIndex { get; private set; }

		// Token: 0x060020D8 RID: 8408 RVA: 0x00093C44 File Offset: 0x00091E44
		public NarrativeMenuCharacter(string stringId, BodyProperties bodyProperties, int race, bool isFemale)
		{
			this.StringId = stringId;
			this.BodyProperties = bodyProperties;
			this.Race = race;
			this.IsFemale = isFemale;
			this.IsHuman = true;
			this.SpawnPointEntityId = "spawnpoint_player_1";
			this.AnimationId = "act_inventory_idle_start";
			this.Equipment = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("player_char_creation_default");
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x00093CAB File Offset: 0x00091EAB
		public NarrativeMenuCharacter(string stringId)
		{
			this.StringId = stringId;
			this.IsHuman = false;
			this.SpawnPointEntityId = "spawnpoint_mount_1";
			this.AnimationId = "act_inventory_idle_start";
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x00093CD7 File Offset: 0x00091ED7
		public void UpdateBodyProperties(BodyProperties bodyProperties, int race, bool isFemale)
		{
			this.BodyProperties = bodyProperties;
			this.Race = race;
			this.IsFemale = isFemale;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x00093CEE File Offset: 0x00091EEE
		public void SetEquipment(MBEquipmentRoster equipment)
		{
			this.Equipment = equipment;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x00093CF7 File Offset: 0x00091EF7
		public void SetAnimationId(string animationId)
		{
			this.AnimationId = animationId;
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x00093D00 File Offset: 0x00091F00
		public void SetRightHandItem(string itemId)
		{
			this.Item1Id = itemId;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x00093D09 File Offset: 0x00091F09
		public void SetLeftHandItem(string itemId)
		{
			this.Item2Id = itemId;
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x00093D12 File Offset: 0x00091F12
		public void EquipRightHandItemWithEquipmentIndex(EquipmentIndex item)
		{
			this.RightHandEquipmentIndex = item;
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x00093D1B File Offset: 0x00091F1B
		public void EquipLeftHandItemWithEquipmentIndex(EquipmentIndex item)
		{
			this.LeftHandEquipmentIndex = item;
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x00093D24 File Offset: 0x00091F24
		public void SetSpawnPointEntityId(string spawnPointEntityId)
		{
			this.SpawnPointEntityId = spawnPointEntityId;
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x00093D30 File Offset: 0x00091F30
		public void ChangeAge(float age)
		{
			BodyProperties bodyProperties = this.BodyProperties;
			this.BodyProperties = FaceGen.GetBodyPropertiesWithAge(ref bodyProperties, age);
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x00093D52 File Offset: 0x00091F52
		public void SetMountCreationKey(MountCreationKey mountCreationKey)
		{
			this.MountCreationKey = mountCreationKey;
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x00093D5B File Offset: 0x00091F5B
		public void SetHorseItemId(string itemId)
		{
			this.Item1Id = itemId;
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x00093D64 File Offset: 0x00091F64
		public void SetHarnessItemId(string itemId)
		{
			this.Item2Id = itemId;
		}

		// Token: 0x0400098C RID: 2444
		public readonly string StringId;

		// Token: 0x0400098D RID: 2445
		public readonly bool IsHuman;

		// Token: 0x0400098E RID: 2446
		public string SpawnPointEntityId;
	}
}
