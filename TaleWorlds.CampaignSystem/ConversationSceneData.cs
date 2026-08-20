using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000090 RID: 144
	public struct ConversationSceneData
	{
		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060012AB RID: 4779 RVA: 0x00056606 File Offset: 0x00054806
		// (set) Token: 0x060012AC RID: 4780 RVA: 0x0005660E File Offset: 0x0005480E
		public string SceneID { get; private set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x00056617 File Offset: 0x00054817
		// (set) Token: 0x060012AE RID: 4782 RVA: 0x0005661F File Offset: 0x0005481F
		public TerrainType Terrain { get; private set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060012AF RID: 4783 RVA: 0x00056628 File Offset: 0x00054828
		// (set) Token: 0x060012B0 RID: 4784 RVA: 0x00056630 File Offset: 0x00054830
		public List<TerrainType> TerrainTypes { get; private set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x00056639 File Offset: 0x00054839
		// (set) Token: 0x060012B2 RID: 4786 RVA: 0x00056641 File Offset: 0x00054841
		public ForestDensity ForestDensity { get; private set; }

		// Token: 0x060012B3 RID: 4787 RVA: 0x0005664A File Offset: 0x0005484A
		public ConversationSceneData(string sceneID, TerrainType terrain, List<TerrainType> terrainTypes, ForestDensity forestDensity)
		{
			this.SceneID = sceneID;
			this.Terrain = terrain;
			this.TerrainTypes = terrainTypes;
			this.ForestDensity = forestDensity;
		}
	}
}
