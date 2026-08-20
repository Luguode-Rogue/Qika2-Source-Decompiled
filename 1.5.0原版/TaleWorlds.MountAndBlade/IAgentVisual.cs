using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002CB RID: 715
	public interface IAgentVisual
	{
		// Token: 0x06002985 RID: 10629
		void SetAction(in ActionIndexCache actionName, float startProgress = 0f, bool forceFaceMorphRestart = true);

		// Token: 0x06002986 RID: 10630
		MBAgentVisuals GetVisuals();

		// Token: 0x06002987 RID: 10631
		MatrixFrame GetFrame();

		// Token: 0x06002988 RID: 10632
		BodyProperties GetBodyProperties();

		// Token: 0x06002989 RID: 10633
		void SetBodyProperties(BodyProperties bodyProperties);

		// Token: 0x0600298A RID: 10634
		bool GetIsFemale();

		// Token: 0x0600298B RID: 10635
		string GetCharacterObjectID();

		// Token: 0x0600298C RID: 10636
		void SetCharacterObjectID(string id);

		// Token: 0x0600298D RID: 10637
		Equipment GetEquipment();

		// Token: 0x0600298E RID: 10638
		void SetClothingColors(uint color1, uint color2);

		// Token: 0x0600298F RID: 10639
		void GetClothingColors(out uint color1, out uint color2);

		// Token: 0x06002990 RID: 10640
		AgentVisualsData GetCopyAgentVisualsData();

		// Token: 0x06002991 RID: 10641
		void Refresh(bool needBatchedVersionForWeaponMeshes, AgentVisualsData data, bool forceUseFaceCache = false);
	}
}
