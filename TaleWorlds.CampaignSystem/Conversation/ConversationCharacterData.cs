using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x02000242 RID: 578
	public struct ConversationCharacterData : ISerializableObject
	{
		// Token: 0x060022FB RID: 8955 RVA: 0x0009B5EC File Offset: 0x000997EC
		public ConversationCharacterData(CharacterObject character, PartyBase party = null, bool noHorse = false, bool noWeapon = false, bool spawnAfterFight = false, bool isCivilianEquipmentRequiredForLeader = false, bool isCivilianEquipmentRequiredForBodyGuardCharacters = false, bool noBodyguards = false)
		{
			this.Character = character;
			this.Party = party;
			this.NoHorse = noHorse;
			this.NoWeapon = noWeapon;
			this.NoBodyguards = noBodyguards;
			this.SpawnedAfterFight = spawnAfterFight;
			this.IsCivilianEquipmentRequiredForLeader = isCivilianEquipmentRequiredForLeader;
			this.IsCivilianEquipmentRequiredForBodyGuardCharacters = isCivilianEquipmentRequiredForBodyGuardCharacters;
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x0009B62C File Offset: 0x0009982C
		void ISerializableObject.DeserializeFrom(IReader reader)
		{
			MBGUID objectId = new MBGUID(reader.ReadUInt());
			this.Character = (CharacterObject)MBObjectManager.Instance.GetObject(objectId);
			int index = reader.ReadInt();
			this.Party = ConversationCharacterData.FindParty(index);
			this.NoHorse = reader.ReadBool();
			this.NoWeapon = reader.ReadBool();
			this.SpawnedAfterFight = reader.ReadBool();
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x0009B694 File Offset: 0x00099894
		void ISerializableObject.SerializeTo(IWriter writer)
		{
			writer.WriteUInt(this.Character.Id.InternalValue);
			writer.WriteInt((this.Party == null) ? -1 : this.Party.Index);
			writer.WriteBool(this.NoHorse);
			writer.WriteBool(this.NoWeapon);
			writer.WriteBool(this.SpawnedAfterFight);
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x0009B6FC File Offset: 0x000998FC
		private static PartyBase FindParty(int index)
		{
			MobileParty mobileParty = Campaign.Current.CampaignObjectManager.FindFirst<MobileParty>((MobileParty x) => x.Party.Index == index);
			if (mobileParty != null)
			{
				return mobileParty.Party;
			}
			Settlement settlement = Settlement.All.FirstOrDefaultQ((Settlement x) => x.Party.Index == index);
			if (settlement != null)
			{
				return settlement.Party;
			}
			return null;
		}

		// Token: 0x04000A34 RID: 2612
		public CharacterObject Character;

		// Token: 0x04000A35 RID: 2613
		public PartyBase Party;

		// Token: 0x04000A36 RID: 2614
		public bool NoHorse;

		// Token: 0x04000A37 RID: 2615
		public bool NoWeapon;

		// Token: 0x04000A38 RID: 2616
		public bool NoBodyguards;

		// Token: 0x04000A39 RID: 2617
		public bool SpawnedAfterFight;

		// Token: 0x04000A3A RID: 2618
		public bool IsCivilianEquipmentRequiredForLeader;

		// Token: 0x04000A3B RID: 2619
		public bool IsCivilianEquipmentRequiredForBodyGuardCharacters;
	}
}
