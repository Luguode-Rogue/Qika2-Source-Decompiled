using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets
{
	// Token: 0x0200003A RID: 58
	public class MissionGenericMarkerTargetVM : MissionNameMarkerTargetBaseVM
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00011511 File Offset: 0x0000F711
		public MissionGenericMarkerTargetVM(string identifier, string nameType, string iconType, Vec3 position, TextObject name)
		{
			this.Identifier = identifier;
			base.NameType = nameType;
			base.IconType = iconType;
			this._position = position;
			this._name = name;
			this.RefreshValues();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00011544 File Offset: 0x0000F744
		public override bool Equals(MissionNameMarkerTargetBaseVM other)
		{
			MissionGenericMarkerTargetVM missionGenericMarkerTargetVM;
			return (missionGenericMarkerTargetVM = (other as MissionGenericMarkerTargetVM)) != null && missionGenericMarkerTargetVM.Identifier == this.Identifier;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001156E File Offset: 0x0000F76E
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, this._position + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00011587 File Offset: 0x0000F787
		protected override TextObject GetName()
		{
			return this._name;
		}

		// Token: 0x04000222 RID: 546
		public readonly string Identifier;

		// Token: 0x04000223 RID: 547
		private readonly Vec3 _position;

		// Token: 0x04000224 RID: 548
		private readonly TextObject _name;
	}
}
