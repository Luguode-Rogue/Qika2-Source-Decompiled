using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200008F RID: 143
	public struct SingleplayerBattleSceneData
	{
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x00056571 File Offset: 0x00054771
		// (set) Token: 0x0600129F RID: 4767 RVA: 0x00056579 File Offset: 0x00054779
		public string SceneID { get; private set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x00056582 File Offset: 0x00054782
		// (set) Token: 0x060012A1 RID: 4769 RVA: 0x0005658A File Offset: 0x0005478A
		public TerrainType Terrain { get; private set; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x00056593 File Offset: 0x00054793
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x0005659B File Offset: 0x0005479B
		public List<TerrainType> TerrainTypes { get; private set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x000565A4 File Offset: 0x000547A4
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x000565AC File Offset: 0x000547AC
		public ForestDensity ForestDensity { get; private set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x000565B5 File Offset: 0x000547B5
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x000565BD File Offset: 0x000547BD
		public List<int> MapIndices { get; private set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x000565C6 File Offset: 0x000547C6
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x000565CE File Offset: 0x000547CE
		public bool IsNaval { get; private set; }

		// Token: 0x060012AA RID: 4778 RVA: 0x000565D7 File Offset: 0x000547D7
		public SingleplayerBattleSceneData(string sceneID, TerrainType terrain, List<TerrainType> terrainTypes, ForestDensity forestDensity, List<int> mapIndices, bool isNaval)
		{
			this.SceneID = sceneID;
			this.Terrain = terrain;
			this.TerrainTypes = terrainTypes;
			this.ForestDensity = forestDensity;
			this.MapIndices = mapIndices;
			this.IsNaval = isNaval;
		}
	}
}
