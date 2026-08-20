using System;
using SandBox.Objects.AreaMarkers;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets
{
	// Token: 0x02000037 RID: 55
	public class MissionAnimatedBasicAreaIndicatorMarkerTargetVM : MissionNameMarkerTargetVM<AnimatedBasicAreaIndicator>
	{
		// Token: 0x06000415 RID: 1045 RVA: 0x000112D0 File Offset: 0x0000F4D0
		public MissionAnimatedBasicAreaIndicatorMarkerTargetVM(AnimatedBasicAreaIndicator target) : base(target)
		{
			base.NameType = "Passage";
			base.IconType = (string.IsNullOrEmpty(base.Target.Type) ? "common_area" : base.Target.Type);
			this.RefreshValues();
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001131F File Offset: 0x0000F51F
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, base.Target.GetPosition() + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001133D File Offset: 0x0000F53D
		protected override TextObject GetName()
		{
			return base.Target.GetName();
		}
	}
}
