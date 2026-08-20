using System;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace SandBox.View.Map
{
	// Token: 0x02000049 RID: 73
	public class MapConversationTableauData
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00017278 File Offset: 0x00015478
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00017280 File Offset: 0x00015480
		public ConversationCharacterData PlayerCharacterData { get; private set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00017289 File Offset: 0x00015489
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00017291 File Offset: 0x00015491
		public ConversationCharacterData ConversationPartnerData { get; private set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0001729A File Offset: 0x0001549A
		// (set) Token: 0x0600026D RID: 621 RVA: 0x000172A2 File Offset: 0x000154A2
		public TerrainType ConversationTerrainType { get; private set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600026E RID: 622 RVA: 0x000172AB File Offset: 0x000154AB
		// (set) Token: 0x0600026F RID: 623 RVA: 0x000172B3 File Offset: 0x000154B3
		public float TimeOfDay { get; private set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000270 RID: 624 RVA: 0x000172BC File Offset: 0x000154BC
		// (set) Token: 0x06000271 RID: 625 RVA: 0x000172C4 File Offset: 0x000154C4
		public bool IsCurrentTerrainUnderSnow { get; private set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000272 RID: 626 RVA: 0x000172CD File Offset: 0x000154CD
		// (set) Token: 0x06000273 RID: 627 RVA: 0x000172D5 File Offset: 0x000154D5
		public Settlement Settlement { get; private set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000274 RID: 628 RVA: 0x000172DE File Offset: 0x000154DE
		// (set) Token: 0x06000275 RID: 629 RVA: 0x000172E6 File Offset: 0x000154E6
		public string LocationId { get; private set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000276 RID: 630 RVA: 0x000172EF File Offset: 0x000154EF
		// (set) Token: 0x06000277 RID: 631 RVA: 0x000172F7 File Offset: 0x000154F7
		public bool IsSnowing { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00017300 File Offset: 0x00015500
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00017308 File Offset: 0x00015508
		public bool IsRaining { get; private set; }

		// Token: 0x0600027A RID: 634 RVA: 0x00017311 File Offset: 0x00015511
		private MapConversationTableauData()
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0001731C File Offset: 0x0001551C
		public static MapConversationTableauData CreateFrom(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData, TerrainType terrainType, float timeOfDay, bool isCurrentTerrainUnderSnow, Settlement settlement, string locationId, bool isRaining, bool isSnowing)
		{
			return new MapConversationTableauData
			{
				PlayerCharacterData = playerCharacterData,
				ConversationPartnerData = conversationPartnerData,
				ConversationTerrainType = terrainType,
				TimeOfDay = timeOfDay,
				IsCurrentTerrainUnderSnow = isCurrentTerrainUnderSnow,
				Settlement = settlement,
				LocationId = locationId,
				IsRaining = isRaining,
				IsSnowing = isSnowing
			};
		}
	}
}
