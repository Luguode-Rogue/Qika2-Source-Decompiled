using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002CC RID: 716
	public class AgentVisualHolder : IAgentVisual
	{
		// Token: 0x06002992 RID: 10642 RVA: 0x0009CD90 File Offset: 0x0009AF90
		public AgentVisualHolder(MatrixFrame frame, Equipment equipment, string name, BodyProperties bodyProperties)
		{
			this.SetFrame(ref frame);
			this._equipment = equipment;
			this._characterObjectStringID = name;
			this._bodyProperties = bodyProperties;
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x0009CDB6 File Offset: 0x0009AFB6
		public void SetAction(in ActionIndexCache actionName, float startProgress = 0f, bool forceFaceMorphRestart = true)
		{
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x0009CDB8 File Offset: 0x0009AFB8
		public GameEntity GetEntity()
		{
			return null;
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x0009CDBB File Offset: 0x0009AFBB
		public MBAgentVisuals GetVisuals()
		{
			return null;
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x0009CDBE File Offset: 0x0009AFBE
		public void SetFrame(ref MatrixFrame frame)
		{
			this._frame = frame;
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x0009CDCC File Offset: 0x0009AFCC
		public MatrixFrame GetFrame()
		{
			return this._frame;
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x0009CDD4 File Offset: 0x0009AFD4
		public BodyProperties GetBodyProperties()
		{
			return this._bodyProperties;
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x0009CDDC File Offset: 0x0009AFDC
		public void SetBodyProperties(BodyProperties bodyProperties)
		{
			this._bodyProperties = bodyProperties;
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x0009CDE5 File Offset: 0x0009AFE5
		public bool GetIsFemale()
		{
			return false;
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x0009CDE8 File Offset: 0x0009AFE8
		public string GetCharacterObjectID()
		{
			return this._characterObjectStringID;
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x0009CDF0 File Offset: 0x0009AFF0
		public void SetCharacterObjectID(string id)
		{
			this._characterObjectStringID = id;
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x0009CDF9 File Offset: 0x0009AFF9
		public Equipment GetEquipment()
		{
			return this._equipment;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x0009CE01 File Offset: 0x0009B001
		public void RefreshWithNewEquipment(Equipment equipment)
		{
			this._equipment = equipment;
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x0009CE0A File Offset: 0x0009B00A
		public void SetClothingColors(uint color1, uint color2)
		{
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x0009CE0C File Offset: 0x0009B00C
		public void GetClothingColors(out uint color1, out uint color2)
		{
			color1 = uint.MaxValue;
			color2 = uint.MaxValue;
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x0009CE14 File Offset: 0x0009B014
		public AgentVisualsData GetCopyAgentVisualsData()
		{
			return null;
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x0009CE17 File Offset: 0x0009B017
		public void Refresh(bool needBatchedVersionForWeaponMeshes, AgentVisualsData data, bool forceUseFaceCache = false)
		{
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x0009CE19 File Offset: 0x0009B019
		void IAgentVisual.SetAction(in ActionIndexCache actionName, float startProgress, bool forceFaceMorphRestart)
		{
			this.SetAction(actionName, startProgress, forceFaceMorphRestart);
		}

		// Token: 0x04000FF1 RID: 4081
		private MatrixFrame _frame;

		// Token: 0x04000FF2 RID: 4082
		private Equipment _equipment;

		// Token: 0x04000FF3 RID: 4083
		private string _characterObjectStringID;

		// Token: 0x04000FF4 RID: 4084
		private BodyProperties _bodyProperties;
	}
}
