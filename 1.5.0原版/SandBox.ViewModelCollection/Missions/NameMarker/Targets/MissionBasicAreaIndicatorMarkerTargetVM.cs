using System;
using SandBox.Objects.AreaMarkers;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets
{
	// Token: 0x02000038 RID: 56
	public class MissionBasicAreaIndicatorMarkerTargetVM : MissionNameMarkerTargetVM<BasicAreaIndicator>
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x0001134C File Offset: 0x0000F54C
		public MissionBasicAreaIndicatorMarkerTargetVM(BasicAreaIndicator target, Vec3 position) : base(target)
		{
			base.NameType = "Passage";
			base.IconType = (string.IsNullOrEmpty(base.Target.Type) ? "common_area" : base.Target.Type);
			this._position = position;
			this.RefreshValues();
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000113A2 File Offset: 0x0000F5A2
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, this._position + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000113BB File Offset: 0x0000F5BB
		protected override TextObject GetName()
		{
			return base.Target.GetName();
		}

		// Token: 0x04000220 RID: 544
		private readonly Vec3 _position;
	}
}
