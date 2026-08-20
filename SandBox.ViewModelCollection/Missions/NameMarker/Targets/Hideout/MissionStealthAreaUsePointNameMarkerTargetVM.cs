using System;
using SandBox.Objects.Usables;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets.Hideout
{
	// Token: 0x0200003E RID: 62
	public class MissionStealthAreaUsePointNameMarkerTargetVM : MissionNameMarkerTargetBaseVM
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x00011710 File Offset: 0x0000F910
		public MissionStealthAreaUsePointNameMarkerTargetVM(StealthAreaUsePoint usePoint)
		{
			this._usePoint = usePoint;
			base.IconType = "call_troops";
			base.NameType = "Normal";
			this.RefreshValues();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001173B File Offset: 0x0000F93B
		public override bool Equals(MissionNameMarkerTargetBaseVM other)
		{
			return false;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00011740 File Offset: 0x0000F940
		public override void UpdatePosition(Camera missionCamera)
		{
			MatrixFrame globalFrame = this._usePoint.GameEntity.GetGlobalFrame();
			base.UpdatePositionWith(missionCamera, globalFrame.origin + Vec3.Up * 0.5f);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00011782 File Offset: 0x0000F982
		protected override TextObject GetName()
		{
			return new TextObject("{=GmjiZk9P}Call Troops", null);
		}

		// Token: 0x04000227 RID: 551
		private StealthAreaUsePoint _usePoint;
	}
}
